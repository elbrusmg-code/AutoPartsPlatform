"use client"

import Link from "next/link"
import { Menu, Search, X } from "lucide-react"
import { useState } from "react"

import { Button } from "@/components/ui/button"
import { cn } from "@/lib/utils"

const navItems = [
  { label: "Elanlar", href: "/listings" },
  { label: "Satıcılar", href: "/sellers" },
  { label: "Ehtiyat hissə sorğusu", href: "#" },
]

export function PublicHeader() {
  const [open, setOpen] = useState(false)

  return (
    <header className="sticky top-0 z-40 border-b border-slate-200 bg-white/90 backdrop-blur">
      <div className="mx-auto flex h-16 max-w-7xl items-center gap-4 px-4 sm:px-6 lg:px-8">
        <Link href="/" className="flex items-center gap-2">
          <span className="flex size-10 items-center justify-center rounded-xl bg-slate-950 text-white">
            <Search className="size-5" />
          </span>
          <span className="text-lg font-semibold tracking-normal text-slate-950">
            AvtoHissə
          </span>
        </Link>

        <nav className="ml-8 hidden items-center gap-6 text-sm font-medium text-slate-600 lg:flex">
          {navItems.map((item) => (
            <Link key={item.label} href={item.href} className="hover:text-blue-700">
              {item.label}
            </Link>
          ))}
        </nav>

        <div className="ml-auto hidden items-center gap-2 sm:flex">
          <Button asChild variant="ghost" className="text-slate-700">
            <Link href="/admin/login">Giriş</Link>
          </Button>
          <Button asChild className="bg-blue-700 text-white hover:bg-blue-800">
            <Link href="#">Elan yerləşdir</Link>
          </Button>
        </div>

        <Button
          variant="outline"
          size="icon"
          className="ml-auto sm:hidden"
          onClick={() => setOpen((value) => !value)}
          aria-label="Menyu"
        >
          {open ? <X className="size-4" /> : <Menu className="size-4" />}
        </Button>
      </div>

      <div
        className={cn(
          "border-t border-slate-200 bg-white px-4 py-4 sm:hidden",
          open ? "block" : "hidden"
        )}
      >
        <nav className="grid gap-2 text-sm font-medium text-slate-700">
          {navItems.map((item) => (
            <Link
              key={item.label}
              href={item.href}
              className="rounded-lg px-3 py-2 hover:bg-slate-50"
              onClick={() => setOpen(false)}
            >
              {item.label}
            </Link>
          ))}
          <Link
            href="/admin/login"
            className="rounded-lg px-3 py-2 hover:bg-slate-50"
            onClick={() => setOpen(false)}
          >
            Giriş
          </Link>
          <Link
            href="#"
            className="rounded-lg bg-blue-700 px-3 py-2 text-white"
            onClick={() => setOpen(false)}
          >
            Elan yerləşdir
          </Link>
        </nav>
      </div>
    </header>
  )
}
