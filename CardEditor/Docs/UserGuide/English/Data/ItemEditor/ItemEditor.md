# Item Editor

## Overview

Item Editor provides a set of tools for managing and editing Card data in CardEditorX.

This tool allows users to perform text replacement operations, update specified data fields, import data, and apply specialized processing to Card descriptions. These operations can be applied to multiple Cards at once, reducing the need to edit each Card manually.

Access **Item Editor** through the menu **Data** → **Item Editor**.

This feature is only available when one of the supported data editing tabs is active.

<a id="supported-tabs"></a>
## Supported Tabs

Item Editor is only available in the following tabs:

- **[Data Editor](../../Windows/DataEditor.md)** – Work with YGO Card data (YGOPro, EDOPro, MDPro).
- **[Omega Data Editor](../../Windows/OmegaDataEditor.md)** – Work with Omega Card data (YGO OMEGA).
- **[BanList Editor](../../Windows/BanListEditor.md)** – Work with BanList Card data.

The two features [Pendulum Language](#pendulum-language) and [Credit Team](#credit-team) are only available in [Data Editor](../../Windows/DataEditor.md) and [Omega Data Editor](../../Windows/OmegaDataEditor.md).

<a id="filter-settings"></a>
## Filter Settings

![FilterSettings](../../../../Images/English/Data/ItemEditor/FilterSettings.png)

**Filter Settings** provides configuration options for text search and matching operations.

These settings determine how text is matched when performing operations such as **[Replace Text](#replace-text)**.

Available options include:

| Option                 | Description |
|------------------------|-------------|
| **Advanced Filter**    | Enables advanced filtering rules. |
| **Match Case**         | Makes text matching case-sensitive. |
| **Match Prefix**       | Matches text at the beginning of a word or text segment. |
| **Match Suffix**       | Matches text at the end of a word or text segment. |
| **Whole Words**        | Matches complete words rather than partial word occurrences. |
| **User Wildcards**     | Enables wildcard characters in the search pattern. |
| **Ignore Punctuation** | Ignores punctuation when matching text. |
| **Ignore White-Space** | Ignores whitespace characters when matching text. |

These settings help users control text matching more flexibly and accurately without manually editing the original Card descriptions.

<a id="replace-text"></a>
## Replace Text

![FilterSettings](../../../../Images/English/Data/ItemEditor/ReplaceText.png)

**Replace Text** searches for specified text within the descriptions of Cards in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) and replaces matching instances with different text content.

The interface provides the following fields:

- **Find what** – The text to search for.
- **Replace with** – The text used for replacement.
- **[Scope](../../../../Concepts/English/Scope.md)** – Determines which Cards will be processed.

When executed, the operation performs the following steps:

1. Retrieves the list of items within the selected [Scope](../../../../Concepts/English/Scope.md).
2. Reads the description content (`Item.desc`) of each item.
3.Searches for instances matching the specified **Find what** value.
4. Replaces matching instances with the **Replace with** content.

The text matching process follows the configurations defined in [Filter Settings](#filter-settings).

<a id="replace-field"></a>
## Replace Field

![FilterSettings](../../../../Images/English/Data/ItemEditor/ReplaceField.png)

**Replace Fields** replaces the data of items in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) for the selected fields with data imported from an external source.

Additionally, this feature allows users to add new items that do not already exist in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) by enabling the **Add New Cards** option.

**How to Use:**

1. Enter the path to a [Card Database](../../../../Concepts/English/CardData.md#card-database) file in the **Replace File Path** text box.

2. Select a data format from the **Format** list.

3. A list of data fields corresponding to the selected **Format** will appear. Select one or more fields to be replaced.

4. Enable or disable the **Add New Cards** option.

5. Click the **Replace** button.

A format and at least one data field must be selected before this operation can be performed.

The application reads the data from the specified file into a separate collection called the [Supplementary List](../../../../Concepts/English/ItemList.md#supplementary-list).
It then compares the items in the [Supplementary List](../../../../Concepts/English/ItemList.md#supplementary-list) with those in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) based on their IDs.

The process follows these rules:

**Existing Items**

If an imported item has an ID that already exists in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list), only the selected data fields are replaced with the corresponding data from the imported item.

Unselected fields remain unchanged.

**New Items**

If an imported item has an ID that does not exist in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list):

- If **Add New Cards** is enabled, the item is added to the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) along with all of its data fields.
- **If Add New Cards** is disabled, the item is ignored.

Replace Fields does not use [Scope](../../../../Concepts/English/Scope.md).

<a id="import-data"></a>
## Import Data

![FilterSettings](../../../../Images/English/Data/ItemEditor/ImportData.png)

**Import Data** allows users to import data from an external file into the [Primary List](../../../../Concepts/English/ItemList.md#primary-list).

Additionally, this feature also allows users to replace the data of existing items in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) for individually selected fields.

**How to Use:**

1. Enter the path to a [Card Database](../../../../Concepts/English/CardData.md#card-database) file in the **Import File Path** text box.

2. Select a data format from the **Format** list.

3. A list of data fields corresponding to the selected **Format** will appear. You can optionally select one or more fields.

4. Click the **Import** button.

Unlike **Replace Fields**, selecting data fields is optional.
Users can perform Import Data without selecting any fields.

The application reads the data from the specified file into a separate collection called the [Supplementary List](../../../../Concepts/English/ItemList.md#supplementary-list).
It then compares the items in the [Supplementary List](../../../../Concepts/English/ItemList.md#supplementary-list) with those in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) based on their IDs.

The process follows these rules:

**New Items**

If an imported item has an ID that does not exist in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list), the item is added to the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) along with all of its data fields.

**Existing Items**

If an imported item has an ID that already exists in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list), only the selected data fields are replaced with the corresponding data from the imported item.
If no fields are selected, existing items remain unchanged.

**Import Data** does not use [Scope](../../../../Concepts/English/Scope.md).

<a id="pendulum-language"></a>
## Pendulum Language

![FilterSettings](../../../../Images/English/Data/ItemEditor/PendulumLanguage.png)

**Pendulum Language** automatically converts the `Card Desc` format of Pendulum Cards between supported language formats.

This feature is only available in **[Data Editor](../../Windows/DataEditor.md)** and **[Omega Data Editor](../../Windows/OmegaDataEditor.md)**.

Different Game Engines use different mechanisms to display Card images and text.

For example, YGOPro/EDOPro directly displays the physical image files of Cards and renders `Card Desc` content as plain text.

However, other Engines, such as MDPro, automatically render Card images and text using Artwork (physical image files) and data from the Database.
For these Engines, each language requires its own `Card Desc` format. Using an incorrect format will cause errors in the Engine's interface rendering process.

**Pendulum Language** automatically detects the current language format of the `Card Desc` and converts it to the format corresponding to the selected target language.
Users do not need to specify the source language or filter Pendulum Cards before performing this operation.

### Language Format Conversion

To convert the language format:

- Select the target language from the Language dropdown.
- Select a [Scope](../../../../Concepts/English/Scope.md).
- Click **Apply Language**.

The application identifies the Pendulum Cards within the selected [Scope](../../../../Concepts/English/Scope.md) and converts their Card Desc sections to the corresponding language format.

This operation only converts the format of the `Card Desc` section. It does not translate the actual text content of the cards.

### Rollback

**Pendulum Language** supports Rollback, allowing users to restore the `Card Desc` sections to their state before the most recent Apply Language operation.

**Rollback** supports only one level. Users can only undo the most recently applied operation.

**Rollback** data is stored temporarily and will be lost when CardEditorX is closed.

<a id="credit-team"></a>
## Credit Team

![FilterSettings](../../../../Images/English/Data/ItemEditor/CreditTeam.png)

**Credit Team** manages attribution information added to the `Desc` section of Cards.

This feature is only available in **[Data Editor](../../Windows/DataEditor.md)** and **[Omega DataEditor](../../Windows/OmegaDataEditor.md)**.

Instead of manually adding attribution information to the description of each Card, users can create and manage reusable Credit entries in the **Credit Database**.

### Credit Database

Information about the structure and data fields of the Credit Database is described in [Credit Database Structure](../../../../Structure/English/CreditStructure.md).

### Apply Credit

To apply a Credit:

1. Create or select a Credit entry from the Credit Database.
2. Select a [Scope](../../../../Concepts/English/Scope.md).
3. Click **Apply**.

The selected Credit will be added to the descriptions of all Cards within the selected [Scope](../../../../Concepts/English/Scope.md).

The Credit is applied using the following structure:

When a Credit Footer is specified:

```text
[Credit Header]
Credit Desc
[Credit Footer]
```

When no Credit Footer is specified, the Credit extends from the Credit Header to the end of the Card's description.

Each Card can contain only one applied Credit at a time. When a new Credit is applied, the previously applied Credit is removed before the new Credit is added.

### Remove Credit

Removing a Credit deletes the applied Credit from Cards within the selected [Scope](../../../../Concepts/English/Scope.md).

The application identifies the Credit based on its Credit Header:

- If a Credit Footer is specified, the Credit region extends from the Credit Header to the end of the Credit Footer.
- If no Credit Footer is specified, the Credit region extends from the Credit Header to the end of the Card's description.

Only Cards within the selected [Scope](../../../../Concepts/English/Scope.md) are affected.

### Rollback

**Credit Team** supports Rollback, allowing users to restore the `Card Desc` sections to their state before the most recent Apply operation.

**Rollback** supports only one level. Users can only undo the most recently applied operation.

Rollback data is stored temporarily and will be lost when CardEditorX is closed.

---

Back to:

[← Data Editor](../../Windows/DataEditor.md)

[← Omega Data Editor](../../Windows/OmegaDataEditor.md)

[← BanList Editor](../../Windows/BanListEditor.md)

[← Getting Started](../../GettingStarted.md)
