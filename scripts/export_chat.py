#!/usr/bin/env python3
"""Экспорт истории Kimi Work: копия JSONL и читаемый Markdown без служебных вставок."""

import json
import re
import shutil
import sys
from datetime import datetime
from pathlib import Path

ROOT_DIR = Path(__file__).resolve().parent.parent
DOCS_DIR = ROOT_DIR / "docs" / "chat_history"
TRANSCRIPT_DST = DOCS_DIR / "transcript_full.jsonl"
MARKDOWN_DST = DOCS_DIR / "chat_history.md"


def clean_user_content(raw: str) -> str:
    text = re.sub(r"<meta\b[^>]*?/>", "", raw, flags=re.IGNORECASE)
    text = re.sub(r"<system-reminder>.*?</system-reminder>", "", text, flags=re.DOTALL | re.IGNORECASE)
    text = re.sub(r"<untrusted_objective>.*?</untrusted_objective>", "", text, flags=re.DOTALL | re.IGNORECASE)
    return text.strip()


def message_text(message: dict) -> str:
    content = message.get("content", "")
    if isinstance(content, str):
        return content
    if isinstance(content, list):
        return "\n".join(
            part.get("text", "")
            for part in content
            if isinstance(part, dict) and part.get("type") == "text"
        )
    return ""


def format_time(milliseconds) -> str:
    if not isinstance(milliseconds, (int, float)):
        return ""
    return datetime.fromtimestamp(milliseconds / 1000).strftime("%Y-%m-%d %H:%M:%S")


def prepare_transcript(source: str | None) -> Path:
    DOCS_DIR.mkdir(parents=True, exist_ok=True)
    if source:
        source_path = Path(source).expanduser().resolve()
        if not source_path.is_file():
            raise FileNotFoundError(f"Transcript source not found: {source_path}")
        if source_path != TRANSCRIPT_DST.resolve():
            shutil.copy2(source_path, TRANSCRIPT_DST)
    if not TRANSCRIPT_DST.is_file():
        raise FileNotFoundError(
            f"Local transcript not found: {TRANSCRIPT_DST}. "
            "Pass the current Kimi wire.jsonl path as the first argument."
        )
    return TRANSCRIPT_DST


def export_chat(source: str | None = None) -> None:
    transcript = prepare_transcript(source)
    session_id = transcript.name
    if source:
        source_path = Path(source).resolve()
        if source_path.name == "wire.jsonl" and len(source_path.parents) > 2:
            session_id = source_path.parents[2].name

    md_lines = [
        "# История диалога разработки (Chat History)",
        "",
        f"* **ID сессии:** `{session_id}`",
        f"* **Дата выгрузки:** {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}",
        "* **Исходный JSONL лог:** [transcript_full.jsonl](transcript_full.jsonl) (локальный ignored-файл)",
        "",
        "---",
        "",
    ]

    request_index = 0
    exported_entries = 0
    with transcript.open("r", encoding="utf-8") as stream:
        for line in stream:
            if not line.strip():
                continue
            try:
                data = json.loads(line)
            except json.JSONDecodeError:
                continue

            record_type = data.get("type")
            timestamp = format_time(data.get("time"))

            if record_type == "context.append_message":
                message = data.get("message", {})
                if message.get("role") != "user" or message.get("origin", {}).get("kind") != "user":
                    continue
                text = clean_user_content(message_text(message))
                if not text or text.startswith("The conversation so far has been compacted"):
                    continue
                if text.startswith("Continue working toward the active goal"):
                    continue
                request_index += 1
                md_lines.extend([f"## 👤 Запрос #{request_index} — {timestamp}", "", text, ""])
                exported_entries += 1
                continue

            if record_type != "context.append_loop_event":
                continue
            event = data.get("event", {})
            if event.get("type") != "content.part":
                continue
            part = event.get("part", {})
            if part.get("type") != "text":
                continue
            text = part.get("text", "").strip()
            if not text:
                continue
            md_lines.extend([f"### 🤖 Ответ ассистента — {timestamp}", "", text, "", "---", ""])
            exported_entries += 1

    if exported_entries == 0:
        raise RuntimeError("No user requests or assistant text responses were found in the transcript.")

    MARKDOWN_DST.write_text("\n".join(line.rstrip() for line in md_lines), encoding="utf-8")
    print(f"Copied raw transcript to: {TRANSCRIPT_DST}")
    print(f"Generated Markdown history at: {MARKDOWN_DST}")
    print(f"Exported entries: {exported_entries} ({request_index} user requests)")


if __name__ == "__main__":
    try:
        if len(sys.argv) == 3 and sys.argv[1] == "--note":
            # Codex sessions have no Kimi wire log. Preserve existing transcripts.
            DOCS_DIR.mkdir(parents=True, exist_ok=True)
            with MARKDOWN_DST.open("a", encoding="utf-8") as history:
                history.write(f"\n\n### Codex — {datetime.now():%Y-%m-%d %H:%M}\n\n{sys.argv[2]}\n")
        else:
            export_chat(sys.argv[1] if len(sys.argv) > 1 else None)
    except Exception as exc:
        print(f"Error: {exc}", file=sys.stderr)
        raise SystemExit(1) from exc
