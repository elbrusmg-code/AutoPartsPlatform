"use client"

import { useMemo, useState } from "react"
import { CreditCard, RefreshCcw, ReceiptText, WalletCards } from "lucide-react"

import { EmptyState } from "@/components/admin/empty-state"
import { LoadingCard } from "@/components/admin/loading-card"
import { PageHeader } from "@/components/admin/page-header"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { ChangePaymentStatusDialog } from "@/features/admin-payments/components/change-payment-status-dialog"
import { PaymentDetailSheet } from "@/features/admin-payments/components/payment-detail-sheet"
import { PaymentProviderCard } from "@/features/admin-payments/components/payment-provider-card"
import { PaymentTransactionsTable } from "@/features/admin-payments/components/payment-transactions-table"
import {
  useAdminPaymentProviders,
  useAdminPaymentTransactions,
} from "@/features/admin-payments/hooks"
import {
  paymentStatusOptions,
  type AdminPaymentTransaction,
} from "@/features/admin-payments/types"
import { useDashboardSummary } from "@/features/dashboard/hooks"
import { formatMoney } from "@/lib/format"

const takeOptions = [20, 50, 100]

export default function AdminPaymentsPage() {
  const [status, setStatus] = useState("all")
  const [take, setTake] = useState(50)
  const [detailTransaction, setDetailTransaction] =
    useState<AdminPaymentTransaction | null>(null)
  const [statusTransaction, setStatusTransaction] =
    useState<AdminPaymentTransaction | null>(null)
  const providersQuery = useAdminPaymentProviders()
  const transactionsQuery = useAdminPaymentTransactions({ status, take })
  const dashboardQuery = useDashboardSummary()
  const transactions = useMemo(
    () => transactionsQuery.data ?? [],
    [transactionsQuery.data]
  )
  const providers = providersQuery.data ?? []
  const paymentSummary = dashboardQuery.data?.payments

  function retry() {
    void providersQuery.refetch()
    void transactionsQuery.refetch()
    void dashboardQuery.refetch()
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Ödənişlər"
        description="Platformadakı ödənişləri və tranzaksiyaları izləyin."
      />

      <section className="grid gap-4 md:grid-cols-3">
        <MetricCard
          icon={ReceiptText}
          label="Göstərilən tranzaksiyalar"
          value={String(transactions.length)}
        />
        <MetricCard
          icon={WalletCards}
          label="Ümumi tranzaksiyalar"
          value={String(paymentSummary?.totalTransactions ?? transactions.length)}
        />
        <MetricCard
          icon={CreditCard}
          label="Ödənilmiş məbləğ"
          value={formatMoney(
            paymentSummary?.totalPaidAmount,
            paymentSummary?.currencyCode
          )}
        />
      </section>

      {providersQuery.isLoading ? (
        <LoadingCard rows={2} />
      ) : providersQuery.isError ? (
        <Alert variant="destructive">
          <AlertTitle>Providerlər yüklənmədi</AlertTitle>
          <AlertDescription className="mt-2">
            Ödəniş providerlərini almaq mümkün olmadı. Admin icazəsini və API
            bağlantısını yoxlayın.
          </AlertDescription>
        </Alert>
      ) : providers.length ? (
        <section className="grid gap-4 md:grid-cols-2 xl:grid-cols-3">
          {providers.map((provider) => (
            <PaymentProviderCard key={provider.id} provider={provider} />
          ))}
        </section>
      ) : null}

      <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm shadow-slate-200/60">
        <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
          <div className="grid gap-3 sm:grid-cols-2">
            <Select value={status} onValueChange={setStatus}>
              <SelectTrigger className="h-10 w-full min-w-44 sm:w-44">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {paymentStatusOptions.map((item) => (
                  <SelectItem key={item.value} value={item.value}>
                    {item.label}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>

            <Select
              value={String(take)}
              onValueChange={(value) => setTake(Number(value))}
            >
              <SelectTrigger className="h-10 w-full min-w-28 sm:w-28">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {takeOptions.map((item) => (
                  <SelectItem key={item} value={String(item)}>
                    {item}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

          <Button
            type="button"
            variant="outline"
            className="h-10 w-full sm:w-fit"
            onClick={retry}
            disabled={
              providersQuery.isFetching ||
              transactionsQuery.isFetching ||
              dashboardQuery.isFetching
            }
          >
            <RefreshCcw className="size-4" />
            Yenilə
          </Button>
        </div>
      </section>

      {transactionsQuery.isLoading ? (
        <LoadingCard rows={take > 20 ? 8 : 5} />
      ) : transactionsQuery.isError ? (
        <Alert variant="destructive">
          <AlertTitle>Tranzaksiyalar yüklənmədi</AlertTitle>
          <AlertDescription className="mt-2">
            Ödəniş siyahısını almaq mümkün olmadı. API bağlantısını və admin
            icazəsini yoxlayın.
          </AlertDescription>
          <Button
            type="button"
            variant="outline"
            className="mt-4 w-fit bg-white"
            onClick={retry}
          >
            Təkrar yoxla
          </Button>
        </Alert>
      ) : transactions.length ? (
        <PaymentTransactionsTable
          transactions={transactions}
          onViewDetail={setDetailTransaction}
          onChangeStatus={setStatusTransaction}
        />
      ) : (
        <EmptyState
          icon={ReceiptText}
          title="Tranzaksiya tapılmadı"
          description="Seçilmiş filtrə uyğun ödəniş tranzaksiyası yoxdur."
        />
      )}

      <PaymentDetailSheet
        transactionNumber={detailTransaction?.transactionNumber}
        fallbackTransaction={detailTransaction}
        open={Boolean(detailTransaction)}
        onOpenChange={(open) => {
          if (!open) {
            setDetailTransaction(null)
          }
        }}
      />

      <ChangePaymentStatusDialog
        key={`${statusTransaction?.transactionNumber ?? "payment-empty"}-${statusTransaction?.statusCode ?? statusTransaction?.status ?? "status-empty"}`}
        transaction={statusTransaction}
        open={Boolean(statusTransaction)}
        onOpenChange={(open) => {
          if (!open) {
            setStatusTransaction(null)
          }
        }}
      />
    </div>
  )
}

function MetricCard({
  icon: Icon,
  label,
  value,
}: {
  icon: typeof ReceiptText
  label: string
  value: string
}) {
  return (
    <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
      <CardHeader className="flex-row items-center justify-between space-y-0">
        <CardTitle className="text-sm font-medium text-slate-500">
          {label}
        </CardTitle>
        <Icon className="size-4 text-blue-600" />
      </CardHeader>
      <CardContent>
        <div className="text-2xl font-semibold text-slate-950">{value}</div>
      </CardContent>
    </Card>
  )
}
