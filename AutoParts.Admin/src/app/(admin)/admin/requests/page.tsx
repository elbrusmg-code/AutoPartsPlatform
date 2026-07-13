"use client"

import { useEffect, useMemo, useState } from "react"
import Link from "next/link"
import { ExternalLink, FileSearch, RefreshCcw, Search } from "lucide-react"

import { EmptyState } from "@/components/admin/empty-state"
import { LoadingCard } from "@/components/admin/loading-card"
import { PageHeader } from "@/components/admin/page-header"
import { StatusBadge } from "@/components/admin/status-badge"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Input } from "@/components/ui/input"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { useAdminPartRequests } from "@/features/admin-requests/hooks"
import type { AdminPartRequestListItem } from "@/features/admin-requests/types"
import { getApiErrorMessage } from "@/lib/api-client"
import { formatDate, formatMoney } from "@/lib/format"

const statusOptions = ["all", "Open", "OfferReceived", "Closed", "Cancelled", "Expired"]
const pageSize = 20

export default function AdminRequestsPage() {
  const [page, setPage] = useState(1)
  const [query, setQuery] = useState("")
  const [debouncedQuery, setDebouncedQuery] = useState("")
  const [status, setStatus] = useState("all")
  const params = useMemo(
    () => ({
      page,
      pageSize,
      status: status === "all" ? undefined : status,
      search: debouncedQuery.trim() || undefined,
    }),
    [debouncedQuery, page, status]
  )
  const requestsQuery = useAdminPartRequests(params)
  const response = requestsQuery.data
  const requests = response?.items ?? []

  useEffect(() => {
    const timer = window.setTimeout(() => {
      setDebouncedQuery(query)
      setPage(1)
    }, 300)

    return () => window.clearTimeout(timer)
  }, [query])

  return (
    <div className="space-y-6">
      <PageHeader
        title="Part Requests"
        description="Müştəri ehtiyat hissəsi sorğularını və seller təkliflərini admin səviyyəsində yoxlayın."
        actions={
          <Button variant="outline" onClick={() => requestsQuery.refetch()}>
            <RefreshCcw className="size-4" />
            Yenilə
          </Button>
        }
      />

      <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm">
        <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
          <div className="relative w-full lg:max-w-md">
            <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
            <Input
              value={query}
              onChange={(event) => setQuery(event.target.value)}
              placeholder="ID, müştəri, başlıq və ya açıqlama ilə axtar..."
              className="h-10 border-slate-200 bg-slate-50 pl-9"
            />
          </div>
          <Select
            value={status}
            onValueChange={(value) => {
              setStatus(value)
              setPage(1)
            }}
          >
            <SelectTrigger className="h-10 w-full lg:w-48">
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              {statusOptions.map((item) => (
                <SelectItem key={item} value={item}>
                  {item === "all" ? "Bütün statuslar" : item}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>
      </section>

      {requestsQuery.isLoading ? (
        <LoadingCard rows={6} />
      ) : requestsQuery.isError ? (
        <Alert variant="destructive">
          <AlertTitle>Part requests yüklənmədi</AlertTitle>
          <AlertDescription>{getApiErrorMessage(requestsQuery.error)}</AlertDescription>
        </Alert>
      ) : requests.length ? (
        <div className="space-y-3">
          {requests.map((request) => (
            <RequestCard key={request.id} request={request} />
          ))}
        </div>
      ) : (
        <EmptyState
          icon={FileSearch}
          title="Sorğu tapılmadı"
          description="Seçilmiş filtr və axtarışa uyğun part request yoxdur."
        />
      )}

      {response ? (
        <div className="flex flex-col gap-3 rounded-xl border border-slate-200 bg-white p-4 sm:flex-row sm:items-center sm:justify-between">
          <p className="text-sm text-slate-500">
            Səhifə {response.page} / {response.totalPages || 1} · Cəmi {response.totalCount}
          </p>
          <div className="flex gap-2">
            <Button
              variant="outline"
              disabled={page <= 1 || requestsQuery.isFetching}
              onClick={() => setPage((value) => Math.max(1, value - 1))}
            >
              Əvvəlki
            </Button>
            <Button
              variant="outline"
              disabled={page >= (response.totalPages || 1) || requestsQuery.isFetching}
              onClick={() => setPage((value) => value + 1)}
            >
              Növbəti
            </Button>
          </div>
        </div>
      ) : null}
    </div>
  )
}

function RequestCard({ request }: { request: AdminPartRequestListItem }) {
  return (
    <Card className="border-slate-200 bg-white shadow-sm">
      <CardContent className="p-4">
        <div className="flex flex-col gap-4 lg:flex-row lg:items-start lg:justify-between">
          <div className="min-w-0 space-y-2">
            <div className="flex flex-wrap items-center gap-2">
              <h2 className="break-words text-lg font-semibold text-slate-950">
                {request.title || request.partName || `Request #${request.id}`}
              </h2>
              <StatusBadge value={request.status} />
            </div>
            <p className="line-clamp-2 text-sm text-slate-500">
              {request.description || "Açıqlama yoxdur."}
            </p>
            <div className="flex flex-wrap gap-2 text-xs text-slate-500">
              <Badge variant="outline">#{request.id}</Badge>
              {request.customerUserId ? <Badge variant="outline">User #{request.customerUserId}</Badge> : null}
              {request.cityName ? <Badge variant="outline">{request.cityName}</Badge> : null}
              {request.brandName ? <Badge variant="outline">{request.brandName}</Badge> : null}
              {request.carModelName ? <Badge variant="outline">{request.carModelName}</Badge> : null}
              {request.partCategoryName ? <Badge variant="outline">{request.partCategoryName}</Badge> : null}
            </div>
          </div>
          <div className="grid shrink-0 gap-2 text-sm sm:grid-cols-2 lg:w-72">
            <Metric label="Budget" value={formatMoney(request.maxBudget, request.currencyCode)} />
            <Metric label="Offers" value={String(request.offerCount ?? 0)} />
            <Metric label="Images" value={String(request.imageCount ?? 0)} />
            <Metric label="Created" value={formatDate(request.createdAt)} />
          </div>
        </div>
        <div className="mt-4 flex justify-end">
          <Button asChild variant="outline">
            <Link href={`/admin/requests/${request.id}`}>
              <ExternalLink className="size-4" />
              Detail
            </Link>
          </Button>
        </div>
      </CardContent>
    </Card>
  )
}

function Metric({ label, value }: { label: string; value: string }) {
  return (
    <div className="rounded-md bg-slate-50 px-3 py-2">
      <p className="text-xs text-slate-500">{label}</p>
      <p className="font-medium text-slate-900">{value}</p>
    </div>
  )
}
