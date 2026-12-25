import gzip
import struct
import sys
import zipfile

MAGIC = b"UnityWebData1.0\0"
TAKEN = ("data.unity3d", "Resources/unity default resources")


def unpack(data):
    if data[:2] == b"\x1f\x8b":
        data = gzip.decompress(data)
    if not data.startswith(MAGIC):
        raise SystemExit("not a unity web data file")
    end, = struct.unpack_from("<I", data, len(MAGIC))
    at = len(MAGIC) + 4
    files = []
    while at < end:
        offset, size, length = struct.unpack_from("<III", data, at)
        name = data[at + 12:at + 12 + length].decode()
        files.append((name, data[offset:offset + size]))
        at += 12 + length
    return files


def pack(files):
    header = len(MAGIC) + 4 + sum(12 + len(name.encode()) for name, _ in files)
    table, offset = b"", header
    for name, content in files:
        encoded = name.encode()
        table += struct.pack("<III", offset, len(content), len(encoded)) + encoded
        offset += len(content)
    return MAGIC + struct.pack("<I", header) + table + b"".join(content for _, content in files)


def main(original, built, out):
    with zipfile.ZipFile(original) as archive:
        source = dict(unpack(archive.read("Build/WebGLBuild.data.gz")))
    with open(built, "rb") as file:
        ours = unpack(file.read())
    missing = [name for name in TAKEN if name not in source]
    if missing:
        raise SystemExit("the original build has no " + ", ".join(missing))
    files = [(name, content) for name, content in ours if name not in TAKEN and not name.endswith((".assets", ".resource", ".resS"))]
    files += [(name, source[name]) for name in TAKEN]
    with open(out, "wb") as file:
        file.write(pack(files))
    for name, content in files:
        print(f"{len(content):>10} {name}")


if __name__ == "__main__":
    main(*sys.argv[1:])
