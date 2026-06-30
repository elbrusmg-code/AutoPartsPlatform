"use client"

import { useState } from "react"
import { useQueryClient } from "@tanstack/react-query"
import { Heart } from "lucide-react"
import { useRouter } from "next/navigation"
import { toast } from "sonner"

import { Button } from "@/components/ui/button"
import {
  useAddFavorite,
  useFavoriteStatus,
  useRemoveFavorite,
} from "@/features/customer-favorites/hooks"
import { useHasAccessToken } from "@/features/public-auth/hooks"
import { publicText } from "@/lib/public-texts"
import { cn } from "@/lib/utils"

type FavoriteButtonProps = {
  listingId?: number | null
  initialIsFavorite?: boolean
  checkStatus?: boolean
  className?: string
  compact?: boolean
  onFavoriteChange?: (isFavorite: boolean) => void
}

export function FavoriteButton({
  listingId,
  initialIsFavorite = false,
  checkStatus = false,
  className,
  compact = false,
  onFavoriteChange,
}: FavoriteButtonProps) {
  const router = useRouter()
  const queryClient = useQueryClient()
  const hasToken = useHasAccessToken()
  const [favoriteOverride, setFavoriteOverride] = useState<boolean | null>(null)
  const favoriteStatus = useFavoriteStatus(
    listingId ?? undefined,
    hasToken && checkStatus
  )
  const addFavorite = useAddFavorite()
  const removeFavorite = useRemoveFavorite()
  const isPending = addFavorite.isPending || removeFavorite.isPending
  const isFavorite =
    favoriteOverride ??
    favoriteStatus.data?.isFavorite ??
    initialIsFavorite

  async function handleClick() {
    if (!listingId) {
      return
    }

    if (!hasToken) {
      toast.info(publicText.auth.loginRequired)
      router.push(`/login?returnUrl=${encodeURIComponent(getCurrentRelativeUrl())}`)
      return
    }

    const previousValue = isFavorite
    const nextValue = !previousValue
    setFavoriteOverride(nextValue)
    onFavoriteChange?.(nextValue)

    try {
      if (nextValue) {
        await addFavorite.mutateAsync(listingId)
        toast.success(publicText.favorites.added)
      } else {
        await removeFavorite.mutateAsync(listingId)
        toast.success(publicText.favorites.removed)
      }

      await Promise.all([
        queryClient.invalidateQueries({ queryKey: ["customer-favorites"] }),
        queryClient.invalidateQueries({ queryKey: ["public-listings"] }),
      ])
    } catch {
      setFavoriteOverride(previousValue)
      onFavoriteChange?.(previousValue)
      toast.error(publicText.common.operationFailed)
    }
  }

  return (
    <Button
      type="button"
      variant={isFavorite ? "default" : "outline"}
      size={compact ? "icon" : "default"}
      className={cn(
        compact
          ? "size-9 rounded-full border-slate-200 bg-white/95 text-slate-700 shadow-sm hover:bg-white hover:text-red-700"
          : "h-11",
        isFavorite &&
          "border-rose-600 bg-rose-600 text-white hover:bg-rose-700",
        className
      )}
      onClick={handleClick}
      disabled={!listingId || isPending}
      aria-label={isFavorite ? publicText.favorites.remove : publicText.favorites.add}
    >
      <Heart className={cn("size-4", isFavorite && "fill-current")} />
      {compact ? null : (
        <span>
          {isFavorite ? publicText.favorites.remove : publicText.favorites.add}
        </span>
      )}
    </Button>
  )
}

function getCurrentRelativeUrl() {
  if (typeof window === "undefined") {
    return "/"
  }

  return `${window.location.pathname}${window.location.search}${window.location.hash}`
}
