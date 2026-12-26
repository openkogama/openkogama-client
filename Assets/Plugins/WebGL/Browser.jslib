var Browser = {
  $BrowserSockets: { next: 1, open: {} },

  BrowserEval: function (script) {
    try {
      (0, eval)(UTF8ToString(script));
    } catch (error) {
      if (!(error instanceof ReferenceError)) throw error;
      console.log("kogama: ignored " + error.message);
    }
  },

  ScriptsMediaAddress: function (data, length) {
    var address = URL.createObjectURL(new Blob([HEAPU8.slice(data, data + length)], { type: "video/mp4" }));
    var size = lengthBytesUTF8(address) + 1;
    var text = _malloc(size);
    stringToUTF8(address, text, size);
    return text;
  },

  BrowserSocketOpen__deps: ["$BrowserSockets"],
  BrowserSocketOpen: function (url, protocol) {
    var entry = { state: 0, messages: [], socket: null };
    var id = BrowserSockets.next++;
    try {
      var socket = new WebSocket(UTF8ToString(url), UTF8ToString(protocol));
      socket.binaryType = "arraybuffer";
      socket.onopen = function () { if (entry.state === 0) entry.state = 1; };
      socket.onmessage = function (event) {
        if (typeof event.data !== "string") entry.messages.push(new Uint8Array(event.data));
      };
      socket.onerror = function () { entry.state = 3; };
      socket.onclose = function () { if (entry.state !== 3) entry.state = 2; };
      entry.socket = socket;
    } catch (error) {
      console.error(error);
      entry.state = 3;
    }
    BrowserSockets.open[id] = entry;
    return id;
  },

  BrowserSocketState__deps: ["$BrowserSockets"],
  BrowserSocketState: function (id) {
    var entry = BrowserSockets.open[id];
    return entry ? entry.state : 2;
  },

  BrowserSocketSend__deps: ["$BrowserSockets"],
  BrowserSocketSend: function (id, data, length) {
    var entry = BrowserSockets.open[id];
    if (!entry || entry.state !== 1) return 0;
    entry.socket.send(HEAPU8.slice(data, data + length));
    return 1;
  },

  BrowserSocketPeek__deps: ["$BrowserSockets"],
  BrowserSocketPeek: function (id) {
    var entry = BrowserSockets.open[id];
    return entry && entry.messages.length ? entry.messages[0].length : -1;
  },

  BrowserSocketRead__deps: ["$BrowserSockets"],
  BrowserSocketRead: function (id, data, length) {
    var entry = BrowserSockets.open[id];
    if (!entry || !entry.messages.length) return 0;
    var message = entry.messages.shift();
    if (message.length > length) return 0;
    HEAPU8.set(message, data);
    return message.length;
  },

  BrowserSocketClose__deps: ["$BrowserSockets"],
  BrowserSocketClose: function (id) {
    var entry = BrowserSockets.open[id];
    if (!entry) return;
    delete BrowserSockets.open[id];
    entry.state = 2;
    entry.messages = [];
    if (entry.socket) entry.socket.close();
  },

  BrowserPixelRatio: function () {
    var canvas = Module.canvas;
    return canvas && canvas.clientWidth ? canvas.width / canvas.clientWidth : 1;
  },

  BrowserVibrate: function (milliseconds) {
    if (navigator.vibrate) navigator.vibrate(milliseconds);
  },

  BrowserSharpness: function (ratio) {
    Module.devicePixelRatio = Math.min(ratio, window.devicePixelRatio || 1);
  },

  $BrowserChat: { zone: null, input: null, sent: [], draft: "", touch: null },

  $BrowserChatOpen__deps: ["$BrowserChat"],
  $BrowserChatOpen: function () {
    var input = document.createElement("input");
    input.type = "text";
    input.maxLength = 200;
    input.autocomplete = "off";
    input.enterKeyHint = "send";
    input.value = BrowserChat.draft;
    input.style.cssText = "position:fixed;top:8px;left:15%;width:70%;height:44px;box-sizing:border-box;margin:0;padding:0 14px;border:0;border-radius:8px;background:#fff;color:#111;font:16px sans-serif;z-index:10;user-select:text;-webkit-user-select:text;touch-action:auto";
    var close = function () {
      if (BrowserChat.input !== input) return;
      BrowserChat.input = null;
      BrowserChat.draft = input.value;
      input.remove();
      window.scrollTo(0, 0);
    };
    ["keydown", "keypress", "keyup"].forEach(function (kind) {
      input.addEventListener(kind, function (event) {
        event.stopPropagation();
        if (kind !== "keydown" || event.isComposing) return;
        if (event.key === "Enter") {
          event.preventDefault();
          if (input.value.trim()) BrowserChat.sent.push(input.value);
          input.value = "";
          close();
        } else if (event.key === "Escape") close();
      });
    });
    input.addEventListener("blur", close);
    document.body.appendChild(input);
    BrowserChat.input = input;
    input.focus();
  },

  BrowserChatZone__deps: ["$BrowserChat", "$BrowserChatOpen"],
  BrowserChatZone: function (x, y, width, height) {
    var first = !BrowserChat.zone;
    BrowserChat.zone = [x, y, width, height];
    if (!first) return;
    var inside = function (touch) {
      var box = Module.canvas.getBoundingClientRect(), zone = BrowserChat.zone;
      var left = (touch.clientX - box.left) / box.width - zone[0], top = (touch.clientY - box.top) / box.height - zone[1];
      return touch.target === Module.canvas && zone[2] > 0 && left >= 0 && top >= 0 && left <= zone[2] && top <= zone[3];
    };
    window.addEventListener("touchstart", function (event) {
      var touch = event.changedTouches[0];
      if (BrowserChat.input) {
        if (event.target !== BrowserChat.input) BrowserChat.input.blur();
        return;
      }
      if (inside(touch)) BrowserChat.touch = touch.identifier;
    }, { capture: true, passive: true });
    window.addEventListener("touchend", function (event) {
      for (var i = 0; i < event.changedTouches.length; i++) {
        var touch = event.changedTouches[i];
        if (touch.identifier !== BrowserChat.touch) continue;
        BrowserChat.touch = null;
        if (inside(touch) && !BrowserChat.input) BrowserChatOpen();
      }
    }, { capture: true, passive: true });
    window.addEventListener("touchcancel", function () { BrowserChat.touch = null; }, { capture: true, passive: true });
  },

  BrowserChatTake__deps: ["$BrowserChat"],
  BrowserChatTake: function () {
    if (!BrowserChat.sent.length) return 0;
    var message = BrowserChat.sent.shift();
    var size = lengthBytesUTF8(message) + 1;
    var text = _malloc(size);
    stringToUTF8(message, text, size);
    return text;
  }
};

mergeInto(LibraryManager.library, Browser);
