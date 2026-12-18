# Rarity Manager

**Rarity Manager** allows users to manage rarity definitions, assign rarities to individual Cards, and generate Card images with rarity labels.

The interface consists of three main sections:

- Configuration Panel (Left): Configures image directories and other settings used during image generation.
- Rarity Card Manager (Center): Manages the list of Cards and their corresponding rarity data.
- Rarity List Manager (Right): Defines and manages rarity information, including rarity names, codes, and rarity label images.

<a id="configuration-panel"></a>
## Configuration Panel

![Configuration Panel](../../../Images/English/Managers/Rarity/Left.png)

The **Configuration Panel** contains settings used by Rarity Manager and its image generation features.

**Folder Path:**

- **Original Image Folder:** Specifies the folder containing the original card images used by the Create Image feature.

- **Export Image Folder:** Specifies the destination folder for the generated card images.

**Image Generation Settings:**

### Size and Position

- **Image Size** — Sets the dimensions of the main Card image.
- **Stamp Size** — Sets the dimensions of the rarity label.
- **Stamp Position** — Determines where the rarity stamp appears on the main image.
- **Stamp Margin** — Sets the spacing (margin) between the rarity stamp and the edges of the image.

### Format

- **Image Format** — Specifies the file format used for generated images, such as PNG or JPEG.

### Image Components

These settings control the visual components and supporting assets used when generating Card images.

**Card Foild**

Defines the foil overlay applied to the Card surface.

Additional custom Card Foil assets can be placed in the corresponding directory:

```text
CardEditor/data/CardImage/<Series>/Foild/
```

**Secret**

Applies a **Secret Rare** overlay beneath the Artwork.

This effect is only visible when the selected artwork contains transparent areas.
Alternatively, the "Extra Secret" option can be used to apply this effect across the entire Card surface.

**Background Artwork**

Defines the background for the Card's Artwork image.

Additional custom Background Artwork assets can be placed in the corresponding directory:

```text
CardEditor/data/CardImage/<Current Series>/BackgroundArt/
```

For both Card Foil and Artwork Backgrounds, you can use the provided assets or add your own custom resources.

>Note: Turn On **Includes Rarity** if you want the Create Image feature to overlay Rarity Labels onto the generated card images.

<a id="rarity-list-manager"></a>
## Rarity List Manager

![Rarity List Manager](../../../Images/English/Managers/Rarity/Right.png)

The **Rarity List Manager** allows users to define rarity levels that can be assigned to Cards.

Each rarity entry contains the following fields:

### Rarity Fields

|  Field            |  Description                         |
|-------------------|--------------------------------------|
| Index             | The ordering index of the rarity. Any integer value may be used, provided that it is unique within the list. Starting from `1` is recommended. |
| Rarity Name       | The display name of the rarity. Any name may be used. |
| Code              | The zero-based bit position assigned to the rarity. The first bit position MUST is `0`. The corresponding bit flag value is calculated as 2<sup>code</sup>. |
| Image Path        | The path to the image file used as the Rarity Label. This field is optional. If no image is specified, the *Create Image* feature will not draw a Rarity Label for that rarity. |

### Understanding Rarity Codes

The `code` field represents the position of a bit, with indexing starting from `0`, rather than the bit flag value itself.

Each rarity level is assigned a unique bit position, allowing multiple rarity levels to be combined using bitwise operations.

The corresponding bit flag value is calculated using the following formula:

Bit Flag Value = 2<sup>Code</sup>

For example:

| Rarity Name   | Code  |    Binary Flag    | Decimal Value           |
|---------------|------:|------------------:|------------------------:|
| Normal        | `0`   | `1` (`01`)        | (2<sup>0</sup> = 1)     |
| Rare          | `1`   | `10` (`10`)       | (2<sup>1</sup> = 2)     |
| Super Rare    | `2`   | `100` (`100`)     | (2<sup>2</sup> = 4)     |
| Ultra Rare    | `3`   | `1000` (`1000`)   | (2<sup>3</sup> = 8)     |
| Secret Rare   | `4`   | `10000` (`10000`) | (2<sup>4</sup> = 16)    |

**Important**: Each rarity level must use a unique bit position. Do not use the decimal bit flag value as the `Code`; enter the bit position, with indexing starting from 0.

For detailed instructions on the Rarity List Database structure, refer to [Rarity List Structure](../../../Structure/English/RarityListStructure.md).

#### Rarity Label

A Rarity Label is an image overlaid onto a card image to represent its rarity. Its appearance and placement depend on the configured label image and the relevant image settings.

If a rarity has no associated image, the card can still be listed and managed, but no Rarity Label will be drawn for that rarity during image generation.

<a id="rarity-card-manager"></a>
## Rarity Card Manager

![Rarity List Manager](../../../Images/English/Managers/Rarity/Center.png)

The **Rarity Card Manager** is used to manage rarity data associated with individual Cards.

The data is stored in the [Rarity Card Database](../../../Structure/English/RarityCardStructure.md). The manager provides operations for loading, editing, filtering, sorting, importing, and saving Card rarity data.

1. Data Management

- **Load**: Loads Rarity Card data from the database and displays it in the View.
- **Add**: Adds a new Rarity Card entry to the View and immediately saves that item to the database.
- **Modify**: Modifies an existing Rarity Card entry in the View and immediately saves the updated entry to the Database.
- **Save**: Saves the entire list currently displayed in the View to the Database. This operation is required after importing data using either of the two **Browse** features.
- **Reset**: Restores the selected Rarity Card's displayed data to its original state.
- **Clear**: Removes all data currently displayed in the View.

>Note: The **Add** and **Modify** operations save their respective items immediately. In contrast, data imported through the **Browse** features is not saved automatically.

2. Data Sorting and Filtering

- **Sort:** Sorts the Rarity Card list according to the sorting order configured in Settings.
- **Filter/Search:** Filters the Rarity Card entries displayed in the View based on the specified search criteria.

Filtering only affects the entries currently displayed and can be used to narrow down the list before performing operations such as Delete [Found Cards](../../../Concepts/English/Scope.md#found-cards).

3. Deleting Rarity Cards

The Rarity Card Manager provides four deletion operations, each with a different [Scope](../../../Concepts/English/Scope.md).


|  Operation            |          Description            |
|-----------------------|---------------------------------|
| Delete                | Deletes the currently selected item. If multiple items are selected, only the last selected item is deleted.
| Delete [Selected Card](../../../Concepts/English/Scope.md#selected-cards) | Deletes all items currently selected in the Rarity Card list.
| Delete [Found Card](../../../Concepts/English/Scope.md#found-cards)   | Deletes all items currently displayed in the list after the active filtering or search conditions have been applied.
| Delete [All Card](../../../Concepts/English/Scope.md#all-cards)          | Deletes all Rarity Card entries, regardless of the current filtering or search conditions.

>Warning: These operations may delete multiple entries at once.
Pay particular attention to the deletion [Scope](../../../Concepts/English/Scope.md), especially when using Delete [Found Card](../../../Concepts/English/Scope.md#found-cards) or Delete [All Card](../../../Concepts/English/Scope.md#all-cards), to avoid accidentally deleting data.

4. Browse Card Data

Select a Card List file to import card data into the View.

The following file formats are supported:

- Card Database (SQLite): `*.cdb`, `*.db`, `*.bytes`, `*.sqlite`
- Excel: `*.xlsx`, `*.xlsm`, `*.xltx`, `*.xltm`
- Text: `*.ceds`, `*.json`, `*.txt`

The imported data depends on the selected file type:

- Card List (`SQLite`, `Excel`, `JSON`): Import only the Card ID and Card Name for each card. The card rarity is set to 0.
- Rarity Card List (`.cdb`): Imports the Card ID, Card Name, and Card Rarity of each card.

For the file structures, refer to:

- [Card List Structure](../../../Structure/English/CardListStructure.md)
- [Rarity Card List Structure](../../../Structure/English/RarityCardStructure.md)

**Note:** After using **Browse Card List** to import a Card List, proceed with **Browse Rarity** to import the corresponding rarity data.

5. Importing Rarity Data

Select a JSON file containing a list of Rarity entries to import into the View.

Each data entry must contain the following fields:

- Card ID
- Card Name
- Card Rarity

After reviewing the imported data, click **Save** to save the entire list currently displayed in the View to the Rarity Card Database.

**Important:** The Browse operations only update the data in the View. Imported entries are not automatically saved to the Database.

6. Creating Card Images

The Create Image feature generates Card images using the original Card images, Rarity Card data, and rarity configuration.

For each Rarity Card entry, the feature performs the following steps:

- Searches for the corresponding original Card image in the **Original Image Folder**.
- Loads the original image and processes it according to the configured image settings.
- Overlays the corresponding Rarity Label onto the image at the configured position, if the rarity label display feature is enabled and the label image is available.
- Saves the generated image to the **Export Image Folder**.

The generated images can be used anywhere in the project where Card illustrations for different rarity levels are required.

**Note:** The generated images depend on the availability of the original Card images, corresponding rarity data, Rarity Label images, and relevant configuration settings.

---

Next:

[Genesys Manager →](../Manager/GenesysManager.md)

Previous:

[← Translation Config Editor](../Translations/TranslationConf.md)

[← Strings Config Editor](../Translations/StringsConf.md)

[← Getting Started](../GettingStarted.md)
