import { apiClient, unwrapApiResponse } from "@/lib/api-client"

export type ReportTargetType = "Listing" | "SellerProfile" | "PartRequest"
export type ReportReasonType =
  | "Spam"
  | "Fraud"
  | "WrongInformation"
  | "ProhibitedItem"
  | "Duplicate"
  | "SellerBehavior"
  | "Other"

export type CreateReportPayload = {
  targetType: ReportTargetType
  targetId: number
  reasonType: ReportReasonType
  description?: string
}

export async function createReport(payload: CreateReportPayload) {
  const response = await apiClient.post<{ id: number; status: string } | { data: { id: number; status: string } }>(
    "/api/reports",
    payload
  )
  return unwrapApiResponse<{ id: number; status: string }>(response.data)
}
