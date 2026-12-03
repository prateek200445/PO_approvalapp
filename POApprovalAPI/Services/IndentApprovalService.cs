using System.Data;
using System.Text;
using Dapper;
using Microsoft.Data.SqlClient;
using POApprovalAPI.Models;

namespace POApprovalAPI.Services;

/// <summary>
/// Purchase-indent approval from frmApprovePurchaseIndent.
/// Store HODs (LoginRights.IsstoreHOD = yes, except naresh.burad) act on ApproveHODIndent
/// and then allocate ApproveIndent. Other users act on ApproveIndent.
/// Authority 1 on IndentAllocation for this indent's company is the final approver.
/// </summary>
public class IndentApprovalService
{
    private const string ApprovalDateSql = "CONVERT(datetime, CONVERT(date, GETDATE()))";
    private const string NareshBurad = "naresh.burad";

    private static readonly string[] GroupCompanies =
    {
        "HCP Plastene Bulkpack Ltd",
        "HCP Plastene Bulkpack Ltd (UNIT - IV)",
        "HCP Plastene Bulkpack ltd (Vadodara)",
        "K.P. WOVEN PRIVATE LIMITED",
        "Plastene India Limited",
        "Plastene India Limited (Unit -II)",
        "Plastene Polyfilms Limited",
        "Oswal Extrusion Limited"
    };

    private readonly DatabaseService _database;
    private readonly ILogger<IndentApprovalService> _logger;

    public IndentApprovalService(DatabaseService database, ILogger<IndentApprovalService> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<IEnumerable<dynamic>> GetPendingAsync(string username)
    {
        using var connection = _database.CreateConnection();
        var user = username.Trim();
        var table = await UsesHodQueueAsync(connection, null, user)
            ? "ApproveHODIndent"
            : "ApproveIndent";

        var sql = $@"
WITH pending AS (
  SELECT
    IndentNo,
    MAX(IndentDate) AS IndentDate,
    COUNT(*) AS TotalItems,
    CAST(N'Pending' AS nvarchar(20)) AS Status
  FROM {table}
  WHERE ApprovalName = @username
    AND Status = 'Pending'
  GROUP BY IndentNo
)
SELECT x.*, c.CompanyName, g.GroupName
FROM pending x
OUTER APPLY (
  SELECT TOP 1 NULLIF(LTRIM(RTRIM(s.CompanyName)), N'') AS CompanyName
  FROM vw_storedeptt s
  WHERE s.Expr1 = x.IndentNo
) c
{GroupCompanySql.OuterApply("c.CompanyName")}
ORDER BY x.IndentDate DESC";

        return await connection.QueryAsync(sql, new { username = user });
    }

    public async Task<IndentDetailsResponse> GetDetailsAsync(string indentNo, string username)
    {
        using var connection = _database.CreateConnection();
        var user = username.Trim();
        var indent = indentNo.Trim();
        var hod = await UsesHodQueueAsync(connection, null, user);
        var authority = hod ? 0m : await GetAuthorityAsync(connection, null, user, indent);

        var header = await connection.QueryFirstOrDefaultAsync<IndentHeaderRow>(
            @"SELECT TOP 1
                NULLIF(LTRIM(RTRIM(CompanyName)), N'') AS CompanyName,
                NULLIF(LTRIM(RTRIM(Deptt)), N'') AS Department,
                NULLIF(LTRIM(RTRIM(purpose)), N'') AS Purpose,
                NULLIF(LTRIM(RTRIM(IndentSignal)), N'') AS IndentSignal
              FROM storedeptt WITH (NOLOCK)
              WHERE storecode = @indent",
            new { indent });

        var lineSql = hod
            ? LineSql("ApproveHODIndent", "a.Status = 'Pending'")
            : authority == 1
                ? LineSql("ApproveIndent", "(ISNULL(LTRIM(RTRIM(i.Approved)), N'') = N'' OR i.Approved = N'Pending')")
                : LineSql("ApproveIndent", "a.Status = 'Pending'");

        var items = (await connection.QueryAsync<IndentLineDto>(lineSql, new { indent, username = user })).ToList();

        string? approvedBy = null;
        if (!hod)
        {
            approvedBy = await connection.ExecuteScalarAsync<string?>(
                @"SELECT TOP 1 ApprovalName
                  FROM ApproveIndent WITH (NOLOCK)
                  WHERE IndentNo = @indent AND Status = 'Approved'",
                new { indent });
        }

        return new IndentDetailsResponse
        {
            IsStoreHod = hod,
            Authority = authority,
            CompanyName = header?.CompanyName,
            Department = header?.Department,
            Purpose = header?.Purpose ?? items.FirstOrDefault()?.Purpose,
            IndentSignal = header?.IndentSignal,
            ApprovedBy = string.IsNullOrWhiteSpace(approvedBy) ? null : approvedBy.Trim(),
            Items = items
        };
    }

    public async Task<IEnumerable<dynamic>> GetWorkflowAsync(string indentNo)
    {
        using var connection = _database.CreateConnection();
        var indent = indentNo.Trim();

        try
        {
            return await connection.QueryAsync(
                @"SELECT ApprovalName, Status, ApprovalDate, TransId, Stage
                  FROM (
                    SELECT
                      ApprovalName,
                      MAX(Status) AS Status,
                      MAX(HODApprovalDate) AS ApprovalDate,
                      CAST(NULL AS int) AS TransId,
                      CAST(N'Store HOD' AS nvarchar(30)) AS Stage,
                      0 AS SortGroup
                    FROM ApproveHODIndent WITH (NOLOCK)
                    WHERE IndentNo = @indent
                    GROUP BY ApprovalName
                    UNION ALL
                    SELECT
                      ApprovalName,
                      MAX(Status) AS Status,
                      MAX(ApprovalDate) AS ApprovalDate,
                      MIN(TransId) AS TransId,
                      CAST(N'Approver' AS nvarchar(30)) AS Stage,
                      1 AS SortGroup
                    FROM ApproveIndent WITH (NOLOCK)
                    WHERE IndentNo = @indent
                    GROUP BY ApprovalName
                  ) w
                  ORDER BY SortGroup, TransId",
                new { indent });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "HOD workflow query failed for indent {IndentNo}; returning ApproveIndent only.", indent);
            return await connection.QueryAsync(
                @"SELECT
                    ApprovalName,
                    MAX(Status) AS Status,
                    MAX(ApprovalDate) AS ApprovalDate,
                    MIN(TransId) AS TransId,
                    CAST(N'Approver' AS nvarchar(30)) AS Stage
                  FROM ApproveIndent WITH (NOLOCK)
                  WHERE IndentNo = @indent
                  GROUP BY ApprovalName
                  ORDER BY MIN(TransId)",
                new { indent });
        }
    }

    public async Task<IEnumerable<dynamic>> GetItemHistoryAsync(string itemCode, string companyName)
    {
        using var connection = _database.CreateConnection();
        return await connection.QueryAsync(
            @"SELECT TOP 5
                expr1 AS IndentNo,
                Sysdate,
                Deptt,
                Qty,
                Purpose,
                Required
              FROM Vw_StoreDeptt WITH (NOLOCK)
              WHERE itemcode = @itemCode
                AND companyname = @companyName
                AND iscancel = 'no'
                AND indentapproved = 'Approved'
              ORDER BY sysdate DESC",
            new { itemCode = itemCode.Trim(), companyName = companyName.Trim() });
    }

    public async Task<IndentGroupStockResponse> GetGroupStockAsync(IReadOnlyList<IndentStockLine> items)
    {
        var selected = items
            .Where(item => !string.IsNullOrWhiteSpace(item.ItemCode))
            .GroupBy(item => item.ItemCode.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .ToList();

        var response = new IndentGroupStockResponse
        {
            Companies = GroupCompanies.ToList()
        };
        if (selected.Count == 0)
            return response;

        var sql = new StringBuilder("SELECT ItemCode");
        var parameters = new DynamicParameters();
        var codes = selected.Select(item => item.ItemCode.Trim()).ToList();
        parameters.Add("ItemCodes", codes);
        parameters.Add("Companies", GroupCompanies);

        for (var c = 0; c < GroupCompanies.Length; c++)
        {
            sql.Append(", ISNULL(MAX(CASE WHEN CompanyName = @Company");
            sql.Append(c);
            sql.Append(" THEN StkInHand END), 0) AS Stock");
            sql.Append(c);
            parameters.Add("Company" + c, GroupCompanies[c]);
        }

        sql.Append(@"
FROM Item WITH (NOLOCK)
WHERE ItemCode IN @ItemCodes
  AND CompanyName IN @Companies
GROUP BY ItemCode");

        using var connection = _database.CreateConnection();
        var rows = (await connection.QueryAsync(sql.ToString(), parameters)).ToList();
        var byCode = new Dictionary<string, IDictionary<string, object>>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in rows)
        {
            if (row is not IDictionary<string, object> dict)
                continue;
            var code = Convert.ToString(dict["ItemCode"])?.Trim();
            if (!string.IsNullOrEmpty(code) && !byCode.ContainsKey(code))
                byCode[code] = dict;
        }

        foreach (var item in selected)
        {
            var code = item.ItemCode.Trim();
            byCode.TryGetValue(code, out var dict);
            var stocks = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            decimal total = 0;
            for (var c = 0; c < GroupCompanies.Length; c++)
            {
                decimal stock = 0;
                if (dict != null && dict.TryGetValue("Stock" + c, out var value) && value != null && value != DBNull.Value)
                    stock = Convert.ToDecimal(value);
                stocks[GroupCompanies[c]] = stock;
                total += stock;
            }

            response.Items.Add(new IndentGroupStockRow
            {
                ItemCode = code,
                ItemName = item.ItemName,
                Unit = item.Unit,
                Stocks = stocks,
                Total = total
            });
        }

        return response;
    }

    public async Task<IndentActionResult> ApproveAsync(IndentApprovalRequest request)
    {
        var user = request.Username.Trim();
        var indent = request.IndentNo.Trim();
        var lines = request.ResolvedLines();
        if (user.Length == 0 || indent.Length == 0 || lines.Count == 0)
            return IndentActionResult.Fail("Username, indent number, and at least one line are required.");

        using var connection = _database.CreateConnection();
        using var tx = connection.BeginTransaction();
        try
        {
            var hod = await UsesHodQueueAsync(connection, tx, user);
            var authority = hod ? 0m : await GetAuthorityAsync(connection, tx, user, indent);
            var updated = 0;
            var anyLineComplete = false;

            foreach (var line in lines)
            {
                var subCode = line.IndentSubCode.Trim();
                if (hod)
                {
                    var rows = await connection.ExecuteAsync(
                        $@"UPDATE ApproveHODIndent
                           SET Status = 'Approved',
                               HODApprovalDate = {ApprovalDateSql}
                           WHERE IndentNo = @indent
                             AND IndentSubcode = @subCode
                             AND ApprovalName = @user",
                        new { indent, subCode, user },
                        tx);
                    if (rows == 0)
                        continue;

                    await AllocateIndentAsync(connection, tx, indent, subCode);
                    updated++;
                }
                else
                {
                    var ownsLine = await connection.ExecuteScalarAsync<int>(
                        @"SELECT COUNT(1)
                          FROM ApproveIndent WITH (NOLOCK)
                          WHERE IndentNo = @indent
                            AND IndentSubCode = @subCode
                            AND ApprovalName = @user",
                        new { indent, subCode, user },
                        tx);
                    if (ownsLine == 0)
                        continue;

                    await connection.ExecuteAsync(
                        $@"UPDATE ApproveIndent
                           SET Status = 'Approved',
                               ApprovalDate = {ApprovalDateSql}
                           WHERE IndentNo = @indent
                             AND IndentSubCode = @subCode
                             AND ApprovalName = @user",
                        new { indent, subCode, user },
                        tx);

                    if (line.Qty.HasValue)
                    {
                        await connection.ExecuteAsync(
                            @"UPDATE iteminfo
                              SET Qty = @qty
                              WHERE storecode = @indent AND code = @subCode",
                            new { qty = line.Qty.Value, indent, subCode },
                            tx);
                    }

                    var pendingLeft = await connection.ExecuteScalarAsync<int>(
                        @"SELECT COUNT(1)
                          FROM ApproveIndent
                          WHERE IndentNo = @indent
                            AND IndentSubCode = @subCode
                            AND Status = 'Pending'",
                        new { indent, subCode },
                        tx);
                    if (pendingLeft == 0)
                        anyLineComplete = true;

                    if (authority == 1)
                    {
                        await connection.ExecuteAsync(
                            @"UPDATE iteminfo
                              SET Approved = 'Approved'
                              WHERE storecode = @indent AND code = @subCode",
                            new { indent, subCode },
                            tx);

                        await connection.ExecuteAsync(
                            $@"UPDATE ApproveIndent
                               SET Status = @closedStatus,
                                   ApprovalDate = {ApprovalDateSql}
                               WHERE IndentNo = @indent
                                 AND IndentSubCode = @subCode
                                 AND Status <> 'Approved'",
                            new { indent, subCode, closedStatus = "Approved by " + user },
                            tx);
                    }

                    updated++;
                }
            }

            if (!hod && anyLineComplete)
                await SetIndentSignalAsync(connection, tx, indent);

            if (updated == 0)
            {
                tx.Rollback();
                return IndentActionResult.Fail("No indent lines matched your approval.");
            }

            tx.Commit();
            return IndentActionResult.Ok(updated);
        }
        catch (Exception ex)
        {
            tx.Rollback();
            _logger.LogError(ex, "Indent approve failed for {IndentNo} / {User}", indent, user);
            throw;
        }
    }

    public async Task<IndentActionResult> RejectAsync(IndentApprovalRequest request)
    {
        var user = request.Username.Trim();
        var indent = request.IndentNo.Trim();
        var lines = request.ResolvedLines();
        if (user.Length == 0 || indent.Length == 0 || lines.Count == 0)
            return IndentActionResult.Fail("Username, indent number, and at least one line are required.");

        using var connection = _database.CreateConnection();
        using var tx = connection.BeginTransaction();
        try
        {
            var hod = await UsesHodQueueAsync(connection, tx, user);
            var updated = 0;

            foreach (var line in lines)
            {
                var subCode = line.IndentSubCode.Trim();
                var itemCode = line.ItemCode.Trim();
                if (itemCode.Length == 0)
                {
                    itemCode = await connection.ExecuteScalarAsync<string>(
                        @"SELECT TOP 1 itemcode
                          FROM iteminfo WITH (NOLOCK)
                          WHERE storecode = @indent AND code = @subCode",
                        new { indent, subCode },
                        tx) ?? "";
                }

                int rows;
                if (hod)
                {
                    rows = await connection.ExecuteAsync(
                        $@"UPDATE ApproveHODIndent
                           SET Status = 'Rejected',
                               HODApprovalDate = {ApprovalDateSql}
                           WHERE IndentNo = @indent
                             AND IndentSubcode = @subCode
                             AND ApprovalName = @user",
                        new { indent, subCode, user },
                        tx);
                }
                else
                {
                    rows = await connection.ExecuteAsync(
                        @"UPDATE ApproveIndent
                          SET Status = 'Rejected'
                          WHERE IndentNo = @indent
                            AND IndentSubCode = @subCode
                            AND ApprovalName = @user",
                        new { indent, subCode, user },
                        tx);
                }

                if (rows == 0)
                    continue;

                if (itemCode.Length > 0)
                {
                    await connection.ExecuteAsync(
                        @"UPDATE iteminfo
                          SET Approved = 'Rejected'
                          WHERE storecode = @indent AND itemcode = @itemCode",
                        new { indent, itemCode },
                        tx);
                }

                updated++;
            }

            if (updated == 0)
            {
                tx.Rollback();
                return IndentActionResult.Fail("No indent lines matched your rejection.");
            }

            tx.Commit();
            return IndentActionResult.Ok(updated);
        }
        catch (Exception ex)
        {
            tx.Rollback();
            _logger.LogError(ex, "Indent reject failed for {IndentNo} / {User}", indent, user);
            throw;
        }
    }

    private async Task AllocateIndentAsync(SqlConnection connection, IDbTransaction tx, string indent, string subCode)
    {
        await connection.ExecuteAsync(
            @"DELETE FROM ApproveIndent
              WHERE IndentNo = @indent AND IndentSubCode = @subCode",
            new { indent, subCode },
            tx);

        var source = await connection.QueryFirstOrDefaultAsync<IndentAllocSource>(
            @"SELECT TOP 1
                NULLIF(LTRIM(RTRIM(i.DepttReq)), N'') AS DepttReq,
                s.sysdate AS Sysdate,
                NULLIF(LTRIM(RTRIM(s.CompanyName)), N'') AS CompanyName
              FROM storedeptt s WITH (NOLOCK)
              INNER JOIN iteminfo i WITH (NOLOCK) ON s.storecode = i.storecode
              WHERE s.storecode = @indent AND i.code = @subCode",
            new { indent, subCode },
            tx);

        if (string.IsNullOrWhiteSpace(source?.CompanyName))
            return;

        var dept = source.DepttReq ?? "";
        var indentDate = source.Sysdate?.Date ?? DateTime.Today;
        var approvers = (await connection.QueryAsync<string>(
            @"SELECT DISTINCT LTRIM(RTRIM(username))
              FROM IndentAllocation WITH (NOLOCK)
              WHERE LTRIM(RTRIM(companyname)) = @company
                AND Deptt LIKE '%' + @dept + '%'",
            new { company = source.CompanyName.Trim(), dept },
            tx)).Where(name => !string.IsNullOrWhiteSpace(name)).Distinct(StringComparer.OrdinalIgnoreCase);

        foreach (var approver in approvers)
        {
            await connection.ExecuteAsync(
                @"INSERT INTO ApproveIndent (IndentNo, IndentSubCode, ApprovalName, Status, IndentDate, ApprovalDate)
                  VALUES (@indent, @subCode, @approver, 'Pending', @indentDate, NULL)",
                new { indent, subCode, approver = approver.Trim(), indentDate },
                tx);
        }
    }

    private static async Task SetIndentSignalAsync(SqlConnection connection, IDbTransaction tx, string indent)
    {
        var approvedCount = await connection.ExecuteScalarAsync<int>(
            @"SELECT COUNT(1)
              FROM ApproveIndent
              WHERE IndentNo = @indent AND Status = 'Approved'",
            new { indent },
            tx);

        var signal = approvedCount <= 0 ? "#" : new string('*', Math.Min(approvedCount, 500));
        await connection.ExecuteAsync(
            @"UPDATE storedeptt
              SET IndentSignal = @signal
              WHERE Storecode = @indent",
            new { indent, signal },
            tx);
    }

    private static async Task<bool> UsesHodQueueAsync(SqlConnection connection, IDbTransaction? tx, string username)
    {
        if (username.Equals(NareshBurad, StringComparison.OrdinalIgnoreCase))
            return false;

        var flag = await connection.ExecuteScalarAsync<string?>(
            @"SELECT TOP 1 LTRIM(RTRIM(IsstoreHOD))
              FROM loginentry.dbo.LoginRights WITH (NOLOCK)
              WHERE LTRIM(RTRIM(Name)) = @username",
            new { username },
            tx);

        return flag != null && (
            flag.Equals("yes", StringComparison.OrdinalIgnoreCase)
            || flag.Equals("true", StringComparison.OrdinalIgnoreCase)
            || flag == "1");
    }

    private static async Task<decimal> GetAuthorityAsync(
        SqlConnection connection,
        IDbTransaction? tx,
        string username,
        string indent)
    {
        var authority = await connection.ExecuteScalarAsync<decimal?>(
            @"SELECT TOP 1 CAST(Authority AS decimal(18, 4))
              FROM IndentAllocation WITH (NOLOCK)
              WHERE LTRIM(RTRIM(Username)) = @username
                AND LTRIM(RTRIM(companyname)) IN (
                  SELECT DISTINCT LTRIM(RTRIM(CompanyName))
                  FROM storedeptt WITH (NOLOCK)
                  WHERE storecode = @indent
                )",
            new { username, indent },
            tx);

        return authority ?? 0m;
    }

    private static string LineSql(string approvalTable, string pendingFilter) => $@"
SELECT DISTINCT
  i.code AS IndentSubCode,
  i.itemcode AS ItemCode,
  i.itemdesc AS ItemDesc,
  i.Qty AS IndentQty,
  i.Unit,
  i.Stock,
  i.MnthConsum,
  i.Required,
  i.MachineName,
  i.Remarks,
  s.purpose AS Purpose,
  dbo.fn_LastPur_rate(s.CompanyName, i.itemcode) AS LastPurRate,
  i.AvgMnthConum AS AvgMonthlyConsumption
FROM iteminfo i WITH (NOLOCK)
INNER JOIN storedeptt s WITH (NOLOCK) ON s.storecode = i.storecode
INNER JOIN {approvalTable} a WITH (NOLOCK) ON a.IndentSubCode = i.code
WHERE i.storecode = @indent
  AND a.ApprovalName = @username
  AND {pendingFilter}";

    private sealed class IndentHeaderRow
    {
        public string? CompanyName { get; set; }
        public string? Department { get; set; }
        public string? Purpose { get; set; }
        public string? IndentSignal { get; set; }
    }

    private sealed class IndentAllocSource
    {
        public string? DepttReq { get; set; }
        public DateTime? Sysdate { get; set; }
        public string? CompanyName { get; set; }
    }
}
