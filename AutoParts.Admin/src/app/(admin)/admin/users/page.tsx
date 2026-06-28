"use client"

import { useEffect, useMemo, useState } from "react"
import { RefreshCcw, Search, Users } from "lucide-react"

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
import { ChangeUserBlockStatusDialog } from "@/features/admin-users/components/change-user-block-status-dialog"
import { ChangeUserRoleDialog } from "@/features/admin-users/components/change-user-role-dialog"
import { UserDetailSheet } from "@/features/admin-users/components/user-detail-sheet"
import { UsersTable } from "@/features/admin-users/components/users-table"
import {
  useLatestAdminUsers,
  useSearchAdminUsers,
} from "@/features/admin-users/hooks"
import type { AdminUserListItem } from "@/features/admin-users/types"

const takeOptions = [20, 50, 100]

export default function AdminUsersPage() {
  const [query, setQuery] = useState("")
  const [debouncedQuery, setDebouncedQuery] = useState("")
  const [take, setTake] = useState(50)
  const [detailUserId, setDetailUserId] = useState<number | null>(null)
  const [roleUser, setRoleUser] = useState<AdminUserListItem | null>(null)
  const [blockUser, setBlockUser] = useState<AdminUserListItem | null>(null)
  const isSearching = debouncedQuery.trim().length > 0
  const latestQuery = useLatestAdminUsers(take, !isSearching)
  const searchQuery = useSearchAdminUsers(debouncedQuery.trim(), take)
  const activeQuery = isSearching ? searchQuery : latestQuery
  const users = useMemo(() => activeQuery.data ?? [], [activeQuery.data])

  useEffect(() => {
    const timer = window.setTimeout(() => {
      setDebouncedQuery(query)
    }, 300)

    return () => window.clearTimeout(timer)
  }, [query])

  function retry() {
    void activeQuery.refetch()
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="İstifadəçilər"
        description="Platformadakı istifadəçiləri idarə edin."
      />

      <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm shadow-slate-200/60">
        <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
          <div className="relative w-full lg:max-w-md">
            <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
            <Input
              value={query}
              onChange={(event) => setQuery(event.target.value)}
              placeholder="Ad, email və ya telefon ilə axtar..."
              className="h-10 border-slate-200 bg-slate-50 pl-9"
            />
          </div>

          <div className="flex items-center gap-2">
            <Select
              value={String(take)}
              onValueChange={(value) => setTake(Number(value))}
            >
              <SelectTrigger className="h-10 w-28">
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
            <Button
              type="button"
              variant="outline"
              className="h-10"
              onClick={retry}
              disabled={activeQuery.isFetching}
            >
              <RefreshCcw className="size-4" />
              Yenilə
            </Button>
          </div>
        </div>
      </section>

      {activeQuery.isLoading ? (
        <LoadingCard rows={take > 20 ? 8 : 5} />
      ) : activeQuery.isError ? (
        <Alert variant="destructive">
          <AlertTitle>İstifadəçilər yüklənmədi</AlertTitle>
          <AlertDescription className="mt-2">
            Siyahını almaq mümkün olmadı. Bağlantını yoxlayın və yenidən cəhd edin.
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
      ) : users.length ? (
        <UsersTable
          users={users}
          onViewDetail={(user) => setDetailUserId(user.id)}
          onChangeRole={setRoleUser}
          onChangeBlockStatus={setBlockUser}
        />
      ) : (
        <EmptyState
          icon={Users}
          title="İstifadəçi tapılmadı"
          description={
            isSearching
              ? "Axtarış şərtinə uyğun istifadəçi yoxdur."
              : "Hələ göstəriləcək istifadəçi yoxdur."
          }
        />
      )}

      <UserDetailSheet
        userId={detailUserId}
        open={Boolean(detailUserId)}
        onOpenChange={(open) => {
          if (!open) {
            setDetailUserId(null)
          }
        }}
      />

      <ChangeUserRoleDialog
        key={roleUser?.id ?? "role-empty"}
        user={roleUser}
        open={Boolean(roleUser)}
        onOpenChange={(open) => {
          if (!open) {
            setRoleUser(null)
          }
        }}
      />

      <ChangeUserBlockStatusDialog
        key={blockUser?.id ?? "block-empty"}
        user={blockUser}
        open={Boolean(blockUser)}
        onOpenChange={(open) => {
          if (!open) {
            setBlockUser(null)
          }
        }}
      />
    </div>
  )
}
