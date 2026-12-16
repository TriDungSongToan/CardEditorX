# Create Image

## 1. Overview

![Create Image](../../../../Images/English/Card/CreateImage/CreateImage.png)

**Create Image** is a bulk image generation feature that automatically generates image files for all Cards in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) of the currently selected Tab.

This feature is only available in **DataEditor** and **OmegaDataEditor**. It uses data from the [Card Database](../../../../Concepts/English/CardData.md#card-database), together with external Artwork image files, to automatically generate images for multiple Cards based on the selected [Scope](../../../../Concepts/English/Scope.md).

**Create Image** relies on the information stored in the [Card Database](../../../../Concepts/English/CardData.md#card-database) to determine the content and appearance of the generated images.
The [Card Database](../../../../Concepts/English/CardData.md#card-database) has been extended to support additional Card data and states beyond the original OCG-Core specifications, including DEF and Level values for Link Monsters.

These extensions are intentional design decisions aimed at providing greater flexibility in Card data management and image generation. They are not intended to redefine or replace the official Card specifications established by Konami.

However, not every Yu-Gi-Oh! Card state can be represented in the [Card Database](../../../../Concepts/English/CardData.md#card-database).
Therefore, certain special Card types that cannot be defined in the [Card Database](../../../../Concepts/English/CardData.md#card-database) are outside the scope of this feature's support.

# Important Note

CardEditorX follows its own design decisions regarding Card Data representation and image generation. In particular, although official Yu-Gi-Oh! specifications do not assign DEF or Level to Link Monsters, CardEditorX intentionally allows these values to be defined and used for image generation.

This is a deliberate design choice, not a misunderstanding or an attempt to redefine Konami's official card specifications.

**If you believe that allowing DEF and Level for Link Monsters makes this feature - or the application itself - "garbage" simply because official Link Monsters do not have these attributes, then this application is not for you. Please use another tool that better aligns with your expectations.**

These design decisions are not up for debate, and this feature is not intended to satisfy users who demand strict adherence to official card specifications. If you disagree with this approach, you are free to choose a different application.

---

## 2. Requirements

**Create Image** requires data from the **Card Image Data** package to generate Card Images.

If you encounter the error message **"Data source is missing"** when attempting to use Image Generator features, make sure that the Card Image Data package has been downloaded and installed.

Downloading the Card Image Data Package

To download the required data package, follow these steps:

1. Open the **Help** menu.
2. Select **Check Update**.
3. Select **Card Image**.

The download size is approximately 250 MB. Make sure your device has sufficient free storage space before starting the download.

**Note:**
- Maintain a stable Internet connection throughout the download process.
- Do not close the application while the data package is being downloaded or installed.
- Wait until the process is complete before using Image Generator features.

## 3. Configuration

The Configuration section provides settings for specifying artwork sources, output locations, image dimensions, and visual components used during the image generation process.

### General Settings

#### Artwork Image Folder

The Artwork Folder is the folder used to store Card Artwork images.

- When using the **Select Artwork** features, the selected Artwork images are copied into this directory.
- When using the **Create Image** features, the application uses the Artwork images stored in this directory to generate Card images in the Output Folder.

#### Export Image Folder

The **Export Image Folder** specifies the destination folder for storing generated or selected Card images when **DataEditor** / **OmegaDataEditor** operates in [Standalone Mode](../../../../Concepts/English/OperatingMode.md#standalone-mode) (not connected to a Card Database).

This directory is used as the output destination for the following features:

- Select Image
- Create Image

Additionally, the **Export Image Folder** is also used as the destination folder when performing the Generate Rarity Images feature.

For instructions on how to enter file or directory paths, see [Path Input](../../../../Concepts/English/PathInput.md).

#### Output

**Output** specifies the directory used to store generated or selected Card images when **DataEditor** / **Omega DataEditor** operates in [Linked Mode](../../../../Concepts/English/OperatingMode.md#linked-mode) with the [Card Database](../../../../Concepts/English/CardData.md#card-database).

### Notes: 

- In [Linked Mode](../../../../Concepts/English/OperatingMode.md#linked-mode), the image storage location is determined by the selected **Output** option, not by the **Export Image Folder** setting.
- Both the **Artwork Folder** and **Export Image Folder** must be configured in order to generate images.

### Image Generation Settings

These settings control the dimensions, layout, text formatting, and output format of the generated Card images.

<a id="size-and-position"></a>
#### Size and Position

- **Image Size** — Specifies the dimensions of the main Card image.
- **Stamp Size** — Specifies the dimensions of the rarity stamp label.
- **Stamp Position** — Determines where the rarity stamp is displayed on the main image.
- **Stamp Margin** — Specifies the spacing (margin) between the rarity stamp and the edges of the image.

#### Formatting

- **Format Name** — Specifies the font formatting for the Card name.
- **Format Effect** — Specifies the font formatting for the Effect description text.
- **Image Format** — Specifies the file format used for generated images, such as PNG or JPEG.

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

#### Image Components

These settings control the image components and supporting resources used during Card image generation.

**Rarity:** Determines the border color of the Card.

Available options include:

- Normal (Default glossy black border)
- Gold (Glossy gold foil border)
- Platinum (Platinum foil border)

**Card Foil:** Specifies the foil overlay applied to the Card surface.

Additional resources for custom Card Foil effects can be placed in the corresponding directory:

```text
CardEditor/data/CardImage/<Series>/Foild/
```

**Secret**

Applies a "Secret Rare" overlay beneath the Artwork.

This effect is only visible when the selected Artwork contains transparent areas.
Additionally, the "Extra Secret" option can be used to apply this effect across the entire Card surface.

**Artwork Background**

Specifies the background displayed behind the Artwork.

This component is only visible when the selected Artwork contains transparent areas.

Additional resources for custom Artwork Backgrounds can be placed in the corresponding directory:

```text
CardEditor/data/CardImage/<Current Series>/BackgroundArt/
```

For both Card Foil and Artwork Background, you can use the provided resources or add your own custom resources.

### Create Image Options

The following toggle options provide additional control over the image generation process.

#### Full Art

When enabled, the Create Image feature processes the selected Artwork as a full-art image, allowing it to occupy the entire Card area instead of being restricted to the standard image frame.

Additional options can be configured through the popup menu in **DataEditor** by right-clicking the group of three Create Image buttons.

#### Include Rarity

When enabled, generated images of Cards with a configured rarity will display the corresponding Rarity Label overlaid on the Card.

The position and size of the Rarity Label can be configured under [Size and Position](#size-and-position).

When disabled, the Rarity Label will not appear on generated images.

## 4. Image Generation

### 4.1. Preparing for Image Generation

Before generating images, make sure the following settings have been configured:

- **Artwork Image Folder:** Specifies the directory containing the Artwork images used during the image generation process.
-- **Export Image Folder:** Specifies the destination directory for storing generated images.

Both directories must be configured, regardless of whether the Editor is running in [Standalone Mode](../../../../Concepts/English/OperatingMode.md#standalone-mode) or [Linked Mode](../../../../Concepts/English/OperatingMode.md#linked-mode).

- **Scope:** [Scope](../../../../Concepts/English/Scope.md) defines which Cards in the [Primary List](../../../../Concepts/English/ItemList.md#primary-list) of the current Tab will be processed.

The **Create Image** button is only enabled after both directories have been configured and a Scope has been selected.

> **Note:** Other configuration settings already have default values and do not need to be changed unless you want to further customize the generated images.

### 4.2. Generating Images

After configuring the required settings and selecting a Scope, click **Create Image** to begin the image generation process.

A progress bar will appear below the** Create Image** window, displaying the current processing progress.

Image generation is performed concurrently using multiple threads to improve processing performance.
The number of threads used is equal to half the maximum number of logical CPU threads available on the device.

### 4.3. Image Generation Results

Once the generation process is complete, the application will display a summary containing:

- **Total:** The total number of Cards included in the selected [Scope](../../../../Concepts/English/Scope.md).
- **Completed:** The number of Cards successfully generated.
 **Failed IDs:** The IDs of Cards for which image generation failed.

 Each Card within the selected [Scope](../../../../Concepts/English/Scope.md) will produce an output image. If certain image data is unavailable, the corresponding image components will use a default value of `0`. As a result, the generated image may be completely transparent or contain transparent areas, depending on the available data.

Image generation failures are rare. Such failures may occur, for example, when the application is unable to delete an existing image file before saving the newly generated one. The IDs of affected Cards will be listed under Failed IDs, allowing you to identify and investigate them.

---

Previous:

[← Data Editor](../../Windows/DataEditor.md)

[← Omega Data Editor](../../Windows/OmegaDataEditor.md)
