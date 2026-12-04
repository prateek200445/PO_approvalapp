import { getApiUrl } from "@/lib/api-config";

export interface ApprovalBucket {
  period: string;
  poCount: number;
  poValue: number;
  woCount: number;
  woValue: number;
}

export interface ApprovalCurrencyLine {
  currency: string;
  count: number;
  originalValue: number;
  inrValue: number;
  unconverted: number;
}

export interface ApprovalOrder {
  kind: "PO" | "WO";
  poNo: string;
  date: string;
  orderDate: string;
  currency: string;
  amount: number;
  rate: number | null;
  createdBy: string | null;
  inrValue: number | null;
}

export interface ApprovalInsights {
  approver: string;
  from: string;
  to: string;
  totals: ApprovalBucket;
  monthly: ApprovalBucket[];
  daily: ApprovalBucket[];
  byCurrency: ApprovalCurrencyLine[];
  topOrders: ApprovalOrder[];
  flagged: ApprovalOrder[];
  suspectAboveInr: number;
}

export async function getApprovalInsights(
  username: string,
  from: string,
  to: string,
): Promise<ApprovalInsights> {
  const query = new URLSearchParams({ username, from, to });
  const response = await fetch(getApiUrl(`/api/approval-insights?${query}`));
  if (!response.ok) {
    const body = await response.json().catch(() => null);
    throw new Error(body?.message ?? `Request failed (${response.status})`);
  }
  return response.json();
}

export function average(value: number, count: number): number {
  return count > 0 ? value / count : 0;
}

export function formatInr(value: number): string {
  if (Math.abs(value) >= 1e12) return `₹${(value / 1e12).toFixed(1)} lakh Cr`;
  if (Math.abs(value) >= 1e7) return `₹${(value / 1e7).toFixed(2)} Cr`;
  if (Math.abs(value) >= 1e5) return `₹${(value / 1e5).toFixed(2)} L`;
  return `₹${Math.round(value).toLocaleString("en-IN")}`;
}
