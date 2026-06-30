import Link from "next/link"
import { Gauge, Headphones } from "lucide-react"

import { publicText } from "@/lib/public-texts"

export function PublicFooter() {
  return (
    <footer className="border-t border-slate-200 bg-white">
      <div className="mx-auto grid max-w-7xl gap-5 px-4 py-6 sm:px-6 md:grid-cols-[1.2fr_1fr_1fr] lg:px-8">
        <div>
          <div className="flex items-center gap-2">
            <span className="flex size-8 items-center justify-center rounded-lg bg-slate-900 text-blue-300">
              <Gauge className="size-4" />
            </span>
            <h2 className="text-base font-bold text-slate-950">
              {publicText.nav.brand}
            </h2>
          </div>
          <p className="mt-2 max-w-sm text-sm leading-6 text-slate-600">
            Azərbaycanda avtomobil ehtiyat hissələri üçün elanlar, mağazalar və
            müştəri hesabı bir yerdə.
          </p>
        </div>
        <div>
          <h3 className="text-sm font-semibold text-slate-950">Sürətli keçidlər</h3>
          <div className="mt-2 grid grid-cols-2 gap-2 text-sm text-slate-600 sm:grid-cols-1">
            <Link href="/#latest-listings" className="hover:text-blue-700">
              {publicText.home.latestListings}
            </Link>
            <Link href="/listings" className="hover:text-blue-700">
              Elanlar
            </Link>
            <Link href="/sellers" className="hover:text-blue-700">
              Satıcılar
            </Link>
            <Link href="#" className="hover:text-blue-700">
              Sorğu yarat
            </Link>
          </div>
        </div>
        <div>
          <h3 className="flex items-center gap-2 text-sm font-semibold text-slate-950">
            <Headphones className="size-4 text-blue-700" />
            {publicText.common.support}
          </h3>
          <p className="mt-2 text-sm leading-6 text-slate-600">
            Hesab, elan və satıcı dəstəyi üçün əlaqə bölməsi növbəti
            mərhələlərdə əlavə ediləcək.
          </p>
        </div>
      </div>
      <div className="border-t border-slate-100 px-4 py-3 text-center text-xs text-slate-500">
        © {new Date().getFullYear()} {publicText.nav.brand}. Bütün hüquqlar qorunur.
      </div>
    </footer>
  )
}
