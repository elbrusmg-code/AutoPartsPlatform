"use client"

import { ExternalLink, MoreHorizontal, ShieldAlert, ShieldCheck, UserCog, UserRound } from "lucide-react"
import Link from "next/link"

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

import type { AdminUserListItem } from "../types"

export function UsersTable({
  users,
  onViewDetail,
  onChangeRole,
  onChangeBlockStatus,
}: {
  users: AdminUserListItem[]
  onViewDetail: (user: AdminUserListItem) => void
  onChangeRole: (user: AdminUserListItem) => void
  onChangeBlockStatus: (user: AdminUserListItem) => void
}) {
  return (
    <AdminDataTable>
      <Table>
        <TableHeader>
          <TableRow className="bg-slate-50/80 hover:bg-slate-50/80">
            <TableHead className="min-w-56 px-4">User</TableHead>
            <TableHead className="min-w-56">Email</TableHead>
            <TableHead className="min-w-40">Phone</TableHead>
            <TableHead>Role</TableHead>
            <TableHead>Status</TableHead>
            <TableHead className="min-w-36">Created date</TableHead>
            <TableHead className="w-20 text-right">Actions</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {users.map((user) => {
            const isBlocked = getIsBlocked(user)

            return (
              <TableRow key={user.id} className="hover:bg-slate-50">
                <TableCell className="px-4">
                  <div className="flex items-center gap-3">
                    <span className="flex size-9 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
                      <UserRound className="size-4" />
                    </span>
                    <div className="min-w-0">
                      <p className="truncate font-medium text-slate-950">
                        {user.fullName || "Adsız istifadəçi"}
                      </p>
                      <p className="text-xs text-slate-500">ID: {user.id}</p>
                    </div>
                  </div>
                </TableCell>
                <TableCell className="text-slate-600">
                  {user.email || "—"}
                </TableCell>
                <TableCell className="text-slate-600">
                  {user.phoneNumber || "—"}
                </TableCell>
                <TableCell>
                  <StatusBadge value={user.role} />
                </TableCell>
                <TableCell>
                  <div className="flex flex-wrap gap-1.5">
                    <StatusBadge value={user.isActive ?? false} />
                    {isBlocked ? <StatusBadge value="banned" /> : null}
                  </div>
                </TableCell>
                <TableCell className="text-slate-600">
                  {formatDate(user.createdAt)}
                </TableCell>
                <TableCell className="text-right">
                  <DropdownMenu>
                    <DropdownMenuTrigger asChild>
                      <Button variant="ghost" size="icon" aria-label="User actions">
                        <MoreHorizontal className="size-4" />
                      </Button>
                    </DropdownMenuTrigger>
                    <DropdownMenuContent align="end" className="w-48">
                      <DropdownMenuItem onClick={() => onViewDetail(user)}>
                        <UserRound className="size-4" />
                        Detala bax
                      </DropdownMenuItem>
                      <DropdownMenuItem asChild>
                        <Link href={`/admin/users/${user.id}`}>
                          <ExternalLink className="size-4" />
                          Detail page
                        </Link>
                      </DropdownMenuItem>
                      <DropdownMenuItem onClick={() => onChangeRole(user)}>
                        <UserCog className="size-4" />
                        Rolu dəyiş
                      </DropdownMenuItem>
                      <DropdownMenuSeparator />
                      <DropdownMenuItem
                        variant={isBlocked ? "default" : "destructive"}
                        onClick={() => onChangeBlockStatus(user)}
                      >
                        {isBlocked ? (
                          <ShieldCheck className="size-4" />
                        ) : (
                          <ShieldAlert className="size-4" />
                        )}
                        {isBlocked ? "Bloku aç" : "Blokla"}
                      </DropdownMenuItem>
                    </DropdownMenuContent>
                  </DropdownMenu>
                </TableCell>
              </TableRow>
            )
          })}
        </TableBody>
      </Table>
    </AdminDataTable>
  )
}

function getIsBlocked(user: AdminUserListItem) {
  return Boolean(user.isBlocked ?? user.isBanned)
}

function formatDate(value?: string) {
  if (!value) {
    return "—"
  }

  return new Intl.DateTimeFormat("az-AZ", {
    dateStyle: "medium",
  }).format(new Date(value))
}
