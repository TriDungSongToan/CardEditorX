# Configuration

このドキュメントでは、CardEditorXで利用可能な設定オプションについて説明します。

Configurationウィンドウを開くには、メインメニューから **Settings** → **Configuration** を選択するか、キーボードショートカット `Alt` + `S` を押します。

設定項目は、それぞれの機能や目的に応じて複数のセクションに分類されています。
Settingsウィンドウで行った変更は、アプリケーション内の対応するコンポーネントに適用されます。

---

<a id="user-settings"></a>
## User Settings

![User Settings](../../../Images/Japanese/Configuration/UserSettings.png)

**User Settings** では、アプリケーションの動作に必要な基本情報やデータソースを設定できます。

### User Name

アプリケーションへのログインは必要ありませんが、Create/Edit/Save Deck操作を実行する場合や、ChatBotを使用する場合には、ユーザー名が必要です。

### Language

**Language** 設定では、アプリケーションのインターフェースおよびコンテンツの表示に使用する言語を指定します。

言語を変更するには：

1. **User Settings** を開きます。
2. Languageのドロップダウンリストから希望する言語を選択します。
3. **Save** ボタンをクリックして変更を適用します。

現在利用可能な言語：English, Vietnamese, Japanese.

新しい言語を追加するには：
1. `CardEditor/data/CardData/Language/` 内にある任意のサブフォルダー（例：`Japanese`）をコピーします。
2. コピーしたフォルダーを同じ `Language` フォルダー内に貼り付けます。
3. 新しく貼り付けたフォルダーの名前を、追加する言語の名前に変更します。
4. 新しいフォルダー内にある各ファイルの内容を、対象言語に翻訳します。
5. Configuration ウィンドウを再度開き、追加した言語を選択します。

**Note:** アプリケーションを再起動する必要はありません。CardEditorXは、アプリケーションの実行中でもすべての設定を変更できるように設計されています。

<a id="data-source"></a>
### Data Source

CardEditorXでは、**Data Source** ディレクトリを、カードデータおよび関連リソースを格納するルートフォルダーとして使用します。これには以下が含まれます：

- カードデータ
- スクリプト
- 画像
- デッキ
- 禁止・制限リスト

選択するディレクトリは、データソースのルートフォルダーである必要があります。通常は、ゲームフォルダーの親フォルダーを指定します。

**Data Source** が設定されていなくても、アプリケーション自体は実行できます。ただし、データの参照、検索、リソースの識別に依存するほとんどの機能は、正常に動作しません。

ファイルまたはディレクトリのパスの入力方法については、[Path Input](../../../Concepts/Japanese/PathInput.md) を参照してください。

**Note:** サイズが極端に大きいディレクトリや、関連性のないデータが大量に含まれるディレクトリを選択しないでください。データソースのサイズが大きいほど、その内容のスキャンとインデックス作成に時間がかかります。

### Game

この設定は、[Card Database](../../../Concepts/Japanese/CardData.md#card-database) における Data Realization の表示元のみを指定します。

[Card Database](../../../Concepts/Japanese/CardData.md#card-database) の内部データ処理ロジックや操作には影響しません。

この設定が未設定でも、CardEditorXは通常どおり [Card Database](../../../Concepts/Japanese/CardData.md#card-database) の操作を実行できます。ただし、Data Realizationに依存する機能では、ゲーム関連の情報が期待どおりに表示されない場合があります。

---

<a id="display-settings"></a>
## Display Settings

![Display Settings](../../../Images/Japanese/Configuration/DisplaySettings.png)

**Display Settings** では、CardEditorXの外観やテキストのレイアウトを設定できます。

### Colors

- **Background** — アプリケーションの背景色を設定します。
- **Foreground** — デフォルトの前景色（テキストの色）を設定します。
- **Theme** — ユーザーインターフェースのヘッダー、境界線、選択時のエフェクトに使用する色を設定します。

### Background Image

- **Background Image Path** — S背景として使用する画像ファイルのパスを指定します。パスが空の場合、または指定されたファイルが存在しない場合は、代わりにBackground Colorが使用されます。
- **Use Image Background** — 有効にすると、Background Image Pathで指定された画像をアプリケーションの背景として使用します。無効にすると、代わりにBackground Colorが使用されます。指定された画像を利用できない場合は、フォールバックとしてBackground Colorが使用されます。
- **Use Image CodeEditor** — 有効にすると、Background Image Pathで指定された画像をCode Editorの背景のみに使用します。無効にすると、代わりにBackground Colorが使用されます。指定された画像を利用できない場合は、フォールバックとしてBackground Colorが使用されます。

ファイルまたはディレクトリのパスの入力方法については、[Path Input](../../../Concepts/Japanese/PathInput.md) を参照してください。

### Font

- **Font Family** — アプリケーションで使用するフォントファミリーを選択します。
- **Font Size** — デフォルトのフォントサイズを設定します。
- **Highlight** — Code Editorで使用するシンタックスハイライトの色を設定します。

### Text Layout

- **Flow Direction** — テキストおよびユーザーインターフェースのコンテンツが流れる方向を制御します。
- **Text Alignment** — 対応するコントロール内でのテキストの配置を制御します。

Note: 一部の表示設定は、特定のユーザーインターフェース要素またはエディターにのみ適用される場合があります。

---

<a id="sort-settings"></a>
## Sort Settings

![Sort Settings](../../../Images/Japanese/Configuration/SortSettings.png)

**Sort Settings** では、アプリケーションに表示されるカードリストの並び替え動作を設定できます。

設定された並び替えオプションは、カードリストが読み込まれる、または更新されるたびに自動的に適用されます。

CardEditorXは複数の条件による並び替えに対応しています。並び替えルールは上から順番に評価されます：

- 一番上のルールが最も高い優先順位を持ちます。
- 上位のルールで同じ結果となった場合、その下のルールが追加の並び替え条件として使用されます。
- したがって、追加のルールは上位のルールに対する同順位の結果を決定するための条件として機能します。

例えば：

- Rule 1: Card Type
- Rule 2: Level
- Rule 3: Name

カードは最初に **Card Type** によって並び替えられます。
**Card Type** が同じカードは、次に **Level** によって並び替えられます。さらに **Level** も同じ場合は、**Name** によって並び替えられます。

**Note:** 並び替えルールは上から順番に適用されるため、最初の並び替えルールに **ID** を設定すると、それ以降のすべてのルールは意味を持たなくなります。

並び替えルールを追加する方法：

- 左側の列からルールをドラッグし、右側の列にドロップします。
- トグルスイッチを使用して、各ルールの並び替え方向（昇順または降順）を切り替えます。

---

<a id="data-handling"></a>
## Data Handling

![Data Handling](../../../Images/Japanese/Configuration/DataHandling.png)

**Data Handling** では、アプリケーションによるデータの書き込み方法、フィルター条件の評価方法、およびデータの損失や変更につながる可能性のある操作の確認方法を設定できます。

<a id="write-mode"></a>
### Write Mode

**Write Mode** は、データの書き込みまたはインポート時にCardEditorXがデータをどのように処理するかを決定します。

| Mode                 | Description           |
|----------------------|-----------------------|
| Overwrite Duplicates | 重複データが検出された場合、既存のレコードを上書きします。 |
| Overwrite All        | 操作の対象となるすべての既存レコードを上書きします。 |
| Appendwrite          | 既存のレコードを上書きせず、新しいレコードを追加します。 |
| Create New           | 新しいタブを自動的に作成し、そのタブにレコードを追加します。 |
| Skip Write           | 対象のコンテンツがすでに存在する場合、更新をスキップします。 |

<a id="filter-mode"></a>
### Filter Mode

**Filter Mode** は データのフィルタリング時に複数のフィルター条件をどのように組み合わせるかを決定します。

| Mode         | Description           |
|--------------|-----------------------|
| Pure AND     | カードはすべてのフィルター条件を満たす必要があります。 |
| Pure OR      | カードはいずれか1つ以上のフィルター条件を満たせばよいです。|
| Mixed AND-OR | グループ間ではANDを使用し、同じグループ内の条件間ではORを使用します。|
| Mixed OR-AND | グループ間ではORを使用し、同じグループ内の条件間ではANDを使用します。|

**Example:** 2つのフィルター条件グループがあるとします：

- Group A: Condition 1 + Condition 2
- Group B: Condition 3 + Condition 4

**AND-OR** Combinationの場合、カードは次の式を満たす必要があります：

`(Condition 1 OR Condition 2) AND (Condition 3 OR Condition 4)`

**OR-AND** Combinationの場合、各グループは次の式で結合されます：

`(Condition 1 AND Condition 2) OR (Condition 3 AND Condition 4)`

### Confirmation Settings

以下のオプションでは、データの損失や変更につながる可能性のある操作を実行する前に、確認を要求するかどうかを設定できます：

- Clear Confirmation: すべてのデータを消去する前に確認を要求します。
- Delete Confirmation: 削除を実行する前に確認を要求します。
- Reset Confirmation: データまたは設定をリセットする前に確認を要求します。
- Reload Confirmation: 再読み込みを実行する前に確認を要求します。

有効にすると、該当する操作を実行する前に確認ダイアログが表示されます。

無効にすると、確認ダイアログを表示せずに操作が直ちに実行されます。

---

<a id="image-settings"></a>
## Image Settings

![Image Settings](../../../Images/Japanese/Configuration/ImageSettings.png)

**Image Settings** はカード画像処理に関連する操作を実行する際にアプリケーションが使用する構成を定義するものです。

<a id="artwork-image-folder"></a>
### Artwork Image Folder

**Artwork Image Folder** は Card Artwork 画像が保存されているディレクトリです。

- Select Artwork 機能を使用すると、選択した Artwork 画像がこのフォルダーにコピーされます。
- Generate Image 機能を使用すると、アプリケーションはこのフォルダーに保存されている Artwork 画像を使用して、Output Folder に Card 画像を生成します。

<a id="export-image-folder"></a>
### Export Image Folder

**Export Image Folder** は **DataEditor** / **Omega DataEditor** が [Standalone Mode](../../../Concepts/Japanese/OperatingMode.md#standalone-mode)（Card Database に接続されていない状態）で動作している際に、生成または選択された Card 画像の保存先ディレクトリを指定します。

このフォルダーは、以下の機能の出力先として使用されます。

- Select Image
- Create Image

また、**Export Image Folder** は Rarity Images の作成時にも保存先ディレクトリとして使用されます。

ファイルまたはディレクトリのパスの入力方法については、[Path Input](../../../Concepts/Japanese/PathInput.md) を参照してください。

<a id="output"></a>
### Output

**Output** は **DataEditor** / **Omega DataEditor** が [Linked Mode](../../../Concepts/Japanese/OperatingMode.md#linked-mode)（Database に接続された状態）で動作している際に、生成または選択された Card 画像の保存先ディレクトリを指定します。

### Notes:

- [Linked Mode](../../../Concepts/Japanese/OperatingMode.md#linked-mode) では、画像の保存先は **Export Image Folder** の設定ではなく、選択された **Output** オプションによって決まります。
- 画像を生成するには、**Artwork Image Folder** と **Export Image Folder** の両方を設定する必要があります。

### Original Image Folder

**Original Image Folder** は、**Create Rarity Images** 機能で使用される元画像が保存されているディレクトリです。

これらの画像をベースとして、その上に Rarity ラベル画像が描画されます。

### Downloads Folder

**Downloads Folder** は **Image Editor** タブからダウンロードした画像の保存先ディレクトリを指定します。

**Image Editor** を開く際には、**Card Maker** で選択されている Web サイトが対象ページとして使用されます。

- **Note**: 設定したすべてのフォルダーにアクセスできること、および CardEditorX にそれらのフォルダーへの読み取り・書き込み権限があることを確認してください。

---

### Image Generation

以下の設定では、Create Image 機能で生成される画像の外観とレイアウトを制御します。

#### Size and Position

- Image Size — メインとなる Card 画像のサイズを設定します。
- Stamp Size — Rarity Stamp Label のサイズを設定します。
- Stamp Position — メイン画像上に Rarity Stamp を描画する位置を指定します。
- Stamp Margin — Rarity Stamp と画像の端との間の余白を設定します。

#### Text Format

- Format Name — Create Image 使用時に `Card Name` に適用するフォント形式を指定します。
- Format Effect — Create Image 使用時に `Card Effect` に適用するフォント形式を指定します。

#### Image Components

**Create Image** がカード画像を生成する際、以下のコンポーネントがサポート用アセットとして使用されます。

- Rarity
- Secret
- Foil
- Background Artwork

**Foil** と **Background Artwork** については、付属の画像を使用することも、独自の素材を追加することもできます。
カスタム素材は、対応するディレクトリに配置してください。

```
CardEditor/data/CardImage/<Current Series>/BackgroundArt/
CardEditor/data/CardImage/<Current Series>/Foild/
```

- Note: **Background Artwork** は 選択した Artwork 画像に透明部分が含まれている場合にのみ表示されます。

#### Create Image Options

- Full Artwork — **Create Image** で選択した Artwork をフルアート画像として処理します。追加オプションは、**DataEditor** / **Omega DataEditor** で Create Image ボタンの枠線を右クリックすると表示されるポップアップメニューから設定できます。
- Includes Rarity — 生成された Card 画像の上に Rarity Label 画像を重ねて表示します。

#### Series

画像生成時に使用するカードシリーズを指定します。

利用可能なオプションは以下のとおりです。

- Series 1
- Series 2
- Series 3~8
- Series 9
- Series 10
- Rush
- For Kid
- Manga

現在、Create Image 機能がサポートしているのは Series 10 のみです。

その他のシリーズについても、必要な画像素材はすでに用意されていますが、まだ実装に統合されていません。

なぜでしょうか？

面倒だったとかじゃなくて、単純に私が怠けてただけです（~~Photoshopのライセンスを更新するお金がなかったので~~）。 ¯\\(ツ)/¯

もっと多くのシリーズに対応してほしいですか？

それなら、開発者（つまり私）への支援をご検討ください！

少額の寄付でも、開発のモチベーションにつながります（~~Photoshop のライセンスを更新できます~~）。

☕ Support the Developer

このプロジェクトを気に入っていただき、今後さらに多くのシリーズに対応してほしいと思われる場合は、ぜひ寄付をご検討ください！

- [PayPalで寄付する](https://www.youtube.com/watch?v=xvFZjo5PgG0)
- [コーヒー1杯で応援する](https://www.youtube.com/watch?v=dQw4w9WgXcQ)

---

<a id="codeeditor-settings"></a>
## CodeEditor Settings

![CodeEditor Settings](../../../Images/Japanese/Configuration/CodeEditorSettings.png)

スクリプトの作成および編集時のエディター操作に関する設定です。

これらのオプションでは、エディターの外観、テキストレイアウト、入力動作、ナビゲーション、インデント、ワードラップ、コードの折りたたみ、その他の編集設定をカスタマイズできます。

---

<a id="deck-settings"></a>
## Deck Settings

![Deck Settings](../../../Images/Japanese/Configuration/DeckSettings.png)

DeckEditor Settingsでは、デッキのレイアウト、カードの表示、並べ替え、フィルタリング、その他のデッキ構築に関する設定など、デッキ編集時の操作環境をカスタマイズできます。

---

Next:

[DataEditor →](../Windows/DataEditor.md)

[Omega DataEditor →](../Windows/OmegaDataEditor.md)

Previous:

[← Getting Started](../GettingStarted.md)
