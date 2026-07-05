/* eslint-disable @next/next/no-img-element */
import Image from "next/image"
import type { ReactNode } from "react"

import { cn } from "@/lib/utils"
import { getApiBaseUrl } from "@/lib/runtime-config"

const localImageHosts = new Set(["localhost", "127.0.0.1"])

export function AdminImage({
  src,
  alt,
  className,
  width = 96,
  height = 96,
  placeholder,
}: {
  src?: string | null
  alt: string
  className?: string
  width?: number
  height?: number
  placeholder?: ReactNode
}) {
  const resolvedSrc = resolveImageUrl(src)

  if (!resolvedSrc) {
    return placeholder ?? <DefaultImagePlaceholder className={className} />
  }

  if (canUseNextImage(resolvedSrc)) {
    return (
      <Image
        src={resolvedSrc}
        alt={alt}
        width={width}
        height={height}
        className={cn("object-cover", className)}
        unoptimized
      />
    )
  }

  return (
    <img
      src={resolvedSrc}
      alt={alt}
      className={cn("object-cover", className)}
      loading="lazy"
    />
  )
}

function DefaultImagePlaceholder({ className }: { className?: string }) {
  return (
    <span
      className={cn(
        "flex items-center justify-center rounded-lg border border-dashed border-slate-200 bg-slate-50 text-xs text-slate-400",
        className
      )}
    >
      No image
    </span>
  )
}

function resolveImageUrl(value?: string | null) {
  if (!value?.trim()) {
    return null
  }

  if (/^https?:\/\//i.test(value)) {
    return value
  }

  const baseUrl = getApiBaseUrl()
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}

function canUseNextImage(value: string) {
  try {
    const url = new URL(value)
    return localImageHosts.has(url.hostname)
  } catch {
    return false
  }
}
