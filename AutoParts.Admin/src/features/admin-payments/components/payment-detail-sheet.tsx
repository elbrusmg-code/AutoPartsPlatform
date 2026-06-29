"use client"

import {
  CalendarDays,
  CheckCircle2,
  CircleDollarSign,
  CreditCard,
  Hash,
  ReceiptText,
  UserRound,
  XCircle,
} from "lucide-react"
import type { LucideIcon } from "lucide-react"

import { EmptyState } from "@/components/admin/empty-state"
import { StatusBadge } from "@/components/admin/status-badge"
import { Separator } from "@/components/ui/separator"
import {
  Sheet,
  SheetContent,
  SheetDescription,
  SheetHeader,
  SheetTitle,
} from "@/components/ui/sheet"
import { Skeleton } from "@/components/ui/skeleton"
import { formatDate, formatMoney } from "@/lib/format"

import { useAdminPaymentTransactionDetail } from "../hooks"
import type { AdminPaymentTransaction } from "../types"

export function PaymentDetailSheet({
  transactionNumber,
  fallbackTransaction,
  open,
  onOpenChange,
}: {
  transactionNumber?: string | null
  fallbackTransaction?: AdminPaymentTransaction | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const detailQuery = useAdminPaymentTransactionDetail(
    open ? transactionNumber : null
  )
  const transaction = detailQuery.data ?? fallbackTransaction

  return (
    <Sheet open={open} onOpenChange={onOpenChange}>
      <SheetContent className="w-full overflow-y-auto sm:max-w-xl">
        <SheetHeader className="border-b border-slate-100 pr-12">
          <SheetTitle>Ödəniş detalları</SheetTitle>
          <SheetDescription>
            Tranzaksiya statusu, provider və təyinat məlumatları.
          </SheetDescription>
        </SheetHeader>

        {detailQuery.isLoading && !transaction ? (
          <div className="space-y-4 p-4">
            <Skeleton className="h-24 w-full" />
            <Skeleton className="h-40 w-full" />
            <Skeleton className="h-40 w-full" />
          </div>
        ) : transaction ? (
          <div className="space-y-6 p-4">
            <div className="flex items-start gap-3">
              <span className="flex size-12 shrink-0 items-center justify-center rounded-xl bg-blue-50 text-blue-700">
                <ReceiptText className="size-6" />
              </span>
              <div className="min-w-0 flex-1">
                <h3 className="truncate text-lg font-semibold text-slate-950">
                  {transaction.transactionNumber}
                </h3>
                <p className="mt-1 text-sm text-slate-500">
                  {formatMoney(transaction.amount, transaction.currencyCode)}
                </p>
                <div className="mt-3 flex flex-wrap gap-2">
                  <StatusBadge
                    value={transaction.statusCode ?? transaction.status}
                  />
                  {transaction.providerName ? (
                    <StatusBadge value={transaction.providerName} />
                  ) : null}
                </div>
              </div>
            </div>

            <Separator />

            <dl className="grid gap-3 text-sm">
              <DetailRow
                icon={Hash}
                label="Tranzaksiya nömrəsi"
                value={transaction.transactionNumber}
              />
              <DetailRow
                icon={CreditCard}
                label="Provider"
                value={
                  transaction.providerName ||
                  transaction.providerCode ||
                  (transaction.paymentProviderId
                    ? `#${transaction.paymentProviderId}`
                    : undefined)
                }
              />
              <DetailRow
                icon={UserRound}
                label="İstifadəçi"
                value={getUser(transaction)}
              />
              <DetailRow
                icon={CircleDollarSign}
                label="Məbləğ"
                value={formatMoney(transaction.amount, transaction.currencyCode)}
              />
              <DetailRow
                icon={ReceiptText}
                label="Təyinat"
                value={getPurpose(transaction)}
              />
              <DetailRow
                icon={CalendarDays}
                label="Yaradılma tarixi"
                value={formatDate(transaction.createdAt)}
              />
              <DetailRow
                icon={CheckCircle2}
                label="Ödəniş tarixi"
                value={formatDate(transaction.paidAt)}
              />
              <DetailRow
                icon={XCircle}
                label="Uğursuzluq tarixi"
                value={formatDate(transaction.failedAt)}
              />
              <DetailText
                label="Provider referansı"
                value={transaction.providerReference}
              />
              <DetailText
                label="Qeyd / səbəb"
                value={transaction.reason ?? transaction.note}
              />
            </dl>
          </div>
        ) : (
          <div className="p-4">
            <EmptyState
              icon={ReceiptText}
              title="Tranzaksiya seçilməyib"
              description="Detalları görmək üçün siyahıdan ödəniş seçin."
            />
          </div>
        )}
      </SheetContent>
    </Sheet>
  )
}

function DetailRow({
  icon: Icon,
  label,
  value,
}: {
  icon: LucideIcon
  label: string
  value?: string | null
}) {
  return (
    <div className="flex items-center justify-between gap-4 rounded-lg border border-slate-100 bg-slate-50 px-3 py-2">
      <dt className="flex items-center gap-2 text-slate-500">
        <Icon className="size-4" />
        {label}
      </dt>
      <dd className="truncate text-right font-medium text-slate-800">
        {value || "-"}
      </dd>
    </div>
  )
}

function DetailText({
  label,
  value,
}: {
  label: string
  value?: string | null
}) {
  return (
    <div className="flex items-center justify-between gap-4 rounded-lg border border-slate-100 bg-slate-50 px-3 py-2">
      <dt className="text-slate-500">{label}</dt>
      <dd className="truncate text-right font-medium text-slate-800">
        {value || "-"}
      </dd>
    </div>
  )
}

function getUser(transaction: AdminPaymentTransaction) {
  return (
    transaction.userFullName ||
    transaction.userEmail ||
    (transaction.userId ? `İstifadəçi #${transaction.userId}` : "-")
  )
}

function getPurpose(transaction: AdminPaymentTransaction) {
  const purpose =
    transaction.purpose ||
    transaction.purposeType ||
    transaction.targetType ||
    "-"
  const targetId = transaction.targetId ?? transaction.relatedEntityId

  return targetId ? `${purpose} #${targetId}` : purpose
}
