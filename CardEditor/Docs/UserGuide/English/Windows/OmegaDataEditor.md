# Omega Data Editor

**Omega DataEditor** is the primary tool in CardEditorX for managing and editing card data stored in Card Database files.

It provides tools for browsing, decoding, searching, filtering, sorting, adding, editing, deleting, importing, and exporting card data.

Additionally, it provides tools for Creating and Selecting Card Images and Artwork Images.

<details>

<summary><strong><big>&nbsp;&nbsp;Overview</big></strong></summary>

</br>

![DataEditor](../../../Images/English/Windows/DataEditor/OmegaDataEditor.png)

Omega DataEditor operates in one of two modes: [Standalone Mode](../../../Concepts/English/OperatingMode.md#standalone-mode) or [Linked Mode](../../../Concepts/English/OperatingMode.md#linked-mode), depending on whether it is connected to a [Card Database](../../../Concepts/English/CardData.md#card-database) file.

Omega DataEditor always stores and manages a [Primary List](../../../Concepts/English/ItemList.md#primary-list) containing `CardOmega` data.

>**The main workspace consists of:**

- **Left Area**

	- **Card List** — Displays available cards from the [Primary List](../../../Concepts/English/ItemList.md#primary-list).
	- **Filter Card Button** — Searches and filters the Card list based on the data currently displayed in the interface.
		- Right-click **Filter Card** button to open the advanced filter menu.

- **Right Area**
	- **Top Row**

		- **Left Column** — Displays the card image of the currently selected card.
		- **Right Column** — Displays the card data of the currently selected card.

	- **Action Bar** — Contains buttons for performing operations on the currently selected card.
	- **Bottom Row**

		- **Left Column** — Displays the Card Description (`desc`) of the currently selected card.
		- **Right Column** — Displays the Card Strings (`str`) of the currently selected card.

</details>

---

<details>

<summary><strong><big>&nbsp;&nbsp;Card Database Structure</big></strong></summary>

</br>

For detailed instructions on the Card Database Structure, see [Card List Structure](../../../Structure/English/CardListStructure.md).

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Open A Database</big></strong></summary>

### To begin working with card data, open a supported Card Database File using one of the following methods:

>If you have registered the [Windows Registry Keys](../Registry/Registry.md), you can open a Card Database File using any of the following methods:

- Double-click the Card Database File (`*.db`, `*.cdb`, `*.sqlite`, `*.xlsx`, `*.ceds`).
- Right-click the File and select `Open With`, then choose `CardEditorX`.
- Open `CardEditorX` and select `File` → `Open` → `Card Database` to choose the Card Database File.
- Open `CardEditorX` and press the key combination `Ctrl + O + D`.

>If you have **NOT** registered the [Windows Registry Keys](../Registry/Registry.md), you can only open a Card Database File using the following methods:

- Open `CardEditorX` and select `File` → `Open` → `Card Database` to choose the Card Database File.
- Open `CardEditorX` and press the key combination `Ctrl + O + D`.

### To open Omega DataEditor in standalone mode

- Select `Windows` → `DataEditor Ω`

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Basic Operations</big></strong></summary>

</br>

> If you have used [**DataEditorX**](https://github.com/247321453/DataEditorX/blob/master/README.md) or any of its forks before, the DataEditor interface and its basic operations should feel very familiar.

The following sections describe the most common operations when working with card data.

### Adding/Modifying/Resetting/Clearing/Deleting a Card

These operations are extremely simple, and I don't believe they require an instruction manual 😂

### Filter Card

This feature uses the data currently displayed in the interface to filter the card list.

The filtering behavior is determined by the **Filter Mode** configured in

[Setting → Configuration → Data Handling → Filter Mode](../Settings/Configuration.md#filter-mode)

To clear all filter rules and restore the Card List to its original state:

1. Right-click the **Filter Card** button.
2. Select **Clear Filter**.

### Sort Card

The **Sort Card** feature sorts the Card List according to the sorting rules configured in

[Setting → Configuration → Sort Settings](../Settings/Configuration.md#L120).

The configured sorting rules are automatically applied whenever the Card List is loaded or refreshed.

Sorting rules are processed from top to bottom. A rule below another rule is only used as an additional sorting rule when the previous rule cannot determine the order.

For example, if **ID** is placed as the first sorting rule, the Card List will already have a unique order based on the card ID. Any rules placed below it will therefore have no effect.

To restore the Card List to its original order, right-click the **Sort Card** button.

### Script Card

The **Script** button opens the **Code Editor** tab, displaying the contents of the `script` field of the currently selected CardOmega in the Card List.

Additionally, Omega DataEditor also searches for external Card Script files named `c<id>.lua` corresponding to the Card ID of the currently selected Card, following the same search process as **DataEditor**.

The search scope is determined by the current operating mode:

- [Standalone Mode](../../../Concepts/Vietnamese/OperatingMode.md#che-do-doc-lap): Searches the entire [Data Source](../Settings/Configuration.md#nguon-du-lieu) directory.
- [Linked Mode](../../../Concepts/English/OperatingMode.md#linked-mode): Searches the entire parent directory of the currently opened [Card Database](../../../Concepts/Vietnamese/CardData.md#card-database) file (including all its subdirectories), as well as the entire [Data Source](../Settings/Configuration.md#nguon-du-lieu) directory.

The Card Script files being searched for must follow the naming format `c{id}.lua`, where `id` is the Card ID of the currently selected Card.

If multiple matching Card Script files are found, each file will be opened in a separate **CodeEditor** tab, alongside the Code Editor tab displaying the contents of the `script` field from the Card List.

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Advanced Operations</big></strong></summary>

### Card Filtering

The **Card Filter** function allows you to filter Cards in the [Primary List](../../../Concepts/English/ItemList.md#primary-list) based on the options and data configured directly in the Editor interface.

How to use:

- In the Editor interface, select one or more options to use as filtering criteria.
- Click the **Card Filter** button.
- The application will filter the Cards in the [Primary List](../../../Concepts/English/ItemList.md#primary-list) according to the selected criteria and display a result notification.

To clear the filter: Right-click the **Card Filter** button, then select **Clear Filter** from the context menu to remove the filtering criteria and restore the [Primary List](../../../Concepts/English/ItemList.md#primary-list) to its original state.

To open String Comparison Settings: Right-click the **Card Filter** button, then select **Filter Settings** from the context menu to open the interface for configuring string comparison options.

For details about other advanced filtering features, such as filtering Cards by referencing another file or filtering Cards by language, see [Card Filter](../Card/FilterCard/FilterCard.md).

### Pendulum Language

**Pendulum Language** automatically converts the `Card Desc` format of Pendulum Cards between supported language formats. It is specifically designed for Pendulum Cards.

The tool automatically detects the language format used in the Card's `desc` field, allowing the `desc` field to be converted between supported language formats.

Click **Preview** to open the **Preview window**, or select a language and click **Apply** to automatically apply the selected format to the Card's `desc` field.

For detailed instructions on using the Pendulum Language feature, see [Item Editor](../Data/ItemEditor/ItemEditor.md#pendulum-language).

### Select / Create Image

#### Select Artwork

Allows you to select an Artwork Image File and copy it to the

[Setting → Configuration → Image Settings → Artwork Image Folder](../Settings/Configuration.md#artwork-image-folder).

The selected image is copied to the configured **Artwork Image Folder** and saved as `<id>.png`.

#### Select Image

Allows you to select a Card image file and copy it to the configured output location.

The destination depends on the current DataEditor mode:

- **[Standalone Mode](../../../Concepts/English/OperatingMode.md#standalone-mode)** — When DataEditor operates in **Standalone Mode**, the image will be copied to the directory configured at: [Settings → Configuration → Image Settings → Export Image Folder](../Settings/Configuration.md#export-image-folder).
- **[Linked Mode](../../../Concepts/English/OperatingMode.md#linked-mode)** - When DataEditor operates in Linked Mode, the output location is determined by the Output setting at: [Settings → Configuration → Image Settings → Output](../Settings/Configuration.md#output).

    - If **Output** is set to `pics`, the image is copied to:
    ```text
    <Database Parent Folder>/pics/<id>.png
    ```
    - If **Output** is set to `picsGene`, the image is copied to:
    ```text
    <Database Parent Folder>/picsGene/<id>.png
    ```

The selected image is saved using the Card ID as its filename.

#### Create Image Card

This feature automatically generates an image for the currently selected Card and saves it to the configured output directory.

The image output location is determined according to the same rules as the **Select Image** feature.

The Card image is generated directly from the data of the currently selected Card. The Artwork is loaded from the directory configured at:

[Setting → Configuration → Image Settings → Artwork Image Folder](../Settings/Configuration.md#artwork-image-folder).

To configure **Full Artwork** options, right-click the group of three **Create/Select Image** buttons on the right side of the **DataEditor** interface to open the options window.

### ItemEditor

For detailed instructions on using ItemEditor and its features, see [ItemEditor](../Data/ItemEditor/ItemEditor.md).

</details>

---

Next:

[CodeEditor →](./CodeEditor.md)

Previous:

[← Configuration](../Settings/Configuration.md)

[← ItemEditor](../Data/ItemEditor/ItemEditor.md)

[← Getting Started](../GettingStarted.md)
