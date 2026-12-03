namespace POApprovalAPI.Models;

public class IndentApprovalRequest
{
    public string Username { get; set; } = "";
    public string IndentNo { get; set; } = "";
    public List<string> IndentSubCodes { get; set; } = new();
    public List<IndentApprovalLine> Lines { get; set; } = new();

    public List<IndentApprovalLine> ResolvedLines()
    {
        if (Lines.Count > 0)
            return Lines
                .Where(line => !string.IsNullOrWhiteSpace(line.IndentSubCode))
                .GroupBy(line => line.IndentSubCode.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .ToList();

        return IndentSubCodes
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(code => new IndentApprovalLine { IndentSubCode = code })
            .ToList();
    }
}

public class IndentApprovalLine
{
    public string IndentSubCode { get; set; } = "";
    public string ItemCode { get; set; } = "";
    public decimal? Qty { get; set; }
}

public class IndentGroupStockRequest
{
    public List<IndentStockLine> Items { get; set; } = new();
}

public class IndentStockLine
{
    public string ItemCode { get; set; } = "";
    public string? ItemName { get; set; }
    public string? Unit { get; set; }
}

public class IndentDetailsResponse
{
    public bool IsStoreHod { get; set; }
    public decimal Authority { get; set; }
    public string? CompanyName { get; set; }
    public string? Department { get; set; }
    public string? Purpose { get; set; }
    public string? IndentSignal { get; set; }
    public string? ApprovedBy { get; set; }
    public List<IndentLineDto> Items { get; set; } = new();
}

public class IndentLineDto
{
    public string IndentSubCode { get; set; } = "";
    public string? ItemCode { get; set; }
    public string? ItemDesc { get; set; }
    public double? IndentQty { get; set; }
    public string? Unit { get; set; }
    public decimal? Stock { get; set; }
    public string? MnthConsum { get; set; }
    public string? Required { get; set; }
    public string? MachineName { get; set; }
    public string? Remarks { get; set; }
    public string? Purpose { get; set; }
    public decimal? LastPurRate { get; set; }
    public double? AvgMonthlyConsumption { get; set; }
}

public class IndentGroupStockResponse
{
    public List<string> Companies { get; set; } = new();
    public List<IndentGroupStockRow> Items { get; set; } = new();
}

public class IndentGroupStockRow
{
    public string ItemCode { get; set; } = "";
    public string? ItemName { get; set; }
    public string? Unit { get; set; }
    public Dictionary<string, decimal> Stocks { get; set; } = new();
    public decimal Total { get; set; }
}

public class IndentActionResult
{
    public bool Success { get; init; }
    public string? Message { get; init; }
    public int Count { get; init; }

    public static IndentActionResult Ok(int count) => new() { Success = true, Count = count };
    public static IndentActionResult Fail(string message) => new() { Success = false, Message = message };
}
