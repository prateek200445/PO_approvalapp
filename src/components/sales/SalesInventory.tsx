import { useMemo, useState } from "react";
import { FileDown, Loader2 } from "lucide-react";
import { toast } from "sonner";
import type {
  SalesInventoryCompanyItem,
  SalesInventoryItemRow,
} from "@/lib/sales-dashboard-types";
import { downloadSalesInventoryExcel } from "@/lib/sales-dashboard-api";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { cn } from "@/lib/utils";

interface SalesInventoryProps {
  companies: SalesInventoryCompanyItem[];
  items: SalesInventoryItemRow[];
  companyCount: number;
  itemCount: number;
  totalQuantity: number;
  totalValueAmount: number;
  totalValueLacs: number;
  company: string;
  asOfDate: string;
  stockMonth: string;
  loading?: boolean;
  error?: string | null;
}

type MobilePane = "companies" | "items";

function formatQty(n: number): string {
  return n.toLocaleString("en-IN", { maximumFractionDigits: 4 });
}

function ExcelDownloadButton({
  canDownload,
  downloading,
  onClick,
  className,
}: {
  canDownload: boolean;
  downloading: boolean;
  onClick: () => void;
  className?: string;
}) {
  return (
    <Button
      type="button"
      variant="outline"
      size="sm"
      className={cn("h-11 shrink-0 touch-manipulation gap-1.5 sm:h-9", className)}
      disabled={!canDownload}
      onClick={onClick}
      title="Download Excel with By Company and By Item sheets"
    >
      {downloading ? (
        <Loader2 className="h-3.5 w-3.5 animate-spin" aria-hidden />
      ) : (
        <FileDown className="h-3.5 w-3.5" aria-hidden />
      )}
      Excel
    </Button>
  );
}

function CompanyCard({ row }: { row: SalesInventoryCompanyItem }) {
  return (
    <article className="rounded-xl border border-border/70 bg-background px-3 py-3">
      <div className="flex items-start justify-between gap-3">
        <h3 className="min-w-0 break-words text-sm font-semibold leading-snug">
          {row.companyName}
        </h3>
        <p className="shrink-0 text-right text-sm font-semibold tabular-nums">
          {formatQty(row.quantity)}
        </p>
      </div>
      <p className="mt-1 text-[11px] text-muted-foreground">
        {row.itemCount.toLocaleString("en-IN")} item / WH rows · total qty
      </p>
      <dl className="mt-2.5 grid grid-cols-3 gap-2 text-center">
        <div className="rounded-lg bg-muted/50 px-1.5 py-1.5">
          <dt className="text-[10px] uppercase tracking-wide text-muted-foreground">RM</dt>
          <dd className="mt-0.5 text-xs font-medium tabular-nums">{formatQty(row.rawMaterialAmount)}</dd>
        </div>
        <div className="rounded-lg bg-muted/50 px-1.5 py-1.5">
          <dt className="text-[10px] uppercase tracking-wide text-muted-foreground">SF</dt>
          <dd className="mt-0.5 text-xs font-medium tabular-nums">{formatQty(row.wipAmount)}</dd>
        </div>
        <div className="rounded-lg bg-muted/50 px-1.5 py-1.5">
          <dt className="text-[10px] uppercase tracking-wide text-muted-foreground">FG</dt>
          <dd className="mt-0.5 text-xs font-medium tabular-nums">{formatQty(row.finishedGoodsAmount)}</dd>
        </div>
      </dl>
    </article>
  );
}

function ItemCard({ row }: { row: SalesInventoryItemRow }) {
  return (
    <article className="rounded-xl border border-border/70 bg-background px-3 py-3">
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0">
          <h3 className="break-words text-sm font-semibold leading-snug">{row.itemCode}</h3>
          {row.itemName ? (
            <p className="mt-0.5 break-words text-[11px] text-muted-foreground">{row.itemName}</p>
          ) : null}
        </div>
        <p className="shrink-0 text-right text-sm font-semibold tabular-nums">
          {formatQty(row.quantity)}
          {row.unit ? (
            <span className="mt-0.5 block text-[10px] font-normal text-muted-foreground">
              {row.unit}
            </span>
          ) : null}
        </p>
      </div>
      <dl className="mt-2.5 grid grid-cols-1 gap-1 text-[11px]">
        <div className="flex justify-between gap-2">
          <dt className="text-muted-foreground">Company</dt>
          <dd className="max-w-[65%] break-words text-right font-medium">{row.companyName || "—"}</dd>
        </div>
        <div className="flex justify-between gap-2">
          <dt className="text-muted-foreground">Warehouse</dt>
          <dd className="max-w-[65%] break-words text-right font-medium">
            {row.wareHouseName || "—"}
          </dd>
        </div>
        <div className="flex justify-between gap-2">
          <dt className="text-muted-foreground">Deptt</dt>
          <dd className="font-medium">{row.deptt || "—"}</dd>
        </div>
      </dl>
    </article>
  );
}

export function SalesInventory({
  companies,
  items,
  companyCount,
  itemCount,
  totalQuantity,
  company,
  asOfDate,
  loading,
  error,
}: SalesInventoryProps) {
  const [downloading, setDownloading] = useState(false);
  const [search, setSearch] = useState("");
  const [mobilePane, setMobilePane] = useState<MobilePane>("companies");

  const filteredItems = useMemo(() => {
    const q = search.trim().toLowerCase();
    if (!q) return items;
    return items.filter((row) => {
      const hay =
        `${row.companyName} ${row.itemCode} ${row.itemName} ${row.unit} ${row.wareHouseName} ${row.deptt}`.toLowerCase();
      return hay.includes(q);
    });
  }, [items, search]);

  const canDownload = !downloading && !loading && (companies.length > 0 || items.length > 0);

  async function handleDownloadExcel() {
    setDownloading(true);
    try {
      await downloadSalesInventoryExcel({ company, dateTo: asOfDate });
      toast.success("Excel downloaded (By Company + By Item)");
    } catch (e) {
      toast.error(e instanceof Error ? e.message : "Could not create the Excel file");
    } finally {
      setDownloading(false);
    }
  }

  const excelProps = {
    canDownload,
    downloading,
    onClick: () => void handleDownloadExcel(),
  };

  return (
    <section className="space-y-3 sm:space-y-4" aria-label="Company inventory">
      <div className="overflow-hidden rounded-2xl border border-border bg-card shadow-soft">
        <header className="flex flex-col gap-2.5 border-b border-border px-3 py-3 sm:flex-row sm:items-center sm:justify-between sm:px-4 sm:py-3">
          <div className="min-w-0">
            <h2 className="text-sm font-semibold">Company inventory</h2>
            <p className="mt-0.5 text-[11px] leading-relaxed text-muted-foreground">
              Live stock · RM / SF / FG · as of {asOfDate || "—"}
            </p>
          </div>
          <ExcelDownloadButton {...excelProps} className="w-full sm:w-auto" />
        </header>

        <div className="grid grid-cols-2 gap-2 border-b border-border p-3 sm:grid-cols-3 sm:gap-3 sm:p-4">
          <div className="rounded-xl border border-border/70 bg-background px-3 py-2.5">
            <div className="text-[11px] text-muted-foreground">Companies</div>
            <div className="mt-0.5 text-base font-semibold tabular-nums">{companyCount}</div>
          </div>
          <div className="rounded-xl border border-border/70 bg-background px-3 py-2.5">
            <div className="text-[11px] text-muted-foreground">Item rows</div>
            <div className="mt-0.5 text-base font-semibold tabular-nums">{itemCount}</div>
          </div>
          <div className="col-span-2 rounded-xl border border-border/70 bg-background px-3 py-2.5 sm:col-span-1">
            <div className="text-[11px] text-muted-foreground">Total qty</div>
            <div className="mt-0.5 break-all text-base font-semibold tabular-nums">
              {formatQty(totalQuantity)}
            </div>
          </div>
        </div>

        {/* Mobile: Companies | Items toggle */}
        <div className="border-b border-border p-3 sm:hidden">
          <div
            className="flex rounded-md border border-border bg-muted/40 p-0.5"
            role="tablist"
            aria-label="Inventory view"
          >
            {(
              [
                { id: "companies" as const, label: `Companies (${companies.length})` },
                { id: "items" as const, label: `Items (${filteredItems.length})` },
              ]
            ).map((opt) => (
              <button
                key={opt.id}
                type="button"
                role="tab"
                aria-selected={mobilePane === opt.id}
                onClick={() => setMobilePane(opt.id)}
                className={cn(
                  "min-h-11 flex-1 touch-manipulation rounded-sm px-2 text-xs font-medium transition-colors",
                  mobilePane === opt.id
                    ? "bg-primary text-primary-foreground shadow-sm"
                    : "text-muted-foreground",
                )}
              >
                {opt.label}
              </button>
            ))}
          </div>
        </div>

        {/* Mobile company cards */}
        <div className={cn("space-y-2 p-3 sm:hidden", mobilePane !== "companies" && "hidden")}>
          {loading && companies.length === 0 ? (
            <p className="py-8 text-center text-sm text-muted-foreground">Loading inventory…</p>
          ) : error ? (
            <p className="py-8 text-center text-sm text-destructive" role="alert">
              {error}
            </p>
          ) : companies.length === 0 ? (
            <p className="py-6 text-center text-sm text-muted-foreground">
              No positive stock for this selection.
            </p>
          ) : (
            companies.map((row) => <CompanyCard key={row.companyName} row={row} />)
          )}
        </div>

        {/* Desktop company table */}
        <div className="hidden p-2 sm:block sm:p-3">
          <p className="mb-2 px-1 text-[11px] font-medium uppercase tracking-wide text-muted-foreground">
            By company
          </p>
          {loading && companies.length === 0 ? (
            <div className="flex h-[120px] items-center justify-center text-sm text-muted-foreground">
              Loading inventory…
            </div>
          ) : error ? (
            <div className="flex h-[120px] items-center justify-center text-sm text-destructive" role="alert">
              {error}
            </div>
          ) : companies.length === 0 ? (
            <p className="px-1 text-sm text-muted-foreground">
              No positive stock for this company selection (Deptt RM/SF/FG).
            </p>
          ) : (
            <div className="max-h-[16rem] overflow-auto">
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Company</TableHead>
                    <TableHead className="text-right">Items</TableHead>
                    <TableHead className="text-right">Qty</TableHead>
                    <TableHead className="text-right">RM</TableHead>
                    <TableHead className="text-right">SF</TableHead>
                    <TableHead className="text-right">FG</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {companies.map((row) => (
                    <TableRow key={row.companyName}>
                      <TableCell className="max-w-[14rem] font-medium">{row.companyName}</TableCell>
                      <TableCell className="text-right tabular-nums text-muted-foreground">
                        {row.itemCount.toLocaleString("en-IN")}
                      </TableCell>
                      <TableCell className="text-right font-medium tabular-nums">
                        {formatQty(row.quantity)}
                      </TableCell>
                      <TableCell className="text-right tabular-nums text-muted-foreground">
                        {formatQty(row.rawMaterialAmount)}
                      </TableCell>
                      <TableCell className="text-right tabular-nums text-muted-foreground">
                        {formatQty(row.wipAmount)}
                      </TableCell>
                      <TableCell className="text-right tabular-nums text-muted-foreground">
                        {formatQty(row.finishedGoodsAmount)}
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </div>
          )}
        </div>
      </div>

      {/* Items — mobile cards / desktop table */}
      <div
        className={cn(
          "overflow-hidden rounded-2xl border border-border bg-card shadow-soft",
          "sm:block",
          mobilePane !== "items" && "hidden sm:block",
        )}
      >
        <header className="flex flex-col gap-2.5 border-b border-border px-3 py-3 sm:flex-row sm:items-center sm:justify-between sm:px-4">
          <div className="min-w-0">
            <h3 className="text-sm font-semibold">By item / warehouse</h3>
            <p className="mt-0.5 text-[11px] text-muted-foreground">
              {filteredItems.length === items.length
                ? `${itemCount} rows`
                : `${filteredItems.length} of ${itemCount} rows`}
            </p>
          </div>
          <div className="flex w-full flex-col gap-2 sm:w-auto sm:flex-row sm:items-center">
            <Input
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Search company, item, warehouse…"
              className="h-11 w-full bg-background sm:h-9 sm:max-w-xs"
              aria-label="Search inventory items"
            />
            <ExcelDownloadButton {...excelProps} className="hidden w-full sm:flex sm:w-auto" />
          </div>
        </header>

        {/* Mobile item cards */}
        <div className="space-y-2 p-3 sm:hidden">
          {loading && items.length === 0 ? (
            <p className="py-8 text-center text-sm text-muted-foreground">Loading items…</p>
          ) : filteredItems.length === 0 ? (
            <p className="py-6 text-center text-sm text-muted-foreground">No matching rows</p>
          ) : (
            filteredItems.map((row) => (
              <ItemCard
                key={`${row.companyName}|${row.itemCode}|${row.wareHouseName}|${row.unit}`}
                row={row}
              />
            ))
          )}
        </div>

        {/* Desktop item table */}
        <div className="hidden p-2 sm:block sm:p-3">
          {loading && items.length === 0 ? (
            <div className="flex h-[160px] items-center justify-center text-sm text-muted-foreground">
              Loading items…
            </div>
          ) : filteredItems.length === 0 ? (
            <p className="px-1 text-sm text-muted-foreground">No matching rows</p>
          ) : (
            <div className="max-h-[28rem] overflow-auto">
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Company</TableHead>
                    <TableHead>Item</TableHead>
                    <TableHead>Unit</TableHead>
                    <TableHead>Warehouse</TableHead>
                    <TableHead>Deptt</TableHead>
                    <TableHead className="text-right">Qty</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {filteredItems.map((row) => (
                    <TableRow
                      key={`${row.companyName}|${row.itemCode}|${row.wareHouseName}|${row.unit}`}
                    >
                      <TableCell className="max-w-[10rem] text-muted-foreground">
                        {row.companyName}
                      </TableCell>
                      <TableCell className="max-w-[16rem]">
                        <div className="font-medium">{row.itemCode}</div>
                        <div className="truncate text-[11px] text-muted-foreground">
                          {row.itemName}
                        </div>
                      </TableCell>
                      <TableCell className="text-muted-foreground">{row.unit || "—"}</TableCell>
                      <TableCell>{row.wareHouseName || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{row.deptt || "—"}</TableCell>
                      <TableCell className="text-right font-medium tabular-nums">
                        {formatQty(row.quantity)}
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </div>
          )}
        </div>
      </div>
    </section>
  );
}
