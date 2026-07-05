"use client"

import { useEffect, useRef } from "react"
import { Loader2 } from "lucide-react"

import { Button } from "@/components/ui/button"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"

/**
 * Shared chunked-loading control for listing grids: a "load more" button plus
 * an optional near-bottom scroll trigger (IntersectionObserver sentinel).
 * Shows a friendly end state once every page has been loaded.
 */
export function LoadMoreControls({
  hasNextPage,
  isFetchingNextPage,
  onLoadMore,
  showEndState = false,
  autoLoadOnScroll = false,
}: {
  hasNextPage: boolean
  isFetchingNextPage: boolean
  onLoadMore: () => void
  showEndState?: boolean
  autoLoadOnScroll?: boolean
}) {
  const language = useCurrentLanguage()
  const sentinelRef = useRef<HTMLDivElement | null>(null)
  const loadRef = useRef(onLoadMore)

  useEffect(() => {
    loadRef.current = onLoadMore
  }, [onLoadMore])

  useEffect(() => {
    if (!autoLoadOnScroll || !hasNextPage || isFetchingNextPage) {
      return
    }

    const sentinel = sentinelRef.current
    if (!sentinel || typeof IntersectionObserver === "undefined") {
      return
    }

    const observer = new IntersectionObserver(
      (entries) => {
        if (entries.some((entry) => entry.isIntersecting)) {
          loadRef.current()
        }
      },
      { rootMargin: "600px 0px" }
    )

    observer.observe(sentinel)
    return () => observer.disconnect()
  }, [autoLoadOnScroll, hasNextPage, isFetchingNextPage])

  if (!hasNextPage && !isFetchingNextPage) {
    if (!showEndState) {
      return null
    }

    return (
      <p className="mt-5 text-center text-sm text-slate-400">
        {t("listings.noMoreResults", language)}
      </p>
    )
  }

  return (
    <div className="mt-5 flex justify-center">
      {autoLoadOnScroll ? <div ref={sentinelRef} aria-hidden /> : null}
      <Button
        variant="outline"
        className="h-10 min-w-48 border-blue-200 bg-white text-blue-700 hover:bg-blue-50"
        disabled={isFetchingNextPage}
        onClick={onLoadMore}
      >
        {isFetchingNextPage ? (
          <>
            <Loader2 className="size-4 animate-spin" />
            {t("listings.loadingMore", language)}
          </>
        ) : (
          t("common.loadMore", language)
        )}
      </Button>
    </div>
  )
}
