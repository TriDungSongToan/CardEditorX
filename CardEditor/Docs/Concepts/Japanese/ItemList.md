# Item List

## Overview

CardEditorX はデータ管理操作を行う際、**Primary List** と **Supplementary List** の2種類の Item List を使用します。

これらの用語により、現在の **Editor** が管理している既存データと、処理のために外部から読み込まれたデータを一貫して区別できます。

## Primary List

**Primary List** は、現在の **Editor** が管理している項目のコレクションです。

対応する各 Item Tab は、それぞれ固有の **Primary List** を保持します。

| Tab Item        | Item Type     |
|-----------------|---------------|
| DataEditor      | `Card`        |
| OmegaDataEditor | `CardOmega`   |
| BanListEditor   | `CardBanList` |

**Primary List** には、現在の **Editor** が管理しているメインのデータセットが含まれます。

既存項目を変更する操作や新しい項目を追加する操作は、通常このリストに対して適用されます。

## Supplementary List

**Supplementary List** は、データ管理操作のために外部データソースから読み込まれた項目の別コレクションです。

このリストは、次のような機能で使用されます。

- **Import data**
- **Replace Field**
- **Filter Card**

**Supplementary List** はインポート元データとして機能します。通常、項目の ID を基準に **Primary List** と比較し、既存項目を更新するか、新しい項目を追加するか判断します。

**Supplementary List** は **Primary List** から完全に独立しており、現在の **Editor** が管理するメインデータセットを表すものではありません。

## Usage of the Lists

次の表は、それぞれのリストの用途をまとめたものです。

| List                  | Purpose           |
|-----------------------|-------------------|
| **Primary List**      | 現在の **Editor** が管理する項目を保持します。 |
| **Supplementary List**| データ管理操作のために外部データソースから読み込まれた項目を保持します。 |

ドキュメントでは、これら2つのデータセットを区別するために **Primary List** と **Supplementary List** という用語を一貫して使用します。

---

Back to:

[← Data Editor](../../UserGuide/Japanese/Windows/DataEditor.md)

[← Omega Data Editor](../../UserGuide/Japanese/Windows/OmegaDataEditor.md)

[← BanList Editor](../../UserGuide/Japanese/Windows/BanListEditor.md)

[← Filter Cards](../../UserGuide/Japanese/Card/FilterCard/FilterCard.md)

[← Create Images](../../UserGuide/Japanese/Card/CreateImage/CreateImage.md)

[← Item Editor](../../UserGuide/Japanese/Data/ItemEditor/ItemEditor.md)
