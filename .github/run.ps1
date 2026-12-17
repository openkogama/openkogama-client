param([string]$Server, [string]$Build, [string]$Out, [string]$Mode = "play", [string]$Template = "city", [int]$Timeout = 120, [int]$Width = 1280, [int]$Height = 720, [int]$Shots = 4, [switch]$Original)
$ErrorActionPreference = "Stop"
$Server = (Resolve-Path $Server).Path
New-Item -ItemType Directory -Force $Out | Out-Null
$Out = (Resolve-Path $Out).Path

Add-Type -ReferencedAssemblies System.Drawing @"
using System; using System.Runtime.InteropServices; using System.Drawing; using System.Drawing.Drawing2D; using System.Drawing.Imaging;
public static class Shot {
  [DllImport("user32.dll")] static extern bool PrintWindow(IntPtr h, IntPtr dc, uint f);
  [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr h, ref POINT p);
  [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint f);
  [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
  [DllImport("user32.dll")] static extern bool AdjustWindowRect(ref RECT r, int style, bool menu);
  [DllImport("user32.dll")] static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] static extern void mouse_event(uint flags, int dx, int dy, uint data, UIntPtr extra);
  [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
  [DllImport("user32.dll")] static extern uint MapVirtualKey(uint code, uint type);
  public static bool AllowScreen;
  public static void Key(IntPtr h, byte vk, int hold) {
    SetForegroundWindow(h); System.Threading.Thread.Sleep(200);
    byte sc = (byte)MapVirtualKey(vk, 0);
    keybd_event(vk, sc, 0, UIntPtr.Zero); System.Threading.Thread.Sleep(hold); keybd_event(vk, sc, 2, UIntPtr.Zero);
  }
  public static void Click(IntPtr h, int x, int y) {
    var p = new POINT { X = x, Y = y }; ClientToScreen(h, ref p);
    SetForegroundWindow(h); System.Threading.Thread.Sleep(300);
    SetCursorPos(p.X, p.Y); System.Threading.Thread.Sleep(200);
    mouse_event(0x0002, 0, 0, 0, UIntPtr.Zero); System.Threading.Thread.Sleep(80); mouse_event(0x0004, 0, 0, 0, UIntPtr.Zero);
  }
  public static int[] LightButton(Bitmap b) {
    int x = b.Width / 2 - b.Width / 20, start = -1;
    for (int y = b.Height / 8; y < b.Height * 7 / 8; y++) {
      var c = b.GetPixel(x, y);
      bool light = c.R > 200 && c.G > 200 && c.B > 190 && Math.Abs(c.R - c.B) < 30;
      if (light && start < 0) start = y;
      if (!light && start >= 0) { if (y - start > b.Height / 40) return new[] { x, (start + y) / 2 }; start = -1; }
    }
    return null;
  }
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
  [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }
  public static void Size(IntPtr h, int w, int hh) {
    var r = new RECT { L = 0, T = 0, R = w, B = hh };
    AdjustWindowRect(ref r, GetWindowLong(h, -16), false);
    SetWindowPos(h, IntPtr.Zero, 0, 0, r.R - r.L, r.B - r.T, 0x0004 | 0x0010);
  }
  public static bool Blank(Bitmap b) {
    Color first = b.GetPixel(0, 0); int dark = 0, total = 0, same = 0;
    for (int y = 0; y < b.Height; y += 23) for (int x = 0; x < b.Width; x += 23) {
      var c = b.GetPixel(x, y); total++;
      if (c.R + c.G + c.B < 30) dark++;
      if (Math.Abs(c.R - first.R) + Math.Abs(c.G - first.G) + Math.Abs(c.B - first.B) < 12) same++;
    }
    return dark * 10 > total * 9 || same * 100 > total * 99;
  }
  public static Bitmap Capture(IntPtr h) {
    RECT r; GetClientRect(h, out r); int w = r.R - r.L, hh = r.B - r.T;
    var b = new Bitmap(w, hh);
    using (var g = Graphics.FromImage(b)) { var dc = g.GetHdc(); PrintWindow(h, dc, 3); g.ReleaseHdc(dc); }
    if (!Blank(b) || !AllowScreen) return b;
    var p = new POINT(); ClientToScreen(h, ref p);
    using (var g = Graphics.FromImage(b)) g.CopyFromScreen(p.X, p.Y, 0, 0, new Size(w, hh));
    return b;
  }
  public static void Save(Bitmap b, int w, int hh, string path) {
    using (var o = new Bitmap(w, hh)) {
      using (var g = Graphics.FromImage(o)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.DrawImage(b, 0, 0, w, hh); }
      o.Save(path, ImageFormat.Png);
    }
  }
}
"@

[Shot]::AllowScreen = $true
Add-Type -AssemblyName System.Windows.Forms
$agent = @{ "User-Agent" = "openkogama-client" }
$entry = (Invoke-RestMethod "https://cdn.openkogama.org/versions.json" -Headers $agent).versions | Where-Object { $_.version -eq "3.5.25" } | Select-Object -First 1
$work = Join-Path $env:RUNNER_TEMP "play"
New-Item -ItemType Directory -Force $work | Out-Null
$zip = Join-Path $work "client.zip"
Invoke-WebRequest ($entry.urls | Select-Object -First 1) -OutFile $zip -Headers $agent
if ((Get-FileHash $zip -Algorithm SHA256).Hash -ne $entry.sha256.ToUpper()) { throw "sha256 mismatch" }
$client = Join-Path $work "client"
Expand-Archive $zip $client
$exe = Get-ChildItem $client -Recurse -Filter kogama.exe | Select-Object -First 1
Get-ChildItem $client -Recurse -File | ForEach-Object { "{0,10} {1}" -f $_.Length, $_.FullName.Substring($client.Length) } | Set-Content (Join-Path $Out "original.txt")
if (-not $Original) {
    $served = Join-Path $Server "scripts\served"
    New-Item -ItemType Directory -Force $served | Out-Null
    Set-Content -Path (Join-Path $served "main.lua") -Encoding UTF8 -Value 'print("from server", require("util").name)'
    Set-Content -Path (Join-Path $served "util.lua") -Encoding UTF8 -Value 'return { name = "util" }'
    $scripts = Join-Path $env:USERPROFILE "AppData\LocalLow\Multiverse ApS\KoGaMa\scripts\test"
    New-Item -ItemType Directory -Force $scripts | Out-Null
    Set-Content -Path (Join-Path $scripts "main.lua") -Encoding UTF8 -Value @'
local clicks = 0
print("loaded", _VERSION)
on("world", function()
    print("world", player.name(), player.position())
end)
on("key", function(name, down)
    if down then print("key", name) end
end)
every(5, function()
    print("tick", math.floor(screen.size()))
end)
on("draw", function()
    draw.rect(20, 80, 180, 40, "#00000099", { rounding = 6 })
    draw.circle(40, 100, 10, rgb(255, 136, 0))
    draw.text("scripts " .. clicks, 58, 92, { color = "#ffffff" })
    ui.window("test", function()
        ui.text("hello")
        if ui.button("click") then clicks = clicks + 1 end
        ui.sameline()
        ui.progress(0.5)
    end, { x = 20, y = 140, width = 220 })
end)
'@
    $data = Join-Path $exe.DirectoryName "kogama_Data"
    $ours = (Resolve-Path $Build).Path
    Get-ChildItem $ours -Recurse -File | Where-Object { $_.FullName -notmatch "MonoBleedingEdge" } | ForEach-Object { "{0,10} {1}" -f $_.Length, $_.FullName.Substring($ours.Length) } | Set-Content (Join-Path $Out "built.txt")
    $target = Join-Path $ours "kogama_Data"
    Get-ChildItem $target -File | Where-Object { $_.Name -notin "boot.config", "ScriptingAssemblies.json", "RuntimeInitializeOnLoads.json" } | Remove-Item -Force
    foreach ($item in Get-ChildItem $data) {
        if ($item.Name -in "il2cpp_data", "Plugins", "boot.config", "ScriptingAssemblies.json", "RuntimeInitializeOnLoads.json") { continue }
        Copy-Item $item.FullName $target -Recurse -Force
    }
    Copy-Item (Join-Path $data "ScriptingAssemblies.json") $Out -ErrorAction SilentlyContinue
    Copy-Item (Join-Path $data "RuntimeInitializeOnLoads.json") $Out -ErrorAction SilentlyContinue
    Copy-Item (Join-Path $data "boot.config") $Out -ErrorAction SilentlyContinue
    if (Test-Path (Join-Path $data "Plugins")) { Copy-Item (Join-Path $data "Plugins") $target -Recurse -Force }
    $exe = Get-Item (Join-Path $ours "kogama.exe")
}

$serverLog = Join-Path $Out "server.log"
$serverProcess = Start-Process (Join-Path $Server "openkogama-server.exe") -WorkingDirectory $Server -RedirectStandardOutput $serverLog -RedirectStandardError (Join-Path $Out "server-errors.log") -PassThru -NoNewWindow
for ($i = 0; $i -lt 60 -and -not ((Test-Path $serverLog) -and (Select-String -Path $serverLog -Pattern "http 8080" -Quiet)); $i++) { Start-Sleep 1 }
$world = (Invoke-RestMethod -Method Post "http://127.0.0.1:8080/api/worlds?name=$Template&template=$Template" -Body "").id

$clientLog = Join-Path $Out "client.log"
$psi = New-Object System.Diagnostics.ProcessStartInfo
$psi.UseShellExecute = $false
$psi.EnvironmentVariables["http_proxy"] = "http://127.0.0.1:8081"
$psi.EnvironmentVariables["no_proxy"] = "127.0.0.1,localhost"
$session = "http://127.0.0.1:8080/session?mode=$Mode&world=$world&client=3.5.25&unity=$($entry.unityVersion)"
$psi.FileName = $exe.FullName
$psi.WorkingDirectory = $exe.DirectoryName
$psi.Arguments = "kogamaPackage:" + [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($session)) + " -popupwindow -screen-fullscreen 0 -screen-width $Width -screen-height $Height -logFile `"$clientLog`""
$game = [System.Diagnostics.Process]::Start($psi)

function Save-Shot($name) {
    $game.Refresh()
    if ($game.HasExited -or $game.MainWindowHandle -eq [IntPtr]::Zero) { return }
    $bitmap = [Shot]::Capture($game.MainWindowHandle)
    [Shot]::Save($bitmap, $bitmap.Width, $bitmap.Height, (Join-Path $Out "$name.png"))
    $bitmap.Dispose()
}

$ready = $false
for ($i = 0; $i -lt $Timeout; $i++) {
    Start-Sleep 1
    if ($i -eq 15) { Save-Shot "00-start" }
    if (Select-String -Path $serverLog -Pattern "actor ready|synchronize finished" -Quiet) { $ready = $true; break }
    if ($game.HasExited) { break }
}
Start-Sleep 10
Save-Shot "01-ready"
if ($Mode -eq "play" -and -not $game.HasExited -and (Test-Path (Join-Path $Out "01-ready.png"))) {
    $found = & (Join-Path $PSScriptRoot "../server-src/.github/ocr.ps1") -Image (Join-Path $Out "01-ready.png") -Word PLAY | Select-Object -Last 1
    if (-not $found) {
        $shot = New-Object System.Drawing.Bitmap (Join-Path $Out "01-ready.png")
        $light = [Shot]::LightButton($shot)
        $shot.Dispose()
        if ($light) { $found = "$($light[0]) $($light[1])" }
    }
    Write-Host "play button: $found"
    if ($found) { $point = $found.Split(' ') | ForEach-Object { [int]$_ }; [Shot]::Click($game.MainWindowHandle, $point[0], $point[1]) }
}
for ($i = 1; $i -le $Shots; $i++) { Start-Sleep 5; Save-Shot ("{0:00}-after" -f ($i + 1)) }
$game.Refresh()
if (-not $game.HasExited -and $game.MainWindowHandle -ne [IntPtr]::Zero) {
    $h = $game.MainWindowHandle
    [Shot]::Key($h, 0x57, 1500); Start-Sleep 1; Save-Shot "06-walk"
    [Shot]::Key($h, 0x20, 100); Start-Sleep -Milliseconds 250; Save-Shot "07-jump"
    Start-Sleep 2; Save-Shot "08-land"
    [Shot]::Key($h, 0x1B, 100); Start-Sleep 2; Save-Shot "09-escape"
    [Shot]::Key($h, 0x1B, 100); Start-Sleep 2; Save-Shot "10-back"
    $n = 11
    foreach ($word in "SETTINGS", "SHOP", "BOOST", "CONTINUE", "PLAY") {
        Save-Shot "find"
        $img = Join-Path $Out "find.png"
        if (-not (Test-Path $img)) { break }
        $at = & (Join-Path $PSScriptRoot "../server-src/.github/ocr.ps1") -Image $img -Word $word | Select-Object -Last 1
        Remove-Item $img -Force
        Write-Host "${word}: $at"
        if (-not $at) { continue }
        $point = $at.Split(' ') | ForEach-Object { [int]$_ }
        [Shot]::Click($h, $point[0], $point[1]); Start-Sleep 3
        Save-Shot ("{0:00}-{1}" -f $n, $word.ToLower()); $n++
        if ($word -in "CONTINUE", "PLAY") { break }
        [Shot]::Key($h, 0x1B, 100); Start-Sleep 2
        Save-Shot ("{0:00}-{1}-closed" -f $n, $word.ToLower()); $n++
    }
}
$exited = $game.HasExited
Stop-Process -Id $game.Id -Force -ErrorAction SilentlyContinue
Stop-Process -Id $serverProcess.Id -Force -ErrorAction SilentlyContinue
Write-Host "mode $Mode ready $ready exited $exited"
Get-Content $clientLog -ErrorAction SilentlyContinue | Where-Object { $_ -match "Exception|Error|error" } | Group-Object | Sort-Object Count -Descending | Select-Object -First 40 | ForEach-Object { "{0,6} {1}" -f $_.Count, $_.Name }
