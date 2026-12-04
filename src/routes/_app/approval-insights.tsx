import { useEffect, useMemo, useState } from "react";
import { createFileRoute, useNavigate } from "@tanstack/react-router";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import { Bar, BarChart, CartesianGrid, XAxis, YAxis } from "recharts";
import {
  AlertTriangle,
  ArrowRight,
  CalendarDays,
  ClipboardList,
  Hammer,
  Loader2,
  ShieldCheck,
  TrendingUp,
} from "lucide-react";
import { Button } from "@/components/ui/button";
import { Label } from "@/components/ui/label";
import { DatePickerField } from "@/components/DatePickerField";
import {
  ChartContainer,
  ChartLegend,
  ChartLegendContent,
  ChartTooltip,
  ChartTooltipContent,
  type ChartConfig,
} from "@/components/ui/chart";
import { useAuth } from "@/lib/auth-context";
import { cn } from "@/lib/utils";
import { canAccessApprovalInsights } from "@/lib/feature-flags";
import {
  average,
  formatInr,
  getApprovalInsights,
  type ApprovalBucket,
  type ApprovalOrder,
} from "@/lib/approval-insights-api";
import { OrderDetailsDialog } from "@/components/OrderDetailsDialog";

export const Route = createFileRoute("/_app/approval-insights")({
  head: () => ({ meta: [{ title: "Approval Insights — PO Portal" }] }),
  component: ApprovalInsightsPage,
});

const MONTHS = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

function isoDate(d: Date): string {
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, "0")}-${String(d.getDate()).padStart(2, "0")}`;
}

function fyStartIso(): string {
  const today = new Date();
  const year = today.getMonth() >= 3 ? today.getFullYear() : today.getFullYear() - 1;
  return `${year}-04-01`;
}

function fyStartYear(d: Date): number {
  return d.getMonth() >= 3 ? d.getFullYear() : d.getFullYear() - 1;
}

const RANGE_PRESETS: { label: string; range: () => { from: string; to: string } }[] = [
  {
    label: "This month",
    range: () => {
      const d = new Date();
      return { from: isoDate(new Date(d.getFullYear(), d.getMonth(), 1)), to: isoDate(d) };
    },
  },
  {
    label: "Last month",
    range: () => {
      const d = new Date();
      return {
        from: isoDate(new Date(d.getFullYear(), d.getMonth() - 1, 1)),
        to: isoDate(new Date(d.getFullYear(), d.getMonth(), 0)),
      };
    },
  },
  {
    label: "Last 90 days",
    range: () => {
      const d = new Date();
      return { from: isoDate(new Date(d.getFullYear(), d.getMonth(), d.getDate() - 89)), to: isoDate(d) };
    },
  },
  {
    label: "This FY",
    range: () => ({ from: `${fyStartYear(new Date())}-04-01`, to: isoDate(new Date()) }),
  },
  {
    label: "Last FY",
    range: () => {
      const y = fyStartYear(new Date()) - 1;
      return { from: `${y}-04-01`, to: `${y + 1}-03-31` };
    },
  },
];

function monthLabel(period: string): string {
  const [y, m] = period.split("-");
  return `${MONTHS[Number(m) - 1]} ${y.slice(2)}`;
}

function dayLabel(period: string): string {
  const [, m, d] = period.split("-");
  return `${Number(d)} ${MONTHS[Number(m) - 1]}`;
}

const chartConfig = {
  poCount: { label: "POs", color: "var(--primary)" },
  woCount: { label: "WOs", color: "var(--warning)" },
} satisfies ChartConfig;

function ApprovalInsightsPage() {
  const { user } = useAuth();
  const navigate = useNavigate();
  const allowed = canAccessApprovalInsights(user?.username);
  const [from, setFrom] = useState(fyStartIso);
  const [to, setTo] = useState(() => isoDate(new Date()));
  const [selectedMonth, setSelectedMonth] = useState<string | null>(null);
  const [openOrder, setOpenOrder] = useState<ApprovalOrder | null>(null);

  const query = useQuery({
    queryKey: ["approval-insights", user?.username, from, to],
    queryFn: () => getApprovalInsights(user!.username, from, to),
    enabled: allowed && !!user?.username && from <= to,
    staleTime: 5 * 60_000,
    placeholderData: keepPreviousData,
    retry: 1,
  });

  const data = query.data;
  const monthly = data?.monthly ?? [];
  const daily = data?.daily ?? [];

  useEffect(() => {
    if (monthly.length === 0) return;
    if (!selectedMonth || !monthly.some((m) => m.period === selectedMonth)) {
      setSelectedMonth(monthly[monthly.length - 1].period);
    }
  }, [monthly, selectedMonth]);

  const monthDays = useMemo(
    () => (selectedMonth ? daily.filter((d) => d.period.startsWith(selectedMonth)) : []),
    [daily, selectedMonth],
  );

  const highlights = useMemo(() => {
    if (!data) return null;
    const totalOf = (b: ApprovalBucket) => b.poCount + b.woCount;
    const valueOf = (b: ApprovalBucket) => b.poValue + b.woValue;
    const busiestDay = daily.reduce<ApprovalBucket | null>(
      (best, d) => (!best || totalOf(d) > totalOf(best) ? d : best),
      null,
    );
    const topMonth = monthly.reduce<ApprovalBucket | null>(
      (best, m) => (!best || valueOf(m) > valueOf(best) ? m : best),
      null,
    );
    const t = data.totals;
    const today = daily.find((d) => d.period === isoDate(new Date()));
    return {
      activeDays: daily.length,
      perActiveDay: average(totalOf(t), daily.length),
      perMonth: average(totalOf(t), monthly.length),
      busiestDay,
      topMonth,
      todayPo: today?.poCount ?? 0,
      todayWo: today?.woCount ?? 0,
    };
  }, [data, daily, monthly]);

  if (!allowed) {
    return (
      <div className="mx-auto max-w-lg space-y-3 rounded-xl border border-border bg-card p-6 text-center">
        <ShieldCheck className="mx-auto h-8 w-8 text-muted-foreground" />
        <h1 className="text-xl font-semibold">Restricted report</h1>
        <p className="text-sm text-muted-foreground">Approval Insights is only available to Prakash.</p>
        <Button variant="outline" onClick={() => navigate({ to: "/dashboard" })}>
          Back to dashboard
        </Button>
      </div>
    );
  }

  const t = data?.totals;
  const loading = query.isFetching && !data;

  return (
    <div className="space-y-5">
      <div>
        <h1 className="text-2xl font-semibold tracking-tight md:text-3xl">Approval Insights</h1>
        <p className="mt-1 text-sm text-muted-foreground">
          Purchase orders and work orders approved by Prakash, by month and by day.
        </p>
      </div>

      <div className="flex flex-col gap-3 rounded-xl border border-border bg-card p-3 lg:flex-row lg:items-center lg:justify-between">
        <div className="flex flex-wrap gap-1.5">
          {RANGE_PRESETS.map((preset) => {
            const range = preset.range();
            const active = range.from === from && range.to === to;
            return (
              <button
                key={preset.label}
                type="button"
                onClick={() => {
                  setFrom(range.from);
                  setTo(range.to);
                }}
                className={cn(
                  "rounded-lg border px-3 py-1.5 text-xs font-medium transition-colors",
                  active
                    ? "border-primary bg-primary text-primary-foreground"
                    : "border-border text-muted-foreground hover:bg-muted hover:text-foreground",
                )}
              >
                {preset.label}
              </button>
            );
          })}
        </div>
        <div className="flex flex-wrap items-end gap-2">
          <div className="w-44 space-y-1">
            <Label className="text-xs text-muted-foreground">From</Label>
            <DatePickerField value={from} onChange={setFrom} />
          </div>
          <ArrowRight className="mb-2.5 h-4 w-4 text-muted-foreground" aria-hidden />
          <div className="w-44 space-y-1">
            <Label className="text-xs text-muted-foreground">To</Label>
            <DatePickerField value={to} onChange={setTo} />
          </div>
          <Loader2
            className={cn("mb-2.5 h-4 w-4 animate-spin text-muted-foreground", !query.isFetching && "invisible")}
            aria-hidden
          />
        </div>
      </div>

      {from > to && <p className="text-sm text-destructive">"From" date must be on or before "To" date.</p>}
      {query.isError && <p className="text-sm text-destructive">{(query.error as Error).message}</p>}

      <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-4">
        <KpiCard
          icon={ClipboardList}
          tone="bg-primary/15 text-primary border-primary/25"
          bar="bg-primary"
          label="POs approved"
          value={t ? t.poCount.toLocaleString("en-IN") : "…"}
          sub={t ? `${formatInr(t.poValue)} total · avg ${formatInr(average(t.poValue, t.poCount))}` : ""}
          loading={loading}
        />
        <KpiCard
          icon={Hammer}
          tone="bg-warning/15 text-warning border-warning/25"
          bar="bg-warning"
          label="WOs approved"
          value={t ? t.woCount.toLocaleString("en-IN") : "…"}
          sub={t ? `${formatInr(t.woValue)} total · avg ${formatInr(average(t.woValue, t.woCount))}` : ""}
          loading={loading}
        />
        <KpiCard
          icon={TrendingUp}
          tone="bg-success/15 text-success border-success/25"
          bar="bg-success"
          label="Avg approvals / active day"
          value={highlights ? highlights.perActiveDay.toFixed(1) : "…"}
          sub={highlights ? `${highlights.activeDays} active days · ${highlights.perMonth.toFixed(0)} per month` : ""}
          loading={loading}
        />
        <KpiCard
          icon={CalendarDays}
          tone="bg-muted text-foreground border-border"
          bar="bg-muted-foreground"
          label="Approved today"
          value={highlights ? `${highlights.todayPo} PO · ${highlights.todayWo} WO` : "…"}
          sub={
            highlights?.busiestDay
              ? `Busiest day: ${dayLabel(highlights.busiestDay.period)} (${highlights.busiestDay.poCount + highlights.busiestDay.woCount})`
              : ""
          }
          loading={loading}
        />
      </div>

      {data && data.flagged.length > 0 && (
        <div className="flex gap-2.5 rounded-xl border border-destructive/30 bg-destructive/5 p-3 text-sm">
          <AlertTriangle className="mt-0.5 h-4 w-4 shrink-0 text-destructive" aria-hidden />
          <div>
            <span className="font-medium text-destructive">
              Amount too large — {data.flagged.length === 1 ? "this order looks" : "these orders look"} wrong in ERP:{" "}
            </span>
            <ul className="mt-1.5 space-y-1">
              {data.flagged.map((o) => (
                <li key={`${o.kind}-${o.poNo}`}>
                  <button
                    type="button"
                    onClick={() => setOpenOrder(o)}
                    className="w-full rounded-lg border border-destructive/20 bg-background/60 px-3 py-2 text-left transition-colors hover:bg-destructive/10"
                  >
                    <span className="font-semibold text-primary underline-offset-2 hover:underline">{o.poNo}</span>
                    <span className="ml-1.5 text-xs text-muted-foreground">{o.kind}</span>
                    <span className="mx-1.5 text-muted-foreground">—</span>
                    {o.currency === "INR"
                      ? formatInr(o.amount)
                      : `${o.currency} ${o.amount.toLocaleString("en-IN")} ≈ ${formatInr(o.inrValue ?? 0)}`}
                    <span className="text-muted-foreground"> · approved {dayLabel(o.date)}</span>
                    <div className="mt-0.5 text-xs">
                      Created by <span className="font-semibold">{o.createdBy ?? "unknown"}</span>
                      <span className="ml-2 text-muted-foreground">Click to view full details</span>
                    </div>
                  </button>
                </li>
              ))}
            </ul>
            <div className="mt-1 text-xs text-muted-foreground">
              Any single order above {formatInr(data.suspectAboveInr)} is treated as a likely ERP entry mistake (wrong amount or wrong currency) and
              left out of every count, total and average on this page. Once corrected in ERP it is included automatically.
            </div>
          </div>
        </div>
      )}

      {highlights?.topMonth && (
        <p className="text-sm text-muted-foreground">
          Highest-value month: <span className="font-medium text-foreground">{monthLabel(highlights.topMonth.period)}</span>{" "}
          with {formatInr(highlights.topMonth.poValue + highlights.topMonth.woValue)} across{" "}
          {highlights.topMonth.poCount + highlights.topMonth.woCount} approvals.
        </p>
      )}

      <section className="rounded-xl border border-border bg-card p-4 md:p-5">
        <h2 className="mb-3 text-sm font-semibold">Monthly approvals</h2>
        <ChartContainer config={chartConfig} className="h-56 w-full">
          <BarChart data={monthly.map((m) => ({ ...m, label: monthLabel(m.period) }))}>
            <CartesianGrid vertical={false} />
            <XAxis dataKey="label" tickLine={false} axisLine={false} />
            <YAxis allowDecimals={false} tickLine={false} axisLine={false} width={32} />
            <ChartTooltip content={<ChartTooltipContent />} />
            <ChartLegend content={<ChartLegendContent />} />
            <Bar dataKey="poCount" fill="var(--color-poCount)" radius={4} />
            <Bar dataKey="woCount" fill="var(--color-woCount)" radius={4} />
          </BarChart>
        </ChartContainer>
        <BucketTable
          rows={monthly}
          label={monthLabel}
          periodHeader="Month"
          selected={selectedMonth}
          onSelect={setSelectedMonth}
        />
      </section>

      <section className="rounded-xl border border-border bg-card p-4 md:p-5">
        <h2 className="mb-3 text-sm font-semibold">
          Daily approvals{selectedMonth ? ` — ${monthLabel(selectedMonth)}` : ""}
          <span className="ml-2 font-normal text-muted-foreground">(click a month above to switch)</span>
        </h2>
        <ChartContainer config={chartConfig} className="h-48 w-full">
          <BarChart data={monthDays.map((d) => ({ ...d, label: dayLabel(d.period) }))}>
            <CartesianGrid vertical={false} />
            <XAxis dataKey="label" tickLine={false} axisLine={false} />
            <YAxis allowDecimals={false} tickLine={false} axisLine={false} width={32} />
            <ChartTooltip content={<ChartTooltipContent />} />
            <Bar dataKey="poCount" stackId="a" fill="var(--color-poCount)" />
            <Bar dataKey="woCount" stackId="a" fill="var(--color-woCount)" radius={[4, 4, 0, 0]} />
          </BarChart>
        </ChartContainer>
        <BucketTable rows={[...monthDays].reverse()} label={dayLabel} periodHeader="Day" />
      </section>

      {data && (
        <div className="grid gap-4 lg:grid-cols-2">
          <section className="rounded-xl border border-border bg-card p-4 md:p-5">
            <h2 className="mb-3 text-sm font-semibold">Largest approvals</h2>
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border text-xs text-muted-foreground">
                  <th className="py-2 text-left font-medium">Order</th>
                  <th className="py-2 text-left font-medium">Date</th>
                  <th className="py-2 text-right font-medium">Amount</th>
                  <th className="py-2 text-right font-medium">In ₹</th>
                </tr>
              </thead>
              <tbody className="tabular-nums">
                {data.topOrders.map((o) => (
                  <tr
                    key={`${o.kind}-${o.poNo}`}
                    onClick={() => setOpenOrder(o)}
                    className="cursor-pointer border-b border-border/60 last:border-0 hover:bg-muted/50"
                  >
                    <td className="py-2">
                      <span className="mr-1.5 text-xs text-muted-foreground">{o.kind}</span>
                      {o.poNo}
                      {o.createdBy && <div className="text-xs text-muted-foreground">by {o.createdBy}</div>}
                    </td>
                    <td className="py-2">{dayLabel(o.date)}</td>
                    <td className="py-2 text-right">
                      {o.currency === "INR" ? (
                        "—"
                      ) : (
                        <>
                          {`${o.currency} ${o.amount.toLocaleString("en-IN")}`}
                          {o.rate != null && (
                            <div className="text-xs text-muted-foreground">
                              @ ₹{o.rate.toFixed(2)} on {dayLabel(o.orderDate)}
                            </div>
                          )}
                        </>
                      )}
                    </td>
                    <td className="py-2 text-right font-medium">{o.inrValue == null ? "—" : formatInr(o.inrValue)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </section>

          <section className="rounded-xl border border-border bg-card p-4 md:p-5">
            <h2 className="mb-3 text-sm font-semibold">By currency</h2>
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border text-xs text-muted-foreground">
                  <th className="py-2 text-left font-medium">Currency</th>
                  <th className="py-2 text-right font-medium">Orders</th>
                  <th className="py-2 text-right font-medium">Original value</th>
                  <th className="py-2 text-right font-medium">In ₹</th>
                </tr>
              </thead>
              <tbody className="tabular-nums">
                {data.byCurrency.map((c) => (
                  <tr key={c.currency} className="border-b border-border/60 last:border-0">
                    <td className="py-2 font-medium">{c.currency}</td>
                    <td className="py-2 text-right">{c.count.toLocaleString("en-IN")}</td>
                    <td className="py-2 text-right">
                      {c.currency === "INR" ? "—" : `${c.currency} ${Math.round(c.originalValue).toLocaleString("en-IN")}`}
                    </td>
                    <td className="py-2 text-right">
                      {c.unconverted > 0 ? (
                        <span className="text-destructive">no ERP rate ({c.unconverted})</span>
                      ) : (
                        formatInr(c.inrValue)
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </section>
        </div>
      )}

      <OrderDetailsDialog order={openOrder} onOpenChange={(open) => !open && setOpenOrder(null)} />

      <p className="text-xs text-muted-foreground">
        Counts only rows Prakash approved himself (not ones closed as "Approved by …" on his behalf). A PO approved at both
        HOD and final stage counts once. All values are in rupees: foreign-currency orders are converted with the same forex
        rates as Bag quotation, on the PO/WO date; an order with no rate available is counted but not valued.
      </p>
    </div>
  );
}

function KpiCard({
  icon: Icon,
  tone,
  bar,
  label,
  value,
  sub,
  loading,
}: {
  icon: typeof ClipboardList;
  tone: string;
  bar: string;
  label: string;
  value: string;
  sub: string;
  loading: boolean;
}) {
  return (
    <div className="card-3d overflow-hidden rounded-2xl p-4">
      <div className={cn("absolute inset-x-0 top-0 h-1.5", bar)} />
      <div className={cn("icon-3d mb-3 inline-flex h-9 w-9 items-center justify-center rounded-xl border", tone)}>
        <Icon className="h-4 w-4" aria-hidden />
      </div>
      <div className="text-xs text-muted-foreground">{label}</div>
      <div className={cn("mt-1 text-xl font-semibold tabular-nums", loading && "animate-pulse text-muted-foreground")}>
        {loading ? "…" : value}
      </div>
      {!loading && sub && <div className="mt-1 text-xs text-muted-foreground">{sub}</div>}
    </div>
  );
}

function BucketTable({
  rows,
  label,
  periodHeader,
  selected,
  onSelect,
}: {
  rows: ApprovalBucket[];
  label: (period: string) => string;
  periodHeader: string;
  selected?: string | null;
  onSelect?: (period: string) => void;
}) {
  if (rows.length === 0) {
    return <p className="mt-3 text-sm text-muted-foreground">No approvals in this period.</p>;
  }
  return (
    <div className="mt-4 overflow-x-auto">
      <table className="w-full min-w-[640px] text-sm">
        <thead>
          <tr className="border-b border-border text-xs text-muted-foreground">
            <th className="py-2 text-left font-medium">{periodHeader}</th>
            <th className="py-2 text-right font-medium">POs</th>
            <th className="py-2 text-right font-medium">PO value</th>
            <th className="py-2 text-right font-medium">Avg PO</th>
            <th className="py-2 text-right font-medium">WOs</th>
            <th className="py-2 text-right font-medium">WO value</th>
            <th className="py-2 text-right font-medium">Avg WO</th>
          </tr>
        </thead>
        <tbody className="tabular-nums">
          {rows.map((r) => (
            <tr
              key={r.period}
              onClick={onSelect ? () => onSelect(r.period) : undefined}
              className={cn(
                "border-b border-border/60 last:border-0",
                onSelect && "cursor-pointer hover:bg-muted/50",
                selected === r.period && "bg-primary/10",
              )}
            >
              <td className="py-2 font-medium">{label(r.period)}</td>
              <td className="py-2 text-right">{r.poCount}</td>
              <td className="py-2 text-right">{formatInr(r.poValue)}</td>
              <td className="py-2 text-right">{formatInr(average(r.poValue, r.poCount))}</td>
              <td className="py-2 text-right">{r.woCount}</td>
              <td className="py-2 text-right">{formatInr(r.woValue)}</td>
              <td className="py-2 text-right">{formatInr(average(r.woValue, r.woCount))}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
