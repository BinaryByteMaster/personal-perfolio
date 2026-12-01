using System;
using System.Collections.Generic;
using System.Text;

namespace Wordbound.Core
{
    /// <summary>Text helpers shared by the parser, database and challenges.</summary>
    public static class WordText
    {
        /// <summary>Lower-case, trim, keep letters, apostrophes and hyphens.</summary>
        public static string Normalize(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder(s.Length);
            foreach (char raw in s.Trim())
            {
                char c = char.ToLowerInvariant(raw);
                if (char.IsLetter(c) || c == '\'' || c == '-') sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>Split typed input into normalized words, dropping empties.</summary>
        public static List<string> Tokenize(string input)
        {
            var tokens = new List<string>();
            if (string.IsNullOrWhiteSpace(input)) return tokens;
            foreach (var part in input.Split(new[] { ' ', '\t', ',', '.', '!', '?', ';', ':' },
                         StringSplitOptions.RemoveEmptyEntries))
            {
                string n = Normalize(part);
                if (n.Length > 0) tokens.Add(n);
            }
            return tokens;
        }

        /// <summary>Classic edit distance (insert, delete, substitute; adjacent swap counts as 1).</summary>
        public static int EditDistance(string a, string b)
        {
            a = a ?? ""; b = b ?? "";
            int n = a.Length, m = b.Length;
            if (n == 0) return m;
            if (m == 0) return n;
            var d = new int[n + 1, m + 1];
            for (int i = 0; i <= n; i++) d[i, 0] = i;
            for (int j = 0; j <= m; j++) d[0, j] = j;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    int cost = a[i - 1] == b[j - 1] ? 0 : 1;
                    int v = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
                    if (i > 1 && j > 1 && a[i - 1] == b[j - 2] && a[i - 2] == b[j - 1])
                        v = Math.Min(v, d[i - 2, j - 2] + 1); // transposition: "blaez" -> "blaze"
                    d[i, j] = v;
                }
            }
            return d[n, m];
        }

        /// <summary>
        /// How many typos we forgive for a word of this length. Short words must be exact,
        /// otherwise "zap" would match "zip" and players learn the wrong spelling.
        /// </summary>
        public static int AllowedTypos(int wordLength)
        {
            if (wordLength >= 8) return 2;
            if (wordLength >= 5) return 1;
            return 0;
        }
    }
}
