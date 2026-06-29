"use client"

import {
  CalendarDays,
  FileClock,
  FileJson,
  Globe2,
  Monitor,
  UserRound,
} from "lucide-react"
import type { LucideIcon } from "lucide-react"

import { EmptyState } from "@/components/admin/empty-state"
import { Separator } from "@/components/ui/separator"
import {
  Sheet,
  SheetContent,
  SheetDescription,
  SheetHeader,
  SheetTitle,
} from "@/components/ui/sheet"
import { formatDate } from "@/lib/format"

import type { AdminLogItem } from "../types"
import { getAction, getActor, getEntity } from "./logs-table"

export function LogDetailSheet({
  log,
  open,
  onOpenChange,
}: {
  log?: AdminLogItem | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  return (
    <Sheet open={open} onOpenChange={onOpenChange}>
      <SheetContent className="w-full overflow-y-auto sm:max-w-xl">
        <SheetHeader className="border-b border-slate-100 pr-12">
          <SheetTitle>Log detalları</SheetTitle>
          <SheetDescription>
            Admin əməliyyatı və ya audit hadisəsinin detalları.
          </SheetDescription>
        </SheetHeader>

        {log ? (
          <div className="space-y-6 p-4">
            <div className="flex items-start gap-3">
              <span className="flex size-12 shrink-0 items-center justify-center rounded-xl bg-blue-50 text-blue-700">
                <FileClock className="size-6" />
              </span>
              <div className="min-w-0 flex-1">
                <h3 className="truncate text-lg font-semibold text-slate-950">
                  {getAction(log)}
                </h3>
                <p className="mt-1 text-sm text-slate-500">
                  {log.type === "audit" ? "Audit log" : "Admin əməliyyatı"} · ID:{" "}
                  {log.id}
                </p>
              </div>
            </div>

            <Separator />

            <dl className="grid gap-3 text-sm">
              <DetailRow icon={FileJson} label="Action" value={getAction(log)} />
              <DetailRow icon={FileJson} label="Entity" value={getEntity(log)} />
              <DetailRow icon={UserRound} label="İstifadəçi/Admin" value={getActor(log)} />
              <DetailRow icon={Globe2} label="IP address" value={log.ipAddress} />
              <DetailRow icon={Monitor} label="User agent" value={log.userAgent} />
              <DetailRow
                icon={CalendarDays}
                label="Tarix"
                value={formatDate(log.createdAt)}
              />
              <DetailText label="Təsvir" value={log.description} />
              <DetailText label="Dəyişən sahələr" value={log.changedColumns} />
              <DetailBlock label="Köhnə dəyərlər" value={log.oldValues} />
              <DetailBlock label="Yeni dəyərlər" value={log.newValues} />
            </dl>
          </div>
        ) : (
          <div className="p-4">
            <EmptyState
              icon={FileClock}
              title="Log seçilməyib"
              description="Detalları görmək üçün siyahıdan log seçin."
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

function DetailBlock({
  label,
  value,
}: {
  label: string
  value?: string | null
}) {
  return (
    <div className="rounded-lg border border-slate-100 bg-slate-50 px-3 py-2">
      <dt className="text-slate-500">{label}</dt>
      <dd className="mt-2 max-h-48 overflow-auto whitespace-pre-wrap break-all text-sm font-medium text-slate-800">
        {value || "-"}
      </dd>
    </div>
  )
}
