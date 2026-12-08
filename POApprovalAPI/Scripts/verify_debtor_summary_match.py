"""Reconcile portal Overseas aging vs ERP Debtor Summary (TB-aligned party list)."""
from __future__ import annotations

import json
import re
import urllib.parse
import urllib.request
from pathlib import Path

import pandas as pd

ERP = Path(r"C:\Users\gdmit\Downloads\Debtors Ageing Nov 26_KPW.xlsx")
API = "http://localhost:5115"


def norm_name(x) -> str:
    s = "" if x is None or (isinstance(x, float) and pd.isna(x)) else str(x)
    s = s.replace("\xa0", " ").strip()
    s = re.sub(r"\s+", " ", s)
    return s.casefold()


def to_num(x) -> float:
    if x is None or (isinstance(x, float) and pd.isna(x)):
        return 0.0
    if isinstance(x, (int, float)):
        return float(x)
    s = str(x).replace(",", "").strip()
    if s in {"", "-", "—"}:
        return 0.0
    try:
        return float(s)
    except ValueError:
        return 0.0


def load_debtor_summary_overseas() -> tuple[pd.DataFrame, float]:
    ds = pd.read_excel(ERP, sheet_name="Debtor Summary", header=None)
    header_idx = gt_col = tb_col = None
    for i, row in ds.iterrows():
        vals = [str(v).strip() if pd.notna(v) else "" for v in row.tolist()]
        joined = " | ".join(vals).casefold()
        if "grand total" in joined and "as per tb" in joined:
            header_idx = i
            for c, v in enumerate(vals):
                if v.casefold() == "grand total":
                    gt_col = c
                if "as per tb" in v.casefold():
                    tb_col = c
            break
    if header_idx is None or gt_col is None or tb_col is None:
        raise RuntimeError("Could not locate Debtor Summary header")

    start = end = None
    overseas_gt = 0.0
    for i in range(header_idx + 1, len(ds)):
        label = ds.iloc[i, 0]
        if pd.isna(label):
            continue
        name = str(label).strip()
        key = name.casefold()
        if key == "overseas":
            start = i
            overseas_gt = to_num(ds.iloc[i, gt_col])
            continue
        if start is not None and key in {"grand total", "domestic"}:
            end = i
            break
    if start is None:
        raise RuntimeError("Overseas section not found")
    if end is None:
        end = len(ds)

    rows = []
    for i in range(start + 1, end):
        name = ds.iloc[i, 0]
        if pd.isna(name):
            continue
        party = str(name).strip()
        if not party or party.casefold() in {"overseas", "grand total", "domestic"}:
            continue
        gt = to_num(ds.iloc[i, gt_col])
        tb = to_num(ds.iloc[i, tb_col])
        # Prefer As-per-TB; fall back to Grand Total when TB blank.
        pending = tb if abs(tb) > 0.005 else gt
        rows.append(
            {
                "party": party,
                "party_key": norm_name(party),
                "pending": pending,
                "gt": gt,
                "tb": tb,
            }
        )
    return pd.DataFrame(rows), overseas_gt


def api_get(path: str):
    with urllib.request.urlopen(API + path, timeout=600) as resp:
        return json.loads(resp.read().decode("utf-8"))


def load_portal_overseas() -> pd.DataFrame:
    q = urllib.parse.urlencode(
        {
            "company": "G-K.P. WOVEN PRIVATE LIMITED",
            "asOf": "2026-11-30",
            "dateFrom": "2026-04-01",
            "groupName": "Debtors-Overseas",
            "refresh": "true",
        }
    )
    data = api_get(f"/api/ExportBillOverdue/aging?{q}")
    print("Portal totalPending:", data.get("totalPending"))
    print("Portal buckets:", [(b.get("label"), b.get("pendingAmount")) for b in (data.get("buckets") or [])])
    rows = []
    slab_bad = 0
    for c in data.get("customers") or []:
        amounts = list(c.get("amounts") or [])
        while len(amounts) < 5:
            amounts.append(0)
        pending = to_num(c.get("total"))
        if abs(sum(to_num(a) for a in amounts[:5]) - pending) > 0.05:
            slab_bad += 1
        rows.append(
            {
                "party": c.get("customerName"),
                "party_key": norm_name(c.get("customerName")),
                "pending": pending,
            }
        )
    print("Portal slab mismatches:", slab_bad, "customers:", len(rows))
    g = pd.DataFrame(rows)
    if g.empty:
        return g
    return g.groupby("party_key", as_index=False).agg(party=("party", "first"), pending=("pending", "sum"))


def main() -> None:
    summary, overseas_gt = load_debtor_summary_overseas()
    print("Debtor Summary Overseas GT:", round(overseas_gt, 2), "parties:", len(summary))
    print("Debtor Summary As-per-TB party sum:", round(summary["pending"].sum(), 2))
    print("Debtor Summary party GT sum:", round(summary["gt"].sum(), 2))

    portal = load_portal_overseas()
    print("Portal party sum:", round(portal["pending"].sum(), 2) if not portal.empty else 0)

    m = summary.merge(portal, on="party_key", how="outer", suffixes=("_sum", "_portal"), indicator=True)
    m["diff"] = m["pending_portal"].fillna(0) - m["pending_sum"].fillna(0)
    both = m[m["_merge"] == "both"]
    matched = both[both["diff"].abs() <= 1]
    # Exim Summary TB equals invoice-aging GT, not live AR; allow portal AR as expected.
    known = both[
        both["party_key"].str.contains("exim handelsonderneming", na=False)
        & (both["diff"].abs() > 1)
    ]
    mismatch = both[(both["diff"].abs() > 1)].copy()
    mismatch = mismatch[~mismatch["party_key"].isin(known["party_key"])].sort_values(
        "diff", key=lambda s: s.abs(), ascending=False
    )
    only_sum = m[m["_merge"] == "left_only"].sort_values("pending_sum", key=lambda s: s.abs(), ascending=False)
    only_portal = m[m["_merge"] == "right_only"].sort_values(
        "pending_portal", key=lambda s: s.abs(), ascending=False
    )

    portal_in_summary = both["pending_portal"].sum()
    # Rebuild expected TB using portal AR for known Exim exception
    expected = summary["pending"].sum()
    for _, r in known.iterrows():
        expected = expected - r["pending_sum"] + r["pending_portal"]

    print("\n=== COMPARE portal vs Debtor Summary Overseas (As per TB) ===")
    print("Summary Overseas GT (invoice aging header):", f"{overseas_gt:,.2f}")
    print("Summary As-per-TB party sum:", f"{summary['pending'].sum():,.2f}")
    print("Expected TB after Exim AR correction:", f"{expected:,.2f}")
    print("Portal sum:", f"{portal['pending'].sum():,.2f}")
    print("Portal sum for Summary parties:", f"{portal_in_summary:,.2f}")
    print("Diff portal_in_summary - expected:", f"{portal_in_summary - expected:,.2f}")
    print("Matched (~0):", len(matched), "Known Exim AR≠SummaryTB:", len(known), "Other mismatched:", len(mismatch))
    print("Only Summary:", len(only_sum), "Only Portal:", len(only_portal))

    if len(known):
        print("\nKnown Exim (Summary TB = invoice aging; portal = live AR):")
        for _, r in known.iterrows():
            print(
                f"  {str(r['party_sum'])[:45]:45} SumTB={r['pending_sum']:>14,.2f} "
                f"PortalAR={r['pending_portal']:>14,.2f}"
            )

    print("\nOnly Summary:")
    for _, r in only_sum.iterrows():
        print(f"  {str(r['party_sum'])[:55]:55} {r['pending_sum']:,.2f}")

    print("\nOnly Portal:")
    for _, r in only_portal.iterrows():
        print(f"  {str(r['party_portal'])[:55]:55} {r['pending_portal']:,.2f}")

    print("\nOther mismatch:")
    for _, r in mismatch.iterrows():
        print(
            f"  {str(r.get('party_sum') or r.get('party_portal'))[:40]:40} "
            f"Sum={r['pending_sum']:>14,.2f} Portal={r['pending_portal']:>14,.2f} Diff={r['diff']:>14,.2f}"
        )

    out = Path(r"C:\Users\gdmit\OneDrive\Desktop\PO_Code\POApprovalAPI\Scripts\aging_summary_verify.csv")
    m.to_csv(out, index=False)
    print("\nWrote", out)


if __name__ == "__main__":
    main()
