# Filter Cards

## Overview

**Filter Card** is a feature that allows users to filter Cards in the current Tab's [Primary List](../../../../Concepts/English/ItemList.md#primary-list) using another file or based on the language used in the `Desc` content of the Cards themselves.

This feature is only available in **DataEditor** and **OmegaDataEditor**.

Filter Card supports three filtering methods:

- **Filter by Database File**: Uses data from another [Card Database](../../../../Concepts/English/CardData.md#card-database) file as a reference source to filter Cards in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list).

- **Filter by Deck File**: Uses data from a [Deck]() file as a reference source to filter Cards in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list).

- **Filter by Language**: Uses the `Desc` content of Cards in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) to detect their language and perform filtering.

<a id="filter-by-database"></a>
## I. Filter by Database File

![FilterByCDB](../../../../Images/English/Card/FilterCard/FilterByCDB.png)

1. Enter the path to a [Card Database](../../../../Concepts/English/CardData.md#card-database) file in the **Filter File Path** text box.

- For instructions on how to enter a file or folder path, see [Entering Paths](../../../../Concepts/English/PathInput.md).

2. Select one of the two filtering modes:

- **Different Cards**: Keeps only the Cards in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) whose Card IDs do not exist in the selected [Card Database](../../../../Concepts/English/CardData.md#card-database) file specified in Step 1.

- **Duplicate Cards**: Keeps only the Cards in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) whose Card IDs also exist in the selected [Card Database](../../../../Concepts/English/CardData.md#card-database) file specified in Step 1.

3. Click the **Filter** button.

After clicking **Filter**, the application will read the [Card Database](../../../../Concepts/English/CardData.md#card-database) file selected in Step 1 to generate a [Supplementary List](../../../../Concepts/English/ItemList.md#supplementary-list). It will then use the [Supplementary List](../../../../Concepts/English/ItemList.md#supplementary-list) to filter the Cards in the current Tab's [Primary List](../../../../Concepts/English/ItemList.md#primary-list) according to the selected filtering mode.

<a id="filter-by-deck"></a>
## II. Filter by Deck File

![FilterByCDB](../../../../Images/English/Card/FilterCard/FilterByYDK.png)

1. Enter the path to a **Deck** file in the **Filter File Path** text box.

- For instructions on how to enter a file or folder path, see [Entering Paths](../../../../Concepts/English/PathInput.md).

2. Select one of the two filtering modes:

- **Different Cards**: Keeps only the Cards in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) whose Card IDs do not exist in the selected [Deck]() file specified in Step 1.

- **Duplicate Cards**: Keeps only the Cards in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) whose Card IDs also exist in the selected [Deck]() file specified in Step 1.

3. Click the **Filter** button.

After clicking **Filter**, the application will read the [Deck]() file selected in Step 1 to generate a [Supplementary List](../../../../Concepts/English/ItemList.md#supplementary-list). It will then use the [Supplementary List](../../../../Concepts/English/ItemList.md#supplementary-list) to filter the Cards in the current Tab's [Primary List](../../../../Concepts/English/ItemList.md#primary-list) according to the selected filtering mode.

<a id="filter-by-language"></a>
## III. Filter by Language

![FilterByCDB](../../../../Images/English/Card/FilterCard/FilterByLang.png)

### 1. Filter by Language

**Filter by Language** is a feature that allows users to filter Cards in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) based on the language used in their `Desc` content.

Currently, this feature only supports the following languages:

- English (EN-US)
- Vietnamese (VI-VN)
- Chinese (ZH-CN)
- Japanese (JA-JP)
- Korean (KO-KR)

**Filtering Modes:** There are two filtering modes:

- **Include Language:** Keeps Cards whose `Desc` content contains the selected language.
- **Exclude Language:** Keeps Cards whose `Desc` content does not contain the selected language.

**How to Use:**

1. Select the language you want to use for filtering from the dropdown list.

2. Select a filtering mode:

- **Include Language:** Keeps Cards whose `Desc` content contains the selected language.
- **Exclude Language:** Keeps Cards whose `Desc` content does not contain the selected language.

3. Click the **Filter** button.

### 2. Filter by Pendulum Language

**Filter by Pendulum Language** is a feature that allows users to filter **Pendulum Cards** in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) based on the format of their `Desc` content.

**Pendulum Cards** have different `Desc` formats depending on the Game Engine and language. This feature allows users to identify and filter Cards based on their corresponding formats.

The supported language formats are not limited to a predefined set. New formats can be added as needed.

**Note:** When using this feature, non-Pendulum Cards are automatically hidden from the filtering results.

**Filtering Modes:** There are two filtering modes:

- **Include Language:** Keeps Cards whose `Desc` content contains the selected language.
- **Exclude Language:** Keeps Cards whose `Desc` content does not contain the selected language.

**How to Use:**

1. Select the language you want to use for filtering from the dropdown list.

2. Select a filtering mode:

- **Include Language:** Keeps Cards whose `Desc` content contains the selected language.
- **Exclude Language:** Keeps Cards whose `Desc` content does not contain the selected language.

3. Click the **Filter** button.

## IV. Clear Filters

After applying filters, if you want to restore the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) to its initial state (removing all applied filter conditions), follow these steps:

- At the current Item Tab, right-click the **Filter Cards** button.

- Select **Clear Filters** from the context menu.

After performing these steps, the applied filter conditions will be removed and the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) will be restored to its initial state.

---

Previous:

[← Data Editor](../../Windows/DataEditor.md)

[← Omega Data Editor](../../Windows/OmegaDataEditor.md)
