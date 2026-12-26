using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using CardEditor.Models;

namespace CardEditor.Helpers
{
    public static class SearchPattern
    {
        public static string Build(string input, SearchOptions opt)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Chế độ Regex: giữ nguyên pattern người dùng nhập
            if (opt.UseRegex)
                return input;

            var parts = new List<string>();

            foreach (char c in input)
            {
                if (opt.UseWildcards && c == '*')
                    parts.Add(".*");
                else if (opt.UseWildcards && c == '?')
                    parts.Add(".");
                else if (opt.IgnoreWhitespace && char.IsWhiteSpace(c))
                {
                    // Gộp nhiều khoảng trắng liên tiếp thành một \s+
                    if (parts.Count == 0 || parts[parts.Count - 1] != @"\s+")
                        parts.Add(@"\s+");
                }
                else if (opt.IgnorePunctuation && char.IsPunctuation(c))
                    continue;
                else
                    parts.Add(Regex.Escape(c.ToString()));
            }

            if (parts.Count == 0)
                return string.Empty;

            // Cho phép có dấu câu xen giữa các ký tự
            string separator = opt.IgnorePunctuation ? @"\p{P}*" : string.Empty;
            string pattern = string.Join(separator, parts);

            if (opt.WholeWord || opt.MatchPrefix)
                pattern = @"(?<!\w)" + pattern;

            if (opt.WholeWord || opt.MatchSuffix)
                pattern += @"(?!\w)";

            return pattern;
        }
        private static Func<string, string> CreateReplacer(string findWhat, string replaceWith, SearchOptions opt, RegexOptions regexOpt)
        {
            string pattern = Build(findWhat, opt);
            if (pattern.Length == 0) return null;

            var regex = new Regex(pattern, regexOpt);

            if (opt.UseRegex)
            {
                // Đổi \n, \r, \t, \\ trong Replace With thành ký tự thật
                string replacement = Regex.Replace(replaceWith, @"\\([nrt\\])", m =>
                {
                    switch (m.Groups[1].Value)
                    {
                        case "n": return "\n";
                        case "r": return "\r";
                        case "t": return "\t";
                        default: return "\\";
                    }
                });

                // Hỗ trợ $1, $2...
                return text => regex.Replace(text, replacement);
            }

            // Chế độ thường: chèn đúng nguyên văn Replace With
            return text => regex.Replace(text, m => m.Length == 0 ? string.Empty : replaceWith);
        }

        public static int ReplaceCard(List<Card> cards, string findWhat, string replaceWith, SearchOptions opt, RegexOptions regexOpt)
        {
            var replace = CreateReplacer(findWhat, replaceWith, opt, regexOpt);
            if (replace == null)
                return 0;

            int modified = 0;

            foreach (var card in cards)
            {
                if (string.IsNullOrEmpty(card.desc))
                    continue;

                string newText = replace(card.desc);

                if (newText != card.desc)
                {
                    card.desc = newText;
                    modified++;
                }
            }

            return modified;
        }
        public static int ReplaceCardOmega(List<CardOmega> cards, string findWhat, string replaceWith, SearchOptions opt, RegexOptions regexOpt)
        {
            var replace = CreateReplacer(findWhat, replaceWith, opt, regexOpt);
            if (replace == null)
                return 0;

            int modified = 0;

            foreach (var card in cards)
            {
                if (string.IsNullOrEmpty(card.desc))
                    continue;

                string newText = replace(card.desc);

                if (newText != card.desc)
                {
                    card.desc = newText;
                    modified++;
                }
            }

            return modified;
        }
    }
}
