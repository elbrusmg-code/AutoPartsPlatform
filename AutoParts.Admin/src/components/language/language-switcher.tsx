"use client"

import { Languages } from "lucide-react"

import {
  compactLanguageLabels,
  languageLabels,
  supportedLanguages,
} from "@/features/language/constants"
import { useCurrentLanguage, useSetLanguage } from "@/features/language/hooks"
import { cn } from "@/lib/utils"

export function LanguageSwitcher({ compact = false }: { compact?: boolean }) {
  const language = useCurrentLanguage()
  const setLanguage = useSetLanguage()

  return (
    <div
      className={cn(
        "flex w-fit max-w-full items-center gap-1 rounded-md border border-slate-200 bg-slate-50 p-0.5 text-[11px] font-bold text-slate-500",
        compact && "mb-2"
      )}
      aria-label="Language selection"
    >
      {!compact ? <Languages className="ml-1 size-3.5 shrink-0 text-slate-400" /> : null}
      {supportedLanguages.map((item) => (
        <button
          key={item}
          type="button"
          className={cn(
            "h-7 min-w-8 whitespace-nowrap rounded px-2 transition",
            item === language
              ? "bg-white text-blue-700 shadow-sm"
              : "hover:bg-white hover:text-slate-800"
          )}
          onClick={() => setLanguage(item)}
          title={languageLabels[item]}
          aria-pressed={item === language}
        >
          {compactLanguageLabels[item]}
        </button>
      ))}
    </div>
  )
}
