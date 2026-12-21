#!/usr/bin/env python3
"""Sanitize a zip of logs and produce a redacted zip.

Usage: python sanitize_logs.py input.zip [output.zip]

Redaction rules (Issue #368):
- Authorization header values (Bearer tokens, Basic credentials)
- x-api-key / API key header values
- Cookie values (ASP.NET session, ai_session, etc.)
- Email addresses
- GUIDs / object IDs (Entra user ids)
- Stack trace source file paths (file paths and line numbers)
- Connection strings and other secret assignments

The script never prints log contents to stdout; only file names.
"""
from __future__ import annotations

import re
import sys
import zipfile
from pathlib import Path

# --- Regex definitions ---

RE_AUTHORIZATION = re.compile(r"(?i)(authorization\s*[:=]\s*)(bearer|basic)\s+[A-Za-z0-9\-._~+/]+=*")
RE_API_KEY = re.compile(r"(?i)(x-api-key\s*[:=]\s*)\S+")
RE_COOKIE = re.compile(r"(?i)((?:\.AspNetCore\.[A-Za-z\.\-]+|ASP\.NET_SessionId|ai_session|ai_user)\s*=\s*)[^\s;]+")
RE_EMAIL = re.compile(r"(?i)\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}\b")
RE_GUID = re.compile(r"(?i)\b[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}\b")
RE_SOURCE_PATH = re.compile(r"(?i)\bin\s+[A-Za-z]:?[/\\][^\s:]+\.cs(?::line\s*\d+)?")
RE_SECRET = re.compile(r"(?i)((?:connectionstring|password|secret|clientsecret|apikey|access[_-]?key)\s*[:=]\s*)[^\s;,\"]+")

REDACTED = "[REDACTED]"


def redact_text(text: str) -> str:
    # Preserve line structure; redact line by line so multi-line entries are kept.
    lines = text.splitlines()
    redacted_lines = []
    for line in lines:
        line = RE_AUTHORIZATION.sub(lambda m: m.group(1) + m.group(2) + " " + REDACTED, line)
        line = RE_API_KEY.sub(lambda m: m.group(1) + REDACTED, line)
        line = RE_COOKIE.sub(lambda m: m.group(1) + REDACTED, line)
        line = RE_EMAIL.sub(REDACTED, line)
        line = RE_SOURCE_PATH.sub(REDACTED, line)
        line = RE_SECRET.sub(lambda m: m.group(1) + REDACTED, line)
        line = RE_GUID.sub(REDACTED, line)
        redacted_lines.append(line)
    return "\n".join(redacted_lines) + ("\n" if text.endswith("\n") else "")


def sanitize_zip(input_path: str, output_path: str) -> None:
    with zipfile.ZipFile(input_path, "r") as zin:
        with zipfile.ZipFile(output_path, "w", zipfile.ZIP_DEFLATED) as zout:
            for info in zin.infolist():
                if info.is_dir():
                    continue
                name = info.filename
                # Only process text-based logs; skip binary files.
                if not (name.endswith(".log") or name.endswith(".txt") or name.endswith(".xml")):
                    # Preserve directories entries and binary files unchanged.
                    zout.writestr(info, zin.read(info))
                    continue
                data = zin.read(info)
                try:
                    text = data.decode("utf-8")
                except UnicodeDecodeError:
                    # Binary or non-UTF8; keep as is.
                    zout.writestr(info, data)
                    continue
                sanitized = redact_text(text)
                zout.writestr(name, sanitized)


def main(argv: list[str]) -> int:
    if len(argv) not in (2, 3):
        print("Usage: python sanitize_logs.py input.zip [output.zip]", file=sys.stderr)
        return 2
    input_path = argv[1]
    output_path = argv[2] if len(argv) == 3 else "sanitized_logs.zip"
    sanitize_zip(input_path, output_path)
    # Do not list file names? The ticket says no raw contents in ticket.
    # We will only print a summary line.
    print(f"Sanitized log zip written to {output_path}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main(sys.argv))
