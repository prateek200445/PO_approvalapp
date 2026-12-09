import { Fragment, useMemo } from "react";
import type {
  ExportAgingBucket,
  ExportAgingCustomer,
  ExportAgingReport,
  ExportAgingSection,
} from "@/lib/export-bill-overdue-api";
import { formatBillAmount, formatPeriod } from "@/lib/export-bill-overdue-api";
import { cn } from "@/lib/utils";
import {
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";

const BUCKET_TONES = [
  { bar: "bg-muted-foreground", tone: "bg-muted text-muted-foreground border-border", fill: "bg-muted-foreground/70" },
  { bar: "bg-success", tone: "bg-success/15 text-success border-success/25", fill: "bg-success" },
  { bar: "bg-primary", tone: "bg-primary/15 text-primary border-primary/25", fill: "bg-primary" },
  { bar: "bg-warning", tone: "bg-warning/15 text-warning border-warning/25", fill: "bg-warning" },
  { bar: "bg-destructive", tone: "bg-destructive/15 text-destructive border-destructive/25", fill: "bg-destructive" },
];

function bucketHeading(label: string): string {
  const t = label.trim();
  if (/days$/i.test(t)) return t;
  return `${t} days`;
}

function moneyOrDash(n: number): string {
  if (!n) return "—";
  return formatBillAmount(n);
}

interface ExportAgingReportViewProps {
  report: ExportAgingReport | undefined;
  loading: boolean;
  showCompany: boolean;
  companyLabel: string;
  search?: string;
}

function matchesSearch(row: ExportAgingCustomer, query: string, companyColumns: string[]): boolean {
  const q = query.trim().toLowerCase();
  if (!q) return true;
  const haystack = [
    row.groupName,
    row.companyName,
    row.customerName,
    String(row.billCount),
    formatBillAmount(row.total),
    String(Math.round(row.total)),
    ...row.amounts.flatMap((n) => [formatBillAmount(n), String(Math.round(n))]),
    formatBillAmount(row.onAccountAmount),
    String(Math.round(row.onAccountAmount)),
    ...row.companyAmounts.flatMap((n, i) => [
      companyColumns[i] ?? "",
      formatBillAmount(n),
      String(Math.round(n)),
    ]),
  ]
    .join(" ")
    .toLowerCase();
  return haystack.includes(q);
}

function filterSection(
  section: ExportAgingSection,
  query: string,
  companyColumns: string[],
): ExportAgingSection {
  if (!query.trim()) return section;
  const customers = section.customers.filter((row) => matchesSearch(row, query, companyColumns));
  const buckets = section.buckets.map((bucket, i) => {
    let pendingAmount = 0;
    let billCount = 0;
    for (const row of customers) {
      const amount = row.amounts[i] ?? 0;
      if (!amount) continue;
      pendingAmount += amount;
      billCount += 1;
    }
    return { ...bucket, pendingAmount, billCount };
  });
  return {
    ...section,
    customers,
    buckets,
    totalPending: customers.reduce((sum, row) => sum + row.total, 0),
    totalBills: customers.reduce((sum, row) => sum + row.billCount, 0),
  };
}

export function ExportAgingReportView({
  report,
  loading,
  showCompany,
  companyLabel,
  search = "",
}: ExportAgingReportViewProps) {
  const buckets = report?.buckets ?? [];
  const companyColumns = report?.companyColumns ?? [];
  const pivotCompanies = Boolean(report?.pivotCompanies);
  const showCompanyCol = pivotCompanies ? false : (report?.showCompanyColumn ?? showCompany);
  const query = search.trim();

  const sections = useMemo(() => {
    const raw =
      report?.sections?.length
        ? report.sections
        : report
          ? [
              {
                groupName: report.groupName,
                totalPending: report.totalPending,
                totalBills: report.totalBills,
                buckets: report.buckets,
                customers: report.customers,
              },
            ]
          : [];
    return raw.map((section) => filterSection(section, query, companyColumns));
  }, [report, query, companyColumns]);

  const visibleCustomers = useMemo(
    () => sections.flatMap((s) => s.customers),
    [sections],
  );
  const totalPending = useMemo(
    () => sections.reduce((sum, s) => sum + s.totalPending, 0),
    [sections],
  );
  const totalBills = useMemo(
    () => sections.reduce((sum, s) => sum + s.totalBills, 0),
    [sections],
  );
  const visibleBuckets: ExportAgingBucket[] = useMemo(() => {
    if (!query) return buckets;
    return buckets.map((bucket, i) => {
      let pendingAmount = 0;
      let billCount = 0;
      for (const row of visibleCustomers) {
        const amount = row.amounts[i] ?? 0;
        if (!amount) continue;
        pendingAmount += amount;
        billCount += 1;
      }
      return { ...bucket, pendingAmount, billCount };
    });
  }, [buckets, visibleCustomers, query]);

  const multiGroup = sections.length > 1;
  const customersCount = report?.customers.length ?? 0;
  const colSpan =
    (showCompanyCol ? 1 : 0) +
    1 +
    (pivotCompanies ? companyColumns.length : 0) +
    buckets.length +
    3; // bills + on account + total

  if (loading && !report) {
    return (
      <div className="@container flex min-h-0 flex-1 flex-col gap-2">
        <div className="grid shrink-0 grid-cols-2 gap-2 @[32rem]:grid-cols-3 @[56rem]:grid-cols-5">
          {Array.from({ length: 3 }).map((_, i) => (
            <div
              key={`sk-kpi-${i}`}
              className="h-[4.5rem] animate-pulse rounded-xl border border-border bg-muted/60"
            />
          ))}
        </div>
        <div className="min-h-0 flex-1 animate-pulse rounded-2xl border border-border bg-muted/60" />
      </div>
    );
  }

  if (!loading && customersCount === 0) {
    return (
      <div className="flex min-h-0 flex-1 items-center justify-center rounded-2xl border border-dashed border-border bg-card px-4 py-10 text-center text-sm text-muted-foreground">
        No outstanding bills to age for this filter
      </div>
    );
  }

  return (
    <div className="@container flex min-h-0 min-w-0 flex-1 flex-col gap-2 overflow-hidden">
      <section className="shrink-0 overflow-hidden rounded-2xl border border-border bg-card shadow-soft">
        <div className="flex items-center justify-between gap-3 border-b border-border bg-primary/5 px-3 py-1.5">
          <p className="min-w-0 truncate text-[0.85em] text-muted-foreground">
            <span className="font-semibold text-foreground">Aging</span>
            {report
              ? ` · ${companyLabel} · ${report.groupName} · ${formatPeriod(report.dateFrom, report.asOf)} · ${visibleCustomers.length} party(ies)${query ? ` of ${customersCount}` : ""} · IC excluded · Apply JV ${report.applyJv === false ? "Off" : "On"}`
              : ` · ${companyLabel}`}
          </p>
          <div className="hidden h-1.5 min-w-[8rem] max-w-xs flex-1 overflow-hidden rounded-full bg-muted @[40rem]:flex">
            {visibleBuckets.map((bucket, i) => {
              const pct = totalPending > 0 ? (bucket.pendingAmount / totalPending) * 100 : 0;
              if (pct <= 0) return null;
              return (
                <div
                  key={bucket.key}
                  className={cn("h-full", BUCKET_TONES[i]?.fill ?? "bg-primary")}
                  style={{ width: `${pct}%` }}
                  title={`${bucketHeading(bucket.label)}: ${pct.toFixed(1)}%`}
                />
              );
            })}
          </div>
        </div>
        <div
          className={cn(
            "grid gap-px bg-border grid-cols-2",
            visibleBuckets.length <= 3
              ? "@[32rem]:grid-cols-3"
              : "@[32rem]:grid-cols-3 @[56rem]:grid-cols-5",
          )}
        >
          {visibleBuckets.map((bucket, i) => {
            const tone = BUCKET_TONES[i] ?? BUCKET_TONES[0];
            const share = totalPending > 0 ? (bucket.pendingAmount / totalPending) * 100 : 0;
            return (
              <div key={bucket.key} className="bg-card px-3 py-2">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[0.8em] font-medium text-muted-foreground">{bucketHeading(bucket.label)}</span>
                  <span className={cn("rounded border px-1 py-px text-[10px] font-medium", tone.tone)}>
                    {bucket.billCount}
                  </span>
                </div>
                <div className="mt-0.5 font-semibold tabular-nums">₹ {formatBillAmount(bucket.pendingAmount)}</div>
                <div className="text-[10px] tabular-nums text-muted-foreground">{share.toFixed(1)}%</div>
              </div>
            );
          })}
        </div>
      </section>

      <section className="flex min-h-0 flex-1 flex-col overflow-hidden rounded-2xl border border-border bg-card shadow-soft">
        <header className="flex shrink-0 flex-wrap items-center justify-between gap-2 border-b border-border px-3 py-1.5">
          <h2 className="text-sm font-semibold">
            Aging by customer
            {pivotCompanies ? " · company columns pivoted" : ""}
            {multiGroup
              ? buckets.length === 3
                ? " · Domestic / Overseas"
                : " · group bifurcation"
              : ""}
          </h2>
          <p className="text-[11px] text-muted-foreground">
            Amounts in INR
            {report ? ` · ₹ ${formatBillAmount(totalPending)} pending` : ""}
          </p>
        </header>

        <div className="min-h-0 flex-1 overflow-y-auto @[56rem]:hidden">
          {visibleCustomers.length === 0 ? (
            <p className="px-4 py-10 text-center text-sm text-muted-foreground">
              No rows match “{query}”
            </p>
          ) : (
            <div className="divide-y divide-border">
              {sections.map((section) => (
                <div key={section.groupName}>
                  {multiGroup ? (
                    <div className="bg-primary/10 px-3 py-2 text-xs font-semibold text-foreground">
                      {section.groupName} · {section.customers.length} · ₹ {formatBillAmount(section.totalPending)}
                    </div>
                  ) : null}
                  {section.customers.map((row, i) => (
                    <article key={`${section.groupName}-${row.companyName}-${row.customerName}-${i}`} className="p-3.5">
                      <div className="flex items-start justify-between gap-3">
                        <div className="min-w-0">
                          <h3 className="truncate text-sm font-semibold">{row.customerName}</h3>
                          {showCompanyCol && row.companyName ? (
                            <p className="mt-0.5 truncate text-[11px] text-muted-foreground">{row.companyName}</p>
                          ) : null}
                        </div>
                        <div className="shrink-0 text-right text-sm font-semibold tabular-nums">
                          ₹ {formatBillAmount(row.total)}
                        </div>
                      </div>
                      {pivotCompanies ? (
                        <dl className="mt-2 grid grid-cols-2 gap-x-3 gap-y-1.5 text-xs">
                          {companyColumns.map((name, ci) => (
                            <div key={name} className="flex justify-between gap-2">
                              <dt className="truncate text-muted-foreground">{name}</dt>
                              <dd className="tabular-nums font-medium">{moneyOrDash(row.companyAmounts[ci] ?? 0)}</dd>
                            </div>
                          ))}
                        </dl>
                      ) : null}
                      <dl className="mt-2 grid grid-cols-2 gap-x-3 gap-y-1.5 text-xs">
                        {buckets.map((bucket, bi) => (
                          <div key={bucket.key} className="flex justify-between gap-2">
                            <dt className="text-muted-foreground">{bucketHeading(bucket.label)}</dt>
                            <dd className="tabular-nums font-medium">{moneyOrDash(row.amounts[bi] ?? 0)}</dd>
                          </div>
                        ))}
                        <div className="flex justify-between gap-2">
                          <dt className="text-muted-foreground">On Account</dt>
                          <dd className="tabular-nums font-medium">{moneyOrDash(row.onAccountAmount)}</dd>
                        </div>
                        <div className="col-span-2 flex justify-between border-t border-border pt-1.5 text-[11px] text-muted-foreground">
                          <dt>{row.billCount} bills</dt>
                          <dd>Total ₹ {formatBillAmount(row.total)}</dd>
                        </div>
                      </dl>
                    </article>
                  ))}
                </div>
              ))}
            </div>
          )}
        </div>

        <div className="hidden min-h-0 min-w-0 flex-1 overflow-auto @[56rem]:block">
          <table className="w-full table-auto border-separate border-spacing-0 caption-bottom">
            <TableHeader>
              <TableRow className="hover:bg-transparent">
                {showCompanyCol ? (
                  <TableHead className="sticky top-0 z-20 border-b border-border bg-card">Company</TableHead>
                ) : null}
                <TableHead className="sticky top-0 z-20 border-b border-border bg-card">Customer</TableHead>
                <TableHead className="sticky top-0 z-20 border-b border-border bg-card text-right">Bills</TableHead>
                {pivotCompanies
                  ? companyColumns.map((name) => (
                      <TableHead
                        key={name}
                        className="sticky top-0 z-20 max-w-[9rem] truncate border-b border-border bg-card text-right"
                        title={name}
                      >
                        {name}
                      </TableHead>
                    ))
                  : null}
                {buckets.map((bucket) => (
                  <TableHead key={bucket.key} className="sticky top-0 z-20 whitespace-nowrap border-b border-border bg-card text-right">
                    {bucketHeading(bucket.label)}
                  </TableHead>
                ))}
                <TableHead className="sticky top-0 z-20 whitespace-nowrap border-b border-border bg-card text-right">
                  On Account
                </TableHead>
                <TableHead className="sticky top-0 z-20 border-b border-border bg-card text-right">Total (₹)</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {visibleCustomers.length === 0 ? (
                <TableRow>
                  <TableCell colSpan={colSpan} className="py-10 text-center text-sm text-muted-foreground">
                    No rows match “{query}”
                  </TableCell>
                </TableRow>
              ) : (
                sections.map((section) => (
                  <Fragment key={`sec-block-${section.groupName}`}>
                    {multiGroup ? (
                      <TableRow className="bg-primary/10 hover:bg-primary/10">
                        <TableCell colSpan={colSpan} className="py-2 text-xs font-semibold">
                          {section.groupName} · {section.customers.length} parties · ₹ {formatBillAmount(section.totalPending)}
                        </TableCell>
                      </TableRow>
                    ) : null}
                    {section.customers.map((row, i) => (
                      <TableRow
                        key={`${section.groupName}-${row.companyName}-${row.customerName}-${i}`}
                        className={i % 2 === 1 ? "bg-muted/30" : undefined}
                      >
                        {showCompanyCol ? (
                          <TableCell className="max-w-[22cqi] truncate">{row.companyName || "—"}</TableCell>
                        ) : null}
                        <TableCell className="max-w-[30cqi] truncate font-medium">{row.customerName}</TableCell>
                        <TableCell className="text-right tabular-nums text-muted-foreground">{row.billCount}</TableCell>
                        {pivotCompanies
                          ? companyColumns.map((name, ci) => (
                              <TableCell key={name} className="whitespace-nowrap text-right tabular-nums">
                                {moneyOrDash(row.companyAmounts[ci] ?? 0)}
                              </TableCell>
                            ))
                          : null}
                        {buckets.map((bucket, bi) => (
                          <TableCell key={bucket.key} className="whitespace-nowrap text-right tabular-nums">
                            {moneyOrDash(row.amounts[bi] ?? 0)}
                          </TableCell>
                        ))}
                        <TableCell className="whitespace-nowrap text-right tabular-nums">
                          {moneyOrDash(row.onAccountAmount)}
                        </TableCell>
                        <TableCell className="whitespace-nowrap text-right font-semibold tabular-nums">
                          {formatBillAmount(row.total)}
                        </TableCell>
                      </TableRow>
                    ))}
                    {multiGroup && section.customers.length > 0 ? (
                      <TableRow className="bg-muted/60 font-semibold hover:bg-muted/60">
                        <TableCell colSpan={(showCompanyCol ? 1 : 0) + 1}>Subtotal</TableCell>
                        <TableCell className="text-right tabular-nums">{section.totalBills}</TableCell>
                        {pivotCompanies
                          ? companyColumns.map((name, ci) => {
                              const sum = section.customers.reduce(
                                (acc, row) => acc + (row.companyAmounts[ci] ?? 0),
                                0,
                              );
                              return (
                                <TableCell key={name} className="whitespace-nowrap text-right tabular-nums">
                                  {formatBillAmount(sum)}
                                </TableCell>
                              );
                            })
                          : null}
                        {section.buckets.map((bucket) => (
                          <TableCell key={bucket.key} className="whitespace-nowrap text-right tabular-nums">
                            {formatBillAmount(bucket.pendingAmount)}
                          </TableCell>
                        ))}
                        <TableCell className="whitespace-nowrap text-right tabular-nums">
                          {formatBillAmount(
                            section.customers.reduce((acc, row) => acc + (row.onAccountAmount ?? 0), 0),
                          )}
                        </TableCell>
                        <TableCell className="whitespace-nowrap text-right tabular-nums">
                          {formatBillAmount(section.totalPending)}
                        </TableCell>
                      </TableRow>
                    ) : null}
                  </Fragment>
                ))
              )}
              {report && visibleCustomers.length > 0 ? (
                <TableRow className="bg-muted font-semibold hover:bg-muted">
                  <TableCell colSpan={(showCompanyCol ? 1 : 0) + 1}>Total</TableCell>
                  <TableCell className="text-right tabular-nums">{totalBills}</TableCell>
                  {pivotCompanies
                    ? companyColumns.map((name, ci) => {
                        const sum = visibleCustomers.reduce(
                          (acc, row) => acc + (row.companyAmounts[ci] ?? 0),
                          0,
                        );
                        return (
                          <TableCell key={name} className="whitespace-nowrap text-right tabular-nums">
                            {formatBillAmount(sum)}
                          </TableCell>
                        );
                      })
                    : null}
                  {visibleBuckets.map((bucket) => (
                    <TableCell key={bucket.key} className="whitespace-nowrap text-right tabular-nums">
                      {formatBillAmount(bucket.pendingAmount)}
                    </TableCell>
                  ))}
                  <TableCell className="whitespace-nowrap text-right tabular-nums">
                    {formatBillAmount(
                      visibleCustomers.reduce((acc, row) => acc + (row.onAccountAmount ?? 0), 0),
                    )}
                  </TableCell>
                  <TableCell className="whitespace-nowrap text-right tabular-nums">
                    {formatBillAmount(totalPending)}
                  </TableCell>
                </TableRow>
              ) : null}
            </TableBody>
          </table>
        </div>
      </section>
    </div>
  );
}
