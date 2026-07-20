"use client"

import { useEffect } from "react"

import { PublicErrorState } from "@/components/public/public-error-state"
import { PublicShell } from "@/components/public/public-shell"

export default function ErrorPage({
  error,
  reset,
}: {
  error: Error & { digest?: string }
  reset: () => void
}) {
  useEffect(() => {
    console.error(error)
  }, [error])

  return (
    <PublicShell>
      <PublicErrorState
        title="Nəsə xəta baş verdi"
        description="Səhifəni yükləmək mümkün olmadı. Bir az sonra yenidən cəhd edin."
        onRetry={reset}
      />
    </PublicShell>
  )
}
