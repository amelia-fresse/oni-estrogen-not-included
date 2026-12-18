using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using KMod;

namespace EstrogenNotIncluded
{
    public sealed class EstrogenMod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            LogoSwapper.AssetsFolder = System.IO.Path.Combine(path, "assets");
            // DLL mods load before Localization.Initialize. English never calls OverloadStrings,
            // so rewrite once now; translations are handled by the OverloadStrings postfix.
            LocStringRewriter.RewriteAll("OnLoad");
        }
    }

    internal static class LocStringRewriter
    {
        private const BindingFlags StaticFields =
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        public static void RewriteAll(string reason)
        {
            int changed = 0;
            try
            {
                Assembly game = typeof(STRINGS.UI).Assembly;
                foreach (Type type in game.GetTypes())
                {
                    if (!type.IsNested && type.Namespace == "STRINGS")
                        changed += RewriteType(type);
                }
                Debug.Log($"[EstrogenNotIncluded] {reason}: rewrote {changed} strings. " +
                          $"Sample: {STRINGS.ELEMENTS.OXYGEN.NAME.text}");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[EstrogenNotIncluded] {reason}: rewrite failed after {changed} strings: {e}");
            }
        }

        private static int RewriteType(Type type)
        {
            int changed = 0;
            foreach (FieldInfo field in type.GetFields(StaticFields))
            {
                if (field.FieldType != typeof(LocString)) continue;
                if (!(field.GetValue(null) is LocString loc) || loc.text == null) continue;

                string rewritten = Estrogenizer.Rewrite(loc.text);
                if (ReferenceEquals(rewritten, loc.text) || rewritten == loc.text) continue;

                var replacement = new LocString(rewritten);
                replacement.SetKey(loc.key);
                field.SetValue(null, replacement);

                // Keys registered before this ran (e.g. STRINGS.UI, registered in Global.Awake)
                // already have a table entry; later CreateLocStringKeys calls copy the new field text.
                if (loc.key.IsValid() && Strings.TryGet(loc.key, out StringEntry entry) && entry.String != null)
                    entry.String = Estrogenizer.Rewrite(entry.String);

                changed++;
            }
            foreach (Type nested in type.GetNestedTypes(StaticFields))
                changed += RewriteType(nested);
            return changed;
        }
    }

    /// <summary>Re-apply after any language load (preinstalled, community or back to English).</summary>
    [HarmonyPatch(typeof(Localization), nameof(Localization.OverloadStrings), new[] { typeof(Dictionary<string, string>) })]
    internal static class Localization_OverloadStrings_Patch
    {
        private static void Postfix() => LocStringRewriter.RewriteAll("OverloadStrings");
    }
}
