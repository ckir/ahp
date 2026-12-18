#!/usr/bin/env python3
"""Write a solid-colour 256x256 placeholder PNG icon to the path given as argv[1]."""
import struct
import sys
import zlib

W = H = 256
RGB = bytes([0x19, 0x76, 0xD2])


def chunk(tag: bytes, data: bytes) -> bytes:
    body = tag + data
    return struct.pack(">I", len(data)) + body + struct.pack(">I", zlib.crc32(body) & 0xFFFFFFFF)


raw = (b"\x00" + RGB * W) * H
png = (
    b"\x89PNG\r\n\x1a\n"
    + chunk(b"IHDR", struct.pack(">IIBBBBB", W, H, 8, 2, 0, 0, 0))
    + chunk(b"IDAT", zlib.compress(raw))
    + chunk(b"IEND", b"")
)

with open(sys.argv[1], "wb") as f:
    f.write(png)
