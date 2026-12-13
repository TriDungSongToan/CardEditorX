# Rarity List Structure

This document describes the Rarity List data structure supported by CardEditorX.

## Rarity List Database

The Rarity List Database is a SQLite database consisting of a single table named `RareList`.

### Table: `RareList`

| Column      | Data Type    | Constraint    | Description                 |
|-------------|--------------|---------------|-----------------------------|
| `IdRare`    | `INTEGER`    | `PRIMARY KEY` | Unique identifier of the rarity entry. |
| `Name`      | `TEXT`       | None          | Name of the rarity. |
| `Code`      | `INTEGER`    | None          | Bit position assigned to the rarity. The corresponding bit flag value is calculated using the formula: 2<sup>Code</sup>. |
| `ImagePath` | `TEXT`       | None          | Path to the image used as the rarity label for this rarity. |


## Code Values and Bit Flags

The `Code` column in the Rarity List Database stores the decimal bit flag value of each rarity level.

However, in Rarity Management, the `Code` value displayed in the user interface represents the bit position, starting from `0`.

When loading data from the database, CardEditorX converts the stored decimal value into its corresponding bit position.

When adding or editing a rarity level, the bit position displayed in the user interface is converted back into its decimal bit flag value before being saved to the database.

The relationship between these values is illustrated below:

| Rarity Name | Code (Database) | Code (UI) | Bit Flag Value (Decimal)   |
|-------------|----------------:|----------:|---------------------------:|
| Normal      | 1               | 0         | 1 (2<sup>0</sup>)          |
| Rare        | 2               | 1         | 2 (2<sup>1</sup>)          |
| Super Rare  | 4               | 2         | 4 (2<sup>2</sup>)          |
| Ultra Rare  | 8               | 3         | 8 (2<sup>3</sup>)          |
| Secret Rare | 16              | 4         | 16 (2<sup>4</sup>)         |

The bit flag value is calculated using the following formula:

`Bit Flag Value` = 2<sup>`Code (UI)`</sup>

### Combining Multiple Rarity Levels

A card can have multiple rarity levels simultaneously. The `rare` value in the **Rarity Card Database** is the sum of the bit flag values corresponding to those rarity levels.

For example, if a card has both **Normal** and **Super Rare** rarities:

rare = 1 (Normal) + 4 (Super Rare) = 5

The decimal value `5` has a binary representation of `101`, in which the bits at positions `0` and `2` are set. These two bit positions correspond to **Normal** and **Super Rare**, respectively.

Due to the nature of this structure, `Code` values in the user interface MUST start from 0 and increase sequentially in ascending integer order (0, 1, 2, 3, ...).

Each Code value MUST be unique and MUST NOT be duplicated.

---

Next:

[Genesys Card Structure →](./GenesysCardStructure.md)

[Rarity Card Structure →](./RarityCardStructure.md)

Back to:

[← Card Database Structure](CardDatabaseStructure.md)

[← Rarity Manager](../../UserGuide/English/Manager/RarityManager.md)
