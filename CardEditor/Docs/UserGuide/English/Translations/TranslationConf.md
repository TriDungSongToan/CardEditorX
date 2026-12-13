# Translation Config Editor

The **Translation Config Editor** is designed to help users manage, compare, and maintain consistency across game translation files.

When the game receives an update, the original **translation** files may be modified by the developers. To ensure that translations remain synchronized with the latest version of the game, users can use **Strings Config Editor** to compare the updated source **translation** file with the existing **translation** files.

The editor helps identify newly added **Translation** entries, entries that remain unchanged, and entries that have been removed. This allows users to easily manage and update **Translation** files without having to manually review thousands of lines.

## Overview

![Translation Config Editor](../../../Images/English/Translations/TranslationConf.png)

The **Translation Config Editor** provides a table-based interface that allows users to view, compare, and edit translation entries stored in Translation.conf files.

Each language has its own Translation.conf file. The editor uses a source file (usually EN-US) as a reference, then compares it with the corresponding translation file to identify entries that need to be reviewed and updated.

## 1. File Format

A Translation.conf file consists of multiple individual lines, each following the format below:

```conf
[Original Content]->[Translated Content]
```

For easier management, translation entries are organized into separate Sections.

Example:

```conf

# Adventures / Duel Expedition
Add one bundle to your run collection, then refine your deck.->Add one bundle to your run collection, then refine your deck.
Add WATER and FIRE allies with their matching Fusion Monsters.->Add WATER and FIRE allies with their matching Fusion Monsters.

# Adventures / Hub and campaigns
Adventure content is missing.->Adventure content is missing.
All Solo Gates are now completed.->All Solo Gates are now completed.

```

## 2. Data Loading and Comparison

1. Enter the path to the source **Strings.conf** file in the **Source File** text box.

2. Enter the path to the translated **Strings.conf** file in the **Translation File** text box.

3. Click the **Merge** button.

For instructions on entering file or directory paths, see [Path Input](../../../Concepts/English/PathInput.md).

When loading translation data, the editor reads each line from both the Source File and the corresponding **Translation File** sequentially.

Each valid entry is split into two parts using the `->` delimiter:

- **Left-hand side:** The Original Content, used as a key to match entries between the two files.

- **Right-hand side:** The text corresponding to the Original Content, used as either the **Source Content** or **Translated Content**, depending on which file is being read.

The editor extracts data from each file as follows:

- Source File:

  - **Original Content:** The text on the left-hand side of the `->` delimiter.
  - **Source Content:** The text on the right-hand side of the `->` delimiter.

- Translation File:

  - **Translated Content:** The text on the right-hand side of the `->` delimiter.

  The editor then combines the extracted data by matching entries based on their **Original Content**.

  This mechanism allows existing translations to be preserved while displaying the latest source text and identifying entries that have been added, modified, or removed.

## 3. Editor Layout

The editor interface consists of two main areas:

- Section List (Left Panel): Displays all Sections found in the translation data. When a Section is selected, its corresponding entries are displayed in the Translation Data Grid.

- Translation Data Grid (Right Panel): Displays the translation entries belonging to the currently selected Section.

The Data Grid consists of the following columns:

| Column             |    Description     |
|--------------------|--------------------|
| Original Content   | The key used to match entries between the S**ource File** and the **Translation File**. Read-only. |
| Source Content     | 	The original text provided by the developers in the Source File. Read-only. |
| Translation Content| 	The translated text retrieved from the Translation File. Editable. |
| Status             | Indicates the current status of the translation entry. Each status is represented by a distinct color. |

## 4. Translation Status

Each translation entry is assigned one of the following statuses:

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

[Strings Config Editor →](../Translations/StringsConf.md)

Next:

[Rarity Manager →](../Manager/RarityManager.md)

[Genesys Manager →](../Manager/GenesysManager.md)

Previous:

[← DeckEditor](../Windows/DeckEditor.md)

[← Getting Started](../GettingStarted.md)
