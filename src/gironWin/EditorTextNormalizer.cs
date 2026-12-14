using System;
using System.Text.RegularExpressions;

namespace gironWin
{
    // Normalizes editor text before comparing it with the text that was entered.
    // Rich editors (for example Gemini) turn line-leading list, heading and quote markers
    // into formatted blocks, so the marker characters disappear from innerText.
    internal static class EditorTextNormalizer
    {
        public static string Normalize(string value, bool textControl)
        {
            string result = (value ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n');
            if (textControl) return result;
            result = StripLineMarkers(result);
            result = Regex.Replace(result, "\n{2,}", "\n");
            return result.TrimEnd('\n');
        }

        private static bool IsBlank(char c) => c == ' ' || (char.IsWhiteSpace(c) && c != '\n');

        private static string StripLineMarkers(string value)
        {
            var lines = value.Split('\n');
            char bullet = (char)0x2022;
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                int p = 0;
                while (p < line.Length && IsBlank(line[p])) p++;
                int q = p;
                if (q < line.Length && (line[q] == '-' || line[q] == '*' || line[q] == '+' || line[q] == bullet || line[q] == '>'))
                {
                    q++;
                }
                else if (q < line.Length && line[q] == '#')
                {
                    while (q < line.Length && line[q] == '#' && q - p < 6) q++;
                }
                else
                {
                    int d = q;
                    while (d < line.Length && char.IsDigit(line[d])) d++;
                    if (d > q && d < line.Length && (line[d] == '.' || line[d] == ')')) q = d + 1;
                }
                if (q > p && q < line.Length && IsBlank(line[q]))
                {
                    while (q < line.Length && IsBlank(line[q])) q++;
                    lines[i] = line.Substring(q);
                }
            }
            return string.Join("\n", lines);
        }
    }
}
