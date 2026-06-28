import type { LucideIcon } from "lucide-react"

export function EmptyState({
  icon: Icon,
  title,
  description,
}: {
  icon: LucideIcon
  title: string
  description?: string
}) {
  return (
    <div className="flex min-h-64 flex-col items-center justify-center rounded-xl border border-dashed border-slate-200 bg-white px-6 py-10 text-center">
      <span className="flex size-12 items-center justify-center rounded-lg bg-slate-100 text-slate-500">
        <Icon className="size-5" />
      </span>
      <h3 className="mt-4 text-sm font-semibold text-slate-950">{title}</h3>
      {description ? (
        <p className="mt-1 max-w-md text-sm text-slate-500">{description}</p>
      ) : null}
    </div>
  )
}
