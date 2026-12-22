import { EOL } from "node:os"
import { Effect, Option } from "effect"
import { Commands } from "../commands"
import { Runtime } from "../../framework/runtime"

const ROUTER_DIR = "C:\\Users\\alex_\\freellmapi"
const ENV_PATH = ROUTER_DIR + "\\.env"
const ROUTER_URL = "http://127.0.0.1:3001"

const readEnv = () => {
  try {
    return require("node:fs").readFileSync(ENV_PATH, "utf8") as string
  } catch {
    return ""
  }
}

const setKey = (content: string, key: string, value: string | undefined) => {
  const filtered = content
    .split(/\r?\n/)
    .filter((line) => line.trim() && !new RegExp("^" + key + "=", "i").test(line))
  if (value !== undefined) filtered.push(key + "=" + value)
  return filtered.join("\n") + "\n"
}

const publicIP = async (proxy?: string) => {
  const response = await fetch("https://api.ipify.org", {
    ...(proxy ? { proxy } : {}),
    signal: AbortSignal.timeout(8000),
  })
  return (await response.text()).trim()
}

const restartRouter = async () => {
  const { spawn } = require("node:child_process")
  const killer = spawn("powershell", [
    "-NoProfile", "-Command",
    "Get-CimInstance Win32_Process -Filter \"Name='node.exe'\" | Where-Object { $_.CommandLine -like '*server/dist/index.js*' -and $_.CommandLine -like '*freellmapi*' } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }",
  ], { stdio: "ignore" })
  await new Promise((resolve) => killer.on("exit", resolve))
  const child = spawn("node", ["server/dist/index.js"], {
    cwd: ROUTER_DIR,
    detached: true,
    stdio: "ignore",
    windowsHide: true,
    env: { ...process.env, TMP: "D:\\tmp", TEMP: "D:\\tmp" },
  })
  child.unref()
  for (let attempt = 0; attempt < 20; attempt++) {
    try {
      const res = await fetch(ROUTER_URL + "/v1/models", { signal: AbortSignal.timeout(1000) })
      if (res.ok) return
    } catch {}
    await new Promise((resolve) => setTimeout(resolve, 400))
  }
}

export default Runtime.handler(
  Commands.commands.ip,
  Effect.fn("cli.ip")(function* (input) {
    const mode = Option.getOrUndefined(input.mode)
    const endpoint = Option.getOrUndefined(input.endpoint)
    return yield* Effect.tryPromise({
      try: async () => {
        const current = publicIP()
        if (mode === "status" || mode === undefined) {
          const env = readEnv()
          const proxy = /^PROXY_URL=(.*)$/im.exec(env)?.[1]?.trim()
          const now = await current
          process.stdout.write("Current IP: " + now + EOL)
          process.stdout.write("Outbound proxy: " + (proxy ?? "system") + EOL)
          return
        }
        if (mode === "reset") {
          const env = setKey(setKey(readEnv(), "PROXY_URL", undefined), "HTTPS_PROXY", undefined)
          require("node:fs").writeFileSync(ENV_PATH, env, "utf8")
          await restartRouter()
          process.stdout.write("Proxy reset. IP: " + (await current) + EOL)
          return
        }
        if (!endpoint) {
          process.stdout.write("Provide a proxy endpoint: vibecode ip set --endpoint socks5h://host:1080" + EOL)
          return
        }
        const before = await current
        let after: string
        try {
          after = await publicIP(endpoint)
        } catch (error) {
          process.stdout.write("Proxy check failed: " + String(error) + EOL)
          return
        }
        let env = readEnv()
        env = setKey(env, "PROXY_URL", endpoint)
        env = setKey(env, "HTTPS_PROXY", undefined)
        require("node:fs").writeFileSync(ENV_PATH, env, "utf8")
        await restartRouter()
        process.stdout.write("IP changed: " + before + " -> " + (await current) + EOL)
        process.stdout.write("Proxy: " + endpoint + EOL)
      },
      catch: (cause) => cause,
    })
  }),
)
