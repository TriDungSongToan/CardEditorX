# Card Database Structure

このドキュメントでは、CardEditorX が対応するカードデータ構造と、カードデータの保存・交換に使用できるファイル形式を定義します。

**DataEditor**、**Omega DataEditor** などは CardEditorX 内のデータ管理モジュールです。
これらは、さまざまな対応 [Card Database](../../Concepts/Japanese/CardData.md#card-database) 形式を使用してカードデータを読み込み、処理、交換できるよう設計されています。

Yu-Gi-Oh! Card Game Engine では一般的に `.cdb` 拡張子の SQLite データベースを使用しますが、CardEditorX はこの形式だけに限定されません。
複数のファイル形式に対応しており、それらはいずれも [Card Database](../../Concepts/Japanese/CardData.md#card-database) と呼べます。

したがって、[Card Database](../../Concepts/Japanese/CardData.md#card-database) ファイルに特定の拡張子は必要ありません。入力ファイルは、必要なカードデータフィールドをすべて提供し、それぞれの形式で定義された構造に準拠していれば使用できます。

CardEditorX は、カードデータの内部表現として統一された [Card List](../../Concepts/Japanese/CardData.md#card-list) 構造を使用します。
元のファイル形式にかかわらず、アプリケーションで処理する前に、カードデータを互換性のある **Card List** 構造へ変換する必要があります。

## Supported Formats

現在、CardEditorX は次の [Card Database](../../Concepts/Japanese/CardData.md#card-database) 形式に対応しています。

| Format       | Supported File Extensions            |
|--------------|--------------------------------------|
| SQLite       |`*.cdb`, `*.db`, `*.bytes`, `*.sqlite`|
| Excel        |`*.xlsx`, `*.xlsm`, `*.xltx`, `*.xltm`|
| JSON         |`*.ceds`, `*.json`, `*.txt`           |

主要な要件はファイル形式そのものではありません。互換性のあるデータ構造を提供できれば、CardEditorX はカードデータソースとして使用できます。

各形式にはそれぞれ独自の構造と要件があります。詳細は以下のセクションで説明します。

## Required Card Database Structure

## I. SQLite Card Database

File Extensions: `*.db`, `*.cdb`, `*.sqlite`

現在、**Editor** は次の3種類の **SQLite Card Database** 形式に対応しています。

- YGO without Flag
- YGO with Flag
- OMEGA

3形式はいずれも **SQLite Card Database** ですが、**table** 構造は完全には同一ではありません。
具体的には、`texts` テーブルは3形式で共通ですが、`datas` テーブルの構造は形式によって異なります。

### The `texts` table

対応する3つの SQLite 形式 — `YGO Without Flag`、`YGO With Flag`、`OMEGA` — は、いずれも同一構造の texts テーブルを使用します。

![SQLite Text Structure](../../Images/Structure/SQLiteTextsStructure.png)

texts テーブルには、少なくとも次の列が必要です。

| Column Name   | 	Data Type   | Description               |
|---------------|---------------|---------------------------|
| id            | INTEGER       | カードの一意な識別子。 |
| name          | TEXT          | カード名。 |
| desc          | TEXT          | カード効果の説明。 |
| str1 ~ str16  | TEXT          | カード文字列。 |

### The `datas` table

対応する SQLite 形式ごとに、`datas` テーブルの構造が異なります。

### 1. YGO Without Flag

![SQLite YGO No Flag Structure](../../Images/Structure/SQLiteDatasNoFlagStructure.png)

**YGO Without Flag** 形式では、元の YGO `datas` テーブル構造を使用します。

テーブルには次の列が必要です。

| Column Name   | Data Type     | Description             |
|---------------|---------------|-------------------------|
| id            | INTEGER       | 識別子。 |
| ot            | INTEGER       | 範囲。 |
| alias         | INTEGER       | エイリアス。 |
| setcode       | INTEGER       | Archetype。 |
| type          | INTEGER       | 種類。 |
| atk           | INTEGER       | 攻撃力。 |
| def           | INTEGER       | 守備力。 |
| level         | INTEGER       | レベル。 |
| race          | INTEGER       | 種族。 |
| attribute     | INTEGER       | 属性。 |
| category      | INTEGER       | カテゴリ。 |

### 2. YGO With Flag

![SQLite YGO Has Flag Structure](../../Images/Structure/SQLiteDatasHasFlagStructure.png)

YGO With Flag 形式は、元の YGO `datas` テーブル構造に `flag` 列を追加したものです。この列は `category` 列の直後に配置します。

テーブルには次の列が必要です。

| Column Name   | Data Type     | Description             |
|---------------|---------------|-------------------------|
| id            | INTEGER       | 識別子。 |
| ot            | INTEGER       | 範囲。 |
| alias         | INTEGER       | エイリアス。 |
| setcode       | INTEGER       | Archetype。 |
| type          | INTEGER       | 種類。 |
| atk           | INTEGER       | 攻撃力。 |
| def           | INTEGER       | 守備力。 |
| level         | INTEGER       | レベル。 |
| race          | INTEGER       | 種族。 |
| attribute     | INTEGER       | 属性。 |
| category      | INTEGER       | カテゴリ。 |
| flag          | INTEGER       | フラグ。 |

### 3. OMEGA

![SQLite OMEGA Structure](../../Images/Structure/SQLiteDatasOMEGAStructure.png)

この形式は YGO OMEGA 専用です。

テーブルには次の列が必要です。

| Column Name   | Data Type     | Description             |
|---------------|---------------|-------------------------|
| id            | INTEGER       | 識別子。 |
| ot            | INTEGER       | 範囲。 |
| alias         | INTEGER       | エイリアス。 |
| setcode       | BLOB          | Archetype。 |
| type          | INTEGER       | 種類。 |
| atk           | INTEGER       | 攻撃力。 |
| def           | INTEGER       | 守備力。 |
| level         | INTEGER       | レベル。 |
| race          | INTEGER       | 種族。 |
| attribute     | INTEGER       | 属性。 |
| category      | INTEGER       | フラグ。 |
| genre         | INTEGER       | OMEGA カテゴリ。 |
| script        | BLOB          | カードスクリプト (Text)。 |
| support       | BLOB          | サポートコード (Integer)。 |

`datas` テーブルには、次の追加列が含まれます。

- `genre`: YGO OMEGA のカテゴリを保存します。
- `script`: YGO OMEGA は `c<id>.lua` ファイルを外部に分けず、カードスクリプトをデータベース内に直接保存します。
- `support`: カードに関連付けられた追加のサポートコードを保存します。
- また、この形式では `category` 列は YGO With Flag 形式の `flag` 列と同じ用途です。

### Linking Card Records

対応するすべての SQLite 形式では、`id` フィールドを使って `texts` と `datas` の各レコードを関連付けます。

例:

```text
texts.id = 611000000
datas.id = 611000000

両方のレコードが同じカードを表します。
```

SQLite データベースが **Editor** と互換性を持つには、対応するいずれかの SQLite 形式に準拠した構造の `texts` と `datas` テーブルを両方含む必要があります。

必要なテーブルや列と競合しない限り、追加のテーブルや列を含めることができます。

これらの追加要素は **Editor** との互換性に影響しません。

## II. Excel Card Database

File Extensions: `.xlsx`, `.xlsm`, `.xltx`, `.xltm`

Excel ベースの Card Database では、カードデータを最初のワークシートに保存し、事前定義された列構造に従う必要があります。

ワークシートの1行目は **Header Row** として扱われます。Editor はこの行を使って、ワークシートが必要な構造に準拠しているか判定します。

カードレコードは2行目から始まります。

現在、Editor は次の3種類の **Excel Card Database** 形式に対応しています。

- YGO without Flag
- YGO with Flag
- OMEGA

### **1. YGO Without Flag**

![SQLite OMEGA Structure](../../Images/Structure/ExcelNoFlagStructure.png)

> **Column Mapping**

Excel の各列は **SQLite Card Database** のデータフィールドに対応します。

| Excel Column | Card Database Field |
|--------------|---------------------|
| A            | `id`                |
| B            | `name`              |
| C            | `desc`              |
| D            | `ot`                |
| E            | `alias`             |
| F            | `setcode`           |
| G            | `type`              |
| H            | `atk`               |
| I            | `def`               |
| J            | `level`             |
| K            | `race`              |
| L            | `attribute`         |
| M            | `category`          |
| N            | `str1`              |
| O            | `str2`              |
| P            | `str3`              |
| Q            | `str4`              |
| R            | `str5`              |
| S            | `str6`              |
| T            | `str7`              |
| U            | `str8`              |
| V            | `str9`              |
| W            | `str10`             |
| X            | `str11`             |
| Y            | `str12`             |
| Z            | `str13`             |
| AA           | `str14`             |
| AB           | `str15`             |
| AC           | `str16`             |

> **Header Row Structure**

Excel ファイルの1行目には、次の列ヘッダーを正確に含める必要があります。

| Cell | Header       |
|------|--------------|
|  A1  | `CardEditorX`|
|  B1  | `name`       |
|  C1  | `desc`       |
|  D1  | `ot`         |
|  E1  | `alias`      |
|  F1  | `setcode`    |
|  G1  | `type`       |
|  H1  | `atk`        |
|  I1  | `def`        |
|  J1  | `level`      |
|  K1  | `race`       |
|  L1  | `attribute`  |
|  M1  | `category`   |
|  N1  | `str1`       |
|  O1  | `str2`       |
|  P1  | `str3`       |
|  Q1  | `str4`       |
|  R1  | `str5`       |
|  S1  | `str6`       |
|  T1  | `str7`       |
|  U1  | `str8`       |
|  V1  | `str9`       |
|  W1  | `str10`      |
|  X1  | `str11`      |
|  Y1  | `str12`      |
|  Z1  | `str13`      |
|  AA1 | `str14`      |
|  AB1 | `str15`      |
|  AC1 | `str16`      |

### **2. YGO With Flag**

![SQLite OMEGA Structure](../../Images/Structure/ExcelHasFlagStructure.png)

> **Column Mapping**

Excel の各列は **SQLite Card Database** のデータフィールドに対応します。

| Excel Column | Card Database Field |
|--------------|---------------------|
| A            | `id`                |
| B            | `name`              |
| C            | `desc`              |
| D            | `ot`                |
| E            | `alias`             |
| F            | `setcode`           |
| G            | `type`              |
| H            | `atk`               |
| I            | `def`               |
| J            | `level`             |
| K            | `race`              |
| L            | `attribute`         |
| M            | `category`          |
| N            | `flag`              |
| O            | `str1`              |
| P            | `str2`              |
| Q            | `str3`              |
| R            | `str4`              |
| S            | `str5`              |
| T            | `str6`              |
| U            | `str7`              |
| V            | `str8`              |
| W            | `str9`              |
| X            | `str10`             |
| Y            | `str11`             |
| Z            | `str12`             |
| AA           | `str13`             |
| AB           | `str14`             |
| AC           | `str15`             |
| AD           | `str16`             |

> **Header Row Structure**

Excel ファイルの1行目には、次の列ヘッダーを正確に含める必要があります。

| Cell | Header       |
|------|--------------|
|  A1  | `CardEditorX`|
|  B1  | `name`       |
|  C1  | `desc`       |
|  D1  | `ot`         |
|  E1  | `alias`      |
|  F1  | `setcode`    |
|  G1  | `type`       |
|  H1  | `atk`        |
|  I1  | `def`        |
|  J1  | `level`      |
|  K1  | `race`       |
|  L1  | `attribute`  |
|  M1  | `category`   |
|  N1  | `flag`       |
|  O1  | `str1`       |
|  P1  | `str2`       |
|  Q1  | `str3`       |
|  R1  | `str4`       |
|  S1  | `str5`       |
|  T1  | `str6`       |
|  U1  | `str7`       |
|  V1  | `str8`       |
|  W1  | `str9`       |
|  X1  | `str10`      |
|  Y1  | `str11`      |
|  Z1  | `str12`      |
|  AA1 | `str13`      |
|  AB1 | `str14`      |
|  AC1 | `str15`      |
|  AD1 | `str16`      |

### **3. OMEGA**

![SQLite OMEGA Structure](../../Images/Structure/ExcelOMEGAStructure.png)

> **Column Mapping**

Excel の各列は **SQLite Card Database** のデータフィールドに対応します。

| Excel Column | Card Database Field |
|--------------|---------------------|
| A            | `id`                |
| B            | `name`              |
| C            | `desc`              |
| D            | `ot`                |
| E            | `alias`             |
| F            | `setcode`           |
| G            | `type`              |
| H            | `atk`               |
| I            | `def`               |
| J            | `level`             |
| K            | `race`              |
| L            | `attribute`         |
| M            | `category`          |
| N            | `genre`             |
| O            | `script`            |
| P            | `support`           |
| Q            | `str1`              |
| R            | `str2`              |
| S            | `str3`              |
| T            | `str4`              |
| U            | `str5`              |
| V            | `str6`              |
| W            | `str7`              |
| X            | `str8`              |
| Y            | `str9`              |
| Z            | `str10`             |
| AA           | `str11`             |
| AB           | `str12`             |
| AC           | `str13`             |
| AD           | `str14`             |
| AE           | `str15`             |
| AF           | `str16`             |

> **Header Row Structure**

Excel ファイルの1行目には、次の列ヘッダーを正確に含める必要があります。

| Cell | Header       |
|------|--------------|
|  A1  | `CardEditorX`|
|  B1  | `name`       |
|  C1  | `desc`       |
|  D1  | `ot`         |
|  E1  | `alias`      |
|  F1  | `setcode`    |
|  G1  | `type`       |
|  H1  | `atk`        |
|  I1  | `def`        |
|  J1  | `level`      |
|  K1  | `race`       |
|  L1  | `attribute`  |
|  M1  | `category`   |
|  N1  | `genre`      |
|  O1  | `script`     |
|  P1  | `support`    |
|  Q1  | `str1`       |
|  R1  | `str2`       |
|  S1  | `str3`       |
|  T1  | `str4`       |
|  U1  | `str5`       |
|  V1  | `str6`       |
|  W1  | `str7`       |
|  X1  | `str8`       |
|  Y1  | `str9`       |
|  Z1  | `str10`      |
|  AA1 | `str11`      |
|  AB1 | `str12`      |
|  AC1 | `str13`      |
|  AD1 | `str14`      |
|  AE1 | `str15`      |
|  AF1 | `str16`      |

---

> **Note:** Header Row は上記の構造と完全に一致する必要があります。セル `A1` には `CardEditorX` を指定してください。

この値を使って、CardEditorX はワークシートが互換性のある Card Database かどうかを識別します。

---

## III. Text Card Database

PFile Extensions: `*.txt`, `*.ceds`

CardEditorX は `*.txt` と `*.ceds` 形式のテキストベースの Card Database に対応しています。

ファイルには Card オブジェクトの配列を含む JSON オブジェクトを記述します。各オブジェクトは1件の Card レコードを表します。

`.txt` と `.ceds` は同じ JSON ベースの構造を使用します。

基本例:

```json
{
  "Format": "YGONoFlag",
  "CardList": [
    {
      "id": 611000000,
      "name": "Card Name",
      "desc": "Card Desc",
      "str1": "",
      "str2": "",
      "str3": "",
      "str4": "",
      "str5": "",
      "str6": "",
      "str7": "",
      "str8": "",
      "str9": "",
      "str10": "",
      "str11": "",
      "str12": "",
      "str13": "",
      "str14": "",
      "str15": "",
      "str16": "",
      "ot": 1,
      "alias": 1000000,
      "setcode": 0,
      "type": 33,
      "atk": 0,
      "def": 0,
      "level": 1,
      "race": 1,
      "attribute": 1,
      "category": 0,
      "flag": 0
    }
  ],
  "CardOmegaList": [],
  "CardBanlistList": []
}
```

- Note: `flag` フィールドは任意であり、互換性のために必須ではありません。

Editor が読み込むと、各 JSON オブジェクトは Card データオブジェクトに変換されます。データベースを保存すると、データは JSON 形式に戻して変換されます。

この形式には、最小限の **Card Database** 構造に含まれない追加のデータフィールドを含めることもできます。

### Compatibility

入力データが互換性のある Card List 構造を提供する限り、Editor は特定のファイル形式を要求しません。

各形式で必要な構造がすべて存在すれば、カスタムデータベースや追加のデータフィールドも使用できます。

これにより、カードデータを単一の固定形式に限定せず、CardEditorX と外部ツールの間で交換できます。

---

Rarity Card Database 構造の詳細は [Rarity Card Structure](RarityCardStructure.md) を参照してください。

Genesys Card Database 構造の詳細は [Genesys Card Structure](GenesysCardStructure.md) を参照してください。

---

Back to:

[←Data Editor](../../UserGuide/Japanese/Windows/DataEditor.md)

[← Omega Data Editor](../../UserGuide/Japanese/Windows/OmegaDataEditor.md)

[← Rarity Manager](../../UserGuide/Japanese/Manager/RarityManager.md)

[← Genesys Manager](../../UserGuide/Japanese/Manager/GenesysManager.md)
