import type { ReactNode } from "react"

import { Card } from "@/components/ui/card"
import { cn } from "@/lib/utils"

export function AdminDataTable({
  children,
  className,
}: {
  children: ReactNode
  className?: string
}) {
  return (
    <Card
      className={cn(
        "overflow-hidden border-slate-200 bg-white py-0 shadow-sm shadow-slate-200/60",
        className
      )}
    >
      {children}
    </Card>
  )
}
