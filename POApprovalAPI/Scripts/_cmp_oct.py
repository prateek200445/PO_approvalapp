import json
from pathlib import Path

d = Path(r"c:\Users\Admin\Desktop\approval\PO_approvalapp\POApprovalAPI\Scripts\_pkg_data\oct_stmt")
ids = [
    "fg", "traded", "job", "scrap", "turnover",
    "materials", "sit", "invchg", "stores",
    "sal", "labour", "power", "jw", "omfg", "freight",
    "common", "ho", "fx", "sold", "ebitda",
]
for path in sorted(d.glob("*.json")):
    data = json.loads(path.read_text(encoding="utf-8-sig"))
    rows = {row["id"]: row for row in data.get("rows") or data.get("Rows") or []}
    print("==", path.stem)
    for key in ids:
        row = rows.get(key)
        if not row:
            continue
        print(f"  {key:10} {row.get('monthLacs')}  ytd {row.get('ytdLacs')}")
