# Estrogen Not Included

![Estrogen Not Included](preview.png)

An Oxygen Not Included mod that replaces every mention of **Oxygen** in the game's text with **Estrogen**.

Polluted Estrogen, Estrogen Diffuser, Estrogen Mask, Liquid Estrogen, the Estrogen overlay, and so on. Oxylite becomes **Estrolite** and Oxyfern becomes **Estrofern**.

Purely cosmetic: it only changes display text, never element IDs, tags, saves or gameplay. It is meant for the base game and Spaced Out!.

> **Status:** tested in game on build 766861 with Spaced Out!: 278 strings rewritten and the logo swapped.

## What changes
- Every visible `Oxygen` / `oxygen` / `OXYGEN` in the game's own strings becomes `Estrogen` / `estrogen` / `ESTROGEN`.
- `Oxylite` becomes `Estrolite` and `Oxyfern` becomes `Estrofern` (same case handling).
- The chemical symbol O₂ becomes E₂ (estradiol). CO₂ is left alone.
- The "Air Systems" research becomes "Estrogen Systems".
- The game logo (main menu, and the small logo in the DLC toggle and Supply Closet filter) reads ESTROGEN NOT INCLUDED, with NOT in trans flag colours.
- Rich-text tags and placeholders are left alone, so codex links (`<link="OXYGEN">`) and styles keep working.

## What doesn't
- Other "oxy" words, like Deoxidizer, are left as they are.
- Text in non-English translations is left as it is (English words in them still get replaced).
- Klei's news tiles on the main menu are downloaded live and aren't changed.
- Text added by other mods isn't changed.

## Building
Requires the .NET SDK (any version that can build `netstandard2.1`) and the game installed.

```sh
dotnet build -c Release                 # builds and copies the mod into mods/Dev/EstrogenNotIncluded
                                        # (on Linux, the Proton prefix's mods folder if it exists)
dotnet build -c Release -p:DeployMod=false
dotnet build -p:GameFolder=/path/to/OxygenNotIncluded
```

Offline check that rewrites every string in the game's `.pot`/`.po` files and verifies that tags and placeholders survive:

```sh
dotnet run --project tests/PotCheck
```

## How it works
After the game loads its strings (and again after any language load), the mod walks every `LocString` in the game's `STRINGS` namespace and rewrites the visible text, updating the string table entries that already exist. The logo sprites `ONI_logo` and `ONI_mini_logo` are replaced with the PNGs in `assets/`, in the sprite table, in `GlobalResources`, and in any UI image already using them.
