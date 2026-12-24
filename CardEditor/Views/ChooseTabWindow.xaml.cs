using System.Windows;
using CardEditor.Enums;
using CardEditor.Commands;

namespace CardEditor
{
    /// <summary>
    /// Interaction logic for ChooseTabWindow.xaml
    /// </summary>
    public partial class ChooseTabWindow : Window
    {
        public EditorType SelectedOption { get; set; }
        public RelayCommand ImageEditorCommand { get; set; }
        public RelayCommand DataEditorCommand { get; set; }
        public RelayCommand OmegaDataEditorCommand { get; set; }
        public RelayCommand DeckEditorCommand { get; set; }
        public RelayCommand CodeEditorCommand { get; set; }
        public RelayCommand BanListEditorCommand { get; set; }
        public RelayCommand TranslationEditorCommand { get; set; }
        public RelayCommand StringsEditorCommand { get; set; }

        public ChooseTabWindow()
        {
            InitializeComponent();
            InitializeCommand();
            this.WindowStyle = WindowStyle.None;
            this.ResizeMode = ResizeMode.NoResize;
            this.ShowInTaskbar = false;

            var mousePosition = System.Windows.Forms.Cursor.Position;

            this.Left = mousePosition.X;
            this.Top = mousePosition.Y;

            this.DataContext = this;
        }
        private void InitializeCommand()
        {
            ImageEditorCommand = new RelayCommand(_ => ImageEditor());
            DataEditorCommand = new RelayCommand(_ => DataEditor());
            OmegaDataEditorCommand = new RelayCommand(_ =>  OmegaDataEditor());
            DeckEditorCommand = new RelayCommand(_ => DeckEditor());
            CodeEditorCommand = new RelayCommand(_ => CodeEditor());
            BanListEditorCommand = new RelayCommand(_ => BanListEditor());
            TranslationEditorCommand = new RelayCommand(_ => TranslationEditor());
            StringsEditorCommand = new RelayCommand(_ => StringsEditor());
        }

        private void ImageEditor()
        {
            SelectedOption = EditorType.Image;
            this.DialogResult = true;
            this.Close();
        }
        private void DataEditor()
        {
            SelectedOption = EditorType.Data;
            this.DialogResult = true;
            this.Close();
        }
        private void OmegaDataEditor()
        {
            SelectedOption = EditorType.Omega;
            this.DialogResult = true;
            this.Close();
        }
        private void DeckEditor()
        {
            SelectedOption = EditorType.Deck;
            this.DialogResult = true;
            this.Close();
        }
        private void CodeEditor()
        {
            SelectedOption = EditorType.Code;
            this.DialogResult = true;
            this.Close();
        }
        private void BanListEditor()
        {
            SelectedOption = EditorType.BanList;
            this.DialogResult = true;
            this.Close();
        }
        private void TranslationEditor()
        {
            SelectedOption = EditorType.Translation;
            this.DialogResult = true;
            this.Close();
        }
        private void StringsEditor()
        {
            SelectedOption = EditorType.Strings;
            this.DialogResult = true;
            this.Close();
        }
    }
}
