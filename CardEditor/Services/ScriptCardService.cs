using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using CardEditor.Enums;
using CardEditor.Models;
using CardEditor.Helpers;
using CardEditor.Services.LoadData;
using CardEditor.Services.CreateFile;
using CardEditor.Interfaces;
using CardEditor.ViewModels;
using CardEditor.Localization;
using CMess = CardEditor.Localization.Language;

namespace CardEditor.Services
{
    public class ScriptCardService : IScriptCardInterface
    {
        private static readonly string TempScriptDir =
            Path.Combine(Path.GetTempPath(), "CardEditorTemp", "script");
        private static List<ulong> GetIds(ScriptRequest req)
        {
            return new[] { req.Password, req.Alias }.Where(x => x.HasValue).Select(x => x.Value).Distinct().ToList();
        }
        public static ulong? ParseId(string text)
        {
            return ulong.TryParse(text?.Trim(), out ulong v) && v > 0 ? (ulong?)v : null;
        }

        // ===== ListRoot =====
        // Chế độ A (file vật lý): tìm trong folder "script" cạnh file Card Database.
        // Chế độ B (zip): tìm trong toàn bộ file zip.
        // Trả về (danh sách, lỗi). error != null nghĩa là lỗi đọc zip.
        public async Task<(List<ScriptCandidate> list, string error)> BuildListRootAsync(ScriptRequest req)
        {
            var list = new List<ScriptCandidate>();

            // Chế độ A: File vật lý
            if (!req.IsArchiveMode)
            {
                string folder = GetScriptFolder(req);
                foreach (var id in GetIds(req))
                    list.AddRange(FindInFolder(folder, id));
                return (list, null);
            }

            // Chế độ B: File zip
            foreach (var id in GetIds(req))
            {
                // 1. Tìm tên entry trong zip: c{id} + chuỗi không bắt đầu bằng số + .lua
                var find = await LoadArchiveService.FindEntriesByName(
                    req.ArchiveFilePath, $"c{id}", "lua", null, EntryMatchMode.IdPrefix);
                if (!find.success) return (list, find.message);

                var entries = find.fileLists?.ToList();
                if (entries == null || entries.Count == 0) continue;

                // 2. Giải nén các entry đó ra file tạm
                var extract = await LoadArchiveService.ExtractTempEntry(req.ArchiveFilePath, entries);
                if (!extract.result) return (list, $"{string.Format(CMess.TwoPlaceholderError.ToText(), CMess.Extract.ToText(), CMess.CardArchive)} {extract.message}");

                foreach (var e in extract.extractedEntries)
                    list.Add(new ScriptCandidate
                    {
                        FullPath = e.TempPath,
                        ArchiveFilePath = req.ArchiveFilePath,
                        ArchiveEntryName = e.EntryFullName,
                        Id = id
                    });
            }
            return (list, null);
        }
        private static string GetScriptFolder(ScriptRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request.DatabasePath) && File.Exists(request.DatabasePath))
            {
                string dir = Path.GetDirectoryName(request.DatabasePath);
                if (!string.IsNullOrWhiteSpace(dir)) return Path.Combine(dir, "script");
            }
            return string.IsNullOrWhiteSpace(request.BaseFolder)
                ? string.Empty
                : Path.Combine(request.BaseFolder, "script");
        }
        private static IEnumerable<ScriptCandidate> FindInFolder(string scriptFolder, ulong id)
        {
            var result = new List<ScriptCandidate>();
            if (string.IsNullOrEmpty(scriptFolder) || !Directory.Exists(scriptFolder)) return result;

            string key = $"c{id}";
            var pending = new Stack<string>();
            pending.Push(scriptFolder);

            while (pending.Count > 0)
            {
                string dir = pending.Pop();
                try
                {
                    foreach (var f in Directory.GetFiles(dir, key + "*.lua", SearchOption.TopDirectoryOnly))
                    {
                        string name = Path.GetFileName(f);
                        if (Path.GetExtension(name).Equals(".lua", StringComparison.OrdinalIgnoreCase) &&
                            LoadArchiveService.IsNameMatch(name, key, EntryMatchMode.IdPrefix))
                            result.Add(new ScriptCandidate { FullPath = f, Id = id });
                    }
                    foreach (var sub in Directory.GetDirectories(dir)) pending.Push(sub);
                }
                catch (UnauthorizedAccessException) { }
                catch (IOException) { }
            }
            return result;
        }

        // ===== ListDS =====
        // Tìm trong Data Source. Hàm này KHÔNG kiểm tra setting OpenFromDataSource:
        public async Task<List<ScriptCandidate>> BuildListDSAsync(ScriptRequest req)
        {
            if (!CardEXDataViewModel.Instance.IsLoadedScript)
                await CardEXDataViewModel.Instance.LoadScriptAsync();

            var list = new List<ScriptCandidate>();
            foreach (var id in GetIds(req))
            {
                var paths = CardEXDataViewModel.Instance.TryGetScriptpath(id) ?? Enumerable.Empty<string>();
                foreach (var p in paths)
                    if (!string.IsNullOrWhiteSpace(p) && File.Exists(p))
                        list.Add(new ScriptCandidate { FullPath = p, Id = id });
            }
            return list;
        }

        // ===== CreateFile =====
        // Chưa có file DB (chế độ A) thì không biết tạo ở đâu. Editor hỏi folder, gán req.BaseFolder
        // TRƯỚC khi gọi hàm tạo file.
        public static bool NeedsBaseFolder(ScriptRequest req)
        {
            return !req.IsArchiveMode && string.IsNullOrEmpty(GetScriptFolder(req));
        }

        // Tạo c{password}.lua (hoặc sao chép từ copyFrom), thêm vào listRoot, trả về chính listRoot.
        // Thất bại: error != null, listRoot giữ nguyên.
        public async Task<(List<ScriptCandidate> listRoot, string error)> CreateScriptFileAsync(
            ScriptRequest req, List<ScriptCandidate> listRoot, string copyFrom = null)
        {
            var r = Create(req, copyFrom);   // tạo file thật hoặc file tạm
            if (!r.Success)
                return (listRoot, r.NeedFolder ? "Script folder is unknown" : r.Error);

            var c = r.Candidate;

            if (req.IsArchiveMode)
            {
                var (ok, message) = await LoadArchiveService.SaveEntryToZip(
                    c.ArchiveFilePath, c.ArchiveEntryName, c.FullPath);

                if (!ok)
                {
                    try { File.Delete(c.FullPath); } catch { }
                    return (listRoot, message);
                }
            }

            listRoot.Add(c);
            return (listRoot, null);
        }
        public ScriptCreateResult Create(ScriptRequest req, string copyFrom = null)
        {
            if (!req.Password.HasValue) return new ScriptCreateResult { Error = string.Format(CMess.PlaceholderInva.ToText(), CMess.cardID.ToText()) };

            ulong id = req.Password.Value;
            bool archiveMode = req.IsArchiveMode;

            string dir = archiveMode ? TempScriptDir : GetScriptFolder(req);
            if (string.IsNullOrWhiteSpace(dir)) return new ScriptCreateResult { NeedFolder = true };

            try
            {
                Directory.CreateDirectory(dir);
                string path;

                if (copyFrom != null)
                {
                    path = Path.Combine(dir, $"c{id}.lua");
                    File.Copy(copyFrom, path, overwrite: archiveMode); // temp có thể còn file cũ
                }
                else
                {
                    string name = req.CardName ?? string.Empty;
                    CreateFileResult r = CreateScriptService.CreateScript(
                        dir, $"c{id}.lua", newScript: true, name, LanguageDetectorHelper.CheckLanguageArea(name));
                    if (!r.Result) return new ScriptCreateResult { Error = r.Messenger };
                    path = r.FilePath;
                }

                // File tạm của archive KHÔNG được đưa vào index Data Source
                if (!archiveMode) CardEXDataViewModel.Instance.AddScriptPath(id, path);

                return new ScriptCreateResult
                {
                    Success = true,
                    Candidate = new ScriptCandidate
                    {
                        FullPath = path,
                        ArchiveFilePath = archiveMode ? req.ArchiveFilePath : null,
                        ArchiveEntryName = archiveMode ? GetArchiveScriptEntry(req, Path.GetFileName(path)) : null,
                        Id = id
                    }
                };
            }
            catch (Exception ex)
            {
                return new ScriptCreateResult { Error = ex.Message };
            }
        }
        private static string GetArchiveScriptEntry(ScriptRequest req, string fileName)
        {
            string dir = Path.GetDirectoryName(req.ArchiveEntryName ?? string.Empty)?.Replace('\\', '/');
            return string.IsNullOrEmpty(dir) ? $"script/{fileName}" : $"{dir}/script/{fileName}";
        }

        /// ====== Remove ======
        // Xóa khỏi listDS các file đã nằm trong listRoot. Trả về chính listDS.
        // Gọi ngay sau khi tạo cả hai danh sách, TRƯỚC khi quyết định mở/hỏi/tạo.
        public static List<ScriptCandidate> RemoveRootFilesFromDS(List<ScriptCandidate> listRoot, List<ScriptCandidate> listDS)
        {
            if (listRoot.Count == 0 || listDS.Count == 0) return listDS;

            var rootKeys = new HashSet<string>(listRoot.Select(c => c.Key));
            listDS.RemoveAll(c => rootKeys.Contains(c.Key));
            return listDS;
        }

        /// ====== PickCopySource ======
        // Chọn file DS để sao chép khi có nhiều file. Thứ tự ưu tiên:
        // 1. Đúng tên c{password}.lua (trước c{password}final.lua)
        // 2. Đường dẫn gần file Card Database nhất (chế độ zip: gần file zip nhất)
        // 3. Theo alphabet
        // Trả null nếu listDS rỗng.
        public ScriptCandidate PickCopySource(ScriptRequest req, List<ScriptCandidate> listDS)
        {
            string reference = req.IsArchiveMode ? req.ArchiveFilePath : req.DatabasePath;
            ulong id = req.Password ?? 0;

            return listDS
                .OrderBy(c => c.Id == id && IsExactName(c) ? 0 : 1)
                .ThenByDescending(c => CommonPrefixLength(reference, c.FullPath))
                .ThenBy(c => c.FullPath, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault();
        }
        private static bool IsExactName(ScriptCandidate c)
            => Path.GetFileNameWithoutExtension(c.ArchiveEntryName ?? c.FullPath)
                   .Equals($"c{c.Id}", StringComparison.OrdinalIgnoreCase);
        private static int CommonPrefixLength(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return 0;
            int n = Math.Min(a.Length, b.Length), i = 0;
            while (i < n && char.ToUpperInvariant(a[i]) == char.ToUpperInvariant(b[i])) i++;
            return i;
        }

    }
}
