import { spawn } from 'node:child_process'
import { setTimeout as delay } from 'node:timers/promises'
import { dirname, resolve } from 'node:path'
import { fileURLToPath } from 'node:url'
import { loadEnv } from 'vite'

const clientDirectory = resolve(dirname(fileURLToPath(import.meta.url)), '..')
const apiDirectory = resolve(clientDirectory, '..', 'server', 'Inventory.API')
const clientEnv = loadEnv('development', clientDirectory, '')
const configuredApiUrl = clientEnv.VITE_API_BASE_URL
const apiOrigin = clientEnv.VITE_API_PROXY_TARGET
  || (configuredApiUrl?.startsWith('http')
    ? new URL(configuredApiUrl).origin
    : 'http://127.0.0.1:5260')
const apiUrl = new URL('/openapi/v1.json', apiOrigin).href
const viteUrl = 'http://127.0.0.1:5173/@vite/client'
const viteEntry = resolve(clientDirectory, 'node_modules', 'vite', 'bin', 'vite.js')
const managedProcesses = []
let shuttingDown = false

function stopAll(exitCode = 0) {
  if (shuttingDown) return
  shuttingDown = true
  process.exitCode = exitCode

  for (const child of managedProcesses) {
    if (child && child.exitCode === null && child.signalCode === null) {
      child.kill('SIGTERM')
    }
  }
}

function monitor(child, name) {
  managedProcesses.push(child)
  child.on('error', (error) => {
    console.error(`Failed to start ${name}: ${error.message}`)
    stopAll(1)
  })
  child.on('exit', (code, signal) => {
    if (!shuttingDown) {
      console.error(`${name} exited (${signal ?? code ?? 'unknown status'}).`)
      stopAll(code ?? 1)
    }
  })
}

async function apiIsAvailable() {
  try {
    const response = await fetch(apiUrl, { signal: AbortSignal.timeout(1000) })
    await response.arrayBuffer()
    return response.ok
  } catch {
    return false
  }
}

async function viteIsAvailable() {
  try {
    const response = await fetch(viteUrl, { signal: AbortSignal.timeout(1000) })
    await response.arrayBuffer()
    return response.ok
  } catch {
    return false
  }
}

async function waitForApi(apiProcess) {
  const startedAt = Date.now()
  while (Date.now() - startedAt < 120_000) {
    if (await apiIsAvailable()) return
    if (apiProcess.exitCode !== null || apiProcess.signalCode !== null) {
      throw new Error('Inventory.API stopped before it became available.')
    }
    await delay(500)
  }

  throw new Error('Inventory.API did not become available on port 5260 within 120 seconds.')
}

async function start() {
  if (await apiIsAvailable()) {
    console.log('Inventory.API is already running on port 5260.')
  } else {
    console.log('Starting Inventory.API on port 5260...')
    const apiProcess = spawn(
      'dotnet',
      ['run', '--project', 'Inventory.API.csproj', '--launch-profile', 'http'],
      {
        cwd: apiDirectory,
        env: {
          ...process.env,
          ASPNETCORE_URLS: 'http://0.0.0.0:5260',
          DOTNET_USE_POLLING_FILE_WATCHER: '1',
        },
        stdio: 'inherit',
      },
    )
    monitor(apiProcess, 'Inventory.API')
    await waitForApi(apiProcess)
    console.log('Inventory.API is ready.')
  }

  if (shuttingDown) return

  if (await viteIsAvailable()) {
    console.log('Vite is already running on port 5173; reusing the existing frontend.')
    return
  }

  const viteProcess = spawn(process.execPath, [viteEntry, ...process.argv.slice(2)], {
    cwd: clientDirectory,
    stdio: 'inherit',
  })
  monitor(viteProcess, 'Vite')
}

process.once('SIGINT', () => stopAll(130))
process.once('SIGTERM', () => stopAll(143))

start().catch((error) => {
  console.error(error instanceof Error ? error.message : error)
  stopAll(1)
})
