"""Read October 2026 EBITDA workbooks and print the October column in lacs."""
from datetime import datetime
from pathlib import Path

from openpyxl import load_workbook

ROOT = Path(r"c:\Users\Admin\Desktop\approval\PO_approvalapp\ebidta oct 26\ebidta")

KEEP = (
    "sale of finished",
    "sale of traded",
    "total revenue",
    "jobwork",
    "total sales of services",
    "export incentive",
    "scrap",
    "waste",
    "total other operating",
    "total other income",
    "total turnover",
    "cost of materials",
    "stock-in-trade",
    "changes in inventory",
    "stores",
    "total cost of goods",
    "salaries",
    "provident",
    "gratuity",
    "staff welfare",
    "labour",
    "total employee",
    "power",
    "jobwork charges",
    "other manufacturing",
    "total manufacturing",
    "freight outward",
    "conveyance",
    "travelling",
    "total selling",
    "insurance",
    "other administrative",
    "common expenses",
    "ho expenses",
    "exchange",
    "total administrative",
    "total cost of goods sold",
    "ebdit",
    "ebitd",
    "net ebidta",
    "net ebitda",
)


def is_oct(value):
    if isinstance(value, datetime):
        return value.year == 2026 and value.month == 10
    text = str(value or "").upper().replace(" ", "")
    return "OCT" in text and ("26" in text or "2026" in text)


def num(value):
    if isinstance(value, (int, float)):
        return float(value)
    return None


def dump_mis(ws, title):
    oct_cols = [c for c in range(1, (ws.max_column or 1) + 1) if is_oct(ws.cell(8, c).value)]
    if not oct_cols:
        return
    print(f"\n## {title} / {ws.title} columns {oct_cols}")
    for col in oct_cols:
        company = ws.cell(6, col).value
        ytd_col = None
        for c in range(1, (ws.max_column or 1) + 1):
            header = str(ws.cell(8, c).value or "").upper()
            if "YTD-OCT-26" in header.replace(" ", ""):
                ytd_col = c
                break
        print(f" company={company} amount_col={col} ytd_col={ytd_col}")
        for r in range(14, 100):
            label = ws.cell(r, 1).value
            if not label:
                continue
            key = " ".join(str(label).split()).lower()
            if not any(part in key for part in KEEP):
                continue
            amount = num(ws.cell(r, col).value)
            ytd = num(ws.cell(r, ytd_col).value) if ytd_col else None
            if amount is None and ytd is None:
                continue
            print(f"  {label} | {amount} | ytd {ytd}")


def dump_wide(ws, title):
    header_row = None
    oct_col = None
    for r in range(1, 8):
        for c in range(1, min(20, (ws.max_column or 1) + 1)):
            if is_oct(ws.cell(r, c).value):
                header_row = r
                oct_col = c
                break
        if oct_col:
            break
    if not oct_col:
        return
    print(f"\n## {title} / {ws.title} header_row={header_row} col={oct_col} header={ws.cell(header_row, oct_col).value}")
    label_col = 1 if ws.cell(header_row + 1, 1).value else 2
    for r in range(header_row + 1, min((ws.max_row or 1), header_row + 90)):
        label = ws.cell(r, label_col).value or ws.cell(r, 2).value
        if not label:
            continue
        key = " ".join(str(label).split()).lower()
        if not any(part in key for part in KEEP):
            continue
        amount = num(ws.cell(r, oct_col).value)
        print(f"  {label} | {amount}")


def main():
    for path in sorted(ROOT.glob("*.xlsx")):
        if path.name.startswith("~$") or path.name.startswith("EBIDTA GROUP"):
            continue
        wb = load_workbook(path, data_only=True)
        print(f"\n===== {path.name} =====")
        for name in wb.sheetnames:
            ws = wb[name]
            if name.upper() == "MIS":
                dump_mis(ws, path.name)
            elif "EBI" in name.upper() or name.upper() in {"MIS", "SUMMARY"}:
                dump_wide(ws, path.name)
        wb.close()


if __name__ == "__main__":
    main()
