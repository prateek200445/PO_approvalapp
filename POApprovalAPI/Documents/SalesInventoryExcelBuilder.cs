using ClosedXML.Excel;
using POApprovalAPI.Services;

namespace POApprovalAPI.Documents;

/// <summary>
/// Builds an .xlsx for company-wise + item/warehouse stock
/// from WareHouse ∪ Item (Deptt RM/SF/FG).
/// </summary>
public static class SalesInventoryExcelBuilder
{
    private static readonly XLColor Navy = XLColor.FromHtml("#0B3A5B");
    private static readonly XLColor HeaderBlue = XLColor.FromHtml("#1565A8");
    private static readonly XLColor Muted = XLColor.FromHtml("#64748B");
    private static readonly XLColor Zebra = XLColor.FromHtml("#F8FAFC");

    public static byte[] Build(SalesInventoryValuationDto data, string company)
    {
        ArgumentNullException.ThrowIfNull(data);
        if ((data.Companies is null || data.Companies.Count == 0) &&
            (data.Items is null || data.Items.Count == 0))
            throw new ArgumentException("Nothing to export.");

        using var workbook = new XLWorkbook();
        WriteCompanySheet(workbook, data, company);
        WriteItemSheet(workbook, data, company);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static void WriteCompanySheet(XLWorkbook workbook, SalesInventoryValuationDto data, string company)
    {
        var sheet = workbook.Worksheets.Add("By Company");
        const int lastCol = 6;
        var row = 1;
        sheet.Cell(row, 1).Value = "Company-wise Stock (RM / SF / FG)";
        sheet.Range(row, 1, row, lastCol).Merge()
            .Style.Font.SetBold().Font.SetFontSize(14).Font.SetFontColor(Navy);

        row = 2;
        sheet.Cell(row, 1).Value =
            $"Company filter: {company}    As of: {data.AsOfDate}    Rows: {data.ItemCount}";
        sheet.Range(row, 1, row, lastCol).Merge()
            .Style.Font.SetFontColor(HeaderBlue);

        row = 3;
        sheet.Cell(row, 1).Value = $"Source: {data.Source}";
        sheet.Range(row, 1, row, lastCol).Merge()
            .Style.Font.SetItalic().Font.SetFontColor(Muted);

        row = 5;
        string[] headers =
        {
            "Company", "Distinct items", "Total qty", "RM qty", "SF qty", "FG qty",
        };
        for (var c = 0; c < headers.Length; c++)
            sheet.Cell(row, c + 1).Value = headers[c];
        sheet.Range(row, 1, row, lastCol).Style
            .Font.SetBold().Font.SetFontColor(XLColor.White)
            .Fill.SetBackgroundColor(Navy)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        var dataStart = row + 1;
        var companies = data.Companies ?? new List<SalesInventoryCompanyDto>();
        for (var i = 0; i < companies.Count; i++)
        {
            var item = companies[i];
            var excelRow = dataStart + i;
            sheet.Cell(excelRow, 1).Value = item.CompanyName;
            sheet.Cell(excelRow, 2).Value = item.ItemCount;
            sheet.Cell(excelRow, 3).Value = item.Quantity;
            sheet.Cell(excelRow, 4).Value = item.RawMaterialAmount;
            sheet.Cell(excelRow, 5).Value = item.WipAmount;
            sheet.Cell(excelRow, 6).Value = item.FinishedGoodsAmount;
            for (var c = 2; c <= lastCol; c++)
            {
                sheet.Cell(excelRow, c).Style.NumberFormat.Format = c == 2 ? "0" : "#,##0.####";
                sheet.Cell(excelRow, c).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            }
            if (i % 2 == 1)
                sheet.Range(excelRow, 1, excelRow, lastCol).Style.Fill.SetBackgroundColor(Zebra);
        }

        var totalRow = dataStart + companies.Count;
        sheet.Cell(totalRow, 1).Value = $"Total ({data.CompanyCount} companies)";
        sheet.Cell(totalRow, 2).Value = companies.Sum(c => c.ItemCount);
        sheet.Cell(totalRow, 3).Value = data.TotalQuantity;
        sheet.Cell(totalRow, 4).Value = companies.Sum(c => c.RawMaterialAmount);
        sheet.Cell(totalRow, 5).Value = companies.Sum(c => c.WipAmount);
        sheet.Cell(totalRow, 6).Value = companies.Sum(c => c.FinishedGoodsAmount);
        sheet.Range(totalRow, 1, totalRow, lastCol).Style
            .Font.SetBold().Font.SetFontColor(XLColor.White)
            .Fill.SetBackgroundColor(Navy);
        for (var c = 2; c <= lastCol; c++)
        {
            sheet.Cell(totalRow, c).Style.NumberFormat.Format = c == 2 ? "0" : "#,##0.####";
            sheet.Cell(totalRow, c).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
        }

        sheet.Columns().AdjustToContents();
        sheet.Column(1).Width = Math.Max(sheet.Column(1).Width, 28);
    }

    private static void WriteItemSheet(XLWorkbook workbook, SalesInventoryValuationDto data, string company)
    {
        var sheet = workbook.Worksheets.Add("By Item");
        const int lastCol = 7;
        var row = 1;
        sheet.Cell(row, 1).Value = "Item / warehouse stock (WareHouse ∪ Item Store)";
        sheet.Range(row, 1, row, lastCol).Merge()
            .Style.Font.SetBold().Font.SetFontSize(14).Font.SetFontColor(Navy);

        row = 2;
        sheet.Cell(row, 1).Value =
            $"Company filter: {company}    As of: {data.AsOfDate}    Rows: {data.ItemCount}";
        sheet.Range(row, 1, row, lastCol).Merge()
            .Style.Font.SetFontColor(HeaderBlue);

        row = 3;
        sheet.Cell(row, 1).Value = $"Source: {data.Source}";
        sheet.Range(row, 1, row, lastCol).Merge()
            .Style.Font.SetItalic().Font.SetFontColor(Muted);

        row = 5;
        string[] headers =
        {
            "Company", "Item code", "Item name", "Unit", "Warehouse", "Deptt", "Qty",
        };
        for (var c = 0; c < headers.Length; c++)
            sheet.Cell(row, c + 1).Value = headers[c];
        sheet.Range(row, 1, row, lastCol).Style
            .Font.SetBold().Font.SetFontColor(XLColor.White)
            .Fill.SetBackgroundColor(Navy)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        var items = data.Items ?? new List<SalesInventoryItemDto>();
        var dataStart = row + 1;
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            var excelRow = dataStart + i;
            sheet.Cell(excelRow, 1).Value = item.CompanyName;
            sheet.Cell(excelRow, 2).Value = item.ItemCode;
            sheet.Cell(excelRow, 3).Value = item.ItemName;
            sheet.Cell(excelRow, 4).Value = item.Unit;
            sheet.Cell(excelRow, 5).Value = item.WareHouseName;
            sheet.Cell(excelRow, 6).Value = item.Deptt;
            sheet.Cell(excelRow, 7).Value = item.Quantity;
            sheet.Cell(excelRow, 7).Style.NumberFormat.Format = "#,##0.####";
            sheet.Cell(excelRow, 7).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            if (i % 2 == 1)
                sheet.Range(excelRow, 1, excelRow, lastCol).Style.Fill.SetBackgroundColor(Zebra);
        }

        sheet.Columns().AdjustToContents();
        sheet.Column(1).Width = Math.Max(sheet.Column(1).Width, 24);
        sheet.Column(3).Width = Math.Max(sheet.Column(3).Width, 28);
        sheet.Column(5).Width = Math.Max(sheet.Column(5).Width, 18);
    }
}
