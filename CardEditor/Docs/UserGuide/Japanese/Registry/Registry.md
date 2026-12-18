# レジストリキー

## 概要

CardEditorX は、対応するファイル形式を登録することで、Windows のエクスプローラーと連携できます。

登録が完了すると、対応するファイルを CardEditorX で直接開いたり、**プログラムから開く** メニューから選択して開いたりできるようになります。

### 対応ファイル形式

| ファイル形式  | 連携方法                      |
|-------------| -----------------------------|
| `.ypk`      | ダブルクリック / 直接開く       |
| `.cdb`      | ダブルクリック / 直接開く       |
| `.ceds`     | ダブルクリック / 直接開く       |
| `.lua`      | ダブルクリック / 直接開く       |
| `.ydk`      | ダブルクリック / 直接開く       |
| `.zip`      | プログラムから開く             |
| `.db`       | プログラムから開く             |
| `.bytes`    | プログラムから開く             |
| `.sqlite`   | プログラムから開く             |
| `.xlsx`     | プログラムから開く             |
| `.txt`      | プログラムから開く             |
| `.md`       | プログラムから開く             |
| `.log`      | プログラムから開く             |
| `.yml`      | プログラムから開く             |
| `.conf`     | プログラムから開く             |

> **Note**
>
> **ダブルクリック** / **直接開く** に対応するファイル形式は、CardEditorX に関連付けることができます。これにより、Windows のエクスプローラーからファイルを直接開けるようになります。
>
> **プログラムから開く** に対応するファイル形式は、Windows の「プログラムから開く」一覧に追加されるだけです。これらのファイル形式を開く際の既定のアプリケーションが、自動的に CardEditorX に変更されることはありません。

---

## CardEditorX の登録

CardEditorX を登録すると、対応するファイル形式が Windows のエクスプローラーに追加されます。

### ステップ 1：レジストリファイルの作成

メインウィンドウから、以下のメニューを選択します。

```text
Help -> Registry -> Register Registry
```

レジストリファイルの保存先を指定し、Save をクリックします。
指定した場所に `.reg` ファイルが生成されます。

### ステップ 2：レジストリファイルのインポート

ステップ 1 で生成された `.reg` ファイルを探し、ダブルクリックします。

Windows のセキュリティ確認ダイアログが表示されます。レジストリ情報の追加を許可するには、`Yes` を選択してください。

レジストリファイルのインポートが正常に完了すると、CardEditorX が Windows に登録されます。

**注意：** 生成された `.reg` ファイルをインポートする必要があるのは 1 回だけです。登録が完了した後は、`.reg` ファイルを安全に削除できます。

## CardEditorX の登録解除

Windows から CardEditorX のファイル関連付けを削除するには、以下のメニューにある Unregister Registry を選択します。

```text
Help -> Registry -> Unregister Registry
```

この操作により、CardEditorX によって作成されたファイル関連付けの設定が削除されます。

CardEditorX の登録を解除しても、アプリケーション自体がアンインストールされたり、削除されたりすることはありません。

---

Previous:

[← Getting Started](../GettingStarted.md)

[← Data Editor](../Windows/DataEditor.md)

[← Omega Data Editor](../Windows/OmegaDataEditor.md)

[← Code Editor](../Windows/CodeEditor.md)

[← BanList Editor](../Windows/BanListEditor.md)

[← Deck Editor](../Windows/DeckEditor.md)
