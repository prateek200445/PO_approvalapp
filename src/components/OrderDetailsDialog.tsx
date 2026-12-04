import { useQuery } from "@tanstack/react-query";
import { Link } from "@tanstack/react-router";
import {
  Briefcase,
  Building2,
  Calendar,
  ClipboardList,
  ExternalLink,
  Hash,
  IndianRupee,
  Loader2,
  User as UserIcon,
} from "lucide-react";
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from "@/components/ui/dialog";
import { PdfJsViewer } from "@/components/PdfJsViewer";
import { getApiUrl } from "@/lib/api-config";
import { currencyLabel, formatMoney, formatMoneyAmount } from "@/lib/mock-data";
import type { ApprovalOrder } from "@/lib/approval-insights-api";
import { formatInr } from "@/lib/approval-insights-api";

async function getJson(path: string) {
  const response = await fetch(getApiUrl(path));
  if (!response.ok) throw new Error(`Request failed (${response.status})`);
  return response.json();
}

/** Read-only view of a PO / WO with the same data as the approval screens (no approve / reject). */
export function OrderDetailsDialog({
  order,
  onOpenChange,
}: {
  order: ApprovalOrder | null;
  onOpenChange: (open: boolean) => void;
}) {
  const isPo = order?.kind === "PO";
  const poNo = order?.poNo ?? "";
  const api = isPo ? "PO" : "WorkOrder";
  const encoded = encodeURIComponent(poNo);

  const details = useQuery({
    queryKey: [isPo ? "po-details" : "wo-details", poNo, "insights"],
    queryFn: () =>
      getJson(isPo ? `/api/PO/details?poNo=${encoded}&includePreviousQuotes=false` : `/api/WorkOrder/details?poNo=${encoded}`),
    enabled: !!order,
    staleTime: 5 * 60_000,
  });

  const workflow = useQuery({
    queryKey: [isPo ? "po-workflow" : "wo-workflow", poNo],
    queryFn: () => getJson(`/api/${api}/workflow?poNo=${encoded}`),
    enabled: !!order,
    staleTime: 5 * 60_000,
  });

  const payload = details.data;
  const lines: any[] = Array.isArray(payload) ? payload : Array.isArray(payload?.items) ? payload.items : [];
  const head = lines[0];
  const indentNo: string | null = String(payload?.indent?.indentNo ?? "").trim() || null;
  const indentRemarks: string | null =
    String(payload?.indent?.indentRemarks ?? payload?.indent?.indentPurpose ?? "").trim() || null;
  const currency = head?.Currency ?? order?.currency;
  const curLabel = currencyLabel(currency);
  const total = Number(head?.TotalAmount ?? order?.amount ?? 0);
  const steps: any[] = Array.isArray(workflow.data) ? workflow.data : [];
  const pdfUrl = getApiUrl(isPo ? `/api/pdf?poNo=${encoded}` : `/api/pdf/workorder?poNo=${encoded}`);

  const headerItems = [
    { icon: Hash, label: isPo ? "PO Number" : "Work Order", value: head?.PurchaseCode ?? poNo },
    { icon: Building2, label: "Vendor", value: head?.FirmName },
    { icon: Calendar, label: isPo ? "PO Date" : "WO Date", value: order?.orderDate },
    { icon: Briefcase, label: "Department", value: head?.DepttName },
    { icon: UserIcon, label: "Created By", value: order?.createdBy, highlight: true },
    ...(isPo ? [{ icon: ClipboardList, label: "Indent Number", value: indentNo }] : []),
    ...(!isPo && head?.CompanyName ? [{ icon: Building2, label: "Company", value: head.CompanyName }] : []),
    {
      icon: IndianRupee,
      label: isPo ? "PO Amount" : "WO Amount",
      value:
        formatMoney(total, currency) +
        (order && order.currency !== "INR" && order.inrValue != null ? ` ≈ ${formatInr(order.inrValue)}` : ""),
      strong: true,
    },
  ];

  return (
    <Dialog open={!!order} onOpenChange={onOpenChange}>
      <DialogContent className="max-h-[90vh] max-w-4xl overflow-y-auto">
        <DialogHeader>
          <div className="text-xs font-medium uppercase tracking-wide text-muted-foreground">
            {isPo ? "Purchase Order" : "Work Order"}
          </div>
          <DialogTitle className="text-xl">{poNo}</DialogTitle>
          <DialogDescription>{head?.FirmName ?? " "}</DialogDescription>
        </DialogHeader>

        {details.isLoading ? (
          <div className="flex items-center justify-center py-12 text-muted-foreground">
            <Loader2 className="mr-2 h-5 w-5 animate-spin" /> Loading details…
          </div>
        ) : details.isError ? (
          <p className="text-sm text-destructive">{(details.error as Error).message}</p>
        ) : (
          <div className="space-y-5">
            <div className="grid grid-cols-2 gap-x-4 gap-y-3 rounded-xl border border-border p-4 md:grid-cols-3">
              {headerItems.map((h) => (
                <div key={h.label} className="flex items-start gap-2.5">
                  <h.icon className="mt-0.5 h-4 w-4 flex-shrink-0 text-muted-foreground" />
                  <div className="min-w-0">
                    <div className="text-[11px] uppercase tracking-wide text-muted-foreground">{h.label}</div>
                    {h.label === "Indent Number" && indentNo ? (
                      <Link
                        to="/indent/$indentNo"
                        params={{ indentNo }}
                        className="truncate text-sm font-medium text-primary underline-offset-2 hover:underline"
                      >
                        {indentNo}
                      </Link>
                    ) : (
                      <div
                        className={`break-words text-sm ${"strong" in h && h.strong ? "font-semibold tabular-nums" : "font-medium"} ${"highlight" in h && h.highlight ? "text-primary" : ""}`}
                      >
                        {h.value || "—"}
                      </div>
                    )}
                  </div>
                </div>
              ))}
              {indentRemarks && (
                <div className="col-span-full border-t border-border pt-3">
                  <div className="text-[11px] uppercase tracking-wide text-muted-foreground">Indent Remarks</div>
                  <p className="mt-0.5 whitespace-pre-wrap text-sm">{indentRemarks}</p>
                </div>
              )}
              {!isPo && (head?.ApprovalRemarks || head?.PONote) && (
                <div className="col-span-full border-t border-border pt-3 text-sm">
                  {head?.PONote && <p className="whitespace-pre-wrap">Note: {head.PONote}</p>}
                  {head?.ApprovalRemarks && (
                    <p className="whitespace-pre-wrap text-muted-foreground">Remarks: {head.ApprovalRemarks}</p>
                  )}
                </div>
              )}
            </div>

            <section>
              <h3 className="mb-2 text-sm font-semibold">{isPo ? "Purchase Order Summary" : "Work Order Summary"}</h3>
              <div className="overflow-x-auto rounded-xl border border-border">
                <table className="w-full text-sm">
                  <thead className="bg-secondary/50 text-left text-xs uppercase tracking-wide text-muted-foreground">
                    <tr>
                      <th className="px-3 py-2 font-medium">Item</th>
                      <th className="px-3 py-2 text-right font-medium">Qty</th>
                      <th className="px-3 py-2 text-right font-medium">Rate({curLabel})</th>
                      <th className="px-3 py-2 text-right font-medium">Amount({curLabel})</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-border">
                    {lines.map((item, index) => (
                      <tr key={index}>
                        <td className="px-3 py-2">
                          {item.ItemCode && (
                            <div className="text-[11px] font-medium uppercase tracking-wide text-muted-foreground">
                              {item.ItemCode}
                            </div>
                          )}
                          <div>{item.ItemDesc}</div>
                        </td>
                        <td className="px-3 py-2 text-right">{item.Qty}</td>
                        <td className="px-3 py-2 text-right">{formatMoneyAmount(item.Rate)}</td>
                        <td className="px-3 py-2 text-right">{formatMoneyAmount(item.Total)}</td>
                      </tr>
                    ))}
                  </tbody>
                  <tfoot className="bg-secondary/30">
                    <tr>
                      <td colSpan={3} className="px-3 py-2 text-right text-xs font-medium uppercase text-muted-foreground">
                        Total
                      </td>
                      <td className="px-3 py-2 text-right font-semibold tabular-nums">{formatMoneyAmount(total)}</td>
                    </tr>
                  </tfoot>
                </table>
              </div>
            </section>

            <section>
              <h3 className="mb-2 text-sm font-semibold">Approval Workflow</h3>
              {steps.length === 0 ? (
                <p className="text-sm text-muted-foreground">
                  {workflow.isLoading ? "Loading…" : "No approval steps recorded."}
                </p>
              ) : (
                <ul className="divide-y divide-border rounded-xl border border-border">
                  {steps.map((step, i) => (
                    <li key={step.TransId ?? i} className="flex flex-wrap items-center justify-between gap-2 px-3 py-2 text-sm">
                      <span className="font-medium">{step.ApprovalName}</span>
                      <span className="flex items-center gap-3 text-xs text-muted-foreground">
                        {step.ApprovalDate ? String(step.ApprovalDate).replace("T", " ").slice(0, 16) : "—"}
                        <span
                          className={`rounded px-2 py-0.5 font-semibold ${
                            String(step.Status).startsWith("Approved")
                              ? "bg-success/15 text-success"
                              : String(step.Status).startsWith("Rejected")
                                ? "bg-destructive/15 text-destructive"
                                : "bg-warning/15 text-warning"
                          }`}
                        >
                          {step.Status}
                        </span>
                      </span>
                    </li>
                  ))}
                </ul>
              )}
            </section>

            <section>
              <div className="mb-2 flex items-center justify-between">
                <h3 className="text-sm font-semibold">{isPo ? "Purchase Order Document" : "Work Order Document"}</h3>
                <a
                  href={pdfUrl}
                  target="_blank"
                  rel="noopener noreferrer"
                  className="inline-flex items-center gap-1 text-xs font-medium text-primary hover:underline"
                >
                  Open in new tab <ExternalLink className="h-3.5 w-3.5" />
                </a>
              </div>
              <PdfJsViewer
                pdfUrl={pdfUrl}
                downloadFileName={`${poNo.replace(/[\\/]/g, "-")}.pdf`}
                minHeightClass="min-h-[400px] max-h-[70vh]"
              />
            </section>
          </div>
        )}
      </DialogContent>
    </Dialog>
  );
}
