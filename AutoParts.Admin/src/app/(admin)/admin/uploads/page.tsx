"use client"

import { useMemo, useState } from "react"
import Link from "next/link"
import { Copy, ExternalLink, FileLock2, FileQuestion, FileUp, ImageIcon, RefreshCcw } from "lucide-react"
import { toast } from "sonner"

import { EmptyState } from "@/components/admin/empty-state"
import { LoadingCard } from "@/components/admin/loading-card"
import { PageHeader } from "@/components/admin/page-header"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { useAdminUploadInventory, useAdminUploadOrphans } from "@/features/admin-uploads/hooks"
import type { AdminUploadInventoryItem, AdminUploadOrphanItem } from "@/features/admin-uploads/types"
import { getApiErrorMessage } from "@/lib/api-client"
import { resolveApiAssetUrl } from "@/lib/runtime-config"

const pageSize = 25

const sourceTypeOptions = [
  { value: "all", label: "Bütün mənbələr" },
  { value: "ListingImage", label: "Listing image" },
  { value: "PartRequestImage", label: "Part request image" },
  { value: "SellerOfferImage", label: "Seller offer image" },
  { value: "SellerLogo", label: "Seller logo" },
  { value: "SellerCover", label: "Seller cover" },
  { value: "MessageAttachmentMetadata", label: "Message attachment metadata" },
]

export default function AdminUploadsPage() {
  const [page, setPage] = useState(1)
  const [sourceType, setSourceType] = useState("all")
  const [searchInput, setSearchInput] = useState("")
  const [search, setSearch] = useState("")
  const [orphanPage, setOrphanPage] = useState(1)
  const [orphanScope, setOrphanScope] = useState("all")

  const params = useMemo(
    () => ({
      page,
      pageSize,
      sourceType: sourceType === "all" ? undefined : sourceType,
      search: search || undefined,
    }),
    [page, search, sourceType]
  )
  const inventoryQuery = useAdminUploadInventory(params)
  const items = inventoryQuery.data?.items ?? []
  const totalCount = inventoryQuery.data?.totalCount ?? 0
  const totalPages = inventoryQuery.data?.totalPages ?? 0
  const orphanParams = useMemo(
    () => ({
      page: orphanPage,
      pageSize,
      scope: orphanScope === "all" ? undefined : orphanScope,
    }),
    [orphanPage, orphanScope]
  )
  const orphansQuery = useAdminUploadOrphans(orphanParams)
  const orphanItems = orphansQuery.data?.items ?? []
  const orphanTotalCount = orphansQuery.data?.totalCount ?? 0
  const orphanTotalPages = orphansQuery.data?.totalPages ?? 0

  function applySearch() {
    setPage(1)
    setSearch(searchInput.trim())
  }

  function handleSourceChange(value: string) {
    setPage(1)
    setSourceType(value)
  }

  function handleOrphanScopeChange(value: string) {
    setOrphanPage(1)
    setOrphanScope(value)
  }

  async function copyUrl(url: string) {
    const resolvedUrl = resolveApiAssetUrl(url) ?? url
    await navigator.clipboard.writeText(resolvedUrl)
    toast.success("URL kopyalandı")
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Yükləmələr"
        description="Mövcud DB məlumatlarından oxunan read-only upload inventarı. Fiziki fayl silmə, deaktivasiya və cleanup yoxdur."
        actions={
          <Button
            type="button"
            variant="outline"
            onClick={() => inventoryQuery.refetch()}
            disabled={inventoryQuery.isFetching}
          >
            <RefreshCcw className="size-4" />
            Yenilə
          </Button>
        }
      />

      <div className="grid gap-3 rounded-lg border border-slate-200 bg-white p-4 shadow-sm sm:grid-cols-[220px_minmax(0,1fr)_auto]">
        <Select value={sourceType} onValueChange={handleSourceChange}>
          <SelectTrigger className="h-11 w-full">
            <SelectValue />
          </SelectTrigger>
          <SelectContent>
            {sourceTypeOptions.map((option) => (
              <SelectItem key={option.value} value={option.value}>
                {option.label}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>

        <Input
          value={searchInput}
          onChange={(event) => setSearchInput(event.target.value)}
          onKeyDown={(event) => {
            if (event.key === "Enter") {
              applySearch()
            }
          }}
          placeholder="URL, fayl adı, başlıq və ya ID axtar"
          className="h-11"
        />

        <Button type="button" className="h-11" onClick={applySearch}>
          Axtar
        </Button>
      </div>

      {inventoryQuery.isLoading ? (
        <LoadingCard rows={8} />
      ) : inventoryQuery.isError ? (
        <Alert variant="destructive">
          <AlertTitle>Upload inventarı yüklənmədi</AlertTitle>
          <AlertDescription>{getApiErrorMessage(inventoryQuery.error)}</AlertDescription>
        </Alert>
      ) : items.length === 0 ? (
        <EmptyState
          icon={FileUp}
          title="Upload tapılmadı"
          description="Seçilmiş filterlərə uyğun DB upload qeydi yoxdur."
        />
      ) : (
        <>
          <div className="overflow-x-auto rounded-lg border border-slate-200 bg-white shadow-sm">
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Preview</TableHead>
                  <TableHead>Mənbə</TableHead>
                  <TableHead>Fayl</TableHead>
                  <TableHead>Kontekst</TableHead>
                  <TableHead>Keçidlər</TableHead>
                  <TableHead>Ölçü / tip</TableHead>
                  <TableHead>Tarix</TableHead>
                  <TableHead>Status</TableHead>
                  <TableHead className="text-right">Əməliyyat</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {items.map((item) => (
                  <UploadRow key={item.id} item={item} onCopy={copyUrl} />
                ))}
              </TableBody>
            </Table>
          </div>

          <div className="flex flex-col gap-3 rounded-lg border border-slate-200 bg-white p-3 text-sm text-slate-600 sm:flex-row sm:items-center sm:justify-between">
            <span>
              Cəmi {totalCount} qeyd, səhifə {page}
              {totalPages > 0 ? ` / ${totalPages}` : ""}
            </span>
            <div className="flex items-center gap-2">
              <Button
                type="button"
                variant="outline"
                disabled={page <= 1 || inventoryQuery.isFetching}
                onClick={() => setPage((current) => Math.max(1, current - 1))}
              >
                Əvvəlki
              </Button>
              <Button
                type="button"
                variant="outline"
                disabled={page >= totalPages || inventoryQuery.isFetching}
                onClick={() => setPage((current) => current + 1)}
              >
                Növbəti
              </Button>
            </div>
          </div>
        </>
      )}

      <section className="space-y-4 rounded-lg border border-slate-200 bg-white p-4 shadow-sm">
        <div className="flex flex-col gap-3 lg:flex-row lg:items-start lg:justify-between">
          <div>
            <div className="flex items-center gap-2 text-base font-semibold text-slate-950">
              <FileQuestion className="size-5 text-amber-600" />
              Orphan candidates
            </div>
            <p className="mt-1 text-sm text-slate-600">
              Read-only scan. No files are deleted. Candidates only.
            </p>
            {orphansQuery.data?.message ? (
              <p className="mt-1 text-xs text-slate-500">{orphansQuery.data.message}</p>
            ) : null}
          </div>
          <div className="flex flex-col gap-2 sm:flex-row">
            <Select value={orphanScope} onValueChange={handleOrphanScopeChange}>
              <SelectTrigger className="h-10 w-full sm:w-56">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">Bütün scope-lar</SelectItem>
                <SelectItem value="listing-images">listing-images</SelectItem>
                <SelectItem value="seller-logos">seller-logos</SelectItem>
                <SelectItem value="seller-covers">seller-covers</SelectItem>
                <SelectItem value="part-request-images">part-request-images</SelectItem>
                <SelectItem value="seller-offer-images">seller-offer-images</SelectItem>
                <SelectItem value="message-attachments">message-attachments</SelectItem>
                <SelectItem value="admin-content">admin-content</SelectItem>
              </SelectContent>
            </Select>
            <Button
              type="button"
              variant="outline"
              onClick={() => orphansQuery.refetch()}
              disabled={orphansQuery.isFetching}
            >
              <RefreshCcw className="size-4" />
              Scan
            </Button>
          </div>
        </div>

        {orphansQuery.isLoading ? (
          <LoadingCard rows={4} />
        ) : orphansQuery.isError ? (
          <Alert variant="destructive">
            <AlertTitle>Orphan scan yüklənmədi</AlertTitle>
            <AlertDescription>{getApiErrorMessage(orphansQuery.error)}</AlertDescription>
          </Alert>
        ) : orphansQuery.data?.isAvailable === false ? (
          <Alert>
            <AlertTitle>Scan mövcud deyil</AlertTitle>
            <AlertDescription>
              {orphansQuery.data.message || "Current storage provider üçün orphan scan aktiv deyil."}
            </AlertDescription>
          </Alert>
        ) : orphanItems.length === 0 ? (
          <EmptyState
            icon={FileQuestion}
            title="Orphan candidate tapılmadı"
            description="Seçilmiş scope üçün storage-da DB referansı olmayan fayl görünmür."
          />
        ) : (
          <>
            <div className="overflow-x-auto rounded-lg border border-slate-200">
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Scope</TableHead>
                    <TableHead>Fayl</TableHead>
                    <TableHead>Relative path</TableHead>
                    <TableHead>Ölçü</TableHead>
                    <TableHead>Son dəyişiklik</TableHead>
                    <TableHead>Səbəb</TableHead>
                    <TableHead className="text-right">Əməliyyat</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {orphanItems.map((item) => (
                    <OrphanRow
                      key={item.relativePath}
                      item={item}
                      onCopy={copyUrl}
                    />
                  ))}
                </TableBody>
              </Table>
            </div>

            <div className="flex flex-col gap-3 text-sm text-slate-600 sm:flex-row sm:items-center sm:justify-between">
              <span>
                Cəmi {orphanTotalCount} candidate, səhifə {orphanPage}
                {orphanTotalPages > 0 ? ` / ${orphanTotalPages}` : ""}
              </span>
              <div className="flex items-center gap-2">
                <Button
                  type="button"
                  variant="outline"
                  disabled={orphanPage <= 1 || orphansQuery.isFetching}
                  onClick={() => setOrphanPage((current) => Math.max(1, current - 1))}
                >
                  Əvvəlki
                </Button>
                <Button
                  type="button"
                  variant="outline"
                  disabled={orphanPage >= orphanTotalPages || orphansQuery.isFetching}
                  onClick={() => setOrphanPage((current) => current + 1)}
                >
                  Növbəti
                </Button>
              </div>
            </div>
          </>
        )}
      </section>
    </div>
  )
}

function UploadRow({
  item,
  onCopy,
}: {
  item: AdminUploadInventoryItem
  onCopy: (url: string) => Promise<void>
}) {
  const canExposeUrl = Boolean(item.url && !item.isPrivateMetadataOnly)
  const resolvedUrl = canExposeUrl && item.url ? resolveApiAssetUrl(item.url) ?? item.url : null
  const isImage = canExposeUrl && isImageUrlOrType(item)

  return (
    <TableRow>
      <TableCell>
        {isImage && resolvedUrl ? (
          // eslint-disable-next-line @next/next/no-img-element
          <img
            src={resolvedUrl}
            alt={item.fileName || item.relatedTitle || item.sourceType}
            className="size-14 rounded-md border border-slate-200 object-cover"
          />
        ) : item.isPrivateMetadataOnly ? (
          <span className="flex size-14 items-center justify-center rounded-md border border-slate-200 bg-slate-50 text-slate-500">
            <FileLock2 className="size-5" />
          </span>
        ) : (
          <span className="flex size-14 items-center justify-center rounded-md border border-slate-200 bg-slate-50 text-slate-400">
            <ImageIcon className="size-5" />
          </span>
        )}
      </TableCell>
      <TableCell>
        <div className="font-medium text-slate-950">{item.sourceType}</div>
        {item.publicId ? (
          <div className="mt-1 break-all text-xs text-slate-500">{item.publicId}</div>
        ) : null}
      </TableCell>
      <TableCell className="min-w-64">
        <div className="font-medium text-slate-950">
          {item.isPrivateMetadataOnly
            ? "Private attachment metadata"
            : item.fileName || fileNameFromUrl(item.url) || "URL"}
        </div>
        {canExposeUrl && item.url ? (
          <div className="mt-1 break-all text-xs text-slate-500">{item.url}</div>
        ) : (
          <div className="mt-1 text-xs text-slate-500">URL privacy səbəbi ilə göstərilmir</div>
        )}
      </TableCell>
      <TableCell>
        <UploadContext item={item} />
      </TableCell>
      <TableCell>
        <UploadRelatedLinks item={item} />
      </TableCell>
      <TableCell>
        <div>{formatSize(item.sizeInBytes)}</div>
        <div className="mt-1 text-xs text-slate-500">{item.contentType || "unknown"}</div>
      </TableCell>
      <TableCell>{formatDate(item.createdAt)}</TableCell>
      <TableCell>
        <span className={item.isActive ? "text-emerald-700" : "text-slate-500"}>
          {item.isDeleted ? "Silinmiş qeyd" : "Aktiv qeyd"}
        </span>
      </TableCell>
      <TableCell>
        <div className="flex justify-end gap-2">
          {canExposeUrl && item.url && resolvedUrl ? (
            <>
              <Button size="sm" variant="outline" onClick={() => void onCopy(item.url!)}>
                <Copy className="size-4" />
                Kopyala
              </Button>
              <Button size="sm" variant="outline" asChild>
                <a href={resolvedUrl} target="_blank" rel="noreferrer">
                  <ExternalLink className="size-4" />
                  Aç
                </a>
              </Button>
            </>
          ) : (
            <span className="text-xs text-slate-500">Read-only metadata</span>
          )}
        </div>
      </TableCell>
    </TableRow>
  )
}

function OrphanRow({
  item,
  onCopy,
}: {
  item: AdminUploadOrphanItem
  onCopy: (url: string) => Promise<void>
}) {
  const canExposeUrl = Boolean(item.publicUrl && item.privacyLevel !== "private-metadata-only")
  const resolvedUrl = canExposeUrl && item.publicUrl ? resolveApiAssetUrl(item.publicUrl) ?? item.publicUrl : null

  return (
    <TableRow>
      <TableCell>
        <div className="font-medium text-slate-950">{item.scope}</div>
        {item.scope === "admin-content" ? (
          <div className="mt-1 text-xs text-amber-700">Untracked admin content</div>
        ) : null}
        {item.privacyLevel === "private-metadata-only" ? (
          <div className="mt-1 text-xs text-slate-500">Metadata only</div>
        ) : null}
      </TableCell>
      <TableCell className="min-w-48 font-medium text-slate-950">{item.fileName}</TableCell>
      <TableCell className="min-w-72 break-all text-xs text-slate-500">
        {item.relativePath}
      </TableCell>
      <TableCell>{formatSize(item.sizeInBytes)}</TableCell>
      <TableCell>{formatDate(item.lastModified)}</TableCell>
      <TableCell className="min-w-44 text-sm text-slate-600">{item.reason}</TableCell>
      <TableCell>
        <div className="flex justify-end gap-2">
          {canExposeUrl && item.publicUrl && resolvedUrl ? (
            <>
              <Button size="sm" variant="outline" onClick={() => void onCopy(item.publicUrl!)}>
                <Copy className="size-4" />
                Kopyala
              </Button>
              <Button size="sm" variant="outline" asChild>
                <a href={resolvedUrl} target="_blank" rel="noreferrer">
                  <ExternalLink className="size-4" />
                  Aç
                </a>
              </Button>
            </>
          ) : (
            <span className="text-xs text-slate-500">URL gizlidir</span>
          )}
        </div>
      </TableCell>
    </TableRow>
  )
}

function UploadContext({ item }: { item: AdminUploadInventoryItem }) {
  return (
    <div className="min-w-56">
      <div className="font-medium text-slate-950">
        {item.relatedEntityType} #{item.relatedEntityId}
      </div>
      {item.relatedTitle ? (
        <div className="mt-1 max-w-64 truncate text-xs text-slate-500">
          {item.relatedTitle}
        </div>
      ) : null}
      <div className="mt-2 flex flex-wrap gap-1.5 text-[11px] text-slate-500">
        {item.listingId ? <ContextPill label={`Listing #${item.listingId}`} /> : null}
        {item.sellerProfileId ? <ContextPill label={`Seller #${item.sellerProfileId}`} /> : null}
        {item.ownerUserId ? <ContextPill label={`User #${item.ownerUserId}`} /> : null}
        {item.partRequestId ? <ContextPill label={`Request #${item.partRequestId}`} /> : null}
        {item.sellerOfferId ? <ContextPill label={`Offer #${item.sellerOfferId}`} /> : null}
      </div>
      {item.isPrivateMetadataOnly ? (
        <div className="mt-2 text-xs text-slate-500">
          Private attachment metadata only
        </div>
      ) : null}
    </div>
  )
}

function ContextPill({ label }: { label: string }) {
  return (
    <span className="rounded-full border border-slate-200 bg-slate-50 px-2 py-0.5">
      {label}
    </span>
  )
}

function UploadRelatedLinks({ item }: { item: AdminUploadInventoryItem }) {
  const links = getRelatedLinks(item)

  if (item.isPrivateMetadataOnly) {
    return <span className="text-xs text-slate-500">Private conversation link yoxdur</span>
  }

  if (links.length === 0) {
    return <span className="text-xs text-slate-500">Mövcud detal route yoxdur</span>
  }

  return (
    <div className="flex min-w-44 flex-col gap-2">
      {links.map((link) => (
        <Button key={`${link.href}-${link.label}`} size="sm" variant="outline" asChild>
          <Link href={link.href}>
            <ExternalLink className="size-4" />
            {link.label}
          </Link>
        </Button>
      ))}
    </div>
  )
}

function getRelatedLinks(item: AdminUploadInventoryItem) {
  const links: Array<{ href: string; label: string }> = []

  if (item.listingId) {
    links.push({ href: `/admin/listings/${item.listingId}`, label: "Admin listing" })
  } else if (item.listingSlug) {
    links.push({ href: `/listings/${item.listingSlug}`, label: "Public listing" })
  }

  if (item.sellerProfileId) {
    links.push({ href: `/admin/sellers/${item.sellerProfileId}`, label: "Admin seller" })
  } else if (item.sellerSlug) {
    links.push({ href: `/sellers/${item.sellerSlug}`, label: "Public seller" })
  }

  if (item.partRequestId) {
    links.push({ href: `/admin/requests/${item.partRequestId}`, label: "Admin request" })
  }

  return links
}

function isImageUrlOrType(item: AdminUploadInventoryItem) {
  if (item.contentType?.startsWith("image/")) {
    return true
  }

  return /\.(jpe?g|png|webp|gif)$/i.test(item.url ?? "")
}

function fileNameFromUrl(url?: string | null) {
  if (!url) {
    return null
  }

  return url.split("/").filter(Boolean).at(-1) ?? url
}

function formatDate(value?: string | null) {
  if (!value) {
    return "-"
  }

  return new Date(value).toLocaleString("az-AZ")
}

function formatSize(sizeBytes?: number | null) {
  if (!sizeBytes || sizeBytes <= 0) {
    return "-"
  }

  if (sizeBytes < 1024) {
    return `${sizeBytes} B`
  }

  if (sizeBytes < 1024 * 1024) {
    return `${(sizeBytes / 1024).toFixed(1)} KB`
  }

  return `${(sizeBytes / 1024 / 1024).toFixed(1)} MB`
}
