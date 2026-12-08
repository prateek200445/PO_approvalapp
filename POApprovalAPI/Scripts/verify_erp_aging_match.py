from __future__ import annotations

import json
import re
import urllib.parse
import urllib.request
from pathlib import Path

import pandas as pd

ERP = Path(r"C:\Users\gdmit\Downloads\Debtors Ageing Nov 26_KPW.xlsx")
API = "http://localhost:5115"

# Known ledger naming variants between ERP Sheet1 and portal ledgers.
ALIASES = {
    "sarl bazelle": "sas emballage industrie concept - bazelle",
}


def norm_name(x) -> str:
    s = "" if x is None or (isinstance(x, float) and pd.isna(x)) else str(x)
    s = s.replace("\xa0", " ").strip()
    s = re.sub(r"\s+", " ", s)
    key = s.casefold()
    return ALIASES.get(key, key)


def to_num(x) -> float:
    if x is None or (isinstance(x, float) and pd.isna(x)):
        return 0.0
    if isinstance(x, (int, float)):
        return float(x)
    s = str(x).replace(",", "").strip()
    if s in {"", "-", "—"}:
        return 0.0
    return float(s)


def load_erp() -> pd.DataFrame:
    df = pd.read_excel(ERP, sheet_name="Sheet1")
    df = df[df["Type"].astype(str).str.upper().isin(["DR", "CR"])]
    df["party_key"] = df["PartyName"].map(norm_name)
    df = df[df["party_key"].astype(bool)]
    g = df.groupby("party_key", as_index=False).agg(
        party=("PartyName", "first"),
        pending=("PendingAmount", "sum"),
        notoverdue=("Notoverdue", "sum"),
        d1=("1 To 30", "sum"),
        d31=("31 To 60", "sum"),
        d61=("61 To 90", "sum"),
        d91=(">=91", "sum"),
    )
    return g


def api_get(path: str):
    with urllib.request.urlopen(API + path, timeout=600) as resp:
        return json.loads(resp.read().decode("utf-8"))


def pick_company() -> str:
    data = api_get("/api/ExportBillOverdue/companies")
    options = data.get("options") or data.get("Options") or []
    for o in options:
        label = str(o.get("label") or o.get("Label") or "")
        value = str(o.get("value") or o.get("Value") or "")
        if "K.P. WOVEN" in label.upper() and (
            "ALL" in label.upper() or "(ALL)" in label.upper() or label.upper().startswith("G-") or value.upper().startswith("G-")
        ):
            print("Using company option:", label, "=>", value)
            return value
    names = []
    for o in options:
        label = str(o.get("label") or o.get("Label") or "")
        value = str(o.get("value") or o.get("Value") or "")
        if "K.P. WOVEN" in label.upper() and (o.get("kind") or o.get("Kind")) == "company":
            names.append(value or label)
    if names:
        joined = ",".join(names)
        print("Using joined KPW companies:", joined)
        return joined
    print("Fallback C-34,C-68,C-73,C-69")
    return "C-34,C-68,C-73,C-69"


def load_portal(company: str, group_name: str) -> pd.DataFrame:
    q = urllib.parse.urlencode(
        {
            "company": company,
            "asOf": "2026-11-30",
            "dateFrom": "2026-04-01",
            "groupName": group_name,
            "refresh": "true",
        }
    )
    data = api_get(f"/api/ExportBillOverdue/aging?{q}")
    buckets = data.get("buckets") or data.get("Buckets") or []
    print(
        "Portal buckets:",
        [(b.get("label") or b.get("Label"), b.get("pendingAmount") or b.get("PendingAmount")) for b in buckets],
    )
    print("Portal totalPending:", data.get("totalPending") or data.get("TotalPending"))
    print("Portal customers:", len(data.get("customers") or data.get("Customers") or []))

    rows = []
    slab_mismatch = 0
    for c in data.get("customers") or data.get("Customers") or []:
        amounts = list(c.get("amounts") or c.get("Amounts") or [])
        while len(amounts) < 5:
            amounts.append(0)
        pending = to_num(c.get("total") or c.get("Total"))
        slab_sum = sum(to_num(a) for a in amounts[:5])
        if abs(slab_sum - pending) > 0.05:
            slab_mismatch += 1
        rows.append(
            {
                "party_key": norm_name(c.get("customerName") or c.get("CustomerName")),
                "party": c.get("customerName") or c.get("CustomerName"),
                "pending": pending,
                "notoverdue": to_num(amounts[0]),
                "d1": to_num(amounts[1]),
                "d31": to_num(amounts[2]),
                "d61": to_num(amounts[3]),
                "d91": to_num(amounts[4]),
            }
        )
    print("Portal party slab!=total mismatches:", slab_mismatch)
    g = pd.DataFrame(rows)
    if g.empty:
        return g
    return g.groupby("party_key", as_index=False).agg(
        party=("party", "first"),
        pending=("pending", "sum"),
        notoverdue=("notoverdue", "sum"),
        d1=("d1", "sum"),
        d31=("d31", "sum"),
        d61=("d61", "sum"),
        d91=("d91", "sum"),
    )


def compare(erp: pd.DataFrame, portal: pd.DataFrame, label: str) -> None:
    print(f"\n=== COMPARE ({label}) ===")
    print("ERP pending sum:", f"{erp['pending'].sum():,.2f}")
    print("Portal pending sum:", f"{portal['pending'].sum():,.2f}" if not portal.empty else 0)
    if portal.empty:
        return
    print("Diff portal-erp:", f"{portal['pending'].sum() - erp['pending'].sum():,.2f}")

    m = erp.merge(portal, on="party_key", how="outer", suffixes=("_erp", "_portal"), indicator=True)
    m["diff"] = m["pending_portal"].fillna(0) - m["pending_erp"].fillna(0)
    both = m[m["_merge"] == "both"]
    mismatch = both[both["diff"].abs() > 1].sort_values("diff", key=lambda s: s.abs(), ascending=False)
    only_erp = m[m["_merge"] == "left_only"].sort_values("pending_erp", key=lambda s: s.abs(), ascending=False)
    only_portal = m[m["_merge"] == "right_only"].sort_values("pending_portal", key=lambda s: s.abs(), ascending=False)
    matched = both[both["diff"].abs() <= 1]

    print("Only ERP:", len(only_erp))
    print("Only Portal:", len(only_portal))
    print("Matched (~0):", len(matched))
    print("Mismatched:", len(mismatch))

    print("\nOnly ERP top 12:")
    for _, r in only_erp.head(12).iterrows():
        print(f"  {str(r['party_erp'])[:55]:55} {r['pending_erp']:,.2f}")

    print("\nOnly Portal top 12:")
    for _, r in only_portal.head(12).iterrows():
        print(f"  {str(r['party_portal'])[:55]:55} {r['pending_portal']:,.2f}")

    print("\nMismatch top 12:")
    for _, r in mismatch.head(12).iterrows():
        print(
            f"  {str(r['party_erp'])[:40]:40} ERP={r['pending_erp']:>14,.2f} Portal={r['pending_portal']:>14,.2f} Diff={r['diff']:>14,.2f}"
        )

    out = Path(r"C:\Users\gdmit\OneDrive\Desktop\PO_Code\POApprovalAPI\Scripts\aging_erp_verify.csv")
    m.to_csv(out, index=False)
    print("\nWrote", out)


def main() -> None:
    erp = load_erp()
    print("ERP parties:", len(erp), "pending:", round(erp["pending"].sum(), 2))
    company = pick_company()
    # Sheet1 is export/overseas-heavy — primary reconcile scope.
    portal = load_portal(company, "Debtors-Overseas")
    print("Portal parties:", len(portal), "pending:", round(portal["pending"].sum(), 2) if not portal.empty else 0)
    compare(erp, portal, "Debtors-Overseas")

    # Debtor Summary (same workbook) is TB-aligned and usually closer to live outstanding.
    ds = pd.read_excel(ERP, sheet_name="Debtor Summary", header=None)
    overseas_gt = None
    for _, row in ds.iterrows():
        label = str(row.iloc[0]).strip().casefold() if pd.notna(row.iloc[0]) else ""
        if label == "overseas":
            overseas_gt = to_num(row.iloc[6])  # Grand Total column in this file
            break
    if overseas_gt is not None and not portal.empty:
        print("\n=== Debtor Summary Overseas Grand Total ===")
        print("Debtor Summary:", f"{overseas_gt:,.2f}")
        print("Portal Overseas:", f"{portal['pending'].sum():,.2f}")
        print("Diff portal-summary:", f"{portal['pending'].sum() - overseas_gt:,.2f}")

    # Sanity: Domestic+Overseas should not reintroduce sister-company sales ledgers.
    portal_both = load_portal(company, "Debtors-Domestic|Debtors-Overseas")
    sisters = [
        p
        for p in (portal_both["party"].astype(str).tolist() if not portal_both.empty else [])
        if re.search(r"plastene|hcp plastene|k\.?p\.?\s*woven pvt", p, re.I)
    ]
    print("\nSister-company ledgers in Domestic|Overseas:", len(sisters))
    for s in sisters[:10]:
        print(" ", s)


if __name__ == "__main__":
    main()
