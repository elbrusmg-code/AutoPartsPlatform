import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  AdminPaymentProvider,
  AdminPaymentTransaction,
  ChangePaymentStatusRequest,
  GetAdminPaymentTransactionsParams,
} from "./types"

export async function getAdminPaymentProviders() {
  const response = await apiClient.get<
    AdminPaymentProvider[] | { data: AdminPaymentProvider[] }
  >("/api/admin/payments/providers")

  return unwrapApiResponse<AdminPaymentProvider[]>(response.data) ?? []
}

export async function getAdminPaymentTransactions(
  params?: GetAdminPaymentTransactionsParams
) {
  const response = await apiClient.get<
    AdminPaymentTransaction[] | { data: AdminPaymentTransaction[] }
  >("/api/admin/payments/transactions", {
    params: {
      take: params?.take,
    },
  })

  const transactions = unwrapApiResponse<AdminPaymentTransaction[]>(
    response.data
  ) ?? []

  if (!params?.status || params.status === "all") {
    return transactions
  }

  const wantedStatus = normalizeStatus(params.status)

  return transactions.filter((transaction) => {
    const transactionStatus = normalizeStatus(
      transaction.statusCode ?? transaction.status
    )

    return transactionStatus === wantedStatus
  })
}

export async function getAdminPaymentTransactionDetail(
  transactionNumber: string
) {
  const response = await apiClient.get<
    AdminPaymentTransaction | { data: AdminPaymentTransaction }
  >(
    `/api/admin/payments/transactions/${encodeURIComponent(transactionNumber)}`
  )

  return unwrapApiResponse<AdminPaymentTransaction>(response.data)
}

export async function changeAdminPaymentTransactionStatus(
  transactionNumber: string,
  payload: ChangePaymentStatusRequest
) {
  const response = await apiClient.patch<
    AdminPaymentTransaction | { data: AdminPaymentTransaction }
  >(
    `/api/admin/payments/transactions/${encodeURIComponent(transactionNumber)}/status`,
    {
      newStatusCode: payload.status,
      note: payload.reason,
      providerReference: payload.providerReference,
    }
  )

  return unwrapApiResponse<AdminPaymentTransaction>(response.data)
}

function normalizeStatus(value?: string | null) {
  return (value ?? "").trim().replace(/[\s_-]/g, "").toLowerCase()
}
