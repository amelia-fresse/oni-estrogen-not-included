#!/usr/bin/env bash
# Builds the mod, stages it in workshop/content and uploads it to the Steam Workshop with steamcmd.
#
#   STEAM_USER=<steam login> workshop/publish.sh            # upload (first run creates the item)
#   workshop/publish.sh --dry-run                           # build, stage and write the VDF only
#
# VISIBILITY: 0 public, 1 friends only, 2 hidden (default), 3 unlisted.
# CHANGENOTE: text for this upload's change note (default: workshop/changenote.bbcode).
# The first upload creates a new Workshop item; its ID is saved to workshop/publishedfileid.txt
# (commit that file) so later runs update the same item.
set -euo pipefail

cd "$(dirname "$0")/.."
ROOT=$PWD
WS=$ROOT/workshop
CONTENT=$WS/content
VDF=$WS/item.vdf
ID_FILE=$WS/publishedfileid.txt
APPID=457140

DRY_RUN=false
[[ "${1:-}" == "--dry-run" ]] && DRY_RUN=true

rm -rf "$CONTENT"
mkdir -p "$CONTENT"
dotnet build -c Release -p:DeployFolder="$CONTENT" >/dev/null
for f in EstrogenNotIncluded.dll mod.yaml mod_info.yaml preview.png assets/ONI_logo.png assets/ONI_mini_logo.png; do
  [[ -e "$CONTENT/$f" ]] || { echo "Missing $f in staged content" >&2; exit 1; }
done

ID=0
[[ -s "$ID_FILE" ]] && ID=$(tr -d '[:space:]' < "$ID_FILE")

# VDF strings: escape backslashes and double quotes.
esc() { sed -e 's/\\/\\\\/g' -e 's/"/\\"/g' "$1"; }
{
  echo '"workshopitem"'
  echo '{'
  echo "  \"appid\" \"$APPID\""
  echo "  \"publishedfileid\" \"$ID\""
  echo "  \"contentfolder\" \"$CONTENT\""
  echo "  \"previewfile\" \"$ROOT/preview.png\""
  echo "  \"visibility\" \"${VISIBILITY:-2}\""
  echo '  "title" "Estrogen Not Included"'
  echo "  \"description\" \"$(esc "$WS/description.bbcode")\""
  if [[ -n "${CHANGENOTE:-}" ]]; then
    echo "  \"changenote\" \"$(printf '%s' "$CHANGENOTE" | esc /dev/stdin)\""
  else
    echo "  \"changenote\" \"$(esc "$WS/changenote.bbcode")\""
  fi
  echo '}'
} > "$VDF"

echo "Staged $(find "$CONTENT" -type f | wc -l) files in $CONTENT"
echo "Wrote $VDF (publishedfileid $ID, visibility ${VISIBILITY:-2})"
$DRY_RUN && exit 0

: "${STEAM_USER:?Set STEAM_USER to your Steam login}"
steamcmd +login "$STEAM_USER" +workshop_build_item "$VDF" +quit

# steamcmd writes the new item's ID back into the VDF.
NEW_ID=$(sed -n 's/^[[:space:]]*"publishedfileid"[[:space:]]*"\([0-9]*\)".*/\1/p' "$VDF" | head -1)
if [[ -n "$NEW_ID" && "$NEW_ID" != "0" ]]; then
  echo "$NEW_ID" > "$ID_FILE"
  echo "Workshop item: https://steamcommunity.com/sharedfiles/filedetails/?id=$NEW_ID"
fi
