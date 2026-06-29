"use client"

import { Eye, MoreHorizontal, PencilLine, ReceiptText } from "lucide-react"

import { AdminDataTable } from "@/components/admin/admin-data-table"
import { StatusBadge } from "@/components/admin/status-badge"
import { Button } from "@/components/ui/button"
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { formatDate, formatMoney } from "@/lib/format"

import type { AdminPaymentTransaction } from "../types"

export function PaymentTransactionsTable({
  transactions,
  onViewDetail,
  onChangeStatus,
}: {
  transactions: AdminPaymentTransaction[]
  onViewDetail: (transaction: AdminPaymentTransaction) => void
  onChangeStatus: (transaction: AdminPaymentTransaction) => void
}) {
  return (
    <AdminDataTable>
      <div className="overflow-x-auto">
        <Table>
          <TableHeader>
            <TableRow className="bg-slate-50/80 hover:bg-slate-50/80">
              <TableHead className="min-w-64 px-4">Tranzaksiya</TableHead>
              <TableHead className="min-w-44">İstifadəçi</TableHead>
              <TableHead className="min-w-32">Məbləğ</TableHead>
              <TableHead className="min-w-44">Təyinat</TableHead>
              <TableHead className="min-w-36">Provider</TableHead>
              <TableHead className="min-w-32">Status</TableHead>
              <TableHead className="min-w-40">Tarix</TableHead>
              <TableHead className="w-20 text-right">Əməliyyatlar</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {transactions.map((transaction) => (
              <TableRow
                key={transaction.transactionNumber}
                className="hover:bg-slate-50"
              >
                <TableCell className="px-4">
                  <div className="flex items-center gap-3">
                    <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
                      <ReceiptText className="size-5" />
                    </span>
                    <div className="min-w-0">
                      <p className="truncate font-medium text-slate-950">
                        {transaction.transactionNumber}
                      </p>
                      <p className="text-xs text-slate-500">
                        ID: {transaction.id ?? "-"}
                      </p>
                    </div>
                  </div>
                </TableCell>
                <TableCell className="text-slate-600">
                  <div className="min-w-0">
                    <p className="truncate">
                      {transaction.userFullName ||
                        transaction.userEmail ||
                        (transaction.userId
                          ? `İstifadəçi #${transaction.userId}`
                          : "-")}
                    </p>
                    {transaction.userEmail ? (
                      <p className="truncate text-xs text-slate-500">
                        {transaction.userEmail}
                      </p>
                    ) : null}
                  </div>
                </TableCell>
                <TableCell className="font-medium text-slate-700">
                  {formatMoney(transaction.amount, transaction.currencyCode)}
                </TableCell>
                <TableCell className="text-slate-600">
                  {getPurpose(transaction)}
                </TableCell>
                <TableCell className="text-slate-600">
                  {transaction.providerName ||
                    transaction.providerCode ||
                    (transaction.paymentProviderId
                      ? `#${transaction.paymentProviderId}`
                      : "-")}
                </TableCell>
                <TableCell>
                  <StatusBadge
                    value={transaction.statusCode ?? transaction.status}
                  />
                </TableCell>
                <TableCell className="text-slate-600">
                  {formatDate(transaction.createdAt)}
                </TableCell>
                <TableCell className="text-right">
                  <DropdownMenu>
                    <DropdownMenuTrigger asChild>
                      <Button
                        variant="ghost"
                        size="icon"
                        aria-label="Ödəniş əməliyyatları"
                      >
                        <MoreHorizontal className="size-4" />
                      </Button>
                    </DropdownMenuTrigger>
                    <DropdownMenuContent align="end" className="w-44">
                      <DropdownMenuItem
                        onClick={() => onViewDetail(transaction)}
                      >
                        <Eye className="size-4" />
                        Detala bax
                      </DropdownMenuItem>
                      <DropdownMenuSeparator />
                      <DropdownMenuItem
                        onClick={() => onChangeStatus(transaction)}
                      >
                        <PencilLine className="size-4" />
                        Statusu dəyiş
                      </DropdownMenuItem>
                    </DropdownMenuContent>
                  </DropdownMenu>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </div>
    </AdminDataTable>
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
