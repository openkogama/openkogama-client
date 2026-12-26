(() => {
  const report = window.probeReport ?? (text => console.log("[probe] " + text));
  let context, sampling = false, frames = 0, busy = 0, started = 0, calls = {};
  const get = HTMLCanvasElement.prototype.getContext;
  HTMLCanvasElement.prototype.getContext = function (kind, ...rest) {
    const made = get.call(this, kind, ...rest);
    if (made && /webgl/.test(kind) && this.id === "unity-canvas") context = made;
    return made;
  };
  let samples = 0;
  const wrap = () => {
    calls = {};
    if (window.probeReport && samples++) return;
    for (const name of new Set([...Object.getOwnPropertyNames(WebGL2RenderingContext.prototype), ...Object.getOwnPropertyNames(WebGLRenderingContext.prototype)])) {
      if (/^[A-Z]|^constructor$|^canvas$|^drawingBuffer/.test(name) || typeof context[name] !== "function") continue;
      const original = context[name], entry = calls[name] = [0, 0];
      context[name] = function () {
        const at = performance.now();
        const result = original.apply(context, arguments);
        entry[0]++;
        entry[1] += performance.now() - at;
        return result;
      };
    }
  };
  const unwrap = () => { for (const name in calls) delete context[name]; };
  const raf = window.requestAnimationFrame;
  window.requestAnimationFrame = callback => raf.call(window, time => {
    const at = performance.now();
    callback(time);
    const spent = performance.now() - at;
    if (sampling && spent > 0.2) { frames++; busy += spent; }
  });
  const sample = () => {
    if (!context) return setTimeout(sample, 2000);
    wrap();
    frames = busy = 0;
    started = performance.now();
    sampling = true;
    setTimeout(() => {
      sampling = false;
      unwrap();
      const count = Math.max(frames, 1), show = list => list.map(([name, [times, spent]]) => `${name} ${(times / count).toFixed(1)}x ${(spent / count).toFixed(1)}ms`).join(", ");
      const all = Object.entries(calls).filter(([, [times]]) => times);
      const total = all.reduce((sum, [, [, spent]]) => sum + spent, 0);
      report(`frame ${((performance.now() - started) / count).toFixed(0)}ms script ${(busy / count).toFixed(1)}ms gl ${(total / count).toFixed(1)}ms | ` + show(all.sort((a, b) => b[1][1] - a[1][1]).slice(0, 7)) + " | " + show(all.sort((a, b) => b[1][0] - a[1][0]).slice(0, 5)));
      setTimeout(sample, 12000);
    }, 4000);
  };
  setTimeout(sample, 5000);
})();
