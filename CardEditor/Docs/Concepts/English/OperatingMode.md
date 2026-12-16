# Operating Modes

**DataEditor** and **Omega DataEditor** support two operating modes: **Standalone Mode** and **Linked Mode**.

<a id="standalone-mode"></a>
## Standalone Mode

In Standalone Mode, the **Editor** operates independently and stores data exclusively in RAM. The **Editor** does not establish a connection to any Database file.

#### Data Handling

- Add, edit, delete, and other data operations are performed directly on the View.
- All changes are immediately reflected in the interface.
- Data exists only in the Editor's RAM and is not saved to any file.
- All data will be lost when the Editor is closed.

#### Image Handling

For the **Select Image** and **Create Image** functions, the Editor exports images to the **Export Image Folder**.

This folders can be configured at:

```text
Settings → Configuration → Image Settings → Export Image Folder
```

<a id="linked-mode"></a>
## Linked Mode

In Linked Mode, the **Editor** maintains a connection to a Database file.

Data is stored in the Editor's RAM and is normally kept synchronized with the data in the Database.

#### Data Handling

For add, edit, delete, and other data operations, the **Editor** follows this sequence:

- **Database Processing:** The **Editor** performs the operation on the Database first.
- **Result Validation:** The **Editor** checks the result of the operation performed on the Database.
- **View Update:** Only if the operation on the Database succeeds will the Editor proceed to update the corresponding data on the View.

This mechanism ensures that the data displayed on the View is updated according to the results of the Database operation.

#### Image Handling

For the **Select Image** and **Create Image** functions, the Editor exports images to the **Output** folder, which is determined by the selected option in the configuration:

```text
Settings → Configuration → Image Settings → Output
```

There are two **Output** options:

- pics: Stores generated images in the `pics` directory.
- picsGene: Stores generated images in the `picsGene` directory.

Both directories are located in the root directory of the linked Card Database file.

#### Default Option: `pics`.

When using this option, if the `pics` directory does not already exist, the application will automatically create it in the root directory of the currently linked Card Database file.

The following example illustrates the directory structure:

```text
Root Folder/
├── cards.cdb
├── pics/
│   ├── 100001.png
│   ├── 100002.png
│   └── ...
|
└── picsGene/
    ├── 100001.png
    ├── 100002.png
    └── ...
```

**Note:** If you do not want exported images to overwrite existing images in the `pics` directory, change the **Output** option to `picsGene`.

With this option selected, exported images will be saved in the `picsGene` directory, keeping newly generated images separate from those already stored in the `pics` directory.

---

Back to:

[← Configuration](../../UserGuide/English/Settings/Configuration.md)

[← Data Editor](../../UserGuide/English/Windows/DataEditor.md)

[← Omega Data Editor](../../UserGuide/English/Windows/OmegaDataEditor.md)

[← Create Images](../../UserGuide/English/Card/CreateImage/CreateImage.md)

[← Rarity Manager](../../UserGuide/English/Manager/RarityManager.md)

[← Genesys Manager](../../UserGuide/English/Manager/GenesysManager.md)
