<a id="card-data"></a>
# Card Data

This document defines two core concepts in CardEditorX's card data management system: **Card Database** and **Card List**.
These two concepts represent different stages in the process of storing, loading, and processing card data.

<a id="database"></a>
## Database

A Database is a collection of data organized and stored according to a specific structure, designed to facilitate data retrieval, management, updates, and processing.

A Database is not restricted to any particular storage format or file extension. Depending on the system and its intended purpose, data can be stored in various forms, such as relational databases, spreadsheets, or structured documents.

<a id="card-database"></a>
## Card Database

**Card Database** is a data source containing card information, organized in a structure that CardEditorX can recognize and process.

Within the scope of CardEditorX, **Card Database** does not necessarily mean, nor is it required to be, an SQLite database or any specific file format. Any file capable of providing complete card data in a supported structure can be considered a **Card Database**.

The supported formats include:

- SQLite: SQLite database files, such as `.cdb`, `.db`, `.bytes` và `.sqlite`.
- Excel: Spreadsheet files, such as `.xlsx`, `.xlsm`, `.xltx` và `.xltm`.
- Text: Structured text files that conform to a supported data format.
- JSON: JSON data files, such as `.json`, `.ceds` and .txt files that use JSON structures.

Therefore, the concept of **Card Database** is defined by its ability to provide compatible card data rather than by its file format or extension.

<a id="card-list"></a>
## Card List

**Card List** is a general term used within CardEditorX to refer to list-based data structures containing card information.

**Card List** does not represent a specific data type or a single data structure. Instead, it is a general concept encompassing various types of card data lists, each implemented using corresponding classes for the processing requirements of individual modules.

Unlike **Card Database**, **Card List** does not represent a source data file. Instead, it refers to data structures generated after a **Card Database** has been successfully loaded and converted into the application.

The modules in CardEditorX use the corresponding **Card List** data types as follows:

| Module             | 	Data Type                 |
|--------------------|----------------------------|
| DataEditor         | `List<Card>`               |
| Omega DataEditor   | `List<CardOmega>`          |
| BanListEditor      | `List<CardBanList>`        |
| Rarity Manager     | `List<RarityCard>`         |
| Genesys Manager    | `List<GenesysCarrd>`       |

Although these lists use different classes and data structures, they are collectively referred to as **Card List** throughout the documentation and architecture of CardEditorX.

Regardless of whether the source data is stored in **SQLite**, **Excel**, **Text**, or **JSON** format, CardEditorX converts it into the **Card List** structure required by the current module before performing any processing operations.

<a id="conversion"></a>
## Conversion Between Data Types

Some **Card List** data types share common or compatible properties, allowing data to be converted between them through property mapping and conversion between their corresponding object types.

However, the ability to convert between data types does not imply that their structures and information are completely equivalent.

Each data type may contain its own specific properties to serve the processing requirements of its corresponding module. Therefore, during the conversion process:

- Properties with the same meaning and compatible types can be mapped to the target data type.
- Properties that do not exist in the target data type may not be preserved.
- Data specific to one data type may be lost when converted to another.
- Not all data types can be converted directly into one another.

<a id="relationship"></a>
## Relationship

**Card Database** and **Card List** are related through the data loading and processing pipeline:

**Card Database** serves as the input data source. After being loaded and parsed, its data is mapped to the appropriate Card List data type based on the module or functionality that requires it.

The general workflow is as follows:

- **Card Database**: The source containing card information, stored in one of the file formats supported by CardEditorX.
- Loading: CardEditorX reads and parses the data from the **Card Database**.
- Mapping and Conversion: The data is mapped and converted into the corresponding data type.
- **Card List**: A card data list is generated and used by the corresponding module.
- Data Processing: The module performs data processing, editing, and management operations.

This relationship can be illustrated as follows:

```text
  Card Database
        |
      Loading              +----- List<Card> ---------- DataEditor
        |                  |
  Data Parsing             +----- List<CardOmega> ----- Omega DataEditor
        |                  |
Mapping & Conversion ----- +----- List<CardBanList> --- BanListEditor
                           |
                           +----- List<RarityCard> ---- Rarity Manager
                           |
                           +----- List<GenesysCarrd> -- Genesys Manager
```

In addition to converting **Card Database** into the corresponding **Card List** data types, some **Card List** data types can also be converted between one another when necessary.
This process depends on the compatibility of their data structures and may result in the loss of certain information.

In summary:

- **Card Database** is the source of card data, stored in any file format supported by CardEditorX.
- **Card List** is an in-application data structure generated after a Card Database has been successfully loaded and converted.

These two concepts clearly distinguish between the storage format of the source data and the data structures used within the application.

---

Back to:

[← Configuration](../../UserGuide/English/Settings/Configuration.md)

[← Data Editor](../../UserGuide/English/Windows/DataEditor.md)

[← Omega Data Editor](../../UserGuide/English/Windows/OmegaDataEditor.md)

[← Item Editor](../../UserGuide/English/Data/ItemEditor/ItemEditor.md)

[← Filter Cards](../../UserGuide/English/Card/FilterCard/FilterCard.md)

[← Create Images](../../UserGuide/English/Card/CreateImage/CreateImage.md)

[← Rarity Manager](../../UserGuide/English/Manager/RarityManager.md)

[← Genesys Manager](../../UserGuide/English/Manager/GenesysManager.md)

[← Card Database Structure](../../Structure/English/CardDatabaseStructure.md)

[← Rarity Card Structure](../../Structure/English/RarityCardStructure.md)

[← Genesys Card Structure](../../Structure/English/GenesysCardStructure.md)
