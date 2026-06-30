import { CircleCheck, ShieldCheck, Sparkles } from "lucide-react"

import { publicText } from "@/lib/public-texts"

type AuthShellProps = {
  eyebrow: string
  title: string
  subtitle: string
  children: React.ReactNode
  panelTitle?: string
  panelDescription?: string
  benefits?: string[]
}

export function AuthShell({
  eyebrow,
  title,
  subtitle,
  children,
  panelTitle = "AvtoHissə hesabı",
  panelDescription = "Elanları izləmək, seçilmişləri saxlamaq və satıcılarla əlaqəni bir yerdə idarə edin.",
  benefits = [],
}: AuthShellProps) {
  return (
    <section className="bg-[#f5f7fb] px-4 py-6 sm:px-6 lg:px-8">
      <div className="mx-auto grid min-h-[calc(100vh-7rem)] max-w-5xl items-center gap-6 lg:grid-cols-[0.92fr_1.08fr]">
        <aside className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm lg:p-6">
          <div className="flex items-center gap-3">
            <span className="flex size-10 items-center justify-center rounded-xl bg-blue-50 text-blue-700 ring-1 ring-blue-100">
              <ShieldCheck className="size-5" />
            </span>
            <div>
              <p className="text-xs font-bold uppercase tracking-wide text-blue-700">
                {eyebrow}
              </p>
              <h1 className="text-2xl font-bold text-slate-950 sm:text-3xl">
                {title}
              </h1>
            </div>
          </div>
          <p className="mt-4 max-w-xl text-sm leading-6 text-slate-600 sm:text-base">
            {subtitle}
          </p>

          {benefits.length > 0 ? (
            <div className="mt-5 grid gap-2">
              {benefits.map((benefit) => (
                <div
                  key={benefit}
                  className="flex items-center gap-3 rounded-lg border border-slate-100 bg-slate-50 px-3 py-2.5 text-sm font-medium text-slate-700"
                >
                  <CircleCheck className="size-4 shrink-0 text-emerald-600" />
                  {benefit}
                </div>
              ))}
            </div>
          ) : null}

          <div className="mt-5 rounded-lg border border-blue-100 bg-blue-50 px-4 py-3">
            <div className="flex items-start gap-3">
              <Sparkles className="mt-0.5 size-4 shrink-0 text-blue-700" />
              <div>
                <p className="text-sm font-bold text-slate-950">{panelTitle}</p>
                <p className="mt-1 text-sm leading-6 text-slate-600">
                  {panelDescription}
                </p>
              </div>
            </div>
          </div>
        </aside>

        <div className="mx-auto w-full max-w-[520px]">
          {children}
          <p className="mt-4 text-center text-xs text-slate-500">
            © {new Date().getFullYear()} {publicText.nav.brand}. Bütün hüquqlar qorunur.
          </p>
        </div>
      </div>
    </section>
  )
}
