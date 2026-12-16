"use client"

import { useEffect, useMemo } from "react"
import L, { type DragEndEvent, type LeafletMouseEvent } from "leaflet"
import {
  MapContainer,
  Marker,
  TileLayer,
  useMap,
  useMapEvents,
} from "react-leaflet"

import "leaflet/dist/leaflet.css"

const BAKU_CENTER: [number, number] = [40.409264, 49.867092]

const markerIcon = L.icon({
  iconUrl: "https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon.png",
  iconRetinaUrl:
    "https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon-2x.png",
  shadowUrl: "https://unpkg.com/leaflet@1.9.4/dist/images/marker-shadow.png",
  iconSize: [25, 41],
  iconAnchor: [12, 41],
  popupAnchor: [1, -34],
  shadowSize: [41, 41],
})

type Coordinates = [number, number]

export function SellerLocationMap({
  latitude,
  longitude,
  onChange,
}: {
  latitude: string
  longitude: string
  onChange: (latitude: number, longitude: number) => void
}) {
  const position = useMemo(
    () => parseCoordinates(latitude, longitude),
    [latitude, longitude]
  )

  return (
    <div className="relative z-0 h-60 min-w-0 overflow-hidden rounded-lg border border-slate-200 sm:h-80">
      <MapContainer
        center={position ?? BAKU_CENTER}
        zoom={position ? 16 : 12}
        scrollWheelZoom
        className="h-full w-full"
      >
        <TileLayer
          attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
          url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
        />
        <MapInteraction position={position} onChange={onChange} />
      </MapContainer>
    </div>
  )
}

function MapInteraction({
  position,
  onChange,
}: {
  position: Coordinates | null
  onChange: (latitude: number, longitude: number) => void
}) {
  const map = useMap()

  useEffect(() => {
    const container = map.getContainer()
    const frame = window.requestAnimationFrame(() => map.invalidateSize(false))
    const observer = new ResizeObserver(() => map.invalidateSize(false))
    observer.observe(container)

    return () => {
      window.cancelAnimationFrame(frame)
      observer.disconnect()
    }
  }, [map])

  useEffect(() => {
    if (position) {
      map.setView(position, Math.max(map.getZoom(), 16), { animate: false })
    }
  }, [map, position])

  useMapEvents({
    click(event: LeafletMouseEvent) {
      onChange(event.latlng.lat, event.latlng.lng)
    },
  })

  if (!position) {
    return null
  }

  return (
    <Marker
      position={position}
      icon={markerIcon}
      draggable
      eventHandlers={{
        dragend(event: DragEndEvent) {
          const nextPosition = event.target.getLatLng()
          onChange(nextPosition.lat, nextPosition.lng)
        },
      }}
    />
  )
}

function parseCoordinates(latitude: string, longitude: string): Coordinates | null {
  const lat = Number(latitude.trim().replace(",", "."))
  const lng = Number(longitude.trim().replace(",", "."))

  if (
    !Number.isFinite(lat) ||
    !Number.isFinite(lng) ||
    lat < -90 ||
    lat > 90 ||
    lng < -180 ||
    lng > 180
  ) {
    return null
  }

  return [lat, lng]
}
