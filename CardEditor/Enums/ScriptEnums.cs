namespace CardEditor.Enums
{
    public enum ScriptSource
    {
        Archive = 0,
        Folder = 1,
        DataSource = 2
    }
    public enum ScriptStatus
    {
        Error,     // Lỗi (đọc zip...). Hiện Error, KHÔNG tạo mới.
        NotFound,  // Không có script và không được tạo (chỉ có alias).
        Open,      // Mở Candidates (1 file mở thẳng, nhiều file thì cho chọn).
        Create,    // Không có ở đâu cả: tạo mới cho Password.
        Ask        // Nguồn chính không có, DS có: hỏi user (Candidates là các file DS).
    }
    public enum EntryMatchMode
    {
        Contains, // hành vi cũ: tên chứa chuỗi
        Exact,    // tên (không đuôi) bằng chuỗi
        IdPrefix  // bắt đầu bằng chuỗi, ký tự kế tiếp không phải chữ số
    }
    public enum ScriptAction
    {
        Open,      // Mở GetOpenList(result)
        Create,    // Không có ở đâu: tạo mới ở root cho Password, thêm vào ListRoot rồi mở
        Ask,       // Root trống, DS có: hỏi user (Open Empty / Copy from DS / Cancel)
        NotFound   // Không có gì và không được tạo (chỉ có alias)
    }
}
