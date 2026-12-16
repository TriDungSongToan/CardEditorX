# Item List

## Overview

CardEditorX uses two types of Item Lists when performing data management operations: **Primary List** and **Supplementary List**.

These terms provide a consistent distinction between existing data managed by the active **Editor** and external data imported for processing.

<a id="primary-list"></a>
## Primary List

The **Primary List** is the collection of items currently stored and managed by the active **Editor**.

Each supported Item Tab maintains its own **Primary List**:

| Tab Item        | Item Type     |
|-----------------|---------------|
| DataEditor      | `Card`        |
| OmegaDataEditor | `CardOmega`   |
| BanListEditor   | `CardBanList` |

The **Primary List** contains the main dataset currently managed by the active **Editor**.

Operations that modify existing items or add new items generally apply their changes to this list.

<a id="supplementary-list"></a>
## Supplementary List

The **Supplementary List** is a separate collection of items loaded from an external data source for data management operations.

This list is used by features such as:

- **Import data**
- **Replace Field**
- **Filter Card**

The **Supplementary List** serves as the source of imported data. Its items are compared against the **Primary List**, typically based on their IDs, to determine whether existing items should be updated or new items should be added.

The **Supplementary List** is completely independent of the **Primary List** and does not represent the main dataset managed by the active **Editor**.

<a id="usage-of-lists"></a>
## Usage of the Lists

The following table summarizes the purpose of each list:

| List                  | Purpose           |
|-----------------------|-------------------|
| **Primary List**      | Stores the items currently managed by the active **Editor**. |
| **Supplementary List**| Stores items loaded from external data sources for data management operations. |

The terms **Primary List** and **Supplementary List** are used consistently throughout the documentation to distinguish between these two datasets.

---

Back to:

[← Data Editor](../../UserGuide/English/Windows/DataEditor.md)

[← Omega Data Editor](../../UserGuide/English/Windows/OmegaDataEditor.md)

[← BanList Editor](../../UserGuide/English/Windows/BanListEditor.md)

[← Filter Cards](../../UserGuide/English/Card/FilterCard/FilterCard.md)

[← Create Images](../../UserGuide/English/Card/CreateImage/CreateImage.md)

[← Item Editor](../../UserGuide/English/Data/ItemEditor/ItemEditor.md)
