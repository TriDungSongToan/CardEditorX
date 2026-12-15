# Genesys Card Structure

このドキュメントでは、CardEditorX が対応する Genesys Card のデータ構造と、Genesys Point データの保存・交換に利用できるファイル形式について説明します。

**Genesys Manager** は、Card の Genesys Point データを管理するための CardEditorX モジュールです。各 Card に割り当てられた Genesys Point 値を管理できます。

## Genesys Card Database

Genesys Card Database は、`GenesysCard` という単一テーブルで構成される SQLite データベースです。

### Table: `GenesysCard`

| Column    | Data Type    | Constraint    | Description                    |
|-----------|--------------|---------------|--------------------------------|
| `id`      | `INTEGER`    | `PRIMARY KEY` | 一意の識別子。 |
| `name`    | `TEXT`       | Optional      | カード名。 |
| `point`   | `INTEGER`    | `NOT NULL`    | Card の Genesys Point 値。 |

### Notes

- 各レコードは Card と対応する Genesys Point 値を表します。
- `name` フィールドは任意で、空欄にできます。
- `point` フィールドは必須で、Card の Genesys Point 値を整数として保存します。

---

Next:

[Rarity Card Structure →](./RarityCardStructure.md)

Back to:

[← Genesys Manager](../../UserGuide/Japanese/Manager/GenesysManager.md)
