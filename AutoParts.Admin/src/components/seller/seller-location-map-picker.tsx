"use client"

import dynamic from "next/dynamic"

const SellerLocationMap = dynamic(
  () =>
    import("./seller-location-map").then((module) => module.SellerLocationMap),
  {
    ssr: false,
    loading: () => (
      <div className="h-60 animate-pulse rounded-lg border border-slate-200 bg-slate-100 sm:h-80" />
    ),
  }
)

export function SellerLocationMapPicker({
  latitude,
  longitude,
  onChange,
}: {
  latitude: string
  longitude: string
  onChange: (latitude: number, longitude: number) => void
}) {
  return (
    <SellerLocationMap
      latitude={latitude}
      longitude={longitude}
      onChange={onChange}
    />
  )
}
