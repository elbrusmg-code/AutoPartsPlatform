"use client"

import { FormEvent, useState } from "react"
import { Search } from "lucide-react"
import { useRouter } from "next/navigation"

import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"

export function SearchBar() {
  const router = useRouter()
  const language = useCurrentLanguage()
  const [query, setQuery] = useState("")

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const value = query.trim()

    if (value) {
      router.push(`/listings?query=${encodeURIComponent(value)}`)
      return
    }

    router.push("/listings")
  }

  return (
    <form
      onSubmit={handleSubmit}
      className="flex flex-col gap-3 rounded-xl border border-slate-200 bg-white p-2 shadow-xl shadow-blue-950/10 sm:flex-row"
    >
      <div className="relative min-w-0 flex-1">
        <Search className="pointer-events-none absolute top-1/2 left-4 size-5 -translate-y-1/2 text-slate-400" />
        <Input
          value={query}
          onChange={(event) => setQuery(event.target.value)}
          className="h-12 border-0 bg-transparent pl-11 text-base shadow-none focus-visible:ring-0"
          placeholder={t("search.placeholder", language)}
        />
      </div>
      <Button className="h-12 rounded-xl bg-blue-700 px-7 text-white hover:bg-blue-800">
        {t("common.search", language)}
      </Button>
    </form>
  )
}
