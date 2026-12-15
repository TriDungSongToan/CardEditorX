# Rarity List Structure

このドキュメントでは、CardEditorX が対応する Rarity List のデータ構造について説明します。

## Rarity List Database

Rarity List Database は、`RareList` という単一テーブルで構成される SQLite データベースです。

### Table: `RareList`

| Column      | Data Type    | Constraint    | Description                 |
|-------------|--------------|---------------|-----------------------------|
| `IdRare`    | `INTEGER`    | `PRIMARY KEY` | rarity 項目の一意な識別子。 |
| `Name`      | `TEXT`       | None          | rarity 名。 |
| `Code`      | `INTEGER`    | None          | rarity に割り当てるビット位置。対応するビットフラグ値は 2<sup>Code</sup> で計算します。 |
| `ImagePath` | `TEXT`       | None          | この rarity のラベル画像として使用する画像へのパス。 |

## Code Values and Bit Flags

Rarity List Database の `Code` 列には、各 rarity レベルの10進数ビットフラグ値が保存されます。

一方、Rarity Management のユーザーインターフェースに表示される `Code` 値は、0から始まるビット位置を表します。

データベースからデータを読み込む際、CardEditorX は保存されている10進数値を対応するビット位置に変換します。

rarity レベルを追加または編集する際、ユーザーインターフェースに表示されたビット位置は、データベースへ保存する前に10進数のビットフラグ値へ変換されます。

これらの値の関係を次に示します。

| Rarity Name | Code (Database) | Code (UI) | Bit Flag Value (Decimal)   |
|-------------|----------------:|----------:|---------------------------:|
| Normal      | 1               | 0         | 1 (2<sup>0</sup>)          |
| Rare        | 2               | 1         | 2 (2<sup>1</sup>)          |
| Super Rare  | 4               | 2         | 4 (2<sup>2</sup>)          |
| Ultra Rare  | 8               | 3         | 8 (2<sup>3</sup>)          |
| Secret Rare | 16              | 4         | 16 (2<sup>4</sup>)         |

ビットフラグ値は次の式で計算します。

`Bit Flag Value` = 2<sup>`Code (UI)`</sup>

### Combining Multiple Rarity Levels

1枚のカードに複数の rarity レベルを同時に設定できます。**Rarity Card Database** の `rare` 値は、各 rarity レベルに対応するビットフラグ値の合計です。

たとえば、カードが **Normal** と **Super Rare** の両方を持つ場合:

rare = 1 (Normal) + 4 (Super Rare) = 5

10進数の `5` は2進数で `101` です。この値ではビット位置 `0` と `2` がセットされており、それぞれ **Normal** と **Super Rare** に対応します。

この構造上、ユーザーインターフェースの `Code` 値は必ず0から始まり、整数の昇順で連続していなければなりません (0, 1, 2, 3, ...)。

各 Code 値は一意でなければならず、重複してはいけません。

---

Next:

[Genesys Card Structure →](./GenesysCardStructure.md)

[Rarity Card Structure →](./RarityCardStructure.md)

Back to:

[← Card Database Structure](CardDatabaseStructure.md)

[← Rarity Manager](../../UserGuide/Japanese/Manager/RarityManager.md)
