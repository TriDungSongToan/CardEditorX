# Card Archive

CardEditorX allows users to open compressed archive files in ZIP format, regardless of their file extensions (e.g., `.ypk`, `.zip`, or other extensions).

Once opened, the application displays a list of entries contained in the archive, allowing users to directly view, edit, save, and search for entries without manually extracting or re-compressing the archive.

## Overview

![Archive](../../../../../Images/English/File/Open/Archive/Archive.png)

The **Card Archive** feature provides a centralized workspace for managing entries within an archive file.

Entries are automatically identified and categorized into data groups based on their file extensions. Users can search, view, and perform relevant operations on each entry type directly within the interface.

## Opening a Card Archive

To begin working with Card Data Package, open a supported Card Archive File using one of the following methods:

>If you have registered the [Windows Registry Keys](../../../Registry/Registry.md), you can open a Card Archive File using any of the following methods:

- Right-click a Card Archive file (`*.ypk`, `*.zip`), select `Open With`, then choose `CardEditorX`.
- Open `CardEditorX` and select `File` → `Open` → `Card Archive` and choose a Card Archive file.
- Open `CardEditorX` and press the key combination `Ctrl + O + A`.

>If you have **NOT** registered the [Windows Registry Keys](../../../Registry/Registry.md), you can only open a Card Archive File using the following methods:

- Open `CardEditorX` and select `File` → `Open` → `Card Archive` and choose a Card Archive file.
- Open `CardEditorX` and press the key combination `Ctrl + O + A`.

## Main Workspace

The main workspace of the **Card Archive** feature consists of two areas:

### 1. Archive File Selection Area

Located in the upper section of the interface, this area includes:

- **Card Archive** text box: Displays the path to the archive file.
- **Load** button: Loads and reads the contents of the selected archive file.

Once the archive is loaded successfully, the application analyzes its contents and categorizes entries into the supported data groups.

### 2. Entry List Area

Located in the lower section of the interface, this area is divided into tabs displaying valid entries contained in the archive.

Entries are automatically categorized into four groups, each corresponding to a TabItem:

- **Card Database:** Displays Card Database entries with one of the following file extensions:

`.db`, `.cdb`, `.bytes`, `.sqlite`, `.xlsx`, `.xlsm`, `.xltx`, `.xltm`, `.ceds`, `.json`

- **Card Script:** Displays Card Script entries with one of the following file extensions:

`.lua`, `.txt`, `.md`, `.log`, `.yml`, `.conf`

- **Deck:** Displays Deck entries with the following file extension:

`.ydk`

- **BanList:** Displays BanList entries with the following file extension:

`.lflist.conf`

**Entry Classification Rules**

CardEditorX only displays valid entries belonging to the supported data groups.

- Entries with supported file extensions are categorized and displayed in their corresponding TabItems.
- Entries that do not belong to any supported data group are considered invalid and are ignored.
- Entries containing no data (empty entries) are treated as folder and are also ignored.

### 3. Entry Search and Filtering

Each TabItem provides independent search and filtering functionality for entries by name.

The search feature supports partial name matching and is case-insensitive. Users do not need to enter the full entry name to find a specific entry.

Leading and trailing whitespace is automatically trimmed from the search keyword. When the search keyword is empty, all valid entries in the corresponding group are displayed.

Search results are updated whenever the search keyword changes. Searching within one TabItem does not affect the entries displayed in other TabItems.

## Working with Entries

After successfully loading a Card Archive file, users can select one or multiple entries to open and work with in the main CardEditorX interface.

1. Selecting Entries

- In the **Card Archive** window, select the TabItem corresponding to the data type you want to open.
- Find and select the desired entries from the list.

CardEditorX supports selecting multiple entries using the following operations:

- `Ctrl` + `Click`: Select or deselect individual entries.
- `Shift` + `Click`: Select a consecutive range of entries in the list.

2. Opening Entries

After completing the selection, click the **Open** button in the **Card Archive** window.
CardEditorX opens the selected entries as corresponding tabs in the main interface.

Each entry is opened in a separate tab and uses the editor associated with its data type.

**Handling Entries That Are Already Open**

If a selected entry already exists in the MainWindow, CardEditorX will not create an additional tab:

- If the currently active tab is already displaying that entry, the application keeps the current state unchanged.
- If the currently active tab is displaying a different entry, the application switches to the tab containing the previously opened entry.

**Opening Additional Entries**

After clicking **Open**, the **Card Archive** window remains open. Users can continue selecting and opening additional entries without reopening the window.

If an entry cannot be opened, CardEditorX continues processing the remaining entries in the selection.

---

Next:

[Image Editor →](../../../Windows/ImageEditor.md)

Previous:

[← Configuration](../../../Settings/Configuration.md)

[← Getting Started](../../../GettingStarted.md)
