# Operating Modes

**DataEditor** と **Omega DataEditor** は、**Standalone Mode** と **Linked Mode** の2つの動作モードに対応しています。

<a id="standalone-mode"></a>
## スタンドアロンモード

Standalone Mode では、**Editor** は独立して動作し、データを RAM のみに保持します。**Editor** は Database ファイルに接続しません。

#### データ処理

- データの追加、編集、削除などは View 上で直接行われます。
- すべての変更は直ちにインターフェースに反映されます。
- データは **Editor** の RAM にのみ存在し、ファイルには保存されません。
- **Editor** を閉じると、すべてのデータが失われます。

#### 画像処理

**Select Image** と **Create Image** では、**Editor** は画像を **Export Image Folder** に出力します。

このフォルダーは次の設定から指定できます。

```text
Settings → Configuration → Image Settings → Export Image Folder
```

<a id="linked-mode"></a>
## 連携モード

Linked Mode では、**Editor** は Database ファイルとの接続を維持します。

データは **Editor** の RAM に保持され、通常は Database 内のデータと同期されます。

#### データ処理

追加、編集、削除などの操作では、**Editor** は次の順序で処理します。

- **Database Processing:** まず **Editor** が Database に対して操作を実行します。
- **Result Validation:** **Editor** は Database 上で実行した操作の結果を確認します。
- **View Update:** Database 操作が成功した場合に限り、**Editor** は View 上の対応データを更新します。

この仕組みにより、View に表示されるデータは Database 操作の結果に基づいて更新されます。

#### 画像処理

**Select Image** と **Create Image** では、設定で選択したオプションに応じて、**Editor** は画像を **Output** フォルダーに出力します。

```text
Settings → Configuration → Image Settings → Output
```

**Output** には次の2つのオプションがあります。

- pics: 生成画像を `pics` ディレクトリに保存します。
- picsGene: 生成画像を `picsGene` ディレクトリに保存します。

どちらのディレクトリも、接続中の Card Database ファイルのルートディレクトリ内にあります。

#### デフォルトオプション: `pics`.

このオプションを使用して `pics` ディレクトリが存在しない場合、アプリケーションは現在接続されている Card Database ファイルのルートディレクトリ内に自動作成します。

ディレクトリ構造の例:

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

**Note:** 既存の `pics` 内の画像がエクスポート画像で上書きされないようにするには、**Output** オプションを `picsGene` に変更してください。

このオプションを選択すると、エクスポート画像は `picsGene` ディレクトリに保存され、新しく生成した画像を `pics` 内の既存画像と分けて管理できます。

---

Back to:

[← Configuration](../../UserGuide/Japanese/Settings/Configuration.md)

[← Data Editor](../../UserGuide/Japanese/Windows/DataEditor.md)

[← Omega Data Editor](../../UserGuide/Japanese/Windows/OmegaDataEditor.md)

[← Create Images](../../UserGuide/Japanese/Card/CreateImage/CreateImage.md)

[← Rarity Manager](../../UserGuide/Japanese/Manager/RarityManager.md)

[← Genesys Manager](../../UserGuide/Japanese/Manager/GenesysManager.md)
