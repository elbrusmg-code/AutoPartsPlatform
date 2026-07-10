"use client"

import { ChangeEvent, useEffect, useMemo, useState } from "react"
import { Copy, ExternalLink, FileUp, ImageIcon, RefreshCcw, UploadCloud } from "lucide-react"
import { toast } from "sonner"

import { EmptyState } from "@/components/admin/empty-state"
import { LoadingCard } from "@/components/admin/loading-card"
import { PageHeader } from "@/components/admin/page-header"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Input } from "@/components/ui/input"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { useUploadAdminFiles } from "@/features/admin-uploads/hooks"
import type { AdminUploadItem } from "@/features/admin-uploads/types"
import { getApiErrorMessage } from "@/lib/api-client"
import { resolveApiAssetUrl } from "@/lib/runtime-config"

const storageKey = "autoparts.admin.recentUploads"

type RecentUploadItem = AdminUploadItem & {
  uploadedAt: string
}

export default function AdminUploadsPage() {
  const [items, setItems] = useState<RecentUploadItem[]>(() => loadStoredUploads())
  const uploadFiles = useUploadAdminFiles()

  useEffect(() => {
    if (typeof window === "undefined") {
      return
    }

    window.localStorage.setItem(storageKey, JSON.stringify(items.slice(0, 50)))
  }, [items])

  const sortedItems = useMemo(
    () => [...items].sort((first, second) => second.uploadedAt.localeCompare(first.uploadedAt)),
    [items]
  )

  async function handleFiles(event: ChangeEvent<HTMLInputElement>) {
    const files = Array.from(event.target.files ?? [])
    event.target.value = ""

    if (files.length === 0) {
      return
    }

    try {
      const uploadedAt = new Date().toISOString()
      const uploaded = await uploadFiles.mutateAsync(files)
      const nextItems = uploaded.map((item) => ({ ...item, uploadedAt }))
      setItems((current) => [...nextItems, ...current].slice(0, 50))
      toast.success("Fayl yükləndi")
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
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
        description="Admin kontenti üçün fayl yükləyin və bu brauzerdəki son yükləmələri görün."
        actions={
          <Button
            type="button"
            variant="outline"
            onClick={() => setItems([])}
            disabled={!items.length || uploadFiles.isPending}
          >
            <RefreshCcw className="size-4" />
            Siyahını təmizlə
          </Button>
        }
      />

      <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
        <CardContent className="flex flex-col gap-4 p-4 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h2 className="text-sm font-semibold text-slate-950">Admin faylı yüklə</h2>
            <p className="mt-1 text-sm text-slate-500">
              Mövcud backend yalnız admin-content upload endpoint-i təqdim edir.
            </p>
          </div>
          <div className="flex items-center gap-2">
            <Input
              id="admin-upload-files"
              type="file"
              multiple
              className="hidden"
              onChange={handleFiles}
              disabled={uploadFiles.isPending}
            />
            <Button
              type="button"
              onClick={() => document.getElementById("admin-upload-files")?.click()}
              disabled={uploadFiles.isPending}
            >
              <UploadCloud className="size-4" />
              {uploadFiles.isPending ? "Yüklənir" : "Fayl seç"}
            </Button>
          </div>
        </CardContent>
      </Card>

      {uploadFiles.isPending ? (
        <LoadingCard rows={5} />
      ) : uploadFiles.isError ? (
        <Alert variant="destructive">
          <AlertTitle>Yükləmə xətası</AlertTitle>
          <AlertDescription>{getApiErrorMessage(uploadFiles.error)}</AlertDescription>
        </Alert>
      ) : sortedItems.length === 0 ? (
        <EmptyState
          icon={FileUp}
          title="Yükləmə siyahısı boşdur"
          description="Backend hazırda tarixi upload siyahısı vermir. Burada bu brauzerdən edilən yeni admin yükləmələri görünəcək."
        />
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white shadow-sm shadow-slate-200/60">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Preview</TableHead>
                <TableHead>Fayl</TableHead>
                <TableHead>Tip</TableHead>
                <TableHead>Ölçü</TableHead>
                <TableHead>Tarix</TableHead>
                <TableHead>Kontekst</TableHead>
                <TableHead className="text-right">Əməliyyat</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {sortedItems.map((item) => {
                const resolvedUrl = resolveApiAssetUrl(item.url) ?? item.url
                const isImage = item.contentType.startsWith("image/")

                return (
                  <TableRow key={`${item.url}-${item.uploadedAt}`}>
                    <TableCell>
                      {isImage ? (
                        // eslint-disable-next-line @next/next/no-img-element
                        <img
                          src={resolvedUrl}
                          alt={item.originalFileName || item.fileName}
                          className="size-14 rounded-md border border-slate-200 object-cover"
                        />
                      ) : (
                        <span className="flex size-14 items-center justify-center rounded-md border border-slate-200 bg-slate-50 text-slate-400">
                          <ImageIcon className="size-5" />
                        </span>
                      )}
                    </TableCell>
                    <TableCell className="min-w-64">
                      <div className="font-medium text-slate-950">
                        {item.originalFileName || item.fileName}
                      </div>
                      <div className="mt-1 break-all text-xs text-slate-500">{item.url}</div>
                    </TableCell>
                    <TableCell>{item.contentType || "unknown"}</TableCell>
                    <TableCell>{formatSize(item.sizeBytes)}</TableCell>
                    <TableCell>{new Date(item.uploadedAt).toLocaleString("az-AZ")}</TableCell>
                    <TableCell>{item.scope || "admin-content"}</TableCell>
                    <TableCell>
                      <div className="flex justify-end gap-2">
                        <Button size="sm" variant="outline" onClick={() => copyUrl(item.url)}>
                          <Copy className="size-4" />
                          Kopyala
                        </Button>
                        <Button size="sm" variant="outline" asChild>
                          <a href={resolvedUrl} target="_blank" rel="noreferrer">
                            <ExternalLink className="size-4" />
                            Aç
                          </a>
                        </Button>
                      </div>
                    </TableCell>
                  </TableRow>
                )
              })}
            </TableBody>
          </Table>
        </div>
      )}
    </div>
  )
}

function formatSize(sizeBytes?: number) {
  if (!sizeBytes || sizeBytes <= 0) {
    return "—"
  }

  if (sizeBytes < 1024) {
    return `${sizeBytes} B`
  }

  if (sizeBytes < 1024 * 1024) {
    return `${(sizeBytes / 1024).toFixed(1)} KB`
  }

  return `${(sizeBytes / 1024 / 1024).toFixed(1)} MB`
}

function loadStoredUploads(): RecentUploadItem[] {
  if (typeof window === "undefined") {
    return []
  }

  try {
    const stored = window.localStorage.getItem(storageKey)
    return stored ? JSON.parse(stored) : []
  } catch {
    return []
  }
}
