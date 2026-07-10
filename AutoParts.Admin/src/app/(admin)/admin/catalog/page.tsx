"use client"

import Link from "next/link"
import { BookOpen, CarFront, MapPin, ArrowRight } from "lucide-react"

import { PageHeader } from "@/components/admin/page-header"

const catalogSections = [
  {
    title: "Part Catalog",
    description: "Ehtiyat hissə kateqoriyaları və alt kateqoriyalar.",
    href: "/admin/catalog/parts",
    icon: BookOpen,
  },
  {
    title: "Vehicle Catalog",
    description: "Markalar, modellər, generasiyalar, mühərrik və body kodları.",
    href: "/admin/catalog/vehicles",
    icon: CarFront,
  },
  {
    title: "Locations",
    description: "Şəhər və lokasiya datası.",
    href: "/admin/locations",
    icon: MapPin,
  },
]

export default function AdminCatalogOverviewPage() {
  return (
    <div className="space-y-6">
      <PageHeader
        title="Catalog & Data"
        description="Kataloq datası artıq hissə, avtomobil və lokasiya bölmələrinə ayrılıb."
      />

      <div className="grid gap-4 lg:grid-cols-3">
        {catalogSections.map((section) => {
          const Icon = section.icon

          return (
            <Link
              key={section.href}
              href={section.href}
              className="group rounded-xl border border-slate-200 bg-white p-5 shadow-sm shadow-slate-200/60 transition-colors hover:border-blue-200 hover:bg-blue-50"
            >
              <div className="flex items-start justify-between gap-4">
                <span className="flex size-11 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700 ring-1 ring-blue-100 group-hover:bg-white">
                  <Icon className="size-5" />
                </span>
                <ArrowRight className="size-4 shrink-0 text-slate-400 group-hover:text-blue-700" />
              </div>
              <h2 className="mt-4 text-base font-semibold text-slate-950">
                {section.title}
              </h2>
              <p className="mt-2 text-sm leading-6 text-slate-500">
                {section.description}
              </p>
            </Link>
          )
        })}
      </div>
    </div>
  )
}
