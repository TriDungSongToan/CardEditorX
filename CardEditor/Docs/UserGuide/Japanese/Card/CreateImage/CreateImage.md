# Create Image

## 1. Overview

![Create Image](../../../../Images/Japanese/Card/CreateImage/CreateImage.png)

Create Image は、現在選択されているタブの [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) に含まれるすべてのカードを対象に、画像ファイルを一括で自動生成する機能です。

この機能は **DataEditor** および **OmegaDataEditor** でのみ利用できます。[Card Database](../../../../Concepts/Japanese/CardData.md#card-database) のデータと外部の Artwork 画像ファイルを使用し、選択された [Scope](../../../../Concepts/Japanese/Scope.md) に基づいて、複数のカードの画像を自動生成します。

Create Image は、生成される画像の内容と外観を決定するために、[Card Database](../../../../Concepts/Japanese/CardData.md#card-database) に保存されている情報に依存します。
[Card Database](../../../../Concepts/Japanese/CardData.md#card-database) は、元の OCG-Core 仕様を超える追加のカードデータや状態に対応するよう拡張されています。これには、リンクモンスターの DEF および Level の値も含まれます。

これらの拡張は、カードデータの管理と画像生成における柔軟性を高めることを目的とした、意図的な設計上の判断です。Konami によって定められた公式カード仕様を再定義したり、置き換えたりすることを意図したものではありません。

ただし、すべての遊戯王カードの状態を [Card Database](../../../../Concepts/Japanese/CardData.md#card-database) で表現できるわけではありません。
そのため、[Card Database](../../../../Concepts/Japanese/CardData.md#card-database) で定義できない一部の特殊なカードタイプは、本機能のサポート対象外となります。

# Important Note

CardEditorX は、カードデータの表現方法および画像生成に関して、独自の設計方針を採用しています。特に、公式の遊戯王カード仕様ではリンクモンスターに DEF や Level は設定されていませんが、CardEditorX では、これらの値を定義し、画像生成に使用できるよう意図的に設計しています。

これは意図的な設計上の選択であり、誤解に基づくものでも、Konami の公式カード仕様を再定義しようとするものでもありません。

**この機能、あるいはアプリケーション自体が、公式のリンクモンスターにこれらの属性が存在しないという理由だけで、DEF や Level の設定を許可していることを「ゴミ」だと考えるのであれば、このアプリケーションはあなたには向いていません。ご自身の期待により適した別のツールをご利用ください。**

これらの設計上の判断について議論する予定はありません。また、本機能は公式カード仕様への厳密な準拠を要求するユーザーを満足させることを目的としていません。この方針に同意できない場合は、別のアプリケーションを自由にお選びください。

---

## 2. Requirements

**Create Image** でカード画像を生成するには、**Card Image Data** パッケージのデータが必要です。

Image Generator の機能を使用しようとした際に **"Data source is missing"** というエラーメッセージが表示された場合は、Card Image Data パッケージがダウンロードおよびインストールされていることを確認してください。

Card Image Data パッケージのダウンロード

必要なデータパッケージをダウンロードするには、以下の手順に従ってください。

1. **Help** メニューを開きます。
2. **Check Update** を選択します。
3. **Card Image** を選択します。

ダウンロードサイズは約 250 MB です。ダウンロードを開始する前に、デバイスに十分な空きストレージ容量があることを確認してください。

**Note:**
- ダウンロード中は、安定したインターネット接続を維持してください。
- データパッケージのダウンロードまたはインストール中に、アプリケーションを終了しないでください。
- Image Generator の機能を使用する前に、処理が完了するまでお待ちください。

## 3. Configuration

Configuration セクションでは、画像生成時に使用する Artwork の保存元、出力先、画像サイズ、および各種ビジュアル要素を設定できます。

### General Settings

#### Artwork Image Folder

Artwork Folder は、カードの Artwork 画像を保存するためのフォルダーです。

- **Select Artwork** 機能を使用すると、選択した Artwork 画像がこのディレクトリにコピーされます。
- **Create Image** 機能を使用すると、アプリケーションはこのディレクトリに保存されている Artwork 画像を使用して、Output Folder にカード画像を生成します。

#### Export Image Folder

**Export Image Folder** は、**DataEditor** / **OmegaDataEditor** が [Standalone Mode](../../../../Concepts/Japanese/OperatingMode.md#standalone-mode)（Card Database に接続されていない状態）で動作している場合に、生成または選択されたカード画像の保存先を指定します。

このディレクトリは、以下の機能の出力先として使用されます。

- Select Image
- Create Image

また、Generate Rarity Images 機能を実行する際にも、**Export Image Folder** が保存先として使用されます。

ファイルまたはディレクトリのパスの入力方法については、[Path Input](../../../../Concepts/Japanese/PathInput.md) を参照してください。

#### Output

**Output** は、DataEditor / OmegaDataEditor が [Linked Mode](../../../../Concepts/Japanese/OperatingMode.md#linked-mode) で [Card Database](../../../../Concepts/Japanese/CardData.md#card-database) に接続して動作している場合に、生成または選択されたカード画像の保存先となるディレクトリを指定します。

### Notes:

- [Linked Mode](../../../../Concepts/Japanese/OperatingMode.md#linked-mode) では、画像の保存先は **Export Image Folder** の設定ではなく、選択された Output オプションによって決まります。
- 画像を生成するには、**Artwork Folder** と **Export Image Folder** の両方を設定する必要があります。

### Image Generation Settings

これらの設定では、生成されるカード画像のサイズ、レイアウト、テキストの書式、および出力形式を制御します。

<a id="size-and-position"></a>
#### Size and Position

- **Image Size** - メインとなるカード画像のサイズを指定します。
- **Stamp Size** - レアリティスタンプのサイズを指定します。
- **Stamp Position** — メイン画像上でレアリティスタンプを表示する位置を指定します。
- **Stamp Margin** — レアリティスタンプと画像の端との間隔（マージン）を指定します。

#### Formatting

- **Format Name** — カード名のフォント書式を指定します。
- **Format Effect** — 効果テキストのフォント書式を指定します。
- **Image Format** — 生成される画像のファイル形式（PNG や JPEG など）を指定します。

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

さて... あとはどうすればいいか、分かりますよね？ :))))

少額の寄付でも、開発のモチベーションにつながります（~~Photoshop のライセンスを更新できます~~）。

☕ Support the Developer

このプロジェクトを気に入っていただき、今後さらに多くのシリーズに対応してほしいと思われる場合は、ぜひ寄付をご検討ください！

- [PayPalで寄付する](https://www.youtube.com/watch?v=xvFZjo5PgG0)
- [コーヒー1杯で応援する](https://www.youtube.com/watch?v=dQw4w9WgXcQ)

#### Image Components

これらの設定では、カード画像の生成に使用する画像コンポーネントおよび関連リソースを制御します。

**Rarity:** カードの枠線の色を決定します。

利用可能なオプションは以下のとおりです。

- Normal（デフォルトの光沢のある黒色の枠線）
- Gold（金色の光沢のある箔押し枠線）
- Platinum（プラチナ箔押し枠線）

**Card Foil:** カード表面に適用する箔押しオーバーレイを指定します。

カスタム Card Foil エフェクト用の追加リソースは、対応するディレクトリに配置できます。

```text
CardEditor/data/CardImage/<Series>/Foild/
```

**Secret**

Artwork の下に「Secret Rare」オーバーレイを適用します。

このエフェクトは、選択した Artwork に透明部分が含まれている場合にのみ表示されます。
また、「Extra Secret」オプションを使用すると、このエフェクトをカード表面全体に適用できます。

**Artwork Background**

Artwork の背後に表示する背景を指定します。

このコンポーネントは、選択した Artwork に透明部分が含まれている場合にのみ表示されます。

カスタム Artwork Background 用の追加リソースは、対応するディレクトリに配置できます。

```text
CardEditor/data/CardImage/<Current Series>/BackgroundArt/
```

Card Foil と Artwork Background の両方について、付属のリソースを使用することも、独自のカスタムリソースを追加することもできます。

### Create Image Options

以下のトグルオプションを使用すると、画像生成プロセスをさらに細かく制御できます。

#### Full Art

有効にすると、Create Image 機能は選択した Artwork をフルアート画像として処理します。これにより、通常の画像フレーム内に制限されることなく、カード領域全体に Artwork を表示できます。

追加オプションは、**DataEditor** で Create Image ボタン3つのグループを右クリックすると表示されるポップアップメニューから設定できます。

#### Include Rarity

有効にすると、レアリティが設定されているカードの生成画像に、対応する Rarity Label がオーバーレイ表示されます。

Rarity Label の位置とサイズは、[Size and Position](#size-and-position) で設定できます。

無効にすると、生成画像に Rarity Label は表示されません。

## 4. Image Generation

### 4.1. Preparing for Image Generation

画像を生成する前に、以下の設定が完了していることを確認してください。

- **Artwork Image Folder:** 画像生成時に使用する Artwork 画像が格納されているディレクトリを指定します。
-- **Export Image Folder:** 生成された画像の保存先ディレクトリを指定します。

Editor が [Standalone Mode](../../../../Concepts/Japanese/OperatingMode.md#standalone-mode) または [Linked Mode](../../../../Concepts/Japanese/OperatingMode.md#linked-mode) のどちらで動作している場合でも、両方のディレクトリを設定する必要があります。

- **Scope:** [Scope](../../../../Concepts/Japanese/Scope.md) は、現在のタブの [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) に含まれるカードのうち、処理対象となるカードを定義します。

両方のディレクトリが設定され、Scope が選択された後にのみ、**Create Image** ボタンが有効になります。

> **Note:** その他の設定にはすでにデフォルト値が設定されているため、生成画像をさらにカスタマイズしたい場合を除き、変更する必要はありません。

### 4.2. Generating Images

必要な設定を完了し、Scope を選択したら、Create Image をクリックして画像生成を開始します。

Create Image ウィンドウの下部にプログレスバーが表示され、現在の処理状況を確認できます。

画像生成は、処理性能を向上させるため、複数のスレッドを使用して並列実行されます。
使用されるスレッド数は、デバイスで利用可能な論理 CPU スレッドの最大数の半分です。

### 4.3. Image Generation Results

画像生成が完了すると、アプリケーションに以下の情報を含む結果の概要が表示されます。

- **Total:** 選択した [Scope](../../../../Concepts/Japanese/Scope.md) に含まれるカードの総数。
- **Completed:** 画像の生成に成功したカードの数。
- **Failed IDs:** 画像生成に失敗したカードの ID 一覧。

選択した [Scope](../../../../Concepts/Japanese/Scope.md) に含まれる各カードについて、出力画像が生成されます。一部の画像データが利用できない場合、該当する画像コンポーネントにはデフォルト値 `0` が使用されます。その結果、利用可能なデータの状況によっては、生成された画像が完全に透明になったり、一部に透明領域が含まれたりする場合があります。

画像生成の失敗は非常にまれです。例えば、新しい画像を保存する前に、既存の画像ファイルをアプリケーションが削除できない場合などに発生することがあります。影響を受けたカードの ID は Failed IDs に一覧表示されるため、対象のカードを特定して原因を調査できます。

---

Previous:

[← Data Editor](../../Windows/DataEditor.md)

[← Omega Data Editor](../../Windows/OmegaDataEditor.md)
