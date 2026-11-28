# Create Image

## 1. Overview

![Create Image](../../../../Images/English/Card/CreateImage/CreateImage.png)

Create Image is a batch image generation feature that automatically generates image files for Cards in the Original List of the current TabItem.

The feature is available only in **DataEditor** and **OmegaDataEditor**. It uses data from the Card Database and external artwork files to generate Card Images, processing multiple Cards automatically according to the selected Scope.

Create Image relies on the information stored in the Card Database to determine the content and appearance of generated images. The Card Database has been extended to support additional card data and states beyond the original OCG-Core specifications, including DEF and Level values for Link Monsters.

These extensions are intentional design decisions that provide greater flexibility in card data management and image generation. They are not intended to redefine or replace the official card specifications established by Konami.

However, not all Yu-Gi-Oh! Card states can be represented in the Card Database. Special Card types that cannot be defined in the Database are therefore outside the scope of this feature.

# Please note

CardEditorX follows its own design decisions regarding Card Data representation and image generation. In particular, although official Yu-Gi-Oh! specifications do not assign DEF or Level to Link Monsters, CardEditorX intentionally allows these values to be defined and used for image generation.

This is a deliberate design choice, not a misunderstanding or an attempt to redefine Konami's official card specifications.

**If you believe that allowing DEF and Level for Link Monsters makes this feature - or the application itself - "garbage" simply because official Link Monsters do not have these attributes, then this application is not for you. Please use another tool that better aligns with your expectations.**

These design decisions are not up for debate, and this feature is not intended to satisfy users who demand strict adherence to official card specifications. If you disagree with this approach, you are free to choose a different application.

---

## 2. Requirements

Create Image requires data from the **Card Image Data** package to generate Card Images.

If you encounter the error message **"Data source is missing"** when attempting to use Image Generator features, make sure that the Card Image Data package has been downloaded and installed.

### Download Card Image Data

To download the required package:

1. Open the **Help** menu.
2. Select **Check Update**.
3. Select **Card Image**.

The download size is approximately **250 MB**. Make sure you have sufficient free storage space before starting the download.

**Important:**
- Maintain an active Internet connection throughout the download process.
- Do not close the application while the package is being downloaded or installed.
- Wait until the process is complete before using Image Generator features.

## 3. Configuration

The Configuration section provides settings for specifying artwork sources, output locations, image dimensions, and visual components used during image generation.

### General Settings

#### Artwork Image Folder

The Artwork Image Folder stores card artwork images.
When using Select Artwork, the selected artwork image is copied to this folder.

When using Create Image, the application uses the artwork images stored in this folder when generating card images in the output directory.

#### Output Image Folder

**Control:** TextBox

Specifies the destination folder for generated Card Images when the current Editor operates in **Independent Mode**.

#### Output

**Control:** ComboBox

Specifies the output directory when the current Editor operates in **Linked Mode**.

Two output options are available:

- **pics:** Stores generated images in the `pics` folder.
- **picsGene:** Stores generated images in the `picsGene` folder.

Both folders are located in the root directory of the linked Card Database.

The following example illustrates the directory structure:

```text
Root Folder
|----- Cards.cdb
|----- pics
|        |---10001.png
|        |---10002.png
|
|----- picsGene
         |---10001.png
         |---10002.png
```

#### Editor Operating Modes

Create Image is available in **DataEditor** and **OmegaDataEditor**. These Editors support two operating modes:

- **Independent Mode:** The Editor manages Card data internally without being linked to an external Database. Generated images are saved to the folder specified by **Output Image Folder**.

- **Linked Mode:** The Editor is linked to an external Database and can perform data operations such as adding, modifying, and deleting records. Generated images are saved to the `pics` or `picsGene` folder, depending on the selected **Output** option.

**Note:** Both **Artwork Image Folder** and the applicable output location (**Output Image Folder** or **Output**) are required for image generation.

### Image Generation Settings

These settings control the dimensions, layout, text formatting, and output format of generated Card Images.

#### Image Size

Specifies the dimensions of the generated Card Image.

#### Stamp Size

Specifies the dimensions of the Rarity Stamp Label.

#### Stamp Position

Determines the position of the Rarity Stamp Label on the generated Card Image.

#### Stamp Margin

Specifies the margin between the Rarity Stamp Label and the edges of the image.

#### Format Name

Specifies the font format used for the Card name.

#### Format Effect

Specifies the font format used for Card effect text.

#### Series

Specifies the Card series used during image generation.

Available options include:

- Series 1–10
- Rush
- Anima
- Manga

Currently, only **Series 10** is supported by Create Image.

#### Image Format

Specifies the file format used for generated images, such as PNG or JPEG.

### Image Components

These settings control the visual components and supporting assets used when generating Card Images.

#### Rarity

Specifies the Card border color.

Available options include:

- Common
- Gold
- Platinum

#### Card Foild

Specifies the foil overlay applied to the Card surface.

Custom Foil assets can be placed in the corresponding directory:

```text
CardEditor/data/CardImage/<Current Series>/Foild/
```

#### Secret

Applies a Secret Rare overlay beneath the artwork.

This effect is visible only when the selected artwork contains transparency. Extra Secret can also be used to apply the effect across the entire Card surface.

#### Background Artwork

Specifies the background displayed behind the artwork.

This component is visible only when the selected artwork contains transparency.

Custom Background Artwork assets can be placed in the corresponding directory:

```text
CardEditor/data/CardImage/<Current Series>/BackgroundArt/
```

For both Card Foild and Background Artwork, you can use the provided assets or add your own.

### Create Image Options

The following ToggleButtons provide additional control over image generation.

#### Full Artwork

When enabled, Create Image processes the selected artwork as a full-artwork image, allowing it to occupy the entire image instead of being restricted to the standard artwork frame.

Additional options can be configured from the popup menu in DataEditor by right-clicking the border of the Create Image button.

#### Includes Rarity

When enabled, the generated Card Image includes a Rarity Stamp Label overlaid on the Card.

When disabled, the Rarity Stamp Label is omitted from the generated image.















## 4. Create Images

## 5. Output Images

## 6. Notes and Limitations



































































