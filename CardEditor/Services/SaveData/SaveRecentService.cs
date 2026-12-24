using System;
using System.IO;
using System.Linq;
using System.Data.SQLite;
using System.Text.Json;
using CardEditor.Enums;
using CardEditor.Models;
using CardEditor.Localization;
using CMess = CardEditor.Localization.Language;

namespace CardEditor.Services.SaveData
{
    public class SaveRecentService
    {
        // Ghi một mục: đã có thì cập nhật time, chưa có thì thêm mới, sau đó cắt bớt phần dư
        public static (bool Result, string Message) SaveRecentItem(RecentFileType type, string dbFilePath, int maxItems, params string[] urls)
        {
            if (string.IsNullOrEmpty(dbFilePath) || !File.Exists(dbFilePath))
                return (false, CMess.fileNotExit.ToText());

            // 1. Kiểm tra dữ liệu đầu vào theo luật của từng loại (lấy từ Registry)
            var def = RecentTypeRegistry.Get(type);
            if (urls == null || urls.Length != def.UrlCount || urls.Any(string.IsNullOrWhiteSpace))
                return (false, $"{type} requires {def.UrlCount} url(s).");
            if (!def.IsValid(urls))
                return (false, CMess.fileNotExit.ToText());

            // 2. Dùng RecentItem để sinh Key và JSON, để chỉ có một nơi định nghĩa cách ghép url
            var item = new RecentItem(type, DateTime.Now, urls);

            try
            {
                using var connection = new SQLiteConnection($"Data Source={dbFilePath};Version=3;Pooling=False;");
                connection.Open();
                using var transaction = connection.BeginTransaction();

                // 3. Upsert: trùng (type, url_key) thì chỉ cập nhật time
                using (var upsert = new SQLiteCommand(@"INSERT INTO recent_item (type, time, url_key, urls)
                                        VALUES (@type, @time, @key, @urls) ON CONFLICT(type, url_key) DO UPDATE SET time = excluded.time;",
                    connection, transaction))
                {
                    upsert.Parameters.AddWithValue("@type", (int)item.FileType);
                    upsert.Parameters.AddWithValue("@time", item.Time);
                    upsert.Parameters.AddWithValue("@key", item.Key);
                    upsert.Parameters.AddWithValue("@urls", JsonSerializer.Serialize(item.Urls));
                    upsert.ExecuteNonQuery();
                }

                // 4. Giữ tối đa maxItems mục MỚI NHẤT, chỉ trong phạm vi loại này
                using (var trim = new SQLiteCommand(@"DELETE FROM recent_item WHERE type = @type AND id IN (
                                                        SELECT id FROM recent_item WHERE type = @type ORDER BY time DESC LIMIT -1 OFFSET @max);",
                                                        connection, transaction))
                {
                    trim.Parameters.AddWithValue("@type", (int)type);
                    trim.Parameters.AddWithValue("@max", maxItems);
                    trim.ExecuteNonQuery();
                }

                transaction.Commit();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        // Xóa toàn bộ lịch sử của MỘT loại
        public static (bool Result, string Message) ClearRecentItems(RecentFileType type, string dbFilePath)
        {
            if (string.IsNullOrEmpty(dbFilePath) || !File.Exists(dbFilePath))
                return (false, CMess.fileNotExit.ToText());

            try
            {
                using var connection = new SQLiteConnection($"Data Source={dbFilePath};Version=3;Pooling=False;");
                connection.Open();
                using var command = new SQLiteCommand("DELETE FROM recent_item WHERE type = @type", connection);
                command.Parameters.AddWithValue("@type", (int)type);
                command.ExecuteNonQuery();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
