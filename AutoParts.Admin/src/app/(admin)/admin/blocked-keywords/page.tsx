"use client"

import { FormEvent, useMemo, useState } from "react"
import { Ban, Pencil, Plus, RefreshCcw, Trash2 } from "lucide-react"
import { toast } from "sonner"

import { EmptyState } from "@/components/admin/empty-state"
import { LoadingCard } from "@/components/admin/loading-card"
import { PageHeader } from "@/components/admin/page-header"
import { StatusBadge } from "@/components/admin/status-badge"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Input } from "@/components/ui/input"
import { Label } from "@/components/ui/label"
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
import {
  useBlockedKeywords,
  useDeleteBlockedKeyword,
  useSaveBlockedKeyword,
} from "@/features/admin-blocked-keywords/hooks"
import type { BlockedKeyword } from "@/features/admin-blocked-keywords/types"
import { getApiErrorMessage } from "@/lib/api-client"

const scopeOptions = [
  { value: "listing", label: "Elan" },
  { value: "message", label: "Mesaj" },
  { value: "all", label: "Hamısı" },
]

export default function AdminBlockedKeywordsPage() {
  const [editing, setEditing] = useState<BlockedKeyword | null>(null)
  const [keyword, setKeyword] = useState("")
  const [scopeCode, setScopeCode] = useState("listing")
  const blockedKeywordsQuery = useBlockedKeywords()
  const saveKeyword = useSaveBlockedKeyword()
  const deleteKeyword = useDeleteBlockedKeyword()

  const rows = useMemo(
    () => [...(blockedKeywordsQuery.data ?? [])].sort((a, b) => b.id - a.id),
    [blockedKeywordsQuery.data]
  )

  function startEdit(row: BlockedKeyword) {
    setEditing(row)
    setKeyword(row.keyword)
    setScopeCode(normalizeScope(row.scopeCode))
  }

  function resetForm() {
    setEditing(null)
    setKeyword("")
    setScopeCode("listing")
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    const trimmedKeyword = keyword.trim()
    if (!trimmedKeyword) {
      toast.error("Açar söz boş ola bilməz.")
      return
    }

    try {
      await saveKeyword.mutateAsync({
        id: editing?.id,
        payload: {
          keyword: trimmedKeyword,
          scopeCode,
          isActive: editing?.isActive ?? true,
        },
      })
      toast.success(editing ? "Qadağan söz yeniləndi" : "Qadağan söz əlavə edildi")
      resetForm()
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  async function toggleStatus(row: BlockedKeyword) {
    try {
      await saveKeyword.mutateAsync({
        id: row.id,
        payload: {
          keyword: row.keyword,
          scopeCode: normalizeScope(row.scopeCode),
          isActive: !row.isActive,
        },
      })
      toast.success(row.isActive ? "Deaktiv edildi" : "Aktiv edildi")
      if (editing?.id === row.id) resetForm()
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  async function handleDelete(row: BlockedKeyword) {
    try {
      await deleteKeyword.mutateAsync(row.id)
      toast.success("Qadağan söz silindi")
      if (editing?.id === row.id) resetForm()
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Qadağan sözlər"
        description="Elan və mesaj mətnlərində istifadəsi bloklanacaq sözləri idarə edin."
        actions={
          <Button
            type="button"
            variant="outline"
            onClick={() => blockedKeywordsQuery.refetch()}
            disabled={blockedKeywordsQuery.isFetching}
          >
            <RefreshCcw className="size-4" />
            Yenilə
          </Button>
        }
      />

      <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
        <CardHeader>
          <CardTitle className="text-base">
            {editing ? "Sözü redaktə et" : "Yeni qadağan söz"}
          </CardTitle>
        </CardHeader>
        <CardContent>
          <form className="grid gap-4 lg:grid-cols-[1fr_14rem_auto]" onSubmit={handleSubmit}>
            <div className="space-y-2">
              <Label htmlFor="blocked-keyword">Söz</Label>
              <Input
                id="blocked-keyword"
                value={keyword}
                onChange={(event) => setKeyword(event.target.value)}
                placeholder="Məsələn: spam"
                disabled={saveKeyword.isPending}
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="blocked-keyword-scope">Scope</Label>
              <Select
                value={scopeCode}
                onValueChange={setScopeCode}
                disabled={saveKeyword.isPending}
              >
                <SelectTrigger id="blocked-keyword-scope">
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  {scopeOptions.map((option) => (
                    <SelectItem key={option.value} value={option.value}>
                      {option.label}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
            <div className="flex items-end gap-2">
              <Button type="submit" disabled={saveKeyword.isPending}>
                {editing ? <Pencil className="size-4" /> : <Plus className="size-4" />}
                {editing ? "Yadda saxla" : "Əlavə et"}
              </Button>
              {editing ? (
                <Button type="button" variant="outline" onClick={resetForm}>
                  Ləğv et
                </Button>
              ) : null}
            </div>
          </form>
        </CardContent>
      </Card>

      {blockedKeywordsQuery.isLoading ? (
        <LoadingCard rows={6} />
      ) : blockedKeywordsQuery.isError ? (
        <Alert variant="destructive">
          <AlertTitle>Qadağan sözlər yüklənmədi</AlertTitle>
          <AlertDescription>{getApiErrorMessage(blockedKeywordsQuery.error)}</AlertDescription>
        </Alert>
      ) : rows.length === 0 ? (
        <EmptyState icon={Ban} title="Qadağan söz yoxdur" description="Yeni söz əlavə edin." />
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white shadow-sm shadow-slate-200/60">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Söz</TableHead>
                <TableHead>Scope</TableHead>
                <TableHead>Status</TableHead>
                <TableHead>Yaradıldı</TableHead>
                <TableHead className="text-right">Əməliyyat</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {rows.map((row) => (
                <TableRow key={row.id}>
                  <TableCell className="font-medium">{row.keyword}</TableCell>
                  <TableCell className="text-slate-500">
                    {formatScope(row.scopeCode)}
                  </TableCell>
                  <TableCell>
                    <StatusBadge value={row.isActive} />
                  </TableCell>
                  <TableCell className="text-slate-500">
                    {new Date(row.createdAt).toLocaleDateString("az-AZ")}
                  </TableCell>
                  <TableCell>
                    <div className="flex justify-end gap-2">
                      <Button size="sm" variant="outline" onClick={() => startEdit(row)}>
                        Redaktə
                      </Button>
                      <Button
                        size="sm"
                        variant={row.isActive ? "outline" : "default"}
                        onClick={() => toggleStatus(row)}
                        disabled={saveKeyword.isPending}
                      >
                        {row.isActive ? "Deaktiv et" : "Aktiv et"}
                      </Button>
                      <Button
                        size="sm"
                        variant="destructive"
                        onClick={() => handleDelete(row)}
                        disabled={deleteKeyword.isPending}
                      >
                        <Trash2 className="size-4" />
                        Sil
                      </Button>
                    </div>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </div>
      )}
    </div>
  )
}

function normalizeScope(value?: string | null) {
  const normalized = (value ?? "").trim().toLowerCase()
  return scopeOptions.some((option) => option.value === normalized)
    ? normalized
    : "listing"
}

function formatScope(value?: string | null) {
  const normalized = normalizeScope(value)
  return scopeOptions.find((option) => option.value === normalized)?.label ?? normalized
}
