#!/usr/bin/env bash
set -e

VIEW_NAME="${1:-MainWindow}"
echo "[render_ui] Rendering view: $VIEW_NAME..."

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR/.." && pwd)"

cd "$ROOT_DIR"
if (( $# )); then shift; fi
rm -f artifacts/ui_{preview.png,tree.json,summary.txt,before.png,diff.png}
dotnet run --project AvaloniaApplication1.UIValidation/AvaloniaApplication1.UIValidation.csproj -- "$VIEW_NAME" "$@"
test -s artifacts/ui_preview.png
echo "[render_ui] artifacts/ui_preview.png + artifacts/ui_summary.txt"
