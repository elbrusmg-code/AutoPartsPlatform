import { spawn } from "node:child_process"
import net from "node:net"
import { fileURLToPath } from "node:url"
import path from "node:path"

const preferredPort = 3000
const fallbackPort = 3002

const isPreferredPortBusy = await isPortBusy(preferredPort)
const port = isPreferredPortBusy ? fallbackPort : preferredPort

if (isPreferredPortBusy) {
  console.log("Port 3000 is busy. Starting on http://localhost:3002")
} else {
  console.log("Port 3000 is available. Starting on http://localhost:3000")
}

const scriptDir = path.dirname(fileURLToPath(import.meta.url))
const nextBin = path.resolve(scriptDir, "../node_modules/next/dist/bin/next")
const child = spawn(process.execPath, [nextBin, "dev", "-p", String(port)], {
  stdio: "inherit",
  shell: false,
})

child.on("exit", (code, signal) => {
  if (signal) {
    process.kill(process.pid, signal)
    return
  }

  process.exit(code ?? 0)
})

function isPortBusy(port) {
  return new Promise((resolve) => {
    const socket = net.createConnection({ host: "localhost", port })

    socket.once("connect", () => {
      socket.end()
      resolve(true)
    })

    socket.once("error", (error) => {
      resolve(error.code !== "ECONNREFUSED")
    })
  })
}
