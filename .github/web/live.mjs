import { chromium, webkit } from "playwright";
import { createServer } from "node:http";
import { readFile, mkdir, writeFile } from "node:fs/promises";
import { extname, join, normalize } from "node:path";
import { spawn } from "node:child_process";
import { randomUUID } from "node:crypto";
import { createWriteStream } from "node:fs";

const [root, out, server] = process.argv.slice(2);
const types = { ".html": "text/html", ".js": "text/javascript", ".wasm": "application/wasm" };
await mkdir(out, { recursive: true });
createServer(async (request, response) => {
  const path = normalize(new URL(request.url, "http://x").pathname);
  const body = await readFile(join(root, path === "/" ? "index.html" : path)).catch(() => null);
  response.writeHead(body ? 200 : 404, { "content-type": path === "/" ? "text/html" : types[extname(path)] ?? "application/octet-stream" });
  response.end(body);
}).listen(9000);

const content = await (await fetch(`${server}/api/content?client=3.5.25`)).json();
const session = `${server}/session?` + new URLSearchParams({
  mode: "play", client: "3.5.25", unity: "6000.2.7f2", name: process.env.BROWSER === "webkit" ? "websafari" : process.env.PHONE === "1" ? "webphone" : "webtest", key: randomUUID().replaceAll("-", ""),
  patches: "world-switch,teleport,camera" + (content.themesVersion ? ",themes" : ""), ...(content.themesVersion && { themes: content.themesVersion }),
});
const first = await (await fetch(session)).json();
const bridge = spawn("node", [".github/web/bridge.mjs", "9100", first.serverIP.replace(/^ws:\/\//, "")]);
const bridgeLog = createWriteStream(join(out, "bridge.log"));
bridge.stdout.pipe(bridgeLog);
bridge.stderr.pipe(bridgeLog);

const safari = process.env.BROWSER === "webkit";
const browser = safari ? await webkit.launch() : await chromium.launch({ args: ["--use-gl=angle", "--use-angle=swiftshader", "--enable-unsafe-swiftshader", "--ignore-gpu-blocklist"] });
const phone = process.env.PHONE === "1";
const page = await browser.newPage(phone
  ? safari ? { viewport: { width: 744, height: 310 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1.5, userAgent: "Mozilla/5.0 (iPhone; CPU iPhone OS 18_5 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/18.5 Mobile/15E148 Safari/604.1" }
  : { viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1.5, userAgent: "Mozilla/5.0 (Linux; Android 14; Pixel 8) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.0.0 Mobile Safari/537.36" }
  : { viewport: { width: 940, height: 482 } });
const log = [];
page.on("console", message => message.text().includes("AudioContext") || log.push(`[${message.type()}] ${message.text()}`));
page.on("pageerror", error => log.push(`[pageerror] ${error.stack ?? error}`));
page.on("requestfailed", request => log.push(`[failed] ${request.url()} ${request.failure()?.errorText}`));
page.on("response", response => { if (response.status() >= 400) log.push(`[${response.status()}] ${response.url()}`); });
page.on("websocket", socket => {
  log.push(`[socket] ${socket.url()}`);
  socket.on("close", () => log.push("[socket] closed"));
});
await page.route(/\/bundles-[^/]+\//, (route, request) => {
  const url = request.url();
  return url.includes("-webgl/") ? route.continue() : route.fulfill({ status: 302, headers: { location: url.replace(/(\/bundles-[^/]+)\//, "$1-webgl/"), "access-control-allow-origin": "*" } });
});
await page.addInitScript({ path: ".github/web/probe.js" });
await page.goto(`http://${phone ? "game.test" : "127.0.0.1"}:9000/?` + new URLSearchParams({ session, bridge: "ws://127.0.0.1:9100", ...(phone && { touch: 1 }) }));
const shot = name => page.screenshot({ path: join(out, name + ".png"), timeout: 60000 }).catch(error => log.push("[shot] " + error.message));
async function finish() {
  await writeFile(join(out, "client.log"), log.join("\n"));
  await browser.close();
  bridge.kill();
  const text = log.join("\n");
  const entered = text.includes("Activating Culling") && !/RuntimeError|halted/.test(text);
  console.log(JSON.stringify({ server, entered, exceptions: (text.match(/Exception: /g) ?? []).length, lines: log.length }));
  process.exit(entered ? 0 : 1);
}
for (let i = 1; i <= 8; i++) {
  await page.waitForTimeout(12000);
  await shot("load-" + i);
}
if (safari) {
  await shot("lobby");
  await page.touchscreen.tap(372, 100);
  await page.waitForTimeout(12000);
  await shot("playing");
  await finish();
}
if (phone) {
  const touches = await page.context().newCDPSession(page);
  log.push("[page] " + await page.evaluate(() => `${innerWidth}x${innerHeight}`));
  const send = (type, ...points) => touches.send("Input.dispatchTouchEvent", { type, touchPoints: points.map(([x, y], id) => ({ x, y, id })) });
  const tap = async (x, y, hold = 250) => { await send("touchStart", [x, y]); await page.waitForTimeout(hold); await send("touchEnd"); await page.waitForTimeout(3000); };
  await shot("lobby");
  await (server.includes("garden") ? tap(422, 145) : tap(783, 345));
  await page.waitForTimeout(9000);
  await shot("playing");
  await touches.send("Profiler.enable");
  await touches.send("Profiler.start");
  await page.waitForTimeout(15000);
  await writeFile(join(out, "cpu.json"), JSON.stringify((await touches.send("Profiler.stop")).profile));
  if (server.includes("garden")) {
    await tap(785, 135, 100);
    await page.waitForTimeout(4000);
    await shot("label");
    await tap(785, 111, 100);
    await page.waitForTimeout(4000);
    await shot("plot");
  }
  await send("touchStart", [110, 290]);
  for (let i = 1; i <= 10; i++) { await send("touchMove", [110, 290 - i * 6]); await page.waitForTimeout(100); }
  await page.waitForTimeout(3000);
  await shot("walked");
  await send("touchStart", [110, 230], [500, 200]);
  for (let i = 1; i <= 15; i++) { await send("touchMove", [110, 230], [500 + i * 12, 200]); await page.waitForTimeout(60); }
  await shot("turned");
  await send("touchEnd");
  await page.waitForTimeout(1500);
  await send("touchStart", [754, 303]);
  await page.waitForTimeout(400);
  await shot("jump");
  await send("touchEnd");
  await tap(274, 182);
  await shot("keys");
  await tap(292, 236);
  await shot("key");
  if (server.includes("garden")) {
    await tap(667, 227);
    await shot("shop");
    await send("touchStart", [422, 260]);
    for (let i = 1; i <= 12; i++) { await send("touchMove", [422, 260 - i * 10]); await page.waitForTimeout(100); }
    await send("touchEnd");
    await page.waitForTimeout(1500);
    await shot("scrolled");
    await tap(20, 200);
    await shot("closed");
  }
  await (server.includes("garden") ? tap(422, 100) : tap(422, 60));
  await tap(274, 130);
  await shot("typing");
  if (await page.evaluate(() => document.activeElement?.tagName === "INPUT")) {
    await page.keyboard.type("/c", { delay: 80 });
    await page.keyboard.press("Enter");
    await page.waitForTimeout(3000);
    log.push("[chat] sent");
  } else log.push("[chat] input did not open");
  await shot("chat");
  await tap(274, 78);
  await shot("menu");
  if (server.includes("garden")) {
    await tap(422, 178);
    await shot("settings");
  }
  await finish();
}
await page.mouse.click(470, 179);
await page.waitForTimeout(12000);
await shot("playing");
await page.keyboard.down("w");
await page.waitForTimeout(3000);
await page.keyboard.up("w");
await shot("walked");
await page.waitForTimeout(15000);
await shot("later");
if (server.includes("garden")) {
  await page.keyboard.press("c", { delay: 200 });
  await page.waitForTimeout(4000);
  await shot("shop");
  await page.keyboard.press("c", { delay: 200 });
} else {
  await page.mouse.click(560, 132, { delay: 400 });
  await page.waitForTimeout(4000);
  await shot("face");
  await page.mouse.move(860, 425);
  await page.waitForTimeout(500);
  await page.mouse.click(870, 432, { delay: 400 });
  await page.waitForTimeout(10000);
  await shot("character");
}
await page.waitForTimeout(3000);
await page.keyboard.down("w");
await page.waitForTimeout(3000);
await page.keyboard.up("w");
await shot("after");
await finish();
