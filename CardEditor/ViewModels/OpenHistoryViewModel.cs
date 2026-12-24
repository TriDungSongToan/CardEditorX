using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Collections.Generic;
using System.Diagnostics;
using System.ComponentModel;
using CardEditor.Enums;
using CardEditor.Models;
using CardEditor.Commands;
using CardEditor.Services.LoadData;
using CardEditor.Services.SaveData;
using CardEditor.Services.CreateFile;
using CardEditor.Collections;
using CardAppContent = CardEditor.Models.AppContext;

namespace CardEditor.ViewModels
{
    public class OpenHistoryViewModel : INotifyPropertyChanged, IDisposable
    {
        private static readonly Lazy<OpenHistoryViewModel> _instance = new Lazy<OpenHistoryViewModel>(() => new OpenHistoryViewModel());
        public static OpenHistoryViewModel Instance => _instance.Value;

        #region Variable
        private const int MaxItems = 10;
        private const string DbFileName = "RecentOpen.db";
        private readonly string RecentDBPath;
        #endregion

        #region Property
        private readonly Dictionary<RecentFileType, BulkObservableCollection<RecentItem>> _collections =
            RecentTypeRegistry.AllTypes.ToDictionary(t => t, _ => new BulkObservableCollection<RecentItem>());
        public BulkObservableCollection<RecentItem> GetCollection(RecentFileType type) => _collections[type];

        public BulkObservableCollection<RecentItem> Archives => _collections[RecentFileType.Archive];
        public BulkObservableCollection<RecentItem> Databases => _collections[RecentFileType.Database];
        public BulkObservableCollection<RecentItem> Scripts => _collections[RecentFileType.Script];
        public BulkObservableCollection<RecentItem> Decks => _collections[RecentFileType.Deck];
        public BulkObservableCollection<RecentItem> BanLists => _collections[RecentFileType.BanList];
        public BulkObservableCollection<RecentItem> Translations => _collections[RecentFileType.Translation];
        public BulkObservableCollection<RecentItem> StringsList => _collections[RecentFileType.Strings];

        public ICommand ClearCommand { get; }
        #endregion

        #region Constructor
        private OpenHistoryViewModel()
        {
            string folder = Path.Combine(CardAppContent.Instance.DataFolderPath, "RecentOpen");
            RecentDBPath = Path.Combine(folder, DbFileName);

            if (!File.Exists(RecentDBPath))
            {
                var created = CreateRecentService.CreateRecentDatabase(folder, DbFileName);
                if (!created.Item1) Debug.WriteLine($"Không thể tạo {DbFileName}: {created.Item2}");
            }

            ClearCommand = new RelayCommand(p =>
            {
                if (p is RecentFileType type) ClearRecentItems(type);
            });

            ReloadAll();
        }
        #endregion

        #region Methods
        public void UpdateRecentItem(RecentFileType type, params string[] urls)
        {
            var result = SaveRecentService.SaveRecentItem(type, RecentDBPath, MaxItems, urls);
            if (!result.Result)
            {
                Debug.WriteLine($"Lỗi ghi RecentOpen ({type}): {result.Message}");
                return;
            }
            Reload(type);
        }
        public void ClearRecentItems(RecentFileType type)
        {
            var result = SaveRecentService.ClearRecentItems(type, RecentDBPath);
            if (!result.Result) Debug.WriteLine($"Lỗi xóa RecentOpen ({type}): {result.Message}");
            Reload(type);
        }
        public void Reload(RecentFileType type)
        {
            var result = LoadRecentService.LoadRecentItems(type, RecentDBPath, MaxItems);
            if (!result.Result)
            {
                Debug.WriteLine($"Lỗi đọc RecentOpen ({type}): {result.Message}");
                GetCollection(type).ReplaceAll(Enumerable.Empty<RecentItem>());
                return;
            }
            var def = RecentTypeRegistry.Get(type);
            GetCollection(type).ReplaceAll(result.Item2.Where(x => def.IsValid(x.Urls)));
        }
        public void ReloadAll()
        {
            foreach (var type in RecentTypeRegistry.AllTypes) Reload(type);
        }
        #endregion

        #region Event
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        #region IDisposable
        public void Dispose()
        {

        }
        #endregion

    }
}
