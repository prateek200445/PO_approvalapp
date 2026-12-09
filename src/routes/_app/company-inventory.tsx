import { useEffect, useRef, useState } from "react";
import { createFileRoute } from "@tanstack/react-router";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import { Loader2 } from "lucide-react";
import { SalesFilters } from "@/components/sales/SalesFilters";
import { SalesInventory } from "@/components/sales/SalesInventory";
import {
  DEFAULT_SALES_FILTERS,
  getSalesCompanies,
  getSalesInventory,
} from "@/lib/sales-dashboard-api";
import type { SalesDashboardFilters } from "@/lib/sales-dashboard-types";

export const Route = createFileRoute("/_app/company-inventory")({
  head: () => ({ meta: [{ title: "Company Inventory — PO Portal" }] }),
  component: CompanyInventoryPage,
});

const queryOptions = {
  staleTime: 60 * 60_000,
  gcTime: 4 * 60 * 60_000,
  placeholderData: keepPreviousData,
  retry: 1 as const,
  refetchOnWindowFocus: false,
};

function CompanyInventoryPage() {
  const [filters, setFilters] = useState<SalesDashboardFilters>(DEFAULT_SALES_FILTERS);
  const [refreshToken, setRefreshToken] = useState(0);
  const bypassCacheRef = useRef(false);
  const companyFilter = filters.company?.trim() || "All Companies";

  const { data: companyList, isLoading: companiesLoading } = useQuery({
    queryKey: ["sales-dashboard-companies"],
    queryFn: getSalesCompanies,
    staleTime: 60 * 60_000,
  });

  const inventoryQuery = useQuery({
    queryKey: ["company-inventory", companyFilter, filters.dateTo, refreshToken],
    queryFn: () =>
      getSalesInventory({
        company: companyFilter,
        dateTo: filters.dateTo,
        refresh: bypassCacheRef.current,
      }),
    ...queryOptions,
  });

  useEffect(() => {
    if (inventoryQuery.isFetching) return;
    bypassCacheRef.current = false;
  }, [inventoryQuery.isFetching]);

  function patchFilters(next: Partial<SalesDashboardFilters>) {
    setFilters((prev) => ({ ...prev, ...next }));
  }

  const companyOptions = companyList?.options ?? [];
  const isRefreshing = inventoryQuery.isFetching;

  return (
    <div className="mx-auto w-full max-w-6xl space-y-4 pb-6 sm:space-y-6 md:space-y-7">
      <div className="card-3d rounded-2xl p-3.5 sm:p-5">
        <h1 className="text-lg font-semibold tracking-tight sm:text-2xl md:text-3xl">
          Company Inventory
        </h1>
        <p className="mt-1 text-xs leading-relaxed text-muted-foreground sm:text-sm">
          Live warehouse stock (RM / SF / FG). Pick companies below — Excel download on the report.
        </p>
      </div>

      <SalesFilters
        companyOptions={companyOptions}
        companiesLoading={companiesLoading}
        filters={filters}
        isRefreshing={isRefreshing}
        inventoryMode
        onChange={patchFilters}
        onRefresh={() => {
          bypassCacheRef.current = true;
          setRefreshToken((n) => n + 1);
        }}
      />

      {inventoryQuery.isFetching && !inventoryQuery.data && (
        <div
          className="flex items-center gap-2 text-xs text-muted-foreground"
          aria-live="polite"
        >
          <Loader2 className="h-3.5 w-3.5 animate-spin" aria-hidden />
          Loading inventory…
        </div>
      )}
      {isRefreshing && inventoryQuery.data && (
        <div
          className="flex items-center gap-2 text-xs text-muted-foreground"
          aria-live="polite"
        >
          <Loader2 className="h-3.5 w-3.5 animate-spin" aria-hidden />
          Updating inventory…
        </div>
      )}

      <SalesInventory
        companies={inventoryQuery.data?.companies ?? []}
        items={inventoryQuery.data?.items ?? []}
        companyCount={inventoryQuery.data?.companyCount ?? 0}
        itemCount={inventoryQuery.data?.itemCount ?? 0}
        totalQuantity={inventoryQuery.data?.totalQuantity ?? 0}
        totalValueAmount={inventoryQuery.data?.totalValueAmount ?? 0}
        totalValueLacs={inventoryQuery.data?.totalValueLacs ?? 0}
        company={companyFilter}
        asOfDate={inventoryQuery.data?.asOfDate ?? filters.dateTo}
        stockMonth={inventoryQuery.data?.stockMonth ?? ""}
        loading={inventoryQuery.isFetching && !inventoryQuery.data}
        error={
          inventoryQuery.isError
            ? inventoryQuery.error instanceof Error
              ? inventoryQuery.error.message
              : "Failed to load inventory"
            : null
        }
      />
    </div>
  );
}
