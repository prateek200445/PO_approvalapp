import { useAuth } from "@/lib/auth-context";
import { createFileRoute, Link, useNavigate } from "@tanstack/react-router";
import { getApiUrl } from "@/lib/api-config";
import { Fragment, useEffect, useState } from "react";
import { ApprovalDetailNav } from "@/components/ApprovalDetailNav";
import { useApprovalListNavigation } from "@/hooks/use-approval-list-navigation";
import { useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";
import { invalidateApprovalCaches, resolveNextAfterApproval } from "@/lib/approval-after-action";
import { formatINR } from "@/lib/mock-data";
import { formatShortDate } from "@/lib/utils";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";

export const Route = createFileRoute("/_app/indent/$indentNo")({
  component: IndentDetailsPage,
});

type AssociatedPo = {
  PoNo?: string;
  poNo?: string;
  FirmName?: string;
  firmName?: string;
  TotalAmount?: number;
  totalAmount?: number;
  Currency?: string;
  currency?: string;
};

type IndentItem = {
  indentSubCode: string;
  itemCode?: string;
  itemDesc?: string;
  indentQty?: number;
  unit?: string;
  stock?: number | null;
  mnthConsum?: string | null;
  required?: string | null;
  machineName?: string | null;
  remarks?: string | null;
  purpose?: string | null;
  lastPurRate?: number | null;
  avgMonthlyConsumption?: number | null;
};

type IndentDetails = {
  isStoreHod: boolean;
  authority: number;
  companyName?: string | null;
  department?: string | null;
  purpose?: string | null;
  indentSignal?: string | null;
  approvedBy?: string | null;
  items: IndentItem[];
};

type StockRow = {
  itemCode: string;
  itemName?: string | null;
  unit?: string | null;
  stocks: Record<string, number>;
  total: number;
};

type ItemHistory = {
  IndentNo?: string;
  Sysdate?: string;
  Deptt?: string;
  Qty?: number;
  Purpose?: string;
  Required?: string;
};

function IndentDetailsPage() {
  const { indentNo } = Route.useParams();
  const { user } = useAuth();
  const navigate = useNavigate();
  const queryClient = useQueryClient();

  const [details, setDetails] = useState<IndentDetails | null>(null);
  const [selectedItems, setSelectedItems] = useState<string[]>([]);
  const [workflow, setWorkflow] = useState<any[]>([]);
  const [associatedPos, setAssociatedPos] = useState<AssociatedPo[]>([]);
  const [posLoading, setPosLoading] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [stockOpen, setStockOpen] = useState(false);
  const [stockCompanies, setStockCompanies] = useState<string[]>([]);
  const [stockRows, setStockRows] = useState<StockRow[]>([]);
  const [historyFor, setHistoryFor] = useState<string | null>(null);
  const [history, setHistory] = useState<ItemHistory[]>([]);
  const [historyLoading, setHistoryLoading] = useState(false);

  const items = details?.items ?? [];

  const indentNavigation = useApprovalListNavigation({
    kind: "indent",
    currentId: indentNo,
    listQueryKey: "indent-list",
    fallbackApiPath: (username) => `/api/Indent/pending/${username}?amount=&filterType=gte`,
    extractId: (row) => (row.IndentNo as string | undefined) ?? undefined,
  });

  useEffect(() => {
    setSelectedItems([]);
    setAssociatedPos([]);
    setDetails(null);
    setStockOpen(false);
    setHistoryFor(null);
    setHistory([]);
  }, [indentNo]);

  useEffect(() => {
    let cancelled = false;
    setPosLoading(true);
    fetch(getApiUrl(`/api/Indent/purchase-orders?indentNo=${encodeURIComponent(indentNo)}`))
      .then((r) => r.json())
      .then((data) => {
        if (cancelled) return;
        const rows = (data.purchaseOrders ?? data.PurchaseOrders ?? []) as AssociatedPo[];
        setAssociatedPos(Array.isArray(rows) ? rows : []);
      })
      .catch(() => {
        if (!cancelled) setAssociatedPos([]);
      })
      .finally(() => {
        if (!cancelled) setPosLoading(false);
      });
    return () => {
      cancelled = true;
    };
  }, [indentNo]);

  useEffect(() => {
    if (!user?.username) return;
    let cancelled = false;
    fetch(
      getApiUrl(
        `/api/Indent/details?indentNo=${encodeURIComponent(indentNo)}&username=${encodeURIComponent(user.username)}`,
      ),
    )
      .then((r) => r.json())
      .then((data) => {
        if (cancelled) return;
        const rows = Array.isArray(data?.items) ? (data.items as IndentItem[]) : [];
        setDetails({
          isStoreHod: Boolean(data?.isStoreHod),
          authority: Number(data?.authority ?? 0) || 0,
          companyName: data?.companyName ?? null,
          department: data?.department ?? null,
          purpose: data?.purpose ?? null,
          indentSignal: data?.indentSignal ?? null,
          approvedBy: data?.approvedBy ?? null,
          items: rows,
        });
        setSelectedItems(rows.map((row) => row.indentSubCode));
      })
      .catch(() => {
        if (!cancelled) setDetails(null);
      });
    fetch(getApiUrl(`/api/Indent/workflow?indentNo=${encodeURIComponent(indentNo)}`))
      .then((r) => r.json())
      .then((data) => {
        if (!cancelled) setWorkflow(Array.isArray(data) ? data : []);
      })
      .catch(() => {
        if (!cancelled) setWorkflow([]);
      });
    return () => {
      cancelled = true;
    };
  }, [indentNo, user?.username]);

  function navigateAfterAction() {
    const nextIndentNo = resolveNextAfterApproval(indentNo, queryClient, {
      kind: "indent",
      listQueryKey: "indent-list",
      extractId: (row) => (row.IndentNo as string | undefined) ?? undefined,
    });
    invalidateApprovalCaches(queryClient, "indent-list");

    if (nextIndentNo) {
      navigate({ to: "/indent/$indentNo", params: { indentNo: nextIndentNo } });
    } else {
      navigate({ to: "/indents" });
    }
  }

  function selectedLines() {
    return items.filter((item) => selectedItems.includes(item.indentSubCode));
  }

  async function approveIndent() {
    if (isSubmitting) return;
    const lines = selectedLines();
    if (lines.length === 0) {
      toast.error("Select at least one item to approve");
      return;
    }

    const stockItems = lines
      .filter((item) => String(item.itemCode ?? "").trim().length > 0)
      .map((item) => ({
        itemCode: item.itemCode,
        itemName: item.itemDesc,
        unit: item.unit,
      }));

    if (stockItems.length === 0) {
      await submitApproval(lines);
      return;
    }

    setIsSubmitting(true);
    try {
      const response = await fetch(getApiUrl("/api/Indent/group-stock"), {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ items: stockItems }),
      });
      const result = await response.json().catch(() => ({}));
      if (!response.ok) {
        throw new Error(result?.message || "Could not load group company stock");
      }
      setStockCompanies(Array.isArray(result.companies) ? result.companies : []);
      setStockRows(Array.isArray(result.items) ? result.items : []);
      setStockOpen(true);
    } catch (err) {
      console.error(err);
      toast.error(err instanceof Error ? err.message : "Could not load group company stock");
    } finally {
      setIsSubmitting(false);
    }
  }

  async function submitApproval(lines = selectedLines()) {
    if (lines.length === 0) return;
    setIsSubmitting(true);
    try {
      const response = await fetch(getApiUrl("/api/Indent/approve"), {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          username: user?.username,
          indentNo,
          lines: lines.map((item) => ({
            indentSubCode: item.indentSubCode,
            itemCode: item.itemCode,
            qty: item.indentQty,
          })),
        }),
      });

      const result = await response.json().catch(() => ({}));
      if (!response.ok || !result.success) {
        throw new Error(result?.message || "Approval failed");
      }

      setStockOpen(false);
      toast.success(`${result.approvedItems} item(s) approved successfully`);
      navigateAfterAction();
    } catch (err) {
      console.error(err);
      toast.error(err instanceof Error ? err.message : "Error while approving indent");
    } finally {
      setIsSubmitting(false);
    }
  }

  async function rejectIndent() {
    if (isSubmitting) return;
    const lines = selectedLines();
    if (lines.length === 0) {
      toast.error("Select at least one item to reject");
      return;
    }

    setIsSubmitting(true);
    try {
      const response = await fetch(getApiUrl("/api/Indent/reject"), {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          username: user?.username,
          indentNo,
          lines: lines.map((item) => ({
            indentSubCode: item.indentSubCode,
            itemCode: item.itemCode,
          })),
        }),
      });

      const result = await response.json().catch(() => ({}));
      if (!response.ok || !result.success) {
        throw new Error(result?.message || "Rejection failed");
      }

      toast.success(`${result.rejectedItems} item(s) rejected successfully`);
      navigateAfterAction();
    } catch (err) {
      console.error(err);
      toast.error(err instanceof Error ? err.message : "Error while rejecting indent");
    } finally {
      setIsSubmitting(false);
    }
  }

  async function toggleHistory(item: IndentItem) {
    if (!item.itemCode || !details?.companyName) return;
    if (historyFor === item.indentSubCode) {
      setHistoryFor(null);
      setHistory([]);
      return;
    }
    setHistoryFor(item.indentSubCode);
    setHistory([]);
    setHistoryLoading(true);
    try {
      const response = await fetch(
        getApiUrl(
          `/api/Indent/item-history?itemCode=${encodeURIComponent(item.itemCode)}&companyName=${encodeURIComponent(details.companyName)}`,
        ),
      );
      const data = await response.json();
      setHistory(Array.isArray(data) ? data : []);
    } catch {
      setHistory([]);
      toast.error("Could not load earlier indents for this item");
    } finally {
      setHistoryLoading(false);
    }
  }

  const normalizedPos = associatedPos
    .map((row) => {
      const poNo = String(row.PoNo ?? row.poNo ?? "").trim();
      return {
        poNo,
        firmName: String(row.FirmName ?? row.firmName ?? "").trim(),
        totalAmount: Number(row.TotalAmount ?? row.totalAmount ?? 0) || 0,
        currency: String(row.Currency ?? row.currency ?? "").trim() || "INR",
      };
    })
    .filter((row) => row.poNo.length > 0);

  const allSelected = items.length > 0 && selectedItems.length === items.length;
  const roleNote = details?.isStoreHod
    ? "Store HOD approval. Approving the selected lines assigns them to the department approvers."
    : details?.authority === 1
      ? "Final approval. Approving closes the selected lines."
      : "Your approval is recorded on the selected lines. The line stays open until the final approver.";

  return (
    <div className="space-y-6">
      <ApprovalDetailNav
        onBack={() => navigate({ to: "/indents" })}
        navigation={indentNavigation}
        onPrevious={() =>
          indentNavigation.prev &&
          navigate({ to: "/indent/$indentNo", params: { indentNo: indentNavigation.prev } })
        }
        onNext={() =>
          indentNavigation.next &&
          navigate({ to: "/indent/$indentNo", params: { indentNo: indentNavigation.next } })
        }
      />

      <div className="rounded-xl border border-border bg-card p-5 shadow-sm">
        <div className="mb-1 text-xs font-medium uppercase tracking-wide text-muted-foreground">
          Indent Approval
        </div>

        <h1 className="text-xl font-semibold tracking-tight md:text-2xl">{indentNo}</h1>

        <p className="mt-1 text-sm text-muted-foreground">{details?.companyName || "—"}</p>
        {details?.approvedBy ? (
          <p className="mt-2 text-sm font-medium">
            Indent No {indentNo} is approved by Mr. {details.approvedBy.toUpperCase()}
          </p>
        ) : null}

        <div className="mt-4 grid grid-cols-2 gap-x-4 gap-y-3 border-t border-border pt-4">
          <div>
            <div className="text-[11px] uppercase tracking-wide text-muted-foreground">Department</div>
            <div className="text-sm font-medium">{details?.department || "—"}</div>
          </div>

          <div>
            <div className="text-[11px] uppercase tracking-wide text-muted-foreground">Purpose</div>
            <div className="text-sm font-medium">{details?.purpose || "—"}</div>
          </div>

          <div>
            <div className="text-[11px] uppercase tracking-wide text-muted-foreground">Signal</div>
            <div className="text-sm font-medium">{details?.indentSignal || "—"}</div>
          </div>

          <div>
            <div className="text-[11px] uppercase tracking-wide text-muted-foreground">Lines for you</div>
            <div className="text-sm font-medium">{items.length}</div>
          </div>

          <div className="col-span-2">
            <div className="text-[11px] uppercase tracking-wide text-muted-foreground">
              Associated PO Number{normalizedPos.length === 1 ? "" : "s"}
            </div>
            {posLoading ? (
              <div className="mt-1 text-sm text-muted-foreground">Loading…</div>
            ) : normalizedPos.length === 0 ? (
              <div className="mt-1 text-sm text-muted-foreground">
                No PO linked to this indent in ERP yet.
              </div>
            ) : normalizedPos.length === 1 ? (
              <Link
                to="/po/$poNo"
                params={{ poNo: normalizedPos[0].poNo }}
                className="mt-1 inline-block text-sm font-medium text-primary underline-offset-2 hover:underline"
              >
                {normalizedPos[0].poNo}
              </Link>
            ) : (
              <div className="mt-1 flex flex-wrap gap-x-3 gap-y-1">
                {normalizedPos.map((po) => (
                  <Link
                    key={po.poNo}
                    to="/po/$poNo"
                    params={{ poNo: po.poNo }}
                    className="text-sm font-medium text-primary underline-offset-2 hover:underline"
                  >
                    {po.poNo}
                  </Link>
                ))}
              </div>
            )}
          </div>
        </div>
        {details ? <p className="mt-4 text-sm text-muted-foreground">{roleNote}</p> : null}
      </div>

      {normalizedPos.length > 0 && (
        <Section title="Associated Purchase Orders">
          <div className="space-y-2 sm:hidden">
            {normalizedPos.map((po) => (
              <Link
                key={po.poNo}
                to="/po/$poNo"
                params={{ poNo: po.poNo }}
                className="block rounded-xl border border-border/70 bg-background px-3 py-2.5 transition hover:border-primary/40"
              >
                <div className="text-sm font-semibold text-primary">{po.poNo}</div>
                {po.firmName ? (
                  <div className="mt-0.5 break-words text-[11px] text-muted-foreground">{po.firmName}</div>
                ) : null}
                {po.totalAmount > 0 ? (
                  <div className="mt-1.5 text-xs font-medium tabular-nums">
                    {formatINR(po.totalAmount)}
                    {po.currency && po.currency !== "INR" ? ` ${po.currency}` : ""}
                  </div>
                ) : null}
              </Link>
            ))}
          </div>

          <div className="hidden overflow-hidden rounded-lg border border-border sm:block">
            <table className="w-full text-sm">
              <thead className="bg-secondary/50 text-left text-xs uppercase tracking-wide text-muted-foreground">
                <tr>
                  <th className="px-3 py-2">PO Number</th>
                  <th className="px-3 py-2">Vendor</th>
                  <th className="px-3 py-2 text-right">Amount</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-border">
                {normalizedPos.map((po) => (
                  <tr key={po.poNo}>
                    <td className="px-3 py-2">
                      <Link
                        to="/po/$poNo"
                        params={{ poNo: po.poNo }}
                        className="font-medium text-primary underline-offset-2 hover:underline"
                      >
                        {po.poNo}
                      </Link>
                    </td>
                    <td className="px-3 py-2">{po.firmName || "—"}</td>
                    <td className="px-3 py-2 text-right tabular-nums">
                      {po.totalAmount > 0 ? formatINR(po.totalAmount) : "—"}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </Section>
      )}

      <Section title="Indent Items">
        {items.length === 0 ? (
          <p className="text-sm text-muted-foreground">No lines are pending for your approval on this indent.</p>
        ) : (
          <>
            <div className="space-y-3 md:hidden">
              <label className="flex items-center gap-2 text-sm">
                <input
                  type="checkbox"
                  checked={allSelected}
                  onChange={(e) =>
                    setSelectedItems(e.target.checked ? items.map((item) => item.indentSubCode) : [])
                  }
                />
                Select all
              </label>
              {items.map((item) => (
                <div key={item.indentSubCode} className="rounded-xl border border-border/70 bg-background px-3 py-2.5">
                  <label className="flex items-start gap-2">
                    <input
                      type="checkbox"
                      className="mt-1"
                      checked={selectedItems.includes(item.indentSubCode)}
                      onChange={(e) => {
                        if (e.target.checked) {
                          setSelectedItems((prev) => [...prev, item.indentSubCode]);
                        } else {
                          setSelectedItems((prev) => prev.filter((code) => code !== item.indentSubCode));
                        }
                      }}
                    />
                    <span>
                      <span className="block text-sm font-semibold">{item.itemCode || "—"}</span>
                      <span className="mt-0.5 block text-[11px] text-muted-foreground">{item.itemDesc || "—"}</span>
                    </span>
                  </label>
                  <dl className="mt-2 grid grid-cols-2 gap-x-3 gap-y-1 text-[11px]">
                    <Field label="Qty" value={formatQty(item.indentQty)} />
                    <Field label="Unit" value={item.unit} />
                    <Field label="Stock" value={formatQty(item.stock)} />
                    <Field label="Monthly" value={item.mnthConsum} />
                    <Field label="Avg / month" value={formatQty(item.avgMonthlyConsumption)} />
                    <Field label="Required" value={item.required} />
                    <Field label="Machine" value={item.machineName} />
                    <Field label="Last rate" value={formatQty(item.lastPurRate)} />
                  </dl>
                  {item.remarks ? <p className="mt-2 text-[11px] text-muted-foreground">{item.remarks}</p> : null}
                  <button
                    type="button"
                    className="mt-2 text-xs font-medium text-primary"
                    onClick={() => toggleHistory(item)}
                  >
                    {historyFor === item.indentSubCode ? "Hide earlier indents" : "Last 5 approved indents"}
                  </button>
                  {historyFor === item.indentSubCode ? (
                    <HistoryList loading={historyLoading} rows={history} />
                  ) : null}
                </div>
              ))}
            </div>

            <div className="hidden overflow-x-auto rounded-lg border border-border md:block">
              <table className="w-full min-w-[920px] text-sm">
                <thead className="bg-secondary/50 text-left text-xs uppercase tracking-wide text-muted-foreground">
                  <tr>
                    <th className="px-3 py-2">
                      <input
                        type="checkbox"
                        checked={allSelected}
                        aria-label="Select all lines"
                        onChange={(e) =>
                          setSelectedItems(e.target.checked ? items.map((item) => item.indentSubCode) : [])
                        }
                      />
                    </th>
                    <th className="px-3 py-2">Item</th>
                    <th className="px-3 py-2">Description</th>
                    <th className="px-3 py-2 text-right">Qty</th>
                    <th className="px-3 py-2">Unit</th>
                    <th className="px-3 py-2 text-right">Stock</th>
                    <th className="px-3 py-2 text-right">Monthly</th>
                    <th className="px-3 py-2 text-right">Avg</th>
                    <th className="px-3 py-2">Required</th>
                    <th className="px-3 py-2">Machine</th>
                    <th className="px-3 py-2 text-right">Last rate</th>
                    <th className="px-3 py-2">Remarks</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-border">
                  {items.map((item) => (
                    <Fragment key={item.indentSubCode}>
                      <tr>
                        <td className="px-3 py-2">
                          <input
                            type="checkbox"
                            checked={selectedItems.includes(item.indentSubCode)}
                            onChange={(e) => {
                              if (e.target.checked) {
                                setSelectedItems((prev) => [...prev, item.indentSubCode]);
                              } else {
                                setSelectedItems((prev) => prev.filter((code) => code !== item.indentSubCode));
                              }
                            }}
                          />
                        </td>
                        <td className="px-3 py-2 whitespace-nowrap">
                          <div>{item.itemCode}</div>
                          <button
                            type="button"
                            className="mt-1 text-[11px] font-medium text-primary"
                            onClick={() => toggleHistory(item)}
                          >
                            {historyFor === item.indentSubCode ? "Hide history" : "Last 5"}
                          </button>
                        </td>
                        <td className="px-3 py-2">{item.itemDesc}</td>
                        <td className="px-3 py-2 text-right tabular-nums">{formatQty(item.indentQty)}</td>
                        <td className="px-3 py-2">{item.unit || "—"}</td>
                        <td className="px-3 py-2 text-right tabular-nums">{formatQty(item.stock)}</td>
                        <td className="px-3 py-2 text-right">{item.mnthConsum || "—"}</td>
                        <td className="px-3 py-2 text-right tabular-nums">{formatQty(item.avgMonthlyConsumption)}</td>
                        <td className="px-3 py-2">{item.required || "—"}</td>
                        <td className="px-3 py-2">{item.machineName || "—"}</td>
                        <td className="px-3 py-2 text-right tabular-nums">{formatQty(item.lastPurRate)}</td>
                        <td className="px-3 py-2">{item.remarks || "—"}</td>
                      </tr>
                      {historyFor === item.indentSubCode ? (
                        <tr>
                          <td colSpan={12} className="bg-secondary/30 px-3 py-3">
                            <HistoryList loading={historyLoading} rows={history} />
                          </td>
                        </tr>
                      ) : null}
                    </Fragment>
                  ))}
                </tbody>
              </table>
            </div>
          </>
        )}
      </Section>

      <Section title="Approval Workflow">
        <div className="space-y-3">
          {workflow.length === 0 ? (
            <p className="text-sm text-muted-foreground">No approvers are assigned yet.</p>
          ) : (
            workflow.map((w) => {
              const status = String(w.Status ?? w.status ?? "");
              const approved = status === "Approved" || status.startsWith("Approved by ");
              const rejected = status === "Rejected" || status.toLowerCase() === "reject";
              return (
                <div key={`${w.Stage ?? w.stage ?? "step"}-${w.ApprovalName ?? w.approvalName}-${w.TransId ?? ""}`} className="rounded-lg border border-border p-3">
                  <div className="text-[11px] uppercase tracking-wide text-muted-foreground">
                    {w.Stage ?? w.stage ?? "Approver"}
                  </div>
                  <div className="font-medium">{w.ApprovalName ?? w.approvalName}</div>
                  <div
                    className={`mt-2 inline-block rounded px-2 py-1 text-xs font-semibold ${
                      approved
                        ? "bg-green-500/20 text-green-400"
                        : rejected
                          ? "bg-red-500/20 text-red-400"
                          : "bg-yellow-500/20 text-yellow-400"
                    }`}
                  >
                    {status || "Pending"}
                  </div>
                  <div className="mt-2 text-sm text-muted-foreground">
                    Approval Date: {w.ApprovalDate || w.approvalDate ? formatShortDate(w.ApprovalDate || w.approvalDate) : "Pending"}
                  </div>
                </div>
              );
            })
          )}
        </div>
      </Section>

      <Section title="Actions">
        <div className="flex flex-wrap gap-3">
          <button
            onClick={approveIndent}
            disabled={isSubmitting || items.length === 0}
            className="rounded-lg bg-green-600 px-5 py-2 text-sm font-medium text-white transition hover:bg-green-700 disabled:opacity-50"
          >
            {isSubmitting ? "Working…" : "Approve Selected"}
          </button>

          <button
            onClick={rejectIndent}
            disabled={isSubmitting || items.length === 0}
            className="rounded-lg bg-red-600 px-5 py-2 text-sm font-medium text-white transition hover:bg-red-700 disabled:opacity-50"
          >
            Reject Selected
          </button>
        </div>
      </Section>

      <Dialog open={stockOpen} onOpenChange={(open) => { if (!isSubmitting) setStockOpen(open); }}>
        <DialogContent className="flex max-h-[90vh] w-[95vw] max-w-6xl flex-col overflow-hidden">
          <DialogHeader>
            <DialogTitle>Group Company Stock - Confirm Indent Approval</DialogTitle>
            <DialogDescription>
              Review the available stock in all group companies. Do you want to continue with approval?
            </DialogDescription>
          </DialogHeader>
          <div className="min-h-0 flex-1 overflow-auto rounded-lg border border-border">
            <table className="w-full min-w-[980px] text-sm">
              <thead className="sticky top-0 bg-secondary/80 text-left text-xs uppercase tracking-wide text-muted-foreground">
                <tr>
                  <th className="px-3 py-2">Item</th>
                  <th className="px-3 py-2">Name</th>
                  <th className="px-3 py-2">Unit</th>
                  {stockCompanies.map((company) => (
                    <th key={company} className="px-3 py-2 text-right">{company}</th>
                  ))}
                  <th className="px-3 py-2 text-right">Total</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-border">
                {stockRows.map((row) => (
                  <tr key={row.itemCode}>
                    <td className="px-3 py-2 whitespace-nowrap">{row.itemCode}</td>
                    <td className="px-3 py-2">{row.itemName || "—"}</td>
                    <td className="px-3 py-2">{row.unit || "—"}</td>
                    {stockCompanies.map((company) => (
                      <td key={company} className="px-3 py-2 text-right tabular-nums">
                        {formatQty(row.stocks?.[company] ?? 0)}
                      </td>
                    ))}
                    <td className="px-3 py-2 text-right font-semibold tabular-nums">{formatQty(row.total)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <DialogFooter>
            <button
              type="button"
              disabled={isSubmitting}
              onClick={() => setStockOpen(false)}
              className="rounded-lg border border-input px-4 py-2 text-sm font-medium"
            >
              No - Cancel
            </button>
            <button
              type="button"
              disabled={isSubmitting}
              onClick={() => submitApproval()}
              className="rounded-lg bg-green-600 px-4 py-2 text-sm font-medium text-white hover:bg-green-700 disabled:opacity-50"
            >
              Yes - Continue Approval
            </button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}

function Field({ label, value }: { label: string; value?: string | number | null }) {
  return (
    <div>
      <dt className="uppercase tracking-wide text-muted-foreground">{label}</dt>
      <dd className="font-medium text-foreground">{value || value === 0 ? value : "—"}</dd>
    </div>
  );
}

function HistoryList({ loading, rows }: { loading: boolean; rows: ItemHistory[] }) {
  if (loading) return <p className="text-xs text-muted-foreground">Loading earlier indents…</p>;
  if (rows.length === 0) return <p className="text-xs text-muted-foreground">No earlier approved indent for this item.</p>;
  return (
    <div className="mt-2 space-y-1 text-xs">
      {rows.map((row) => (
        <div key={`${row.IndentNo}-${row.Sysdate}`} className="rounded-md border border-border/70 px-2 py-1.5">
          <span className="font-medium">{row.IndentNo}</span>
          <span className="text-muted-foreground"> · {formatShortDate(row.Sysdate)} · Qty {formatQty(row.Qty)}</span>
          {row.Deptt ? <span className="text-muted-foreground"> · {row.Deptt}</span> : null}
          {row.Purpose ? <div className="text-muted-foreground">{row.Purpose}</div> : null}
        </div>
      ))}
    </div>
  );
}

function formatQty(value: unknown) {
  if (value == null || value === "") return "—";
  const number = Number(value);
  if (!Number.isFinite(number)) return String(value);
  return number.toLocaleString("en-IN", { maximumFractionDigits: 2 });
}

function Section({ title, children }: { title: string; children: React.ReactNode }) {
  return (
    <section className="rounded-xl border border-border bg-card">
      <header className="border-b border-border px-5 py-3">
        <h2 className="text-sm font-semibold">{title}</h2>
      </header>
      <div className="p-5">{children}</div>
    </section>
  );
}
