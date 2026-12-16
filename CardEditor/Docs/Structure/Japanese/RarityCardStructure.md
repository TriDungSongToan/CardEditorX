# Rarity Card Structure

このドキュメントでは、CardEditorX が対応する **Rarity Card** のデータ構造と、Rarity Card データの保存・交換に利用できるファイル形式について説明します。

**Rarity Manager** は Card の Rarity データを管理する CardEditorX モジュールです。対応する [Card Database](../../Concepts/Japanese/CardData.md#card-database) 形式を使用して、Card Rarity データの読み込み、処理、保存、交換を行います。

Rarity Manager は2種類のデータソースに対応します。

- [Card Rarity Database](#rarity-card-database): **Rarity Manager** 専用に設計されたデータ構造です。カード情報 (ID、Name) と対応する rarity データを含みます。

- [Card Database](../../Concepts/Japanese/CardData.md#card-database): CardEditorX と互換性のある Card Database 構造です。各 Card の ID と Name のみが必要です。詳細は [Card Database Structure](CardDatabaseStructure.md) を参照してください。

<a id="rarity-card-database"></a>
## Rarity Card Database

Rarity Card Database は、`RareCard` という単一テーブルを含む SQLite データベースです。

Table: `RareCard`

| Column Name | Data Type    | Constraint  | Description                 |
|-------------|--------------|-------------|-----------------------------|
| id          | INTEGER      | PRIMARY KEY | 一意の識別子。 |
| name        | TEXT         | Không có    | カード名。 |
| rare        | INTEGER      | NOT NULL    | Card の rarity 値。 |

### Rarity Bit Flags

`rare` 列は rarity データをビットフラグとして保存し、各ビットが1つの rarity レベルを表します。

対応するビットフラグ値を Bitwise OR 演算で組み合わせることで、1枚のカードに複数の rarity レベルを同時に設定できます。

各 rarity レベルには一意のビット位置が割り当てられ、ビットフラグ値は次の式で計算します: 2<sup>Code</sup>。

例:

| Rarity     | Bit Flag Value | Binary Representation |
|------------|---------------:|----------------------:|
| Normal     | 1              | 001                   |
| Rare       | 2              | 010                   |
| Super Rare | 4              | 100                   |

`rare = 5` の場合、2進数表記は `101` です。つまり、そのカードには `Super Rare` と `Normal` の2つの rarity レベルが同時に設定されています。

Rarity List の構造と各 rarity レベルに割り当てるコードの詳細は、[Rarity List Structure](RarityListStructure.md) を参照してください。

---

Next:

[Genesys Card Structure →](./GenesysCardStructure.md)

[Rarity List Structure →](./RarityListStructure.md)

Back to:

[← Card Database Structure](RarityListStructure.md)

[← Rarity Manager](../../UserGuide/Japanese/Manager/RarityManager.md)
