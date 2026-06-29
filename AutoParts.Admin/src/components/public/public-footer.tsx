import Link from "next/link"

export function PublicFooter() {
  return (
    <footer className="border-t border-slate-200 bg-white">
      <div className="mx-auto grid max-w-7xl gap-8 px-4 py-10 sm:px-6 md:grid-cols-3 lg:px-8">
        <div>
          <h2 className="text-lg font-semibold text-slate-950">AvtoHissə</h2>
          <p className="mt-3 max-w-sm text-sm leading-6 text-slate-600">
            Azərbaycanda avtomobil ehtiyat hissələri üçün müasir elan və satıcı
            platforması.
          </p>
        </div>
        <div>
          <h3 className="text-sm font-semibold text-slate-950">Sürətli keçidlər</h3>
          <div className="mt-3 grid gap-2 text-sm text-slate-600">
            <Link href="#latest-listings" className="hover:text-blue-700">
              Son elanlar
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
          <h3 className="text-sm font-semibold text-slate-950">Dəstək</h3>
          <p className="mt-3 text-sm leading-6 text-slate-600">
            Suallar və hesab dəstəyi üçün müvəqqəti əlaqə bölməsi növbəti
            mərhələlərdə əlavə ediləcək.
          </p>
        </div>
      </div>
      <div className="border-t border-slate-100 px-4 py-4 text-center text-xs text-slate-500">
        © {new Date().getFullYear()} AvtoHissə. Bütün hüquqlar qorunur.
      </div>
    </footer>
  )
}
