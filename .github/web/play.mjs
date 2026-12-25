import { chromium } from "playwright";
import { createServer } from "node:http";
import { readFile, mkdir, writeFile } from "node:fs/promises";
import { extname, join, normalize } from "node:path";

const [root, out, mode, flavor] = process.argv.slice(2);
const api = "http://127.0.0.1:8080";
const types = { ".html": "text/html", ".js": "text/javascript", ".wasm": "application/wasm" };
await mkdir(out, { recursive: true });
createServer(async (request, response) => {
  try {
    const path = normalize(new URL(request.url, "http://x").pathname);
    const body = await readFile(join(root, path === "/" ? "index.html" : path));
    response.writeHead(200, { "content-type": types[extname(path)] ?? (path === "/" ? "text/html" : "application/octet-stream") });
    response.end(body);
  } catch {
    response.writeHead(404).end();
  }
}).listen(9000);

const world = (await (await fetch(`${api}/api/worlds?name=city&template=city`, { method: "POST", body: "" })).json()).id;
const themes = (await (await fetch(`${api}/api/content?client=3.5.25`)).json()).themesVersion;
const session = `${api}/session?` + new URLSearchParams({ mode, world, client: "3.5.25", unity: "6000.2.7f2", transport: "ws", patches: "world-switch,teleport,camera" + (themes ? ",themes" : ""), ...(themes && { themes }) });
const browser = await chromium.launch({ args: ["--use-gl=angle", "--use-angle=swiftshader", "--enable-unsafe-swiftshader", "--ignore-gpu-blocklist"] });
const page = await browser.newPage({ viewport: { width: 940, height: 482 } });
const log = [];
page.on("console", message => message.text().includes("AudioContext") || log.push(`[${message.type()}] ${message.text()}`));
page.on("pageerror", error => log.push(`[pageerror] ${error.stack ?? error}`));
page.on("requestfailed", request => log.push(`[failed] ${request.url()} ${request.failure()?.errorText}`));
page.on("response", response => { if (response.status() >= 400) log.push(`[${response.status()}] ${response.url()}`); });
page.on("dialog", dialog => { log.push(`[dialog] ${dialog.message()}`); dialog.dismiss(); });
page.on("websocket", socket => {
  log.push(`[socket] ${socket.url()}`);
  socket.on("close", () => log.push("[socket] closed"));
});
await page.goto("http://127.0.0.1:9000/?" + new URLSearchParams({ session }));

const shot = async name => {
  await page.screenshot({ path: join(out, name + ".png"), timeout: 60000 }).catch(error => log.push("[shot] " + error.message));
};
let ready = false;
for (let i = 0; i < 48 && !ready; i++) {
  await page.waitForTimeout(5000);
  if (i % 6 === 5) await shot("load-" + String(i + 1).padStart(2, "0"));
  ready = /actor ready|synchronize finished/.test(await readFile("server.log", "utf8").catch(() => ""));
}
await page.waitForTimeout(20000);
await shot("ready");
if (mode === "play") {
  await page.mouse.click(470, 179);
  await page.waitForTimeout(10000);
  await shot("clicked");
  await page.mouse.move(560, 230, { steps: 10 });
  await page.waitForTimeout(1000);
  await shot("looked");
}
await page.keyboard.down("w");
await page.waitForTimeout(3000);
await page.keyboard.up("w");
await shot("walk");
await page.keyboard.press("Space");
await page.waitForTimeout(300);
await shot("jump");
const step = async (name, action, wait = 2500) => {
  log.push(`[step] ${name}`);
  await action();
  await page.waitForTimeout(wait);
  await shot(name);
};
const type = async text => {
  await page.keyboard.press("Enter");
  await page.waitForTimeout(700);
  await page.keyboard.type(text, { delay: 120 });
  await page.waitForTimeout(300);
  await page.keyboard.press("Enter");
};
if (mode === "play") {
  await step("chat", () => type("hello web"));
  await step("menu", () => page.evaluate(() => document.exitPointerLock()), 3000);
  await step("script-click", () => page.mouse.click(132, 163, { delay: 150 }));
  await step("settings", () => page.mouse.click(470, 199, { delay: 100 }));
  await step("settings-closed", () => page.keyboard.press("Escape"));
  await step("respawn", () => page.mouse.click(470, 320, { delay: 100 }), 1500);
  await step("respawned", async () => {}, 8000);
} else {
  const close = name => step(name, () => page.mouse.click(918, 18, { delay: 100 }), 2500);
  await step("inventory", () => page.mouse.click(913, 287, { delay: 100 }), 6000);
  await step("item", () => page.mouse.click(400, 180, { delay: 100 }), 4000);
  await step("placed", () => page.mouse.click(400, 400, { delay: 100 }), 4000);
  await step("deselected", () => page.keyboard.press("Escape"));
  await step("shop", () => page.mouse.click(913, 194, { delay: 100 }), 6000);
  await close("shop-closed");
  await step("world", () => page.mouse.click(913, 240, { delay: 100 }), 6000);
  await close("world-closed");
  await step("model", () => page.mouse.click(913, 334, { delay: 100 }), 6000);
  await step("cube", () => page.mouse.click(470, 260, { delay: 100 }), 2000);
  await step("model-left", () => page.keyboard.press("Escape"), 4000);
  await step("played", () => page.mouse.click(917, 22, { delay: 100 }), 8000);
}
const scripts = log.some(line => line.includes("from server") && line.includes("util"));
await writeFile(join(out, "client.log"), log.join("\n"));
await browser.close();
console.log(JSON.stringify({ flavor, mode, ready, scripts, lines: log.length }));
process.exit(ready ? 0 : 1);
