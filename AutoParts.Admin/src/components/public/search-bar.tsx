"use client"

import { useRouter } from "next/navigation"
import { Search } from "lucide-react"
import { FormEvent, useState } from "react"

import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"

export function SearchBar() {
  const router = useRouter()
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
      className="flex flex-col gap-3 rounded-2xl border border-slate-200 bg-white p-2 shadow-lg shadow-slate-200/70 sm:flex-row"
    >
      <div className="relative min-w-0 flex-1">
        <Search className="pointer-events-none absolute left-4 top-1/2 size-5 -translate-y-1/2 text-slate-400" />
        <Input
          value={query}
          onChange={(event) => setQuery(event.target.value)}
          className="h-12 border-0 bg-transparent pl-11 text-base shadow-none focus-visible:ring-0"
          placeholder="Məsələn: BMW F30 fara, Prius batareya, W211 radiator"
        />
      </div>
      <Button className="h-12 rounded-xl bg-blue-700 px-7 text-white hover:bg-blue-800">
        Axtar
      </Button>
    </form>
  )
}
