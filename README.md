# Estrogen Not Included

An Oxygen Not Included mod that replaces every mention of **Oxygen** in the game's text with **Estrogen**.

Polluted Estrogen, Estrogen Diffuser, Estrogen Mask, Liquid Estrogen, the Estrogen overlay, and so on.

Purely cosmetic: element IDs, tags, saves and gameplay are untouched, so you can add or remove it from any save. Works with the base game and with Spaced Out!.

## What changes
- Every visible `Oxygen` / `oxygen` / `OXYGEN` in the game's own strings becomes `Estrogen` / `estrogen` / `ESTROGEN`.
- Rich-text tags and placeholders are left alone, so codex links (`<link="OXYGEN">`) and styles keep working.

## What doesn't
- Names that only start with "Oxy" (Oxylite, Oxyfern) and words like Deoxidizer are left as they are.
- Text in non-English translations is left as it is (English words in them still get replaced).
- Art, such as the main-menu logo, isn't changed.
- Text added by other mods isn't changed.

## Building
Requires the .NET SDK (any version that can build `netstandard2.1`) and the game installed.

```sh
dotnet build -c Release                 # builds and copies the mod into mods/Dev/EstrogenNotIncluded
dotnet build -c Release -p:DeployMod=false
dotnet build -p:GameFolder=/path/to/OxygenNotIncluded
```

Offline check that rewrites every string in the game's `.pot`/`.po` files and verifies that tags and placeholders survive:

```sh
dotnet run --project tests/PotCheck
```

## How it works
After the game loads its strings (and again after any language load), the mod walks every `LocString` in the game's `STRINGS` namespace and rewrites the visible text, updating the string table entries that already exist.
