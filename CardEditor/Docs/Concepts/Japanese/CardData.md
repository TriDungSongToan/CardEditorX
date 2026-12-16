<a id="card-data"></a>
# カードデータ

このドキュメントでは、CardEditorX のカードデータ管理における2つの基本概念、**Card Database** と **Card List** を定義します。
この2つは、カードデータの保存、読み込み、処理における異なる段階を表します。

<a id="database"></a>
## データベース

Database とは、データの取得、管理、更新、処理を容易にするため、特定の構造に従って整理・保存されたデータの集合です。

Database は特定の保存形式やファイル拡張子に限定されません。システムや目的に応じて、リレーショナルデータベース、スプレッドシート、構造化ドキュメントなど、さまざまな形式でデータを保存できます。

<a id="card-database"></a>
## カードデータベース

**Card Database** は、CardEditorX が認識して処理できる構造で整理されたカード情報を含むデータソースです。

CardEditorX における **Card Database** は、必ずしも SQLite データベースや特定のファイル形式を意味するものではなく、それらである必要もありません。対応する構造で完全なカードデータを提供できるファイルであれば、**Card Database** とみなせます。

対応形式は次のとおりです。

- SQLite: `.cdb`、`.db`、`.bytes`、`.sqlite` などの SQLite データベースファイル。
- Excel: `.xlsx`、`.xlsm`、`.xltx`、`.xltm` などのスプレッドシートファイル。
- Text: 対応データ形式に準拠した構造化テキストファイル。
- JSON: `.json`、`.ceds`、および JSON 構造を使用する `.txt` ファイルなど。

したがって、**Card Database** はファイル形式や拡張子ではなく、互換性のあるカードデータを提供できるかどうかによって定義されます。

<a id="card-list"></a>
## カードリスト

**Card List** は、カード情報を含むリスト形式のデータ構造を指す、CardEditorX 内の一般用語です。

**Card List** は特定のデータ型や単一のデータ構造を指すものではありません。各モジュールの処理要件に応じて対応するクラスで実装された、さまざまなカードデータリストを包括する概念です。

**Card Database** と異なり、**Card List** はソースデータファイルではありません。**Card Database** の読み込みが成功し、アプリケーション内の形式に変換された後に生成されるデータ構造を指します。

CardEditorX の各モジュールでは、次の **Card List** データ型を使用します。

| Module             | 	Data Type                 |
|--------------------|----------------------------|
| DataEditor         | `List<Card>`               |
| Omega DataEditor   | `List<CardOmega>`          |
| BanListEditor      | `List<CardBanList>`        |
| Rarity Manager     | `List<RarityCard>`         |
| Genesys Manager    | `List<GenesysCarrd>`       |

これらのリストは異なるクラスとデータ構造を使用しますが、CardEditorX のドキュメントとアーキテクチャでは総称して **Card List** と呼びます。

ソースデータが **SQLite**、**Excel**、**Text**、**JSON** のいずれの形式で保存されていても、CardEditorX は処理を行う前に、現在のモジュールが必要とする **Card List** 構造へ変換します。

<a id="conversion"></a>
## データ型間の変換

一部の **Card List** データ型は共通または互換性のあるプロパティを持つため、プロパティのマッピングと対応するオブジェクト型間の変換によって相互に変換できます。

ただし、データ型間で変換できるからといって、それぞれの構造や情報が完全に同等であるとは限りません。

各データ型には、対応するモジュールの処理要件を満たす固有のプロパティが含まれる場合があります。そのため、変換時には次の点に注意してください。

- 意味が同じで型に互換性があるプロパティは、変換先のデータ型にマッピングできます。
- 変換先のデータ型に存在しないプロパティは保持されない場合があります。
- あるデータ型に固有のデータは、別の型への変換時に失われる場合があります。
- すべてのデータ型を相互に直接変換できるわけではありません。

<a id="relationship"></a>
## 関係

**Card Database** と **Card List** は、データの読み込みと処理の流れを通じて関連しています。

**Card Database** は入力データソースとして機能します。読み込みと解析の後、必要とするモジュールや機能に応じた適切な Card List データ型へマッピングされます。

一般的な処理の流れは次のとおりです。

- **Card Database**: CardEditorX が対応するファイル形式で保存されたカード情報のソース。
- Loading: CardEditorX が **Card Database** のデータを読み込んで解析します。
- Mapping and Conversion: データを対応するデータ型へマッピング・変換します。
- **Card List**: 対応モジュールが使用するカードデータリストを生成します。
- Data Processing: モジュールがデータの処理、編集、管理を行います。

この関係は次のように表せます。

```text
  Card Database
        |
      Loading              +----- List<Card> ---------- DataEditor
        |                  |
  Data Parsing             +----- List<CardOmega> ----- Omega DataEditor
        |                  |
Mapping & Conversion ----- +----- List<CardBanList> --- BanListEditor
                           |
                           +----- List<RarityCard> ---- Rarity Manager
                           |
                           +----- List<GenesysCarrd> -- Genesys Manager
```

**Card Database** を対応する **Card List** データ型へ変換するだけでなく、必要に応じて一部の **Card List** データ型同士を変換することもできます。
この処理はデータ構造の互換性に依存し、情報の一部が失われる場合があります。

まとめ:

- **Card Database** は、CardEditorX が対応する任意のファイル形式で保存されたカードデータのソースです。
- **Card List** は、Card Database の読み込みと変換が成功した後に生成される、アプリケーション内のデータ構造です。

この2つの概念を区別することで、ソースデータの保存形式と、アプリケーション内で使用するデータ構造を明確にできます。

---

Back to:

[← Configuration](../../UserGuide/Japanese/Settings/Configuration.md)

[← Data Editor](../../UserGuide/Japanese/Windows/DataEditor.md)

[← Omega Data Editor](../../UserGuide/Japanese/Windows/OmegaDataEditor.md)

[← Item Editor](../../UserGuide/Japanese/Data/ItemEditor/ItemEditor.md)

[← Filter Cards](../../UserGuide/Japanese/Card/FilterCard/FilterCard.md)

[← Create Images](../../UserGuide/Japanese/Card/CreateImage/CreateImage.md)

[← Rarity Manager](../../UserGuide/Japanese/Manager/RarityManager.md)

[← Genesys Manager](../../UserGuide/Japanese/Manager/GenesysManager.md)

[← Card Database Structure](../../Structure/Japanese/CardDatabaseStructure.md)

[← Rarity Card Structure](../../Structure/Japanese/RarityCardStructure.md)

[← Genesys Card Structure](../../Structure/Japanese/GenesysCardStructure.md)
