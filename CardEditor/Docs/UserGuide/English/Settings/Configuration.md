# Configuration

This document describes the configuration options available in CardEditorX.

To open the Configuration window, select **Settings** → **Configuration** from the main menu or press the keyboard shortcut `Alt` + `S`.

The configuration settings are divided into several sections based on their respective functions and purposes.
Any changes made in the Settings window will be applied to the corresponding components of the application.

<details>

<summary><strong><big>&nbsp;&nbsp;User Settings</big></strong></summary>

</br>

![User Settings](../../../Images/English/Configuration/UserSettings.png)

**User Settings** allow users to configure basic information and data sources required for the application to function.

### User Name

Although the application does not require users to login, a username is still required when performing Create/Edit/Save Deck operations and when using the ChatBot.

### Language

The **Language** setting determines the language used to display the application's interface and content.

To change the language:

1. Open **User Settings**
2. Select the desired Language from the Language dropdown list
3. Click **Save** button to apply the changes.

The currently available languages: English, English, Japanese.

To add a new language:
1. Copy any subfolder located in `CardEditor/data/CardData/Language/`, for example, `English`.
2. Paste the copied folder into the same `Language` folder.
3. Rename the newly pasted folder to the name of the new language.
4. Translate the contents of the files inside the new folder into the target language.
5. Reopen the Configuration window and select the newly added language.

**Note:** You do not need to restart the application. CardEditorX is designed to allow all configuration settings to be changed while the application is running.

### Data Source

CardEditorX uses the **Data Source** directory as the root folder containing Card data and related resources, including:

- Card data
- Scripts
- Images
- Decks
- Banlists

The selected directory should be the root folder of your data source. In most cases, this should be the parent folder of game folder.

The application can still run even if the **Data Source** has not been configured. However, most features that rely on data lookup, searching, or resource identification will not function correctly.

For instructions on entering file or directory paths, see [Path Input](../../../Concepts/English/PathInput.md).

**Note:** Avoid selecting directories that are excessively large or contain a significant amount of unrelated data. The larger the data source, the longer the application will take to scan and index its contents.

### Game

This setting only determines the display source for Data Realization from the [Card Database](../../../Concepts/English/CardData.md#card-database).

It does not affect the internal data processing logic or operations performed on the [Card Database](../../../Concepts/English/CardData.md#card-database).

If this setting has not been configured, CardEditorX can still perform [Card Database](../../../Concepts/English/CardData.md#card-database) operations as usual. However, features that depend on Data Realization may not display game-related information as expected.

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Display Settings</big></strong></summary>

</br>

![Display Settings](../../../Images/English/Configuration/DisplaySettings.png)

**Display Settings** controls the appearance and text layout of CardEditorX.

### Colors

- **Background** — Sets the background color used by the application.
- **Foreground** — Sets the default foreground (text) color.
- **Theme** — Sets the colors used for headers, borders, and selection effects in the user interface.

### Background Image

- **Background Image Path** — Specifies the path to the image file used as the background. If the path is empty or the specified file does not exist, Background Color is used instead.
- **Use Image Background** — When enabled, uses the image specified by Background Image Path as the application background. When disabled, Background Color is used instead. If the specified image is unavailable, Background Color is used as a fallback.
- **Use Image CodeEditor** — When enabled, uses the image specified by Background Image Path as the Code Editor background ONLY. When disabled, Background Color is used instead. If the specified image is unavailable, Background Color is used as a fallback.

For instructions on entering file or directory paths, see [Path Input](../../../Concepts/English/PathInput.md).

### Font

- **Font Family** — Selects the font family used by the application.
- **Font Size** — Sets the default font size.
- **Highlight** — Configures the syntax highlighting colors used by the Code Editor.

### Text Layout

- **Flow Direction** — Controls the direction in which text and user interface content flows.
- **Text Alignment** — Controls the alignment of text within supported controls.

Note: Some display settings may apply only to specific user interface elements or editors.

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Sort Settings</big></strong></summary>

</br>

![Sort Settings](../../../Images/English/Configuration/SortSettings.png)

**Sort Settings** controls the sorting behavior of card lists displayed in Application.

The configured sorting options are automatically applied whenever a card list is loaded or refreshed.

CardEditorX supports multi-level sorting. Sorting rules are evaluated from top to bottom:

- The rule at the top has the highest priority.
- Each rule below it is used as an additional sorting rule when the previous rule produces equal results.
- Additional rules therefore act as tie-breakers for the rules above them.

For example:

- Rule 1: Card Type
- Rule 2: Level
- Rule 3: Name

Cards will be sorted by **Card Type** first.
Cards with the same **Card Type** will then be sorted by **Level**. If the cards also have the same **Level**, they will be sorted by **Name**.

**Note:** Since sorting rules are applied from top to bottom, setting **ID** as the first sorting rule will make all subsequent rules irrelevant.

How to add sorting rules:

- Drag a rule from the left column and drop it into the right column.
- Use the toggle switch to change the sort direction of each rule (ascending or descending).

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Data Handling</big></strong></summary>

</br>

![Data Handling](../../../Images/English/Configuration/DataHandling.png)

**Data Handling** controls how the application writes data, evaluates filter conditions, and confirms operations that may result in data loss or modification.

### Write Mode

**Write Mode** determines how CardEditorX handles data when writing or importing records.

| Mode                 | Description           |
|----------------------|-----------------------|
| Overwrite Duplicates | 	Overwrites existing records when duplicate data is detected. |
| Overwrite All        | 	Overwrites all existing records affected by the operation. |
| Appendwrite          | Adds new records without overwriting existing ones. |
| Create New           | 	Automatically creates a new tab and adds the records to it. |
| Skip Write           | 	Skips the update if the target content already exists. |

### Filter Mode

**Filter Mode** determines how multiple filter conditions are combined when filtering data.

| Mode         | Description           |
|--------------|-----------------------|
| Pure AND     | A card must satisfy all filter conditions. |
| Pure OR      | A card only needs to satisfy at least one filter condition. |
| Mixed AND-OR | Uses AND between groups and OR between conditions within the same group. |
| Mixed OR-AND | Uses OR between groups and AND between conditions within the same group. |

**Example:** Suppose there are two groups of filter conditions:

- Group A: Condition 1 + Condition 2
- Group B: Condition 3 + Condition 4

With **AND-OR** Combination, a card must satisfy the following expression:

`(Condition 1 OR Condition 2) AND (Condition 3 OR Condition 4)`

With **OR-AND** Combination, the groups are combined using the following expression:

`(Condition 1 AND Condition 2) OR (Condition 3 AND Condition 4)`

### Confirmation Settings

The following options control whether the application requires confirmation before performing operations that may result in data loss or modification:

- Clear Confirmation: Requires confirmation before clearing all data.
- Delete Confirmation: Requires confirmation before deleting.
- Reset Confirmation: Requires confirmation before resetting data or settings.
- Reload Confirmation: Requires confirmation before reloading.

When enabled, the application displays a confirmation dialog before performing the corresponding operation.

When disabled, the operation is performed immediately without displaying a confirmation dialog.

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Image Settings</big></strong></summary>

</br>

![Image Settings](../../../Images/English/Configuration/ImageSettings.png)

**Image Settings** defines the configuration that the application uses when performing operations related to Card image processing.

### **Artwork Image Folder**

The **Artwork Image Folder** is the directory where Card Artwork images are stored.

- When using the Select Artwork function, the selected Artwork image is copied to this folder.
- When using the Generate Image function, the application uses the Artwork images stored in this folder to generate Card images in the Output Folder.

### **Export Image Folder**

The **Export Image Folder** specifies the destination directory for storing Card images that are generated or selected when **DataEditor** / **Omega DataEditor** operates in [Standalone Mode](../../../Concepts/Vietnamese/OperatingMode.md#standalone-mode) (not connected to a Card Database).

This folder is used as the output destination for the following functions:

- Select Image
- Create Image

Additionally, the **Export Image Folder** is also used as the destination directory when create Rarity Images.

For instructions on entering file or directory paths, see [Path Input](../../../Concepts/English/PathInput.md).

### **Output**

**Output** specifies the directory where Card images are stored when they are generated or selected while **DataEditor** / **Omega DataEditor** operates in [Linked Mode](../../../Concepts/Vietnamese/OperatingMode.md#linked-mode) (connected to a Database).

### Notes:

- In [Linked Mode](../../../Concepts/Vietnamese/OperatingMode.md#linked-mode), the image storage location is determined by the selected **Output** option, not by the **Export Image Folder** setting.
- Both the **Artwork Image Folder** and **Export Image Folder** must be configured in order to generate images.

### Original Image Folder

The **Original Image Folder** is the directory containing the source images used by the **Create Rarity Images** function.

These images serve as source images upon which the Rarity label image is drawn.

### Downloads Folder

The **Downloads Folder** specifies the destination directory for storing images downloaded through the **Image Editor** tab.

The website selected in **Card Maker** will be used as the target page when opening **Image Editor**.

- **Note**: Make sure that all configured folders are accessible and that CardEditorX has sufficient permissions to read from and write to those folders.

---

### Image Generation

The following settings control the appearance and layout of images generated using the Create Image function.

#### Size and Position

- Image Size — Sets the dimensions of the main card image.
- Stamp Size — Sets the size of the Rarity Stamp Label.
- Stamp Position — Determines where the Rarity Stamp is drawn on the main image.
- Stamp Margin — Sets the margin between the Rarity Stamp and the edges of the image.

#### Text Format

- Format Name — Specifies the font format used for the `Card Name` when using Create Image.
- Format Effect — Specifies the font format used for the `Card Effect` when using Create Image.

#### Image Components

The following components are used as supporting assets when Create Image generates a card image:

- Rarity
- Secret
- Foil
- Background Artwork

For **Foil** and **Background Artwork**, you can use the provided images or add your own assets.
Place custom assets in the corresponding directories:

```
CardEditor/data/CardImage/<Current Series>/BackgroundArt/
CardEditor/data/CardImage/<Current Series>/Foild/
```

- Note: **Background Artwork** is only visible when the selected Artwork image contains transparency.

#### Create Image Options

- Full Artwork — Makes **Create Image** process the selected Artwork as a full-artwork image. Additional options can be configured from the popup menu in **DataEditor** / **Omega DataEditor** by right-clicking the Border of the Create Image button.
- Includes Rarity — Includes the Rarity Label image on top of the generated card image.

#### Series

Specifies the Card series used during the image generation process.

Available options include:

- Series 1
- Series 2
- Series 3~8
- Series 9
- Series 10
- Rush
- For Kid
- Manga

Currently, the **Create Image** feature only supports Series 10.

For other series, the necessary image assets are already available, but they haven't been integrated yet.

Why?

I was too lazy (~~I couldn't afford to renew my Photoshop license~~) to implement them. ¯\\_(ツ)_/¯

Want to see more series integrated?

Then consider supporting the developer (that's me)!

Even a small donation can give me more motivation (~~Renew my Photoshop license~~).

☕ Support the Developer

If you enjoy this project and would like to see more series supported, consider making a donation!

- [Donate via PayPal](https://www.youtube.com/watch?v=xvFZjo5PgG0)
- [Buy Me a Coffee](https://www.youtube.com/watch?v=dQw4w9WgXcQ)

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;CodeEditor Settings</big></strong></summary>

</br>

![CodeEditor Settings](../../../Images/English/Configuration/CodeEditorSettings.png)

These settings control the editing experience when writing and editing scripts.

These options customize the editor's appearance, text layout, input behavior, navigation, indentation, word wrapping, code folding, and other editing preferences.

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Deck Settings</big></strong></summary>

</br>

![Deck Settings](../../../Images/English/Configuration/DeckSettings.png)

DeckEditor Settings provides configuration options for the deck editing experience, including deck layout, card display, sorting, filtering, and other deck-building preferences.

</details>

---

Next:

[DataEditor →](../Windows/DataEditor.md)

[Omega DataEditor →](../Windows/OmegaDataEditor.md)

Previous:

[← Getting Started](../GettingStarted.md)
