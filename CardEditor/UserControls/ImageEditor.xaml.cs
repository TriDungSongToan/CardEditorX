using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using CardEditor.Models;
using CardEditor.Helpers;
using CardEditor.Services;
using CardEditor.ViewModels;
using CardEditor.Localization;
using CMess = CardEditor.Localization.Language;

namespace CardEditor.UserControls
{
    /// <summary>
    /// Interaction logic for ImageEditor.xaml
    /// </summary>
    public partial class ImageEditor : UserControl, INotifyPropertyChanged
    {
        private IMainWindowService MainWindowService;
        private AppTitle _mainWindowTitle = new();
        public AppTitle MainWindowTitle
        {
            get => _mainWindowTitle;
            set
            {
                if (_mainWindowTitle != value)
                {
                    _mainWindowTitle = value;
                    OnPropertyChanged(nameof(MainWindowTitle));

                    if (MainWindowService == null) return;
                    MainWindowService.UpdateWindowTitle(MainWindowTitle);
                    MainWindowService.UpdateTabItemHeader(this, MainWindowTitle.DisplayTabItemHeader);
                }
            }
        }

        public bool IsSaved { get; set; } = true;
        private string _currentUrl = string.Empty;
        public ImageEditor()
        {
            InitializeComponent();
            this.DataContext = this;
        }
        public ImageEditor(IMainWindowService service) : this()
        {
            MainWindowService = service;
        }
        private void RootGrid_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        }

        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            var env = await WebViewEnvironment.GetAsync();
            await WebViewControl.EnsureCoreWebView2Async(env);
            WebViewControl.CoreWebView2.DownloadStarting += CoreWebView2_DownloadStarting;
            WebViewControl.CoreWebView2.DocumentTitleChanged += CoreWebView2_DocumentTitleChanged;

            if (!string.IsNullOrWhiteSpace(ConfigViewModel.Instance.imageSetting.SelectedCardMaker.Link))
            {
                LoadConfig();
            }
            else
            {
                MainWindowService.SettingCommand();
            }
            LoadWebReady();
        }

        private void CoreWebView2_DownloadStarting(object sender, Microsoft.Web.WebView2.Core.CoreWebView2DownloadStartingEventArgs e)
        {
            string downloadFolder = ConfigViewModel.Instance.imageSetting.DownloadedCardFolder;
            if (string.IsNullOrEmpty(downloadFolder) || !Directory.Exists(downloadFolder))
            {
                string folderDiaLog = FileDiaLogHelper.OpenFolder(CardEditor.Localization.Language.DownloadFolder.ToText());
                if (string.IsNullOrEmpty(folderDiaLog)) return;
                ConfigViewModel.Instance.imageSetting.DownloadedCardFolder = folderDiaLog;
                downloadFolder = folderDiaLog;
            }

            string fileName = Path.GetFileName(e.ResultFilePath);
            e.ResultFilePath = Path.Combine(downloadFolder, fileName);
            e.Handled = true;
        }
        private void CoreWebView2_DocumentTitleChanged(object sender, object e)
        {
            RebuildWindowTitle();
        }

        public void LoadConfig()
        {
            string linkWeb = ConfigViewModel.Instance.imageSetting.SelectedCardMaker.Link;
            if (string.IsNullOrWhiteSpace(linkWeb)) return;

            if (_currentUrl != linkWeb)
            {
                _currentUrl = linkWeb;
                WebViewControl.Source = new Uri(_currentUrl);
            }

            if (MainWindowService != null)
            {
                MainWindowService.UpdateTabItemHeader(this, ConfigViewModel.Instance.imageSetting.SelectedCardMaker.DisplayName);
            }
        }

        private DispatcherTimer _readyTimer;
        private void LoadWebReady()
        {
            if (_readyTimer == null)
            {
                _readyTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
                _readyTimer.Tick += OnReadyTimerTick;
            }
            _readyTimer.Stop();
            _readyTimer.Start();
        }
        private void OnReadyTimerTick(object sender, EventArgs e)
        {
            StopReadyTracking();
            MainWindowService.CloseHomeTabs();
        }
        private void StopReadyTracking()
        {
            _readyTimer?.Stop();
        }

        private void RebuildWindowTitle()
        {
            string displayTitle = string.IsNullOrWhiteSpace(WebViewControl.CoreWebView2.DocumentTitle)
                ? CMess.ImageEdit.ToText()
                : WebViewControl.CoreWebView2.DocumentTitle;

            AppTitle WindowTitle = new AppTitle
            {
                DisplayTitle = displayTitle,
                DisplayTabItemHeader = TrimStringHelper.ShortenTitle(displayTitle, maxLength: 30),
                PhysicalFullPath = string.Empty,
            };

            MainWindowTitle = WindowTitle;
        }
        private void UpdateWindowSavedFlag()
        {
            if (MainWindowService != null)
            {
                MainWindowService.UpdateWindowSavedFlag(IsSaved);
            }
        }

        #region Event
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}
