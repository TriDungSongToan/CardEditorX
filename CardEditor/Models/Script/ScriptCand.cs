using System.IO;
using System.Collections.Generic;
using CardEditor.Enums;

namespace CardEditor.Models
{
    public sealed class ScriptCandidate
    {
        public string FullPath;          // file thật (với archive: file đã extract ra temp)
        public string ArchiveFilePath;   // null nếu không thuộc archive
        public string ArchiveEntryName;  // null nếu không thuộc archive
        public ulong Id;

        public string Key
        {
            get
            {
                if (ArchiveEntryName != null)
                    return "A|" + ArchiveEntryName.Replace('\\', '/').ToUpperInvariant();
                try { return "F|" + Path.GetFullPath(FullPath).ToUpperInvariant(); }
                catch { return "F|" + (FullPath ?? string.Empty).ToUpperInvariant(); }
            }
        }
    }
    public sealed class ScriptRequest
    {
        public ulong? Password;
        public ulong? Alias;
        public string CardName;
        public string DatabasePath;       // file cdb/ceds/xlsx (chế độ A). Chế độ B: file tạm, không dùng.
        public string BaseFolder;         // Editor gán khi chưa có file DB và user đã chọn folder
        public string ArchiveFilePath;    // rỗng nếu chế độ A
        public string ArchiveEntryName;   // vị trí entry Card Database trong zip
        public bool OpenFromDataSource;   // ConfigViewModel.Instance.codeEditSetting.OpenFromDataSource

        public bool IsArchiveMode =>
            !string.IsNullOrEmpty(ArchiveFilePath) && File.Exists(ArchiveFilePath);
    }
    public sealed class ScriptFindResult
    {
        public List<ScriptCandidate> ListRoot = new List<ScriptCandidate>();
        public List<ScriptCandidate> ListDS = new List<ScriptCandidate>();
        public string Error;   // khác null = lỗi (đọc zip...). Editor báo lỗi và DỪNG, không tạo mới.
    }
    public sealed class ScriptLookupResult
    {
        public ScriptStatus Status;
        public List<ScriptCandidate> Candidates = new List<ScriptCandidate>();
        public string Error;
    }
    public sealed class ScriptCreateResult
    {
        public bool Success;
        public bool NeedFolder;           // chưa biết tạo ở đâu: Editor chọn folder, gán req.BaseFolder rồi gọi lại
        public ScriptCandidate Candidate;
        public string Error;
    }
}
