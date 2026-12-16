# Rarity Card Structure

This document describes the **Rarity Card** data structure supported by CardEditorX, as well as the available file formats for storing and exchanging Rarity Card data.

**Rarity Manager** is a module in CardEditorX responsible for managing Card Rarity data. It is designed to load, process, store, and exchange Card Rarity data using supported [Card Database](../../Concepts/English/CardData.md#card-database) formats.

Rarity Manager supports two types of data sources:

- [Card Rarity Database](#rarity-card-database): A specialized data structure designed specifically for **Rarity Manager**, containing card information (ID, Name) and their corresponding rarity data.

- [Card Database](../../Concepts/English/CardData.md#card-database): A Card Database structure compatible with CardEditorX. These files only need to provide the Card ID and Card Name of each Card. For more details, refer to [Card Database Structure](CardDatabaseStructure.md).

<a id="rarity-card-database"></a>
## Rarity Card Database

Rarity Card Database is an SQLite database containing a single table named `RareCard`.

Table: `RareCard`

| Column Name | Data Type    | Constraint  | Description                 |
|-------------|--------------|-------------|-----------------------------|
| id          | INTEGER      | PRIMARY KEY | Unique identifier.          |
| name        | TEXT         | Không có    | Card name.                  |
| rare        | INTEGER      | NOT NULL    | Card rarity value.          |

### Rarity Bit Flags

The `rare` column stores rarity data as bit flags, where each bit represents a rarity level.

A card can have multiple rarity levels simultaneously by combining the corresponding bit flag values using the Bitwise OR operation.

Each rarity level is assigned a unique bit position, and its bit flag value is calculated using the following formula: 2<sup>Code</sup>.

Example:

| Rarity     | Bit Flag Value | Binary Representation |
|------------|---------------:|----------------------:|
| Normal     | 1              | 001                   |
| Rare       | 2              | 010                   |
| Super Rare | 4              | 100                   |

If rare = 5, its binary representation is 101, meaning that the card simultaneously possesses two rarity levels: `Super Rare` and `Normal`.

For more information about the Rarity List structure and the codes assigned to each rarity level, refer to [Rarity List Structure](RarityListStructure.md).

---

Next:

[Genesys Card Structure →](./GenesysCardStructure.md)

[Rarity List Structure →](./RarityListStructure.md)

Back to:

[← Card Database Structure](RarityListStructure.md)

[← Rarity Manager](../../UserGuide/English/Manager/RarityManager.md)
