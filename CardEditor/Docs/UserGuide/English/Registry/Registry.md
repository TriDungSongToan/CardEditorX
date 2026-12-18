# Registry Key

## Overview

CardEditorX can integrate with Windows File Explorer by registering the supported file formats.

Once registered, supported files can be opened directly with CardEditorX or selected from the **Open with** menu.

### Supported File Formats

| File Format | Integration                  |
|-------------| ---------------------------- |
| `.ypk`      | Double-click / Open directly |
| `.cdb`      | Double-click / Open directly |
| `.ceds`     | Double-click / Open directly |
| `.lua`      | Double-click / Open directly |
| `.ydk`      | Double-click / Open directly |
| `.zip`      | Open with                    |
| `.db`       | Open with                    |
| `.bytes`    | Open with                    |
| `.sqlite`   | Open with                    |
| `.xlsx`     | Open with                    |
| `.txt`      | Open with                    |
| `.md`       | Open with                    |
| `.log`      | Open with                    |
| `.yml`      | Open with                    |
| `.conf`     | Open with                    |

> **Note**
>
> Files listed with the **Double-click** / **Open directly** option can be associated with CardEditorX, allowing them to be opened directly from Windows File Explorer.
>
> Files listed with the **Open with** option are only added to Windows' Open with list. CardEditorX will not automatically become the default application for opening these file formats.

---

## Register CardEditorX

Registering CardEditorX adds the supported file formats to Windows File Explorer.

### Step 1: Create Registry Key File

In the main window, navigate to:

```text
Help -> Registry -> Register Registry
```

Choose a location to save the Registry file, then click Save.
CardEditorX will generate a `.reg` file at the selected location.

### Step 2: Import the Registry File

Locate the `.reg` file generated in Step 1 and double-click it.

Windows will display a security confirmation prompt. Select `Yes` to allow Windows to add the Registry entries.

Once the Registry file has been successfully imported, CardEditorX will be registered with Windows.

Note: You only need to import the generated `.reg` file once. After registration is complete, you can safely delete the `.reg` file.

## UnRegister CardEditorX

To remove CardEditorX's file associations from Windows, use the Unregister Registry option located at:

```text
Help -> Registry -> Unregister Registry
```

This operation will remove the file association settings created by CardEditorX.

Unregistering CardEditorX does not uninstall or remove the application.

---

Previous:

[← Getting Started](../GettingStarted.md)

[← Data Editor](../Windows/DataEditor.md)

[← Omega Data Editor](../Windows/OmegaDataEditor.md)

[← Code Editor](../Windows/CodeEditor.md)

[← BanList Editor](../Windows/BanListEditor.md)

[← Deck Editor](../Windows/DeckEditor.md)
