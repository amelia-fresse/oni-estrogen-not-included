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

        // The O of "O<sub>2</sub>" sits right before a tag, so it is handled on the whole string.
        // The lookbehind keeps CO<sub>2</sub> (carbon dioxide) untouched.
        private static readonly Regex OxygenSubscript = new Regex(
            @"(?<![A-Za-z0-9])O(?=<sub>2</sub>)", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        // Plain-text O2 / O₂ in visible text, again leaving CO2 / CO₂ alone.
        private static readonly Regex OxygenSymbol = new Regex(
            @"(?<![A-Za-z0-9_])O(?=[2\u2082](?![0-9]))", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static string Rewrite(string text)
        {
            if (string.IsNullOrEmpty(text) || !MightNeedRewrite(text))
                return text;

            text = OxygenSubscript.Replace(text, "E");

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

        private static bool MightNeedRewrite(string text) =>
            text.IndexOf("oxy", StringComparison.OrdinalIgnoreCase) >= 0 ||
            text.IndexOf("O2", StringComparison.Ordinal) >= 0 ||
            text.IndexOf("O\u2082", StringComparison.Ordinal) >= 0 ||
            text.IndexOf("O<sub>2</sub>", StringComparison.Ordinal) >= 0 ||
            text.IndexOf("Air Systems", StringComparison.Ordinal) >= 0;

        private static string ReplaceWords(string plain)
        {
            if (plain.Length == 0) return plain;
            plain = OxygenSymbol.Replace(plain, "E");
            return plain
                .Replace("Air Systems", "Estrogen Systems")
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
