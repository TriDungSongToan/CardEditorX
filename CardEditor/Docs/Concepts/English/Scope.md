# Scope

## Overview

**Scope** determines which items are affected when an operation is executed.

CardEditorX provides several Scope options, allowing users to control the range of items to be processed without having to manually select or filter items beforehand.

Scope is determined based on the Item collections managed by the currently active **Editor**.

## Available Scopes

CardEditorX provides three **Scope** options:

| Scope                | Description    |
|----------------------|----------------|
| **Selected Cards**   | Processes all items currently selected in the Data Grid. |
| **Found Cards**      | Processes all items currently displayed in the Data Grid. |
| **All Cards**        | Processes all items stored in the Item List of the currently active Editor. |

Each **Editor** maintains its own Item List. Operations that work with an Item List use the data collection belonging to the currently active **Editor**.

<a id="selected-cards"></a>
### Selected Cards

**Selected Cards** refers to all items currently selected in the Data Grid.

This collection contains only selected items, regardless of how many other items are currently displayed.

<a id="found-cards"></a>
### Found Cards

**Visible Cards** refers to all items currently displayed in the Data Grid.

The contents of this collection depend on the currently applied filters:

- When no filters are applied, **Found Cards** contains all items in the Item List.
- When filters are applied, **Found Cards** contains only items that match the filter criteria.

<a id="all-cards"></a>
### All Cards

**All Cards** refers to all items currently stored in the Item List of the active **Editor**.

This collection is independent of the current filters and selection. Items that are not displayed in the Data Grid are still included in this collection.

---

Back to:

[← Create Image](../../UserGuide/English/Card/CreateImage/CreateImage.md)

[← Item Editor](../../UserGuide/English/Data/ItemEditor/ItemEditor.md)

[← Rarity Manager](../../UserGuide/English/Manager/RarityManager.md)

[← Genesys Manager](../../UserGuide/English/Manager/GenesysManager.md)
