import { PublicErrorState } from "@/components/public/public-error-state"
import { PublicShell } from "@/components/public/public-shell"

export default function NotFound() {
  return (
    <PublicShell>
      <PublicErrorState
        kind="not-found"
        title="Səhifə tapılmadı"
        description="Axtardığınız səhifə silinmiş, köçürülmüş və ya ünvanı səhv yazılmış ola bilər."
      />
    </PublicShell>
  )
}
