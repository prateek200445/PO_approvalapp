import { getApiBaseUrl, getApiUrl } from "@/lib/api-config";

export interface BobLodgementCompany {
  id: string;
  title: string;
  shortLabel: string;
}

export interface BobLodgementField {
  key: string;
  label: string;
  value: string;
  multiline: boolean;
  sort: number;
}

export interface BobLodgementDraft {
  companyId: string;
  companyTitle: string;
  invoiceNo: string;
  shippingBillNo: string;
  sourceSummary: string;
  fields: BobLodgementField[];
}

export interface BobLodgementExcelRow {
  rowNumber: number;
  companyName: string;
  invoiceNo: string;
  invoiceDate: string;
  buyerName: string;
  buyerAddress: string;
  buyerCountry: string;
  currency: string;
  amount: number;
  amountWords: string;
  shippingBillNo: string;
  shippingBillDate: string;
  blNo: string;
  blDate: string;
  portOfLoading: string;
  portOfDestination: string;
  portCode: string;
  hsCode: string;
  goods: string;
  termsOfPayment: string;
  usanceDays: string;
}

export interface BobLodgementExcelParseResult {
  fileName: string;
  sheetName: string;
  headerRow: number;
  mappedColumns: Record<string, string>;
  rows: BobLodgementExcelRow[];
}

/** Prefer local API when developing on localhost (same pattern as bill overdue). */
function getBobApiUrl(path: string): string {
  const configured = getApiBaseUrl();
  if (configured) {
    const cleanPath = path.startsWith("/") ? path : `/${path}`;
    return `${configured}${cleanPath}`;
  }

  if (typeof window !== "undefined") {
    const host = window.location.hostname;
    if (host === "localhost" || host === "127.0.0.1") {
      const cleanPath = path.startsWith("/") ? path : `/${path}`;
      return `http://localhost:5115${cleanPath}`;
    }
  }

  return getApiUrl(path);
}

function str(v: unknown): string {
  return v == null ? "" : String(v);
}

function num(v: unknown): number {
  const n = Number(v);
  return Number.isFinite(n) ? n : 0;
}

async function readError(response: Response, fallback: string) {
  try {
    const payload = (await response.json()) as { message?: string; Message?: string };
    const msg = payload.message || payload.Message;
    if (msg) return msg;
  } catch {
    // keep fallback
  }
  if (response.status === 502 || response.status === 503 || response.status === 504) {
    return "API is waking up or busy — wait a few seconds and upload again.";
  }
  if (response.status === 413) {
    return "Excel file is too large. Split the sheet or save as .xlsx and retry.";
  }
  return `${fallback} (HTTP ${response.status})`;
}

function networkErrorMessage(err: unknown, fallback: string): string {
  const msg = err instanceof Error ? err.message : String(err ?? "");
  if (/failed to fetch|networkerror|load failed|network request failed/i.test(msg)) {
    return "Cannot reach the API. Start the local API on port 5115, or check your connection.";
  }
  return msg || fallback;
}

export async function listBobLodgementCompanies(): Promise<BobLodgementCompany[]> {
  try {
    const response = await fetch(getBobApiUrl("/api/BobLodgement/companies"));
    if (!response.ok) throw new Error(await readError(response, "Failed to load companies"));
    const raw = (await response.json()) as Array<Record<string, unknown>>;
    return (Array.isArray(raw) ? raw : []).map((c) => ({
      id: str(c.id ?? c.Id),
      title: str(c.title ?? c.Title),
      shortLabel: str(c.shortLabel ?? c.ShortLabel),
    }));
  } catch (err) {
    throw new Error(networkErrorMessage(err, "Failed to load companies"));
  }
}

export async function parseBobLodgementExcel(file: File): Promise<BobLodgementExcelParseResult> {
  const name = file.name || "";
  if (!/\.xlsx$/i.test(name) && !/\.xlsm$/i.test(name)) {
    throw new Error("Unable to read this Excel — upload .xlsx or .xlsm (not .xls or CSV).");
  }

  const body = new FormData();
  body.append("file", file, name || "lodgement.xlsx");

  try {
    const response = await fetch(getBobApiUrl("/api/BobLodgement/parse-excel"), {
      method: "POST",
      body,
    });
    if (!response.ok) throw new Error(await readError(response, "Unable to read this Excel"));

    const payload = (await response.json()) as Record<string, unknown>;
    const rowsRaw = (payload.rows ?? payload.Rows ?? []) as Array<Record<string, unknown>>;
    const mappedRaw = (payload.mappedColumns ?? payload.MappedColumns ?? {}) as Record<string, unknown>;

    const rows: BobLodgementExcelRow[] = rowsRaw.map((r) => ({
      rowNumber: num(r.rowNumber ?? r.RowNumber),
      companyName: str(r.companyName ?? r.CompanyName),
      invoiceNo: str(r.invoiceNo ?? r.InvoiceNo),
      invoiceDate: str(r.invoiceDate ?? r.InvoiceDate),
      buyerName: str(r.buyerName ?? r.BuyerName),
      buyerAddress: str(r.buyerAddress ?? r.BuyerAddress),
      buyerCountry: str(r.buyerCountry ?? r.BuyerCountry),
      currency: str(r.currency ?? r.Currency),
      amount: num(r.amount ?? r.Amount),
      amountWords: str(r.amountWords ?? r.AmountWords),
      shippingBillNo: str(r.shippingBillNo ?? r.ShippingBillNo),
      shippingBillDate: str(r.shippingBillDate ?? r.ShippingBillDate),
      blNo: str(r.blNo ?? r.BlNo),
      blDate: str(r.blDate ?? r.BlDate),
      portOfLoading: str(r.portOfLoading ?? r.PortOfLoading),
      portOfDestination: str(r.portOfDestination ?? r.PortOfDestination),
      portCode: str(r.portCode ?? r.PortCode),
      hsCode: str(r.hsCode ?? r.HsCode),
      goods: str(r.goods ?? r.Goods),
      termsOfPayment: str(r.termsOfPayment ?? r.TermsOfPayment),
      usanceDays: str(r.usanceDays ?? r.UsanceDays),
    }));

    if (rows.length === 0) {
      throw new Error(
        "Excel headers were found but no data rows. Check the dispatch / finance sheet has invoice or shipping-bill lines.",
      );
    }

    const mappedColumns: Record<string, string> = {};
    for (const [k, v] of Object.entries(mappedRaw)) mappedColumns[k] = str(v);

    return {
      fileName: str(payload.fileName ?? payload.FileName) || name,
      sheetName: str(payload.sheetName ?? payload.SheetName) || "Sheet1",
      headerRow: num(payload.headerRow ?? payload.HeaderRow) || 1,
      mappedColumns,
      rows,
    };
  } catch (err) {
    if (err instanceof Error && !/failed to fetch|networkerror|load failed/i.test(err.message)) {
      throw err;
    }
    throw new Error(networkErrorMessage(err, "Unable to read this Excel"));
  }
}

export async function draftBobLodgementFromExcel(params: {
  companyId: string;
  row: BobLodgementExcelRow;
}): Promise<BobLodgementDraft> {
  try {
    const response = await fetch(getBobApiUrl("/api/BobLodgement/draft-from-excel"), {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(params),
    });
    if (!response.ok) throw new Error(await readError(response, "Failed to build draft"));
    const payload = (await response.json()) as Record<string, unknown>;
    const fieldsRaw = (payload.fields ?? payload.Fields ?? []) as Array<Record<string, unknown>>;
    return {
      companyId: str(payload.companyId ?? payload.CompanyId) || params.companyId,
      companyTitle: str(payload.companyTitle ?? payload.CompanyTitle),
      invoiceNo: str(payload.invoiceNo ?? payload.InvoiceNo),
      shippingBillNo: str(payload.shippingBillNo ?? payload.ShippingBillNo),
      sourceSummary: str(payload.sourceSummary ?? payload.SourceSummary),
      fields: fieldsRaw.map((f) => ({
        key: str(f.key ?? f.Key),
        label: str(f.label ?? f.Label),
        value: str(f.value ?? f.Value),
        multiline: Boolean(f.multiline ?? f.Multiline),
        sort: num(f.sort ?? f.Sort),
      })),
    };
  } catch (err) {
    throw new Error(networkErrorMessage(err, "Failed to build draft"));
  }
}

export async function downloadBobLodgementPdf(request: {
  companyId: string;
  fields: BobLodgementField[];
}): Promise<string> {
  try {
    const response = await fetch(getBobApiUrl("/api/BobLodgement/pdf"), {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(request),
    });
    if (!response.ok) throw new Error(await readError(response, "Failed to download PDF"));
    const blob = await response.blob();
    const fileName =
      response.headers.get("content-disposition")?.match(/filename="?([^";]+)"?/i)?.[1] ||
      `BOB_Lodgement_${request.companyId}_${new Date().toISOString().slice(0, 10)}.pdf`;
    const url = URL.createObjectURL(blob);
    const a = document.createElement("a");
    a.href = url;
    a.download = fileName;
    a.click();
    URL.revokeObjectURL(url);
    return fileName;
  } catch (err) {
    throw new Error(networkErrorMessage(err, "Failed to download PDF"));
  }
}
