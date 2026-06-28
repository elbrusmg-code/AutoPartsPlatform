"use client"

import { useState } from "react"
import { AlertTriangle } from "lucide-react"
import { toast } from "sonner"

import { Button } from "@/components/ui/button"
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog"
import { Label } from "@/components/ui/label"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { getApiErrorMessage } from "@/lib/api-client"

import { useUpdateAdminUserRole } from "../hooks"
import { adminUserRoles, type AdminUserListItem, type AdminUserRole } from "../types"

export function ChangeUserRoleDialog({
  user,
  open,
  onOpenChange,
}: {
  user?: AdminUserListItem | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const [pendingRole, setPendingRole] = useState<AdminUserRole | null>(null)
  const mutation = useUpdateAdminUserRole()
  const currentRole =
    adminUserRoles.find(
      (item) => item.toLowerCase() === (user?.role ?? "").toLowerCase()
    ) ?? "Customer"
  const role = pendingRole ?? currentRole
  const isElevatedRole = role === "Admin" || role === "SuperAdmin"

  async function handleSubmit() {
    if (!user?.id) {
      toast.error("İstifadəçi ID tapılmadı.")
      return
    }

    try {
      await mutation.mutateAsync({ userId: user.id, role })
      toast.success("İstifadəçi rolu yeniləndi.")
      onOpenChange(false)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Rolu dəyiş</DialogTitle>
          <DialogDescription>
            {user?.fullName || user?.email || "İstifadəçi"} üçün yeni rol seçin.
          </DialogDescription>
        </DialogHeader>

        <div className="grid gap-2">
          <Label>Yeni rol</Label>
          <Select
            value={role}
            onValueChange={(value) => setPendingRole(value as AdminUserRole)}
          >
            <SelectTrigger className="h-10 w-full">
              <SelectValue placeholder="Rol seçin" />
            </SelectTrigger>
            <SelectContent>
              {adminUserRoles.map((item) => (
                <SelectItem key={item} value={item}>
                  {item}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>

        {isElevatedRole ? (
          <div className="flex gap-2 rounded-lg border border-amber-200 bg-amber-50 p-3 text-sm text-amber-800">
            <AlertTriangle className="mt-0.5 size-4 shrink-0" />
            <p>
              Admin və SuperAdmin rolları yüksək səlahiyyət verir. Dəyişikliyi
              yalnız təsdiqlənmiş istifadəçilər üçün edin.
            </p>
          </div>
        ) : null}

        <DialogFooter>
          <Button
            type="button"
            variant="outline"
            disabled={mutation.isPending}
            onClick={() => onOpenChange(false)}
          >
            Ləğv et
          </Button>
          <Button
            type="button"
            disabled={mutation.isPending}
            onClick={handleSubmit}
          >
            {mutation.isPending ? "Yadda saxlanılır..." : "Yadda saxla"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
