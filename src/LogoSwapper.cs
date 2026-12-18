using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace EstrogenNotIncluded
{
    /// <summary>
    /// Swaps the game's "OXYGEN NOT INCLUDED" logo sprites for the ones in the mod's assets/ folder.
    /// The logos are referenced three ways: by name through Assets.GetSprite, through
    /// GlobalResources.baseGameLogoSmall, and directly by Image components baked into UI prefabs
    /// (the main menu logo), so all three are covered.
    /// </summary>
    internal static class LogoSwapper
    {
        // Sprite name in the game -> PNG file in assets/
        private static readonly string[] LogoNames = { "ONI_logo", "ONI_mini_logo" };

        private static readonly Dictionary<string, Sprite> replacements = new Dictionary<string, Sprite>();
        private static readonly HashSet<string> missing = new HashSet<string>();
        public static string AssetsFolder;

        private static Sprite GetReplacement(Sprite original)
        {
            if (original == null || AssetsFolder == null) return null;
            string name = original.name;
            if (Array.IndexOf(LogoNames, name) < 0) return null;
            if (replacements.TryGetValue(name, out Sprite cached)) return cached;
            if (missing.Contains(name)) return null;

            string file = Path.Combine(AssetsFolder, name + ".png");
            try
            {
                if (!File.Exists(file)) { missing.Add(name); Debug.LogWarning($"[EstrogenNotIncluded] Missing {file}"); return null; }
                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = name + "_estrogen" };
                if (!ImageConversion.LoadImage(tex, File.ReadAllBytes(file), markNonReadable: true))
                {
                    missing.Add(name);
                    Debug.LogWarning($"[EstrogenNotIncluded] Could not decode {file}");
                    return null;
                }
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;

                // Keep the original's pivot and on-screen size so layouts don't move.
                Rect r = original.rect;
                var pivot = new Vector2(original.pivot.x / r.width, original.pivot.y / r.height);
                float ppu = original.pixelsPerUnit * (tex.width / r.width);
                Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, ppu, 0,
                    SpriteMeshType.FullRect, original.border);
                sprite.name = name; // keep the name so lookups by name still match
                replacements[name] = sprite;
                Debug.Log($"[EstrogenNotIncluded] Loaded logo {name} ({tex.width}x{tex.height})");
                return sprite;
            }
            catch (Exception e)
            {
                missing.Add(name);
                Debug.LogWarning($"[EstrogenNotIncluded] Failed to load {file}: {e}");
                return null;
            }
        }

        private static bool IsReplacement(Sprite s) => s != null && replacements.ContainsValue(s);

        /// <summary>Assets.Sprites is rebuilt every time an Assets object initializes.</summary>
        public static void PatchAssetTable()
        {
            if (Assets.Sprites == null) return;
            foreach (string name in LogoNames)
            {
                HashedString key = name;
                if (Assets.Sprites.TryGetValue(key, out Sprite original) && !IsReplacement(original))
                {
                    Sprite replacement = GetReplacement(original);
                    if (replacement != null) Assets.Sprites[key] = replacement;
                }
            }
        }

        public static void PatchGlobalResources()
        {
            GlobalResources res = GlobalResources.Instance();
            if (res == null) return;
            Sprite replacement = GetReplacement(res.baseGameLogoSmall);
            if (replacement != null) res.baseGameLogoSmall = replacement;
        }

        /// <summary>Every Image in memory, including prefabs, so later instances get the new logo too.</summary>
        public static void PatchImages(string reason)
        {
            int swapped = 0;
            foreach (Image image in Resources.FindObjectsOfTypeAll<Image>())
            {
                Sprite current = image.sprite;
                if (current == null || IsReplacement(current)) continue;
                Sprite replacement = GetReplacement(current);
                if (replacement == null) continue;
                image.sprite = replacement;
                swapped++;
            }
            if (swapped > 0) Debug.Log($"[EstrogenNotIncluded] {reason}: swapped {swapped} logo images");
        }

        public static void PatchAll(string reason)
        {
            try
            {
                PatchAssetTable();
                PatchGlobalResources();
                PatchImages(reason);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[EstrogenNotIncluded] {reason}: logo swap failed: {e}");
            }
        }
    }

    [HarmonyPatch(typeof(Assets), "OnPrefabInit")]
    internal static class Assets_OnPrefabInit_Patch
    {
        private static void Postfix() => LogoSwapper.PatchAll("Assets.OnPrefabInit");
    }

    [HarmonyPatch(typeof(MainMenu), "OnSpawn")]
    internal static class MainMenu_OnSpawn_Patch
    {
        private static void Postfix() => LogoSwapper.PatchAll("MainMenu.OnSpawn");
    }

    [HarmonyPatch(typeof(PauseScreen), "OnSpawn")]
    internal static class PauseScreen_OnSpawn_Patch
    {
        private static void Postfix() => LogoSwapper.PatchAll("PauseScreen.OnSpawn");
    }
}
