import { createSocket } from "node:dgram";
import { WebSocketServer } from "ws";

const [port, target] = process.argv.slice(2);
const [host, udpPort] = target.split(":");
const Header = 12, Limit = 1152, Control = 0xff, Resend = 400, GiveUp = 30000, Window = 128;
const started = Date.now();
const now = () => (Date.now() - started) | 0;

function command(type, channel, flags, sequence, ...parts) {
  const body = Buffer.concat(parts);
  const head = Buffer.alloc(Header);
  head[0] = type;
  head[1] = channel;
  head[2] = flags;
  head[3] = 4;
  head.writeInt32BE(Header + body.length, 4);
  head.writeInt32BE(sequence, 8);
  return Buffer.concat([head, body]);
}

const ints = (...values) => {
  const bytes = Buffer.alloc(values.length * 4);
  values.forEach((value, i) => bytes.writeInt32BE(value | 0, i * 4));
  return bytes;
};

function bridge(web) {
  const udp = createSocket("udp4");
  const challenge = Math.floor(Math.random() * 0x7fffffff);
  const sent = new Map(), queue = [], early = [], outgoing = [];
  const channels = new Map(), fragments = new Map();
  let peer = -1, ready = false, closed = false, lastSeen = now(), lastPing = now(), clock = 0;
  const channel = id => {
    if (!channels.has(id)) channels.set(id, { out: 0, in: 0, unreliable: 0, pending: new Map() });
    return channels.get(id);
  };

  const flush = () => {
    while (outgoing.length) {
      const batch = [];
      let size = Header;
      while (outgoing.length && batch.length < 255 && (!batch.length || size + outgoing[0].length <= 1200)) {
        size += outgoing[0].length;
        batch.push(outgoing.shift());
      }
      const head = Buffer.alloc(Header);
      head.writeInt16BE(peer, 0);
      head[3] = batch.length;
      head.writeInt32BE(now(), 4);
      head.writeInt32BE(challenge, 8);
      udp.send(Buffer.concat([head, ...batch]), Number(udpPort), host);
    }
  };
  const reliable = (type, id, ...parts) => {
    const sequence = ++channel(id).out;
    queue.push([`${id}:${sequence}`, command(type, id, 1, sequence, ...parts)]);
    pump();
  };
  const pump = () => {
    while (queue.length && sent.size < Window) {
      const [key, bytes] = queue.shift();
      sent.set(key, { bytes, first: now(), time: now(), wait: Resend });
      outgoing.push(bytes);
    }
  };
  const send = message => {
    if (message.length <= Limit) {
      reliable(6, 0, message);
    } else {
      const count = Math.ceil(message.length / Limit), start = channel(0).out + 1;
      for (let i = 0; i < count; i++)
        reliable(8, 0, ints(start, count, i, message.length, i * Limit), message.subarray(i * Limit, (i + 1) * Limit));
    }
    flush();
  };
  const close = reason => {
    if (closed) return;
    closed = true;
    console.log(`closed: ${reason}`);
    clearInterval(timer);
    outgoing.push(command(4, Control, 1, ++channel(Control).out));
    flush();
    setTimeout(() => udp.close(), 200);
    web.close();
  };
  const deliver = message => web.readyState === 1 && web.send(message);
  const accept = (type, id, sequence, body) => {
    const state = channel(id);
    if (sequence <= state.in) return;
    state.pending.set(sequence, { type, body });
    for (let next; (next = state.pending.get(state.in + 1)); ) {
      state.pending.delete(++state.in);
      if (next.type === 6) deliver(next.body);
      if (next.type !== 8) continue;
      const start = next.body.readInt32BE(0), key = `${id}:${start}`;
      if (!fragments.has(key)) fragments.set(key, { left: next.body.readInt32BE(4), bytes: Buffer.alloc(next.body.readInt32BE(12)) });
      const whole = fragments.get(key);
      next.body.copy(whole.bytes, next.body.readInt32BE(16), 20);
      if (--whole.left === 0) {
        fragments.delete(key);
        deliver(whole.bytes);
      }
    }
  };

  udp.on("error", error => close(error.message));
  udp.on("message", data => {
    if (closed || data.length < Header) return;
    lastSeen = now();
    const time = data.readInt32BE(4);
    clock = time - lastSeen;
    for (let i = 0, at = Header; i < data[3] && at + Header <= data.length; i++) {
      const type = data[at], id = data[at + 1], length = data.readInt32BE(at + 4), sequence = data.readInt32BE(at + 8);
      if (length < Header || at + length > data.length) return;
      const body = data.subarray(at + Header, at + length);
      at += length;
      if (data[at - length + 2] & 1) outgoing.push(command(1, id, 0, 0, ints(sequence, time)));
      if (type === 1) sent.delete(`${id}:${body.readInt32BE(0)}`);
      else if (type === 3) {
        peer = body.readInt16BE(0);
        channel(Control).in = sequence;
        if (!ready) {
          ready = true;
          console.log(`connected as peer ${peer}`);
          send(Buffer.concat([Buffer.from([0xf3, 0, 1, 6, 0x1e, 1, 4, 1, 0]), Buffer.alloc(32)]));
          early.splice(0).forEach(send);
        }
      } else if (type === 4) return close("server disconnected");
      else if (type === 6 || type === 8) accept(type, id, sequence, Buffer.from(body));
      else if (type === 7) {
        const state = channel(id), unreliable = body.readInt32BE(0);
        if (unreliable > state.unreliable) {
          state.unreliable = unreliable;
          deliver(body.subarray(4));
        }
      }
    }
    pump();
    flush();
  });
  const timer = setInterval(() => {
    const at = now();
    if (at - lastSeen > GiveUp) return close("server timed out");
    for (const item of sent.values()) {
      if (at - item.time < item.wait) continue;
      item.time = at;
      item.wait = Math.min(item.wait * 2, 3000);
      outgoing.push(item.bytes);
    }
    if (ready && at - lastPing > 1000) {
      lastPing = at;
      reliable(5, Control);
    }
    flush();
  }, 50);

  web.on("message", data => {
    if (data[0] === 0xf3 && data[1] === 0) return;
    if (data[0] === 0xf3 && data[1] === 6 && data[2] === 1 && data.length >= 11) {
      const pong = Buffer.from("f30701" + "0000" + "2a" + "0002" + "0169" + "00000000" + "0269" + "00000000", "hex");
      data.copy(pong, 10, 7, 11);
      pong.writeInt32BE((clock + now()) | 0, 16);
      return deliver(pong);
    }
    ready ? send(data) : early.push(data);
  });
  web.on("close", () => close("browser left"));
  web.on("error", error => close(error.message));
  reliable(2, Control, Buffer.from([0, 0, 0x04, 0xb0]), ints(0x8000, 2, 0, 0, 5000, 2, 2));
  flush();
}

new WebSocketServer({ port: Number(port), handleProtocols: protocols => [...protocols][0] ?? false }).on("connection", bridge);
console.log(`bridge ${port} to ${target}`);
