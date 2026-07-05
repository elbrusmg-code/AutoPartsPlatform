import { clsx, type ClassValue } from "clsx"
import { twMerge } from "tailwind-merge"

export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs))
}

/**
 * Return items in insertion order, keeping only the first occurrence of each
 * id. Used to dedupe listing lists that may repeat across sections (e.g. a
 * homepage listing shown in both "Featured" and "Latest") or that infinite
 * scroll may re-append if the backend order shifts between pages.
 */
export function uniqueById<T extends { id: number | string }>(items: T[]): T[] {
  const seen = new Set<string>()
  const result: T[] = []

  for (const item of items) {
    const key = String(item.id)
    if (seen.has(key)) {
      continue
    }

    seen.add(key)
    result.push(item)
  }

  return result
}
