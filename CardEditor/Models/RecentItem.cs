using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using CardEditor.Enums;
using CardEditor.Localization;
using CMess = CardEditor.Localization.Language;

namespace CardEditor.Models
{
    public class RecentItem
    {
        public RecentItem(RecentFileType fileType, DateTime time, IReadOnlyList<string> urls)
        {
            FileType = fileType;
            Time = time;
            Urls = urls;
        }
        public RecentFileType FileType { get; }
        public DateTime Time { get; }
        public IReadOnlyList<string> Urls { get; }

        // Dùng để chống trùng khi ghi DB
        public string Key => string.Join("\n", Urls);

        // Cách hiển thị do định nghĩa của từng loại quyết định (bước Registry)
        public string DisplayContent => RecentTypeRegistry.Get(FileType).BuildDisplay(Urls);

        public string ToolTipText => $"{RecentTypeRegistry.Get(FileType).BuildToolTip(Urls)}\n({CMess.Open.ToText()}: {Time})";
    }

    public sealed class RecentTypeDefinition
    {
        public RecentFileType Type { get; }
        public int UrlCount { get; }
        public Func<IReadOnlyList<string>, string> BuildDisplay { get; }
        public Func<IReadOnlyList<string>, string> BuildToolTip { get; }
        public Func<IReadOnlyList<string>, bool> IsValid { get; }

        public RecentTypeDefinition(RecentFileType type, int urlCount,
            Func<IReadOnlyList<string>, string> display = null,
            Func<IReadOnlyList<string>, string> toolTip = null,
            Func<IReadOnlyList<string>, bool> isValid = null)
        {
            Type = type;
            UrlCount = urlCount;
            BuildDisplay = display ?? (u => Path.GetFileName(u[0]));
            BuildToolTip = toolTip ?? (u => string.Join("\n", u));
            IsValid = isValid ?? (u => u.All(File.Exists));
        }
    }
    public static class RecentTypeRegistry
    {
        private static readonly Dictionary<RecentFileType, RecentTypeDefinition> _defs;

        static RecentTypeRegistry()
        {
            _defs = new[]
            {
                new RecentTypeDefinition(RecentFileType.Archive, 1),
                new RecentTypeDefinition(RecentFileType.Database, 1),
                new RecentTypeDefinition(RecentFileType.Script, 1),
                new RecentTypeDefinition(RecentFileType.Deck, 1),
                new RecentTypeDefinition(RecentFileType.BanList, 1),
                
                // urls[0] = source, urls[1] = translated
                new RecentTypeDefinition(RecentFileType.Translation, 2, display: u => $"{FolderName(u[0])} -> {FolderName(u[1])}", toolTip: u => $"{u[0]}\n-> {u[1]}", isValid: u => File.Exists(u[0])),
                new RecentTypeDefinition(RecentFileType.Strings, 2, display: u => $"{FolderName(u[0])} -> {FolderName(u[1])}", toolTip: u => $"{u[0]}\n-> {u[1]}", isValid: u => File.Exists(u[0])
)
            }.ToDictionary(d => d.Type);
        }

        public static RecentTypeDefinition Get(RecentFileType type) => _defs[type];
        public static IEnumerable<RecentFileType> AllTypes => _defs.Keys;

        private static string FolderName(string url)
        {
            string dir = Path.GetDirectoryName(url);
            if (string.IsNullOrEmpty(dir)) return "";
            string name = Path.GetFileName(dir);
            return string.IsNullOrEmpty(name) ? dir : name;
        }
    }

}
