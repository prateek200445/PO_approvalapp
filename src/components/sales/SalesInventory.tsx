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

function formatQty(n: number): string {
  return n.toLocaleString("en-IN", { maximumFractionDigits: 4 });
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

  function ExcelDownloadButton() {
    return (
      <Button
        type="button"
        variant="outline"
        size="sm"
        className="h-9 shrink-0 touch-manipulation gap-1.5"
        disabled={!canDownload}
        onClick={() => void handleDownloadExcel()}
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

  return (
    <section className="space-y-4" aria-label="Company inventory">
      <div className="rounded-2xl border border-border bg-card shadow-soft">
        <header className="flex flex-col gap-2 border-b border-border px-3 py-2.5 sm:flex-row sm:items-center sm:justify-between sm:px-4 sm:py-3">
          <div className="min-w-0">
            <h2 className="text-sm font-semibold">Company inventory</h2>
            <p className="mt-0.5 text-[11px] text-muted-foreground">
              Live WareHouse ∪ Item (Store) · Deptt RM/SF/FG · as of {asOfDate || "—"}
            </p>
          </div>
          <ExcelDownloadButton />
        </header>

        <div className="grid grid-cols-2 gap-2 border-b border-border p-3 sm:grid-cols-3 sm:gap-3 sm:p-4">
          <div className="rounded-xl border border-border/70 bg-background px-3 py-2.5">
            <div className="text-[11px] text-muted-foreground">Companies</div>
            <div className="mt-0.5 text-base font-semibold tabular-nums">{companyCount}</div>
          </div>
          <div className="rounded-xl border border-border/70 bg-background px-3 py-2.5">
            <div className="text-[11px] text-muted-foreground">Item / WH rows</div>
            <div className="mt-0.5 text-base font-semibold tabular-nums">{itemCount}</div>
          </div>
          <div className="rounded-xl border border-border/70 bg-background px-3 py-2.5 col-span-2 sm:col-span-1">
            <div className="text-[11px] text-muted-foreground">Total qty</div>
            <div className="mt-0.5 text-base font-semibold tabular-nums">
              {formatQty(totalQuantity)}
            </div>
          </div>
        </div>

        <div className="p-2 sm:p-3">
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
                      <TableCell className="text-right tabular-nums font-medium">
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

      <div className="rounded-2xl border border-border bg-card shadow-soft">
        <header className="flex flex-col gap-2 border-b border-border px-3 py-2.5 sm:flex-row sm:items-center sm:justify-between sm:px-4 sm:py-3">
          <div className="min-w-0">
            <h3 className="text-sm font-semibold">By item / warehouse</h3>
            <p className="mt-0.5 text-[11px] text-muted-foreground">
              {filteredItems.length === items.length
                ? `${itemCount} rows`
                : `${filteredItems.length} of ${itemCount} rows`}
            </p>
          </div>
          <div className="flex flex-wrap items-center gap-2">
            <Input
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Search company / item / warehouse…"
              className="h-9 max-w-xs"
              aria-label="Search inventory items"
            />
            <ExcelDownloadButton />
          </div>
        </header>
        <div className="p-2 sm:p-3">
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
                      <TableCell className="text-right tabular-nums font-medium">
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
