# Rarity Manager

**Rarity Manager** では、レアリティの定義の管理、個々のCardへのレアリティの割り当て、レアリティラベル付きのCard画像の生成を行うことができます。

インターフェースは、以下の3つの主要セクションで構成されています。

- Configuration Panel (Left): 画像ディレクトリや、画像生成時に使用するその他の設定を行います。
- Rarity Card Manager (Center): カードのリストおよびそれらに対応するレアリティデータを管理する。
- Rarity List Manager (Right): レアリティ名、コード、レアリティラベル画像などのレアリティ情報を定義・管理します。

<a id="configuration-panel"></a>
## Configuration Panel

![Configuration Panel](../../../Images/Japanese/Managers/Rarity/Left.png)

**Configuration Panel** には、Rarity Managerおよび画像生成機能で使用する設定が含まれています。

**Folder Path:**

- **Original Image Folder:** Create Image 機能で使用する、元のCard画像が保存されているフォルダを指定します。

- **Export Image Folder:** 生成されたCard画像の保存先フォルダを指定します。

**Image Generation Settings:**

### Size and Position

- **Image Size** — メインのCard画像のサイズを設定します。
- **Stamp Size** — レアリティラベルのサイズを設定します。
- **Stamp Position** — メイン画像上にレアリティスタンプを配置する位置を指定します。
- **Stamp Margin** — レアリティスタンプと画像の端との間隔（マージン）を設定します。

### Format

- **Image Format** — PNGやJPEGなど、生成する画像のファイル形式を指定します。

### Image Components

これらの設定では、Card画像の生成時に使用する視覚的なコンポーネントや補助素材を制御します。

**Card Foild**

Card の表面に適用するフォイルオーバーレイを定義します。

追加のカスタムCard Foil素材は、対応するディレクトリに配置できます。

```text
CardEditor/data/CardImage/<Series>/Foild/
```

**Secret**

Artwork の下に「Secret Rare」オーバーレイを適用します。

この効果は、選択したArtworkに透明部分が含まれている場合にのみ表示されます
または、「Extra Secret」オプションを使用することで、Cardの表面全体にこの効果を適用できます。

**Background Artwork**

Artwork の背後に表示する背景を指定します。

このコンポーネントは、選択した Artwork に透明部分が含まれている場合にのみ表示されます。

```text
CardEditor/data/CardImage/<Current Series>/BackgroundArt/
```

Card Foil と Artwork Background の両方について、用意されている素材を使用することも、独自のカスタム素材を追加することもできます。

>Note: 生成されたCard画像に Create Image 機能でレアリティラベルを重ねて表示したい場合は、**Includes Rarity** をオンにしてください。

<a id="rarity-list-manager"></a>
## Rarity List Manager

![Rarity List Manager](../../../Images/Japanese/Managers/Rarity/Right.png)

**Rarity List Manager** は、カードに割り当てることができるレアリティレベルを定義するための機能です。

各レアリティ項目には、以下のフィールドが含まれます。

### Rarity Fields

|  Field            |  Description                         |
|-------------------|--------------------------------------|
| Index             | レアリティの並び順を示すインデックスです。リスト内で一意であれば、任意の整数値を使用できます。`1` から始めることを推奨します。 |
| Rarity Name       | レアリティの表示名です。任意の名前を使用できます。|
| Code              | レアリティに割り当てられる、`0` から始まるビット位置です。最初のビット位置は必ず 0 でなければなりません。対応するビットフラグ値は 2<sup>code</sup> で計算されます。|
| Image Path        | Rarity Label として使用する画像ファイルのパスです。このフィールドは任意です。画像が指定されていない場合、**Create Image** 機能では、そのレアリティの Rarity Label は描画されません。 |

### Understanding Rarity Codes

`code` フィールドは、ビットフラグ値そのものではなく、`0` から始まるビットの位置を表します。

各レアリティレベルには、それぞれ一意のビット位置が割り当てられます。これにより、ビット演算を使用して複数のレアリティレベルを組み合わせることができます。

対応するビットフラグ値は、以下の式で計算されます。

Bit Flag Value = 2<sup>Code</sup>

例えば：

| Rarity Name   | Code  |    Binary Flag    | Decimal Value           |
|---------------|------:|------------------:|------------------------:|
| Normal        | `0`   | `1` (`01`)        | (2<sup>0</sup> = 1)     |
| Rare          | `1`   | `10` (`10`)       | (2<sup>1</sup> = 2)     |
| Super Rare    | `2`   | `100` (`100`)     | (2<sup>2</sup> = 4)     |
| Ultra Rare    | `3`   | `1000` (`1000`)   | (2<sup>3</sup> = 8)     |
| Secret Rare   | `4`   | `10000` (`10000`) | (2<sup>4</sup> = 16)    |

**Important**: 各レアリティレベルには、一意のビット位置を使用する必要があります。`Code` に10進数のビットフラグ値を使用しないでください。0 から始まるビット位置を入力してください。

Rarity List Database の構造に関する詳細な手順については、[Rarity List Structure](../../../Structure/Japanese/RarityListStructure.md) を参照してください。

#### Rarity Label

Rarity Label は、カードのレアリティを表すためにカード画像の上に重ねて表示される画像です。その外観と配置は、設定されたラベル画像および関連する画像設定によって決まります。

レアリティに対応する画像が設定されていない場合でも、そのカードをリストに登録して管理することはできます。ただし、画像生成時に、そのレアリティの Rarity Label は描画されません。

<a id="rarity-card-manager"></a>
## Rarity Card Manager

![Rarity List Manager](../../../Images/Japanese/Managers/Rarity/Center.png)

**Rarity Card Manager** は、個々のカードに関連付けられたレアリティデータを管理するための機能です。

データは [Rarity Card Database](../../../Structure/Japanese/RarityCardStructure.md) に保存されます。このマネージャーでは、カードのレアリティデータの読み込み、編集、フィルタリング、並べ替え、インポート、保存などの操作を行うことができます。

1. Data Management

- **Load**: データベースから Rarity Card データを読み込み、View に表示します。
- **Add**: 新しい Rarity Card 項目を View に追加し、その項目をデータベースに即座に保存します。
- **Modify**: View 内の既存の Rarity Card 項目を変更し、更新した項目をデータベースに即座に保存します。
- **Save**:  現在 View に表示されているリスト全体をデータベースに保存します。2つの **Browse** 機能のいずれかを使用してデータをインポートした後は、この操作が必要です。
- **Reset**: 選択した Rarity Card の表示データを元の状態に戻します。
- **Clear**: 現在 View に表示されているすべてのデータを削除します。

>Note: **Add** と **Modify** の操作では、それぞれの項目が即座に保存されます。一方、**Browse** 機能を使用してインポートしたデータは自動的には保存されません。

2. Data Sorting and Filtering

- **Sort:** Settings で設定された並べ替え順序に従って、Rarity Card リストを並べ替えます。
- **Filter/Search:** 指定された検索条件に基づいて、View に表示される Rarity Card 項目を絞り込みます。

フィルタリングは現在表示されている項目のみに影響します。[Found Cards](../../../Concepts/Japanese/Scope.md#found-cards) の削除などの操作を実行する前に、リストを絞り込むために使用できます。

3. Deleting Rarity Cards

Rarity Card Manager には、異なる [Scope](../../../Concepts/Japanese/Scope.md) を持つ4種類の削除操作が用意されています。


|  Operation            |          Description            |
|-----------------------|---------------------------------|
| Delete                | 現在選択されている項目を削除します。複数の項目が選択されている場合、最後に選択された項目のみが削除されます。 |
| Delete [Selected Card](../../../Concepts/Japanese/Scope.md#selected-cards) | Rarity Card リストで現在選択されているすべての項目を削除します。 |
| Delete [Found Card](../../../Concepts/Japanese/Scope.md#found-cards)       | 有効なフィルタリングまたは検索条件が適用された後、リストに表示されているすべての項目を削除します。 |
| Delete [All Card](../../../Concepts/Japanese/Scope.md#all-cards)           | 現在のフィルタリングや検索条件に関係なく、すべての Rarity Card 項目を削除します。 |

>Warning: これらの操作では、一度に複数の項目が削除される場合があります。
誤ってデータを削除しないよう、削除対象となる [Scope](../../../Concepts/Japanese/Scope.md) に十分注意してください。特に Delete [Found Card](../../../Concepts/Japanese/Scope.md#found-cards) や Delete [All Card](../../../Concepts/Japanese/Scope.md#all-cards) を使用する場合は注意が必要です。

4. Browse Card Data

Card List ファイルを選択して、カードデータを View にインポートします。

以下のファイル形式に対応しています。

- Card Database (SQLite): `*.cdb`, `*.db`, `*.bytes`, `*.sqlite`
- Excel: `*.xlsx`, `*.xlsm`, `*.xltx`, `*.xltm`
- Text: `*.ceds`, `*.json`, `*.txt`

インポートされるデータは、選択したファイル形式によって異なります。

- Card List (`SQLite`, `Excel`, `JSON`): 各カードの Card ID と Card Name のみをインポートします。カードのレアリティは 0 に設定されます。
- Rarity Card List (`.cdb`): 各カードの Card ID、Card Name、Card Rarity をインポートします。

ファイル構造については、以下を参照してください。

- [Card List Structure](../../../Structure/Japanese/CardListStructure.md)
- [Rarity Card List Structure](../../../Structure/Japanese/RarityCardStructure.md)

**Note:** **Browse Card List** を使用して Card List をインポートした後は、**Browse Rarity** を使用して対応するレアリティデータをインポートしてください。るレアリティデータをインポートしてください。

5. Importing Rarity Data

Rarity 項目のリストを含む JSON ファイルを選択して、データを View にインポートします。

各データ項目には、以下のフィールドが含まれている必要があります。

- Card ID
- Card Name
- Card Rarity

インポートしたデータを確認した後、Save をクリックすると、現在 View に表示されているリスト全体が Rarity Card Database に保存されます。

**Important:** Browse 操作では View 内のデータが更新されるだけです。インポートされた項目はデータベースに自動保存されません。

6. Creating Card Images

Create Image 機能では、元のカード画像、Rarity Card データ、およびレアリティ設定を使用してカード画像を生成します。

各 Rarity Card 項目に対して、以下の処理が実行されます。

- **Original Image Folder** 内から、対応する元のカード画像を検索します。
- 元の画像を読み込み、設定された画像設定に従って処理します。
- レアリティラベルの表示機能が有効で、ラベル画像が利用可能な場合、設定された位置に対応する Rarity Label を画像に重ねて表示します。
- 生成された画像を **Export Image Folder** に保存します。

生成された画像は、異なるレアリティレベルのカードイラストが必要なプロジェクト内のあらゆる場所で使用できます。

**Note:** 生成される画像は、元のカード画像、対応するレアリティデータ、Rarity Label 画像、および関連する設定が利用可能かどうかによって異なります。

---

Next:

[Genesys Manager →](../Manager/GenesysManager.md)

Previous:

[← Translation Config Editor](../Translations/TranslationConf.md)

[← Strings Config Editor](../Translations/StringsConf.md)

[← Getting Started](../GettingStarted.md)
