# Card Database Structure

This document defines the card data structures supported by CardEditorX and the file formats that can be used to store and exchange card data.

The **DataEditor**, **Omega DataEditor**, and other modules are data management modules within CardEditorX.
They are designed to load, process, and exchange card data using various supported [Card Database](../../Concepts/English/CardData.md#card-database) formats.

Although Yu-Gi-Oh! Card Game Engines commonly use SQLite databases with the `.cdb` file extension, CardEditorX is not limited to this format. 
Instead, the application supports multiple file formats, all of which can be referred to as [Card Database](../../Concepts/English/CardData.md#card-database).

Therefore, a [Card Database](../../Concepts/English/CardData.md#card-database) file is not required to use any specific file extension. An input file only needs to provide all required card data fields and conform to the structure defined for its respective format.

CardEditorX uses a unified [Card List](../../Concepts/English/CardData.md#card-list) structure as its internal representation of card data.
Regardless of the original file format, card data must first be converted into a compatible **Card List** structure before it can be processed by the application.

## Supported Formats

Currently, CardEditorX supports the following [Card Database](../../Concepts/English/CardData.md#card-database) formats:

| Format       | Supported File Extensions            |
|--------------|--------------------------------------|
| SQLite       |`*.cdb`, `*.db`, `*.bytes`, `*.sqlite`|
| Excel        |`*.xlsx`, `*.xlsm`, `*.xltx`, `*.xltm`|
| JSON         |`*.ceds`, `*.json`, `*.txt`           |

The file format itself is not the primary requirement. As long as a file can provide a compatible data structure, CardEditorX can use it as a card data source.

Each format has its own structure and requirements, which are described in the following sections.

## Required Card Database Structure

## I. SQLite Card Database

File Extensions: `*.db`, `*.cdb`, `*.sqlite`

Currently, **Editor** supports three **SQLite Card Database**formats:

- YGO without Flag
- YGO with Flag
- OMEGA 

Although all three formats share the concept of a **SQLite Card Database**, their **table** structures are NOT entirely identical.
Specifically, the `texts` table follows the same structure across all three formats, while the `datas` table has a different structure depending on the format.

### The `texts` table

All three supported SQLite formats — `YGO Without Flag`, `YGO With Flag`, and `OMEGA` — use the same texts table structure.

![SQLite Text Structure](../../Images/Structure/SQLiteTextsStructure.png)

The texts table must contain at least the following columns:

| Column Name   | 	Data Type   | Description               |
|---------------|---------------|---------------------------|
| id            | INTEGER       | Unique Card Identifier    |
| name          | TEXT          | Card Name                 |
| desc          | TEXT          | Card Effect Description   |
| str1 ~ str16  | TEXT          | Card String               |

### The `datas` table

Each supported SQLite format uses a different `datas` table structure.

### 1. YGO Without Flag

![SQLite YGO No Flag Structure](../../Images/Structure/SQLiteDatasNoFlagStructure.png)

The **YGO Without Flag** format uses the original YGO `datas` table structure.

The table must contain the following columns:

| Column Name   | Data Type     | Description             |
|---------------|---------------|-------------------------|
| id            | INTEGER       | Identifier              |
| ot            | INTEGER       | Scope                   |
| alias         | INTEGER       | Alias                   |
| setcode       | INTEGER       | Archetype               |
| type          | INTEGER       | Type                    |
| atk           | INTEGER       | Attack                  |
| def           | INTEGER       | Defense                 |
| level         | INTEGER       | Level                   |
| race          | INTEGER       | Race                    |
| attribute     | INTEGER       | Attribute               |
| category      | INTEGER       | Category                |

### 2. YGO With Flag

![SQLite YGO Has Flag Structure](../../Images/Structure/SQLiteDatasHasFlagStructure.png)

The YGO With Flag format uses the original YGO `datas` table structure with an additional `flag` column placed immediately after the `category` column.

The table must contain the following columns:

| Column Name   | Data Type     | Description             |
|---------------|---------------|-------------------------|
| id            | INTEGER       | Identifier              |
| ot            | INTEGER       | Scope                   |
| alias         | INTEGER       | Alias                   |
| setcode       | INTEGER       | Archetype               |
| type          | INTEGER       | Type                    |
| atk           | INTEGER       | Attack                  |
| def           | INTEGER       | Defense                 |
| level         | INTEGER       | Level                   |
| race          | INTEGER       | Race                    |
| attribute     | INTEGER       | Attribute               |
| category      | INTEGER       | Category                |
| flag          | INTEGER       | Flag                    |

### 3. OMEGA

![SQLite OMEGA Structure](../../Images/Structure/SQLiteDatasOMEGAStructure.png)

This format is specifically designed for YGO OMEGA.

The table must contain the following columns:

| Column Name   | Data Type     | Description             |
|---------------|---------------|-------------------------|
| id            | INTEGER       | Identifier              |
| ot            | INTEGER       | Scope                   |
| alias         | INTEGER       | Alias                   |
| setcode       | BLOB          | Archetype               |
| type          | INTEGER       | Type                    |
| atk           | INTEGER       | Attack                  |
| def           | INTEGER       | Defense                 |
| level         | INTEGER       | Level                   |
| race          | INTEGER       | Race                    |
| attribute     | INTEGER       | Attribute               |
| category      | INTEGER       | Flag                    |
| genre         | INTEGER       | OMEGA Category          |
| script        | BLOB          | Card Script (Text)      |
| support       | BLOB          | Support Codes (Integer) |

The `datas` table includes the following additional columns:

- `genre`: Stores the YGO OMEGA category.
- `script`: YGO OMEGA stores card scripts directly in the database instead of separating them into external c<id>.lua files.
- `support`: Stores additional support codes associated with cards.
- Additionally, in this format, the `category` column serves the same purpose as the `flag` column in the YGO With Flag format.

### Linking Card Records

Across all supported SQLite formats, the `id` field is used to link records between the `texts` and `datas` tables.

For example:

```text
texts.id = 611000000
datas.id = 611000000

Both records represent the same card.
```

A SQLite database is considered compatible with Editor if it provides both the `texts` and `datas` tables with structures that conform to one of the supported SQLite formats.

Additional tables and columns are allowed, provided that they do not conflict with the required tables and columns.

These additional components do not affect compatibility with Editor.

## II. Excel Card Database

File Extensions: `.xlsx`, `.xlsm`, `.xltx`, `.xltm`

For Excel-based Card Databases, Editor requires card data to be stored in the first worksheet and follow a predefined column structure.

The first row of the worksheet is treated as the **Header Row**. Editor uses this row to determine whether the worksheet conforms to the required structure.

Card records begin from the second row.

Currently, Editor supports three **Excel Card Database** formats:

- YGO without Flag
- YGO with Flag
- OMEGA 

### **1. YGO Without Flag**

![SQLite OMEGA Structure](../../Images/Structure/ExcelNoFlagStructure.png)

> **Column Mapping**

Each Excel column corresponds to a data field in the **SQLite Card Database**:

| Excel Column | Card Database Field |
|--------------|---------------------|
| A            | `id`                |
| B            | `name`              |
| C            | `desc`              |
| D            | `ot`                |
| E            | `alias`             |
| F            | `setcode`           |
| G            | `type`              |
| H            | `atk`               |
| I            | `def`               |
| J            | `level`             |
| K            | `race`              |
| L            | `attribute`         |
| M            | `category`          |
| N            | `str1`              |
| O            | `str2`              |
| P            | `str3`              |
| Q            | `str4`              |
| R            | `str5`              |
| S            | `str6`              |
| T            | `str7`              |
| U            | `str8`              |
| V            | `str9`              |
| W            | `str10`             |
| X            | `str11`             |
| Y            | `str12`             |
| Z            | `str13`             |
| AA           | `str14`             |
| AB           | `str15`             |
| AC           | `str16`             |

> **Header Row Structure**

The first row of the Excel file must contain exactly the following column headers:

| Cell | Header       |
|------|--------------|
|  A1  | `CardEditorX`|
|  B1  | `name`       |
|  C1  | `desc`       |
|  D1  | `ot`         |
|  E1  | `alias`      |
|  F1  | `setcode`    |
|  G1  | `type`       |
|  H1  | `atk`        |
|  I1  | `def`        |
|  J1  | `level`      |
|  K1  | `race`       |
|  L1  | `attribute`  |
|  M1  | `category`   |
|  N1  | `str1`       |
|  O1  | `str2`       |
|  P1  | `str3`       |
|  Q1  | `str4`       |
|  R1  | `str5`       |
|  S1  | `str6`       |
|  T1  | `str7`       |
|  U1  | `str8`       |
|  V1  | `str9`       |
|  W1  | `str10`      |
|  X1  | `str11`      |
|  Y1  | `str12`      |
|  Z1  | `str13`      |
|  AA1 | `str14`      |
|  AB1 | `str15`      |
|  AC1 | `str16`      |

### **2. YGO With Flag**

![SQLite OMEGA Structure](../../Images/Structure/ExcelHasFlagStructure.png)

> **Column Mapping**

Each Excel column corresponds to a data field in the **SQLite Card Database**:

| Excel Column | Card Database Field |
|--------------|---------------------|
| A            | `id`                |
| B            | `name`              |
| C            | `desc`              |
| D            | `ot`                |
| E            | `alias`             |
| F            | `setcode`           |
| G            | `type`              |
| H            | `atk`               |
| I            | `def`               |
| J            | `level`             |
| K            | `race`              |
| L            | `attribute`         |
| M            | `category`          |
| N            | `flag`              |
| O            | `str1`              |
| P            | `str2`              |
| Q            | `str3`              |
| R            | `str4`              |
| S            | `str5`              |
| T            | `str6`              |
| U            | `str7`              |
| V            | `str8`              |
| W            | `str9`              |
| X            | `str10`             |
| Y            | `str11`             |
| Z            | `str12`             |
| AA           | `str13`             |
| AB           | `str14`             |
| AC           | `str15`             |
| AD           | `str16`             |

> **Header Row Structure**

The first row of the Excel file must contain exactly the following column headers:

| Cell | Header       |
|------|--------------|
|  A1  | `CardEditorX`|
|  B1  | `name`       |
|  C1  | `desc`       |
|  D1  | `ot`         |
|  E1  | `alias`      |
|  F1  | `setcode`    |
|  G1  | `type`       |
|  H1  | `atk`        |
|  I1  | `def`        |
|  J1  | `level`      |
|  K1  | `race`       |
|  L1  | `attribute`  |
|  M1  | `category`   |
|  N1  | `flag`       |
|  O1  | `str1`       |
|  P1  | `str2`       |
|  Q1  | `str3`       |
|  R1  | `str4`       |
|  S1  | `str5`       |
|  T1  | `str6`       |
|  U1  | `str7`       |
|  V1  | `str8`       |
|  W1  | `str9`       |
|  X1  | `str10`      |
|  Y1  | `str11`      |
|  Z1  | `str12`      |
|  AA1 | `str13`      |
|  AB1 | `str14`      |
|  AC1 | `str15`      |
|  AD1 | `str16`      |

### **3. OMEGA**

![SQLite OMEGA Structure](../../Images/Structure/ExcelOMEGAStructure.png)

> **Column Mapping**

Each Excel column corresponds to a data field in the **SQLite Card Database**:

| Excel Column | Card Database Field |
|--------------|---------------------|
| A            | `id`                |
| B            | `name`              |
| C            | `desc`              |
| D            | `ot`                |
| E            | `alias`             |
| F            | `setcode`           |
| G            | `type`              |
| H            | `atk`               |
| I            | `def`               |
| J            | `level`             |
| K            | `race`              |
| L            | `attribute`         |
| M            | `category`          |
| N            | `genre`             |
| O            | `script`            |
| P            | `support`           |
| Q            | `str1`              |
| R            | `str2`              |
| S            | `str3`              |
| T            | `str4`              |
| U            | `str5`              |
| V            | `str6`              |
| W            | `str7`              |
| X            | `str8`              |
| Y            | `str9`              |
| Z            | `str10`             |
| AA           | `str11`             |
| AB           | `str12`             |
| AC           | `str13`             |
| AD           | `str14`             |
| AE           | `str15`             |
| AF           | `str16`             |

> **Header Row Structure**

The first row of the Excel file must contain exactly the following column headers:

| Cell | Header       |
|------|--------------|
|  A1  | `CardEditorX`|
|  B1  | `name`       |
|  C1  | `desc`       |
|  D1  | `ot`         |
|  E1  | `alias`      |
|  F1  | `setcode`    |
|  G1  | `type`       |
|  H1  | `atk`        |
|  I1  | `def`        |
|  J1  | `level`      |
|  K1  | `race`       |
|  L1  | `attribute`  |
|  M1  | `category`   |
|  N1  | `genre`      |
|  O1  | `script`     |
|  P1  | `support`    |
|  Q1  | `str1`       |
|  R1  | `str2`       |
|  S1  | `str3`       |
|  T1  | `str4`       |
|  U1  | `str5`       |
|  V1  | `str6`       |
|  W1  | `str7`       |
|  X1  | `str8`       |
|  Y1  | `str9`       |
|  Z1  | `str10`      |
|  AA1 | `str11`      |
|  AB1 | `str12`      |
|  AC1 | `str13`      |
|  AD1 | `str14`      |
|  AE1 | `str15`      |
|  AF1 | `str16`      |

---

> **Note:** The header row must exactly match the structure specified above. Cell `A1` is required to contain `CardEditorX`.

This value is used to identify the worksheet as a Card Database compatible with CardEditorX.

---

## III. Text Card Database

PFile Extensions: `*.txt`, `*.ceds`

CardEditorX supports text-based Card Database files using the `*.txt` and `*.ceds` formats.

The file contains a JSON object consisting of an array of Card objects. Each object represents a Card record.

Both `.txt` and `.ceds` formats share the same JSON-based structure.

Basic Example:

```json
{
  "Format": "YGONoFlag",
  "CardList": [
    {
      "id": 611000000,
      "name": "Card Name",
      "desc": "Card Desc",
      "str1": "",
      "str2": "",
      "str3": "",
      "str4": "",
      "str5": "",
      "str6": "",
      "str7": "",
      "str8": "",
      "str9": "",
      "str10": "",
      "str11": "",
      "str12": "",
      "str13": "",
      "str14": "",
      "str15": "",
      "str16": "",
      "ot": 1,
      "alias": 1000000,
      "setcode": 0,
      "type": 33,
      "atk": 0,
      "def": 0,
      "level": 1,
      "race": 1,
      "attribute": 1,
      "category": 0,
      "flag": 0
    }
  ],
  "CardOmegaList": [],
  "CardBanlistList": []
}
```

- Note: The `flag` field is optional and is not required for compatibility.

Each JSON object is converted into a Card data object when loaded by Editor. When the database is saved, the data is converted back into JSON format.

This format can also contain additional data fields that are not part of the minimum **Card Database** structure.

### Compatibility

Editor does not require a specific file format, as long as the input data provides a compatible Card List structure.

Custom databases and additional data fields are allowed, provided that all required structures corresponding to the respective format are present.

This allows card data to be exchanged between CardEditorX and external tools without requiring data to be stored in a single fixed format.

---

For detailed instructions on the Rarity Card Database structure, refer to [Rarity Card Structure](RarityCardStructure.md).

For detailed instructions on the Genesys Card Database structure, refer to [Genesys Card Structure](GenesysCardStructure.md).

---

Back to:

[←Data Editor](../../UserGuide/English/Windows/DataEditor.md)

[← Omega Data Editor](../../UserGuide/English/Windows/OmegaDataEditor.md)

[← Rarity Manager](../../UserGuide/English/Manager/RarityManager.md)

[← Genesys Manager](../../UserGuide/English/Manager/GenesysManager.md)
