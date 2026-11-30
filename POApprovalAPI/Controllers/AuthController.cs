using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using POApprovalAPI.Services;

namespace POApprovalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    /// <summary>
    /// ERP historically appended a 1-char rights marker to LoginRights.Password.
    /// Portal: passwords without that marker stay as-is; markers are stripped when present.
    /// </summary>
    private static readonly HashSet<char> RightsIdentifiers = new(
        "agnpsmfrudehxAGNPSMFRUDEHX".ToCharArray());

    private readonly DatabaseService _database;
    private readonly AuthOptions _options;

    public AuthController(DatabaseService database, IOptions<AuthOptions> options)
    {
        _database = database;
        _options = options.Value;
    }

    /// <summary>
    /// Login against portal LoginRights (5115). Optional payroll (3445) fallback is off by default.
    /// Authority / Deptt come from poallocation on 5115 in the same round-trip.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var userName = (request.UserName ?? "").Trim();
        var password = NormalizeTypedPassword(request.Password);
        if (userName.Length == 0)
            return Unauthorized(new { message = "Invalid Username or Password" });

        string? empCode = null;
        string? fullName = null;
        object? authority = null;
        string? deptt = null;
        var authenticated = false;

        // Single round-trip: credentials + PO authority from 5115
        try
        {
            using var portal = _database.CreateConnection();
            var portalUser = await portal.QueryFirstOrDefaultAsync<LoginRow>(
                BuildPortalLoginSql(),
                PasswordMatchParams(userName, password));

            if (portalUser != null)
            {
                authenticated = true;
                empCode = portalUser.EmpCode;
                fullName = portalUser.FullName;
                authority = portalUser.Authority;
                deptt = portalUser.Deptt;

                // Passwords that already have no identifier stay unchanged;
                // ones still carrying a trailing rights letter get it removed.
                await TryStripStoredRightsIdentifierAsync(portal, userName);
            }
        }
        catch
        {
            // Fall through to optional payroll
        }

        // Optional payroll LoginRights (3445) — disabled on production by default
        if (!authenticated && _options.EnablePayrollLoginFallback)
        {
            try
            {
                using var payroll = _database.CreatePayrollLoginEntryConnection();
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
                await payroll.OpenAsync(cts.Token);
                var payUser = await payroll.QueryFirstOrDefaultAsync<LoginRow>(
                    BuildPayrollLoginSql(),
                    PasswordMatchParams(userName, password));

                if (payUser != null)
                {
                    authenticated = true;
                    empCode = payUser.EmpCode;
                    fullName = payUser.FullName;
                }
            }
            catch
            {
                // Keep unauthenticated
            }
        }

        if (!authenticated)
            return Unauthorized(new { message = "Invalid Username or Password" });

        return Ok(new
        {
            UserName = userName,
            EmpCode = empCode,
            FullName = fullName,
            authority,
            Deptt = deptt,
        });
    }

    /// <summary>
    /// Change password using plain passwords only (no rights identifier stored).
    /// </summary>
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        var userName = (request.UserName ?? "").Trim();
        var currentPassword = NormalizeTypedPassword(request.CurrentPassword);
        // New password is stored plain — drop a trailing rights letter if typed by habit.
        var newPassword = StripTypedRightsSuffix(NormalizeTypedPassword(request.NewPassword));
        if (userName.Length == 0 || currentPassword.Length == 0)
            return BadRequest(new { message = "Current password is required." });
        if (newPassword.Length < 3)
            return BadRequest(new { message = "New password must be at least 3 characters." });
        if (newPassword.Length > 50)
            return BadRequest(new { message = "New password is too long." });

        try
        {
            using var portal = _database.CreateConnection();
            var stored = await portal.QueryFirstOrDefaultAsync<string>(@"
SELECT RTRIM(Password)
FROM Loginentry.dbo.LoginRights WITH (NOLOCK)
WHERE LTRIM(RTRIM(Name)) = @UserName",
                new { UserName = userName });

            if (stored is null)
                return Unauthorized(new { message = "Invalid Username or Password" });

            if (!PasswordMatchesStored(stored, currentPassword))
                return Unauthorized(new { message = "Current password is incorrect." });

            var updated = await portal.ExecuteAsync(@"
UPDATE Loginentry.dbo.LoginRights
SET Password = @NewPassword
WHERE LTRIM(RTRIM(Name)) = @UserName",
                new { UserName = userName, NewPassword = newPassword });

            if (updated <= 0)
                return StatusCode(500, new { message = "Password could not be updated." });

            return Ok(new { message = "Password updated." });
        }
        catch
        {
            return StatusCode(500, new { message = "Password could not be updated." });
        }
    }

    /// <summary>
    /// If Password ends with a known rights identifier, remove that one character.
    /// Passwords that do not end with an identifier are left unchanged.
    /// </summary>
    private static async Task TryStripStoredRightsIdentifierAsync(
        System.Data.IDbConnection portal,
        string userName)
    {
        try
        {
            await portal.ExecuteAsync(@"
UPDATE Loginentry.dbo.LoginRights
SET Password = LEFT(RTRIM(Password), LEN(RTRIM(Password)) - 1)
WHERE LTRIM(RTRIM(Name)) = @UserName
  AND LEN(RTRIM(Password)) > 1
  AND RIGHT(RTRIM(Password), 1) IN ('a','g','n','p','s','m','f','r','u','d','e','h','x','A','G','N','P','S','M','F','R','U','D','E','H','X')",
                new { UserName = userName });
        }
        catch
        {
            // Login already succeeded; stripping is best-effort.
        }
    }

    private static string NormalizeTypedPassword(string? password)
        => (password ?? "").TrimEnd();

    /// <summary>
    /// Drop a trailing rights letter from typed input when present; otherwise leave unchanged.
    /// </summary>
    private static string StripTypedRightsSuffix(string password)
    {
        if (password.Length <= 1)
            return password;
        return RightsIdentifiers.Contains(password[^1])
            ? password[..^1]
            : password;
    }

    private static bool HasRightsSuffix(string stored)
    {
        var trimmed = stored.TrimEnd();
        return trimmed.Length > 1 && RightsIdentifiers.Contains(trimmed[^1]);
    }

    private static string PasswordCore(string stored)
    {
        var trimmed = stored.TrimEnd();
        return HasRightsSuffix(trimmed) ? trimmed[..^1] : trimmed;
    }

    private static bool PasswordMatchesStored(string stored, string typed)
    {
        var storedTrim = stored.TrimEnd();
        if (storedTrim == typed)
            return true;

        var typedCore = StripTypedRightsSuffix(typed);
        var storedCore = PasswordCore(storedTrim);

        // Stored without identifier: only exact (or typed-with-accidental-ident) match.
        if (!HasRightsSuffix(storedTrim))
            return storedTrim == typedCore;

        // Stored with identifier: accept plain core or core+ident.
        return storedCore == typed || storedCore == typedCore;
    }

    private static object PasswordMatchParams(string userName, string password)
    {
        var passwordCore = StripTypedRightsSuffix(password);
        return new
        {
            UserName = userName,
            Password = password,
            PasswordCore = passwordCore,
        };
    }

    /// <summary>
    /// Exact match always.
    /// Strip the last stored character only when it is a known rights identifier.
    /// Passwords without an identifier are not truncated for matching.
    /// </summary>
    private static string PasswordMatchSql(string passwordColumn)
        => $@"(
        RTRIM({passwordColumn}) = @Password
     OR RTRIM({passwordColumn}) = @PasswordCore
     OR (
            LEN(RTRIM({passwordColumn})) > 1
        AND RIGHT(RTRIM({passwordColumn}), 1) IN ('a','g','n','p','s','m','f','r','u','d','e','h','x','A','G','N','P','S','M','F','R','U','D','E','H','X')
        AND LEFT(RTRIM({passwordColumn}), LEN(RTRIM({passwordColumn})) - 1) = @Password
        )
     OR (
            LEN(RTRIM({passwordColumn})) > 1
        AND RIGHT(RTRIM({passwordColumn}), 1) IN ('a','g','n','p','s','m','f','r','u','d','e','h','x','A','G','N','P','S','M','F','R','U','D','E','H','X')
        AND LEFT(RTRIM({passwordColumn}), LEN(RTRIM({passwordColumn})) - 1) = @PasswordCore
        )
      )";

    private static string BuildPortalLoginSql()
        => $@"
SELECT
    LTRIM(RTRIM(l.Name)) AS UserName,
    NULLIF(LTRIM(RTRIM(l.EmpCode)), '') AS EmpCode,
    NULLIF(LTRIM(RTRIM(ISNULL(l.FullName, l.Name))), '') AS FullName,
    p.authority AS Authority,
    p.Deptt AS Deptt
FROM Loginentry.dbo.LoginRights l
LEFT JOIN poallocation p
    ON LTRIM(RTRIM(p.username)) = LTRIM(RTRIM(l.Name))
WHERE LTRIM(RTRIM(l.Name)) = @UserName
  AND {PasswordMatchSql("l.Password")}";

    private static string BuildPayrollLoginSql()
        => $@"
SELECT
    LTRIM(RTRIM(Name)) AS UserName,
    NULLIF(LTRIM(RTRIM(EmpCode)), '') AS EmpCode,
    NULLIF(LTRIM(RTRIM(ISNULL(FullName, Name))), '') AS FullName
FROM LoginRights WITH (NOLOCK)
WHERE LTRIM(RTRIM(Name)) = @UserName
  AND {PasswordMatchSql("Password")}";

    private sealed class LoginRow
    {
        public string? UserName { get; set; }
        public string? EmpCode { get; set; }
        public string? FullName { get; set; }
        public object? Authority { get; set; }
        public string? Deptt { get; set; }
    }
}

public class LoginRequest
{
    public string UserName { get; set; } = "";
    public string Password { get; set; } = "";
}

public class ChangePasswordRequest
{
    public string UserName { get; set; } = "";
    public string CurrentPassword { get; set; } = "";
    public string NewPassword { get; set; } = "";
}
