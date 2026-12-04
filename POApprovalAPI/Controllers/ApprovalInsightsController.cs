using Dapper;
using Microsoft.AspNetCore.Mvc;
using POApprovalAPI.Services;

namespace POApprovalAPI.Controllers;

/// <summary>PO / WO approvals made by one approver (Prakash), by day and month, valued in INR. Viewable only by ApprovalInsights:AllowedUsers.</summary>
[ApiController]
[Route("api/approval-insights")]
public class ApprovalInsightsController : ControllerBase
{
    private readonly DatabaseService _database;
    private readonly IConfiguration _configuration;
    private readonly ForexRateService _forex;

    public ApprovalInsightsController(DatabaseService database, IConfiguration configuration, ForexRateService forex)
    {
        _database = database;
        _configuration = configuration;
        _forex = forex;
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] string username = "",
        [FromQuery] string? from = null,
        [FromQuery] string? to = null)
    {
        if (!IsAllowed(username))
            return StatusCode(403, new { message = "Approval Insights is only available to Prakash." });

        var today = DateTime.Today;
        var fyStart = new DateTime(today.Month >= 4 ? today.Year : today.Year - 1, 4, 1);
        var fromDate = DateTime.TryParse(from, out var f) ? f.Date : fyStart;
        var toDate = DateTime.TryParse(to, out var t) ? t.Date : today;
        if (toDate < fromDate)
            return BadRequest(new { message = "'to' must be on or after 'from'." });

        var approver = _configuration["ApprovalInsights:Approver"] ?? "prakash";

        // Own rows only: when an authority-1 approver signs, other approvers are stamped "Approved by <name>",
        // so Status = 'Approved' counts each PO once. HOD + final approval of the same PO collapse to one.
        const string sql = @"
WITH po AS (
    SELECT a.PoNo, MAX(a.ApprovalDate) AS ApprovedOn, MAX(a.PODate) AS PODate
    FROM (
        SELECT PoNo, ApprovalDate, PODate FROM ApprovePO WITH (NOLOCK)
        WHERE ApprovalName = @approver AND Status = 'Approved'
          AND ApprovalDate >= @fromDate AND ApprovalDate < @toExclusive
        UNION ALL
        SELECT PoNo, ApprovalDate, PODate FROM ApprovePOHOD WITH (NOLOCK)
        WHERE ApprovalName = @approver AND Status = 'Approved'
          AND ApprovalDate >= @fromDate AND ApprovalDate < @toExclusive
    ) a
    GROUP BY a.PoNo
),
wo AS (
    SELECT PoNo, MAX(ApprovalDate) AS ApprovedOn, MAX(PODate) AS PODate
    FROM ApproveWorkOrder WITH (NOLOCK)
    WHERE ApprovalName = @approver AND Status = 'Approved'
      AND ApprovalDate >= @fromDate AND ApprovalDate < @toExclusive
    GROUP BY PoNo
),
approved AS (
    SELECT 'PO' AS Kind, PoNo, ApprovedOn, PODate FROM po
    UNION ALL
    SELECT 'WO' AS Kind, PoNo, ApprovedOn, PODate FROM wo
)
    SELECT
        x.Kind,
        x.PoNo,
        CAST(x.ApprovedOn AS date) AS Day,
        CAST(ISNULL(x.PODate, x.ApprovedOn) AS date) AS OrderDate,
        CAST(ISNULL(v.Amount, 0) AS decimal(18, 2)) AS Amount,
        v.CreatedBy,
        CASE
            WHEN v.Cur IS NULL OR v.Cur IN ('INR', 'RS', 'RS.', 'RUPEE', 'RUPEES', 'INDIAN RUPEE', '₹') THEN 'INR'
            WHEN v.Cur IN ('USD', '$', 'US$', 'DOLLAR', 'DOLLARS', 'US DOLLAR') THEN 'USD'
            WHEN v.Cur IN ('EUR', 'EURO', 'EUROS', '€') THEN 'EUR'
            WHEN v.Cur IN ('GBP', 'POUND', 'POUNDS', 'STERLING', '£') THEN 'GBP'
            ELSE v.Cur
        END AS Currency
    FROM approved x
    OUTER APPLY (
        SELECT
            MAX(p.TotalAmount) AS Amount,
            MAX(NULLIF(LTRIM(RTRIM(p.LOGINNAME)), N'')) AS CreatedBy,
            MAX(UPPER(NULLIF(LTRIM(RTRIM(p.Currency)), N''))) AS Cur
        FROM PurchasePayment p WITH (NOLOCK)
        WHERE p.PurchaseCode = x.PoNo
    ) v;";

        try
        {
            using var connection = _database.CreateConnection();
            var all = (await connection.QueryAsync<OrderRow>(
                sql,
                new { approver, fromDate, toExclusive = toDate.AddDays(1) },
                commandTimeout: 120)).ToList();

            await ApplyRatesAsync(all, HttpContext.RequestAborted);

            // A single order above this is a data-entry error; it is left out of every figure and only flagged.
            var suspectAbove = _configuration.GetValue<decimal?>("ApprovalInsights:SuspectAboveInr") ?? 1_000_000_000m;
            var suspect = all.Where(r => r.InrValue > suspectAbove).ToList();
            var rows = all.Except(suspect).ToList();

            var daily = rows
                .GroupBy(r => r.Day.Date)
                .OrderBy(g => g.Key)
                .Select(g => Bucket(g.Key.ToString("yyyy-MM-dd"), g))
                .ToList();

            var monthly = rows
                .GroupBy(r => new DateTime(r.Day.Year, r.Day.Month, 1))
                .OrderBy(g => g.Key)
                .Select(g => Bucket(g.Key.ToString("yyyy-MM"), g))
                .ToList();

            var byCurrency = rows
                .GroupBy(r => r.Currency)
                .OrderByDescending(g => g.Count())
                .Select(g => new
                {
                    currency = g.Key,
                    count = g.Count(),
                    originalValue = g.Sum(r => r.Amount),
                    inrValue = g.Sum(r => r.InrValue ?? 0),
                    unconverted = g.Count(r => r.InrValue is null),
                })
                .ToList();

            return Ok(new
            {
                approver,
                from = fromDate.ToString("yyyy-MM-dd"),
                to = toDate.ToString("yyyy-MM-dd"),
                totals = Bucket("total", rows),
                monthly,
                daily,
                byCurrency,
                topOrders = rows
                    .OrderByDescending(r => r.InrValue ?? 0)
                    .Take(10)
                    .Select(Order)
                    .ToList(),
                flagged = suspect.Select(Order).ToList(),
                suspectAboveInr = suspectAbove,
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>Same forex source as the bag quotation, on the PO/WO date. No rate available = left unvalued.</summary>
    private async Task ApplyRatesAsync(List<OrderRow> rows, CancellationToken ct)
    {
        foreach (var row in rows.Where(r => r.Currency == "INR"))
            row.Rate = 1m;

        var keys = rows
            .Where(r => r.Currency != "INR")
            .Select(r => (r.Currency, r.OrderDate.Date))
            .Distinct()
            .ToList();

        var rates = new System.Collections.Concurrent.ConcurrentDictionary<(string, DateTime), decimal?>();
        await Parallel.ForEachAsync(keys, new ParallelOptions { MaxDegreeOfParallelism = 6, CancellationToken = ct }, async (key, token) =>
        {
            try
            {
                rates[key] = (await _forex.GetInrRateAsync(key.Item1, key.Item2, token)).Rate;
            }
            catch (InvalidOperationException)
            {
                rates[key] = null;
            }
        });

        foreach (var row in rows.Where(r => r.Currency != "INR"))
            row.Rate = rates.GetValueOrDefault((row.Currency, row.OrderDate.Date));
    }

    private static object Bucket(string period, IEnumerable<OrderRow> rows)
    {
        var list = rows as IList<OrderRow> ?? rows.ToList();
        var po = list.Where(r => r.Kind == "PO").ToList();
        var wo = list.Where(r => r.Kind == "WO").ToList();
        return new
        {
            period,
            poCount = po.Count,
            poValue = po.Sum(r => r.InrValue ?? 0),
            woCount = wo.Count,
            woValue = wo.Sum(r => r.InrValue ?? 0),
        };
    }

    private static object Order(OrderRow r) => new
    {
        kind = r.Kind,
        poNo = r.PoNo,
        date = r.Day.ToString("yyyy-MM-dd"),
        orderDate = r.OrderDate.ToString("yyyy-MM-dd"),
        currency = r.Currency,
        amount = r.Amount,
        rate = r.Rate,
        createdBy = r.CreatedBy,
        inrValue = r.InrValue,
    };

    private bool IsAllowed(string? username)
    {
        var allowed = _configuration.GetSection("ApprovalInsights:AllowedUsers").Get<string[]>();
        if (allowed is null || allowed.Length == 0)
            allowed = ["prakash"];
        var name = (username ?? "").Trim();
        return name.Length > 0 && allowed.Any(u => string.Equals(u?.Trim(), name, StringComparison.OrdinalIgnoreCase));
    }

    private sealed class OrderRow
    {
        public string Kind { get; set; } = "";
        public string PoNo { get; set; } = "";
        public DateTime Day { get; set; }
        public DateTime OrderDate { get; set; }
        public string Currency { get; set; } = "INR";
        public decimal Amount { get; set; }
        public string? CreatedBy { get; set; }
        public decimal? Rate { get; set; }
        public decimal? InrValue => Rate is > 0 ? Math.Round(Amount * Rate.Value, 2) : null;
    }
}
