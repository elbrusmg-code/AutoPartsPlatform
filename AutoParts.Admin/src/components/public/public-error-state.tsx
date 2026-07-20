import Link from "next/link"
import { CircleAlert, LockKeyhole, SearchX, ShieldX } from "lucide-react"

import { Button } from "@/components/ui/button"

type PublicErrorStateProps = {
  kind?: "not-found" | "forbidden" | "auth" | "error"
  title: string
  description: string
  onRetry?: () => void
}

const icons = {
  "not-found": SearchX,
  forbidden: ShieldX,
  auth: LockKeyhole,
  error: CircleAlert,
}

export function PublicErrorState({
  kind = "error",
  title,
  description,
  onRetry,
}: PublicErrorStateProps) {
  const Icon = icons[kind]

  return (
    <main className="flex min-h-[60vh] items-center bg-slate-50 px-4 py-12 sm:px-6">
      <div className="mx-auto w-full max-w-2xl text-center">
        <span className="mx-auto flex size-14 items-center justify-center rounded-lg border border-blue-100 bg-blue-50 text-blue-700">
          <Icon className="size-7" />
        </span>
        <p className="mt-5 text-sm font-bold uppercase text-blue-700">
          {kind === "not-found" ? "404" : kind === "forbidden" ? "403" : "AvtoHissə"}
        </p>
        <h1 className="mt-2 text-2xl font-semibold text-slate-950 sm:text-3xl">
          {title}
        </h1>
        <p className="mx-auto mt-3 max-w-lg text-sm leading-6 text-slate-600 sm:text-base">
          {description}
        </p>
        <div className="mt-7 flex flex-col justify-center gap-2 sm:flex-row sm:flex-wrap">
          {kind === "auth" ? (
            <>
              <Button asChild className="bg-blue-700 text-white hover:bg-blue-800">
                <Link href="/login">Daxil ol</Link>
              </Button>
              <Button asChild variant="outline">
                <Link href="/register">Qeydiyyatdan keç</Link>
              </Button>
            </>
          ) : null}
          {onRetry ? (
            <Button onClick={onRetry} className="bg-blue-700 text-white hover:bg-blue-800">
              Yenidən cəhd et
            </Button>
          ) : null}
          <Button asChild variant={kind === "auth" || onRetry ? "outline" : "default"}>
            <Link href="/">Ana səhifəyə qayıt</Link>
          </Button>
          {kind !== "auth" ? (
            <Button asChild variant="outline">
              <Link href="/listings">Elanlara bax</Link>
            </Button>
          ) : null}
        </div>
      </div>
    </main>
  )
}

export function AuthRequiredState() {
  return (
    <PublicErrorState
      kind="auth"
      title="Daxil olmaq lazımdır"
      description="Hissə sorğularına baxmaq üçün hesaba daxil olun."
    />
  )
}

export function ForbiddenState() {
  return (
    <PublicErrorState
      kind="forbidden"
      title="Giriş icazəsi yoxdur"
      description="Bu səhifəyə baxmaq üçün hesabınızın lazımi icazəsi yoxdur."
    />
  )
}
