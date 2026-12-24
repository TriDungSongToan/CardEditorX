using System;
using System.Data.SQLite;
using System.Text.Json;
using System.Collections.Generic;
using CardEditor.Enums;
using CardEditor.Models;
using CardEditor.Localization;
using CMess = CardEditor.Localization.Language;

namespace CardEditor.Services.LoadData
{
    public class LoadRecentService
    {
        public static (bool Result, List<RecentItem>, string Message) LoadRecentItems(RecentFileType type, string dbFilePath, int MaxItems)
        {
            if (string.IsNullOrEmpty(dbFilePath) || !System.IO.File.Exists(dbFilePath))
                return (false, null, CMess.fileNotExit.ToText());

            var items = new List<RecentItem>();

            try
            {
                using var connection = new SQLiteConnection($"Data Source={dbFilePath};Version=3;");
                connection.Open();

                using var command = new SQLiteCommand("SELECT time, urls FROM recent_item WHERE type = @type ORDER BY time DESC LIMIT @max", connection);
                command.Parameters.AddWithValue("@type", (int)type);
                command.Parameters.AddWithValue("@max", MaxItems);

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    try
                    {
                        var time = reader.GetDateTime(0);
                        var urls = JsonSerializer.Deserialize<string[]>(reader.GetString(1));
                        if (urls == null || urls.Length == 0) continue;
                        items.Add(new RecentItem(type, time, urls));
                    }
                    catch (JsonException)
                    {
                        // Dòng bị hỏng thì bỏ qua, không làm hỏng cả danh sách
                    }

                }
                return (true, items, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, items, ex.Message);
            }
        }
    }
}
