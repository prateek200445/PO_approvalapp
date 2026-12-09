import type { RankedPartyItem } from "@/lib/sales-dashboard-types";
import { formatSalesCurrency } from "@/lib/sales-dashboard-api";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";

function dash(value?: string | null): string {
  const t = (value ?? "").trim();
  return t.length > 0 ? t : "—";
}

interface SalesTopSuppliersProps {
  items: RankedPartyItem[];
  companyLabel: string;
  dateFrom: string;
  dateTo: string;
  loading?: boolean;
  error?: string | null;
}

export function SalesTopSuppliers({
  items,
  companyLabel,
  dateFrom,
  dateTo,
  loading = false,
  error = null,
}: SalesTopSuppliersProps) {
  return (
    <section className="overflow-hidden rounded-2xl border border-border bg-card shadow-soft">
      <header className="border-b border-border px-3 py-2.5 sm:px-4 sm:py-3">
        <h2 className="text-sm font-semibold">Top 50 suppliers</h2>
        <p className="mt-0.5 text-[11px] text-muted-foreground">
          {companyLabel} · {dateFrom} to {dateTo} · name, contact &amp; email from ledger master
        </p>
      </header>

      {error ? (
        <p className="px-4 py-6 text-sm text-destructive" role="alert">
          {error}
        </p>
      ) : null}

      <div className="space-y-2 p-3 sm:hidden">
        {loading && items.length === 0 ? (
          <p className="py-6 text-center text-sm text-muted-foreground">Loading…</p>
        ) : items.length === 0 ? (
          <p className="py-6 text-center text-sm text-muted-foreground">No suppliers for this filter</p>
        ) : (
          items.map((item) => (
            <article
              key={`${item.rank}-${item.name}`}
              className="rounded-xl border border-border/70 bg-background px-3 py-2.5"
            >
              <div className="flex items-start justify-between gap-3">
                <div className="min-w-0">
                  <p className="text-[11px] tabular-nums text-muted-foreground">#{item.rank}</p>
                  <h3 className="break-words text-sm font-medium leading-snug">{item.name}</h3>
                </div>
                <p className="shrink-0 text-right text-xs font-medium tabular-nums">
                  {formatSalesCurrency(item.amount)}
                </p>
              </div>
              <dl className="mt-2 grid grid-cols-1 gap-1 text-[11px]">
                <div>
                  <dt className="text-muted-foreground">Contact</dt>
                  <dd className="break-words font-medium">{dash(item.contact)}</dd>
                </div>
                <div>
                  <dt className="text-muted-foreground">Email</dt>
                  <dd className="break-all font-medium">{dash(item.email)}</dd>
                </div>
              </dl>
            </article>
          ))
        )}
      </div>

      <div className="hidden overflow-x-auto overscroll-x-contain sm:block">
        <Table>
          <TableHeader>
            <TableRow>
              <TableHead className="w-10">#</TableHead>
              <TableHead>Supplier</TableHead>
              <TableHead>Contact</TableHead>
              <TableHead>Email</TableHead>
              <TableHead className="text-right">Amount (₹)</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {loading && items.length === 0 ? (
              <TableRow>
                <TableCell colSpan={5} className="py-8 text-center text-muted-foreground">
                  Loading…
                </TableCell>
              </TableRow>
            ) : items.length === 0 ? (
              <TableRow>
                <TableCell colSpan={5} className="py-8 text-center text-muted-foreground">
                  No suppliers for this filter
                </TableCell>
              </TableRow>
            ) : (
              items.map((item) => (
                <TableRow key={`${item.rank}-${item.name}`}>
                  <TableCell className="tabular-nums text-muted-foreground">{item.rank}</TableCell>
                  <TableCell className="min-w-[12rem] font-medium">{item.name}</TableCell>
                  <TableCell className="min-w-[9rem] text-sm">{dash(item.contact)}</TableCell>
                  <TableCell className="min-w-[12rem] break-all text-sm">{dash(item.email)}</TableCell>
                  <TableCell className="text-right text-xs tabular-nums whitespace-nowrap sm:text-sm">
                    {formatSalesCurrency(item.amount)}
                  </TableCell>
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </div>
    </section>
  );
}
