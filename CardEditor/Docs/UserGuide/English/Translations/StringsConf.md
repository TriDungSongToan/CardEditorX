# Strings Config Editor

**Strings Config Editor** is designed to help users manage, compare, and maintain consistency across **strings** files in the game.

When the game receives an update, the original **strings** files may be modified by the developers. To ensure that translations remain synchronized with the latest version of the game, users can use **Strings Config Editor** to compare the updated source **strings** file with the existing **strings** files.

The editor helps identify newly added **string** entries, entries that remain unchanged, and entries that have been removed. This allows users to easily manage and update **strings** files without having to manually review thousands of lines.

## Overview

![String Config Editor](../../../Images/English/Translations/StringsConf.png)

**Strings Config Editor** provides a table-based interface that allows users to view, compare, and edit translation entries stored in Strings.conf files.

Each language has its own Strings.conf file. The editor uses a source file (usually EN-US) as the reference and compares it with the corresponding translated file to identify translation entries that need attention.

## 1. File Format

The Strings.conf file consists of individual lines, with each line following this format:

```conf
![type] [ID] [Content]
```

For easier management, string entries are organized into separate **Sections**. Each Section begins with a line starting with the `#` character. All valid entries following this header belong to that **Section** until another **Section** header is encountered.

Example:

```conf
!system 1 Normal Summon
!system 2 Special Summon
!system 3 Flip Summon
!system 4 Normal Summoned
#!system 5 Special Summoned
!system 6 Flip Summoned
!system 7 Activate
!system 10 Remove Counter(s)
#!system 11 Pay LP
!system 12 Remove Material(s)
!system 20 During the Draw Phase.
!system 21 During the Standby Phase.
```

Entries beginning with the `#` character will be treated as disabled.

## 2. Data Loading and Comparison

1. Enter the path to the source **Strings.conf** file in the **Source File** text box.

2. Enter the path to the translated **Strings.conf** file in the **Translation File** text box.

3. Click the **Merge** button.

For instructions on entering file or directory paths, see [Path Input](../../../Concepts/English/PathInput.md).

When loading string data, the editor reads both the **Source File** and the corresponding **Translation File**.

### Entry Recognition

Each line is evaluated to determine whether it represents a valid entry, a disabled entry, a Section header, or an invalid line.

The following formats are recognized:

| Format                    | Description        |
|---------------------------|--------------------|
| ![type] [ID] [Content]    | A valid enabled entry.|
| #![type] [Any Text]       | A valid disabled entry.|
| #[type] [Any Text]        | A valid disabled entry.|
| #[Any Text]               | A Section header.|

A string is recognized as a valid `[type]` if it has previously appeared as the `type` of another valid entry.

Lines that do not match any of the supported formats are considered invalid and ignored.

Note: Entries beginning with `#` are not necessarily **Section** headers. Depending on their format and content, they may represent disabled entries.

### Data Parsing and Merging

The **Strings Editor** processes both files and extracts the following information from each valid entry:

- **Type**: The entry type.
- **ID**: The entry identifier.
- **Content**: The text associated with the entry.
- **Off**: Whether the entry is enabled or disabled.

Entries from both files are matched using the combination of `[Type]` and `[ID]` as the matching key.

After matching, the **Strings Editor** displays the merged data in separate DataGrid columns:

- **Disabled**: The CheckBox state retrieved from the **Source File**. When checked, it indicates that the entry is disabled.
- **Type**: The entry type.
- **ID**: The entry identifier.
- **Source** Content: The Content from the Source File.
- **Translation Content**: The Content from the Translation File.
- **Status**: The translation status of the entry.

This approach preserves existing translations while allowing users to compare source and translated content side by side, making it easier to identify entries that require attention or modification.

## 3. Editor Layout

The **Strings Editor** interface consists of two main areas:

- Section List (Left Panel): Displays all Sections found in the Strings data. When a Section is selected, its corresponding entries are displayed in the Data Grid.
- 
- String Data Grid (Right Panel): Displays the String entries belonging to the currently selected Section.

The Data Grid consists of the following columns:

| Column              |    Description     |
|---------------------|--------------------|
| Off                 | A CheckBox indicating whether the entry is enabled or disabled. Editable.|
| Type                | Displays the type of the String entry (e.g., system, victory, counter, etc.). Read-only. |
| ID                  | Displays the unique identifier of the String entry. Read-only. |
| Source Content      | Displays the original content retrieved from the Source File. Read-only. |
| Translation Content | Displays the translated content retrieved from the Translation File. Editable. |
| Status              | Indicates the current translation status of the entry. Each status is represented by a distinct color. |

## 4. String Status

Each String entry is assigned one of the following statuses:

| Status        | Color    | Description       |
|---------------|----------|-------------------|
| Translated    | Green    | The entry has an existing translation and does not require further action.|
| UnTranslated  | Orange   | The entry does not have a translation and needs to be translated.|
| Deleted       | Red      | The entry exists in the Strings File but is no longer present in the Source File.|
| New           | Blue     | The entry has been newly added to the Source File and requires translation.|

**Important:** Entries displayed in Green (Translated) are considered complete. All entries displayed in other colors require attention and should be reviewed or handled accordingly.

## 5. Saving Files

By default, the editor saves the current content to the Translation File. The Source File is used for reference only and will not be modified.

To save the translated content as a new file, use the Save As function in either of the following ways:

- Select `File` → `Save As` from the menu bar.
- Press `Ctrl` + `Shift` + `S`.

---

[Translation Config Editor →](../Translations/TranslationConf.md)

Next:

[Rarity Manager →](../Manager/RarityManager.md)

[Genesys Manager →](../Manager/GenesysManager.md)

Previous:

[← DeckEditor](../Windows/DeckEditor.md)

[← Getting Started](../GettingStarted.md)
