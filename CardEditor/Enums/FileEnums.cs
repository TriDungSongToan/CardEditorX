namespace CardEditor.Enums
{
    public enum CardListFormat
    {
        YGONoFlag = 0,
        YGOHasFlag = 1,
        OMEGA = 2,
        BanList = 3,
    }
    public enum FileType
    {
        Database = 0,
        Excel = 1,
        Ceds = 2,
    }
    public enum RecentFileType // Feature with a file-opening history
    {
        Archive = 0,
        Database = 1,
        Script = 2,
        Deck = 3,
        BanList = 4,
        Translation = 5,
        Strings = 6
    }
    public enum FileLocation
    {
        PhysicalFile = 0,
        ZipEntry = 1,
        DBCell = 2,
        DBCellZipEntry = 3,
    }
    public enum FeatureItem // Feature without file-opening history
    {
        ImageEdit = 0,
        ScriptSupport = 1,
        RarityManager = 2,
        GenesysManager = 3,
        ChatBot = 4,
        UserGuide = 5,
    }
}
