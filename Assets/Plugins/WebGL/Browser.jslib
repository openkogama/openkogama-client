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
  }
};

mergeInto(LibraryManager.library, Browser);
