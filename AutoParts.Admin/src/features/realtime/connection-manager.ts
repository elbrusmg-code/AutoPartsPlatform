"use client"

import type { HubConnection } from "@microsoft/signalr"

const activeConnections = new Set<HubConnection>()

export function registerRealtimeConnection(connection: HubConnection) {
  activeConnections.add(connection)

  return () => {
    activeConnections.delete(connection)
  }
}

export async function stopAllRealtimeConnections() {
  const connections = Array.from(activeConnections)
  activeConnections.clear()

  await Promise.allSettled(connections.map((connection) => connection.stop()))
}
