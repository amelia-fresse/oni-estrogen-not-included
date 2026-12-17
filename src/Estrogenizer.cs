using System;
using System.Text;
using System.Text.RegularExpressions;

namespace EstrogenNotIncluded
{
    /// <summary>
    /// Pure text rewriting, with no game dependencies so it can be tested offline.
    /// Only visible text is changed: rich-text tags (&lt;link="OXYGEN"&gt;, &lt;style="oxygen"&gt;...)
    /// and {placeholders} are kept byte-for-byte, otherwise codex links and styles break.
    /// </summary>
    public static class Estrogenizer
    {
        // A TextMeshPro tag (starts with a letter, '/' or '#') or a {format} placeholder.
        private static readonly Regex Protected = new Regex(
            @"<\/?[A-Za-z#][^<>]*>|\{[^{}]*\}", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static string Rewrite(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf("oxy", StringComparison.OrdinalIgnoreCase) < 0)
                return text;

            var sb = new StringBuilder(text.Length + 16);
            int pos = 0;
            for (Match m = Protected.Match(text); m.Success; m = m.NextMatch())
            {
                sb.Append(ReplaceWords(text.Substring(pos, m.Index - pos)));
                sb.Append(m.Value);
                pos = m.Index + m.Length;
            }
            sb.Append(ReplaceWords(text.Substring(pos)));
            return sb.ToString();
        }

        private static string ReplaceWords(string plain)
        {
            if (plain.Length == 0) return plain;
            return plain
                .Replace("OXYGEN", "ESTROGEN")
                .Replace("Oxygen", "Estrogen")
                .Replace("oxygen", "estrogen")
                .Replace("OXYLITE", "ESTROLITE")
                .Replace("Oxylite", "Estrolite")
                .Replace("oxylite", "estrolite")
                .Replace("OXYFERN", "ESTROFERN")
                .Replace("Oxyfern", "Estrofern")
                .Replace("oxyfern", "estrofern");
        }
    }
}
