import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import {
  changeAdminPaymentTransactionStatus,
  getAdminPaymentProviders,
  getAdminPaymentTransactionDetail,
  getAdminPaymentTransactions,
} from "./api"
import type {
  ChangePaymentStatusRequest,
  GetAdminPaymentTransactionsParams,
} from "./types"

export const adminPaymentsQueryKeys = {
  all: ["admin-payments"] as const,
  providers: () => [...adminPaymentsQueryKeys.all, "providers"] as const,
  transactions: (params?: GetAdminPaymentTransactionsParams) =>
    [
      ...adminPaymentsQueryKeys.all,
      "transactions",
      params?.status ?? "all",
      params?.take ?? 50,
    ] as const,
  detail: (transactionNumber?: string | null) =>
    [...adminPaymentsQueryKeys.all, "detail", transactionNumber] as const,
}

export function useAdminPaymentProviders() {
  return useQuery({
    queryKey: adminPaymentsQueryKeys.providers(),
    queryFn: getAdminPaymentProviders,
  })
}

export function useAdminPaymentTransactions(
  params?: GetAdminPaymentTransactionsParams
) {
  return useQuery({
    queryKey: adminPaymentsQueryKeys.transactions(params),
    queryFn: () => getAdminPaymentTransactions(params),
  })
}

export function useAdminPaymentTransactionDetail(
  transactionNumber?: string | null
) {
  return useQuery({
    queryKey: adminPaymentsQueryKeys.detail(transactionNumber),
    queryFn: () =>
      getAdminPaymentTransactionDetail(transactionNumber as string),
    enabled: Boolean(transactionNumber),
  })
}

export function useChangeAdminPaymentTransactionStatus() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({
      transactionNumber,
      payload,
    }: {
      transactionNumber: string
      payload: ChangePaymentStatusRequest
    }) => changeAdminPaymentTransactionStatus(transactionNumber, payload),
    onSuccess: async (_, variables) => {
      await Promise.all([
        queryClient.invalidateQueries({
          queryKey: adminPaymentsQueryKeys.all,
        }),
        queryClient.invalidateQueries({
          queryKey: adminPaymentsQueryKeys.detail(variables.transactionNumber),
        }),
        queryClient.invalidateQueries({
          queryKey: ["admin", "dashboard", "summary"],
        }),
      ])
    },
  })
}
