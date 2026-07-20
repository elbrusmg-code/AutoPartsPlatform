"use client"
import Link from "next/link"
import { Gauge, Headphones } from "lucide-react"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import type { PublicPlatformSettings } from "@/features/platform-settings/types"

export function PublicFooter({ settings }: { settings?: PublicPlatformSettings }) {
  const language = useCurrentLanguage()
  const contact = settings?.contact
  return <footer className="border-t border-slate-200 bg-white"><div className="mx-auto grid max-w-7xl gap-5 px-4 py-6 sm:px-6 md:grid-cols-[1.2fr_1fr_1fr] lg:px-8"><div><div className="flex items-center gap-2"><span className="flex size-8 items-center justify-center rounded-lg bg-slate-950 text-blue-300"><Gauge className="size-4"/></span><h2 className="text-base font-bold">{settings?.site.name || "AvtoHissə"}</h2></div><p className="mt-2 max-w-sm text-sm leading-6 text-slate-600">{settings?.site.description || t("footer.description", language)}</p></div><div><h3 className="text-sm font-semibold">{t("footer.quickLinks", language)}</h3><div className="mt-2 grid gap-2 text-sm text-slate-600"><Link href="/listings">{t("nav.listings", language)}</Link><Link href="/sellers">{t("nav.sellers", language)}</Link><Link href="/requests/create">{t("nav.createRequest", language)}</Link></div></div><div><h3 className="flex items-center gap-2 text-sm font-semibold"><Headphones className="size-4 text-blue-700"/>{t("footer.support", language)}</h3><div className="mt-2 space-y-1 text-sm text-slate-600">{contact?.supportEmail ? <a className="block" href={`mailto:${contact.supportEmail}`}>{contact.supportEmail}</a> : null}{contact?.phone ? <a className="block" href={`tel:${contact.phone}`}>{contact.phone}</a> : null}{contact?.whatsapp ? <a className="block" href={contact.whatsapp} rel="noreferrer" target="_blank">WhatsApp</a> : null}{contact?.address ? <p>{contact.address}</p> : null}{contact?.workingHours ? <p>{contact.workingHours}</p> : null}</div></div></div><div className="border-t px-4 py-3 text-center text-xs text-slate-500">© {new Date().getFullYear()} {settings?.site.name || "AvtoHissə"}. {t("footer.copyright", language)}</div></footer>
}
