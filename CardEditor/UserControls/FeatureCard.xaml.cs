using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Controls;
using System.Collections;
using CardEditor.Enums;
using CardEditor.Models;

namespace CardEditor.UserControls
{
    /// <summary>
    /// Interaction logic for FeatureCard.xaml
    /// </summary>
    public partial class FeatureCard : UserControl, IDisposable
    {
        public event EventHandler<RecentItem> RecentItemOpened; // Double Click 1 Item trong ListBox
        public event EventHandler<RecentFileType> HistoryFeatureSelected; // Left Click Image khi có lịch sử mở file
        public event EventHandler<FeatureItem> NonHistoryFeatureSelected; // Left Click Image không không có lịch sử mở file

        public static readonly DependencyProperty ShowItemsProperty =
            DependencyProperty.Register(nameof(ShowItems), typeof(bool), typeof(FeatureCard), new PropertyMetadata(true));
        public bool ShowItems { get => (bool)GetValue(ShowItemsProperty); set => SetValue(ShowItemsProperty, value); }

        public static readonly DependencyProperty RecentFileProperty =
            DependencyProperty.Register(nameof(RecentFile), typeof(RecentFileType), typeof(FeatureCard));
        public RecentFileType RecentFile { get => (RecentFileType)GetValue(RecentFileProperty); set => SetValue(RecentFileProperty, value); }

        public static readonly DependencyProperty FeatureProperty =
            DependencyProperty.Register(nameof(Feature), typeof(FeatureItem), typeof(FeatureCard));
        public FeatureItem Feature { get => (FeatureItem)GetValue(FeatureProperty); set => SetValue(FeatureProperty, value); }

        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register(nameof(ItemsSource), typeof(IEnumerable), typeof(FeatureCard));
        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(ImageSource), typeof(FeatureCard));
        public static readonly DependencyProperty FeatureNameProperty =
            DependencyProperty.Register(nameof(FeatureName), typeof(string), typeof(FeatureCard));
        public static readonly DependencyProperty EmptyTextProperty =
            DependencyProperty.Register(nameof(EmptyText), typeof(string), typeof(FeatureCard));
        public IEnumerable ItemsSource { get => (IEnumerable)GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
        public ImageSource Icon { get => (ImageSource)GetValue(IconProperty); set => SetValue(IconProperty, value); }
        public string FeatureName { get => (string)GetValue(FeatureNameProperty); set => SetValue(FeatureNameProperty, value); }
        public string EmptyText { get => (string)GetValue(EmptyTextProperty); set => SetValue(EmptyTextProperty, value); }

        public static readonly DependencyProperty IconMarginProperty =
            DependencyProperty.Register(nameof(IconMargin), typeof(Thickness), typeof(FeatureCard),new PropertyMetadata(new Thickness(25)));
        public Thickness IconMargin { get => (Thickness)GetValue(IconMarginProperty); set => SetValue(IconMarginProperty, value); }

        public FeatureCard()
        {
            InitializeComponent();

            this.DataContext = this;
        }

        private void Item_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is RecentItem item)
                RecentItemOpened?.Invoke(this, item);
        }
        private void GrLogo_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (ShowItems) HistoryFeatureSelected?.Invoke(this, RecentFile);
            else NonHistoryFeatureSelected?.Invoke(this, Feature);
        }

        private void root_Unloaded(object sender, RoutedEventArgs e)
        {
            Dispose();
        }
        public void Dispose()
        {

        }
    }
}
