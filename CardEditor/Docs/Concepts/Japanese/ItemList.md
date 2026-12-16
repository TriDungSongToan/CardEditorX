# Item List

## 概要

CardEditorX はデータ管理操作を行う際、**主要リスト** と *補足リスト** の2種類の Item List を使用します。

これらの用語により、現在の **Editor** が管理している既存データと、処理のために外部から読み込まれたデータを一貫して区別できます。

<a id="primary-list"></a>
## 主要リスト

**主要リスト** は、現在の **Editor** が管理している項目のコレクションです。

対応する各 Item Tab は、それぞれ固有の **主要リスト** を保持します。

| Tab Item        | Item Type     |
|-----------------|---------------|
| DataEditor      | `Card`        |
| OmegaDataEditor | `CardOmega`   |
| BanListEditor   | `CardBanList` |

**主要リスト** には、現在の **Editor** が管理しているメインのデータセットが含まれます。

既存項目を変更する操作や新しい項目を追加する操作は、通常このリストに対して適用されます。

<a id="supplementary-list"></a>
## 補足リスト

*補足リスト** は、データ管理操作のために外部データソースから読み込まれた項目の別コレクションです。

このリストは、次のような機能で使用されます。

- **Import data**
- **Replace Field**
- **Filter Card**

*補足リスト** はインポート元データとして機能します。通常、項目の ID を基準に **主要リスト** と比較し、既存項目を更新するか、新しい項目を追加するか判断します。

*補足リスト** は **主要リスト** から完全に独立しており、現在の **Editor** が管理するメインデータセットを表すものではありません。

<a id="usage-of-lists"></a>
## リストの利用

次の表は、それぞれのリストの用途をまとめたものです。

| List                  | Purpose           |
|-----------------------|-------------------|
| **主要リスト**      | 現在の **Editor** が管理する項目を保持します。 |
| *補足リスト**| データ管理操作のために外部データソースから読み込まれた項目を保持します。 |

ドキュメントでは、これら2つのデータセットを区別するために **主要リスト** と *補足リスト** という用語を一貫して使用します。

---

Back to:

[← Data Editor](../../UserGuide/Japanese/Windows/DataEditor.md)

[← Omega Data Editor](../../UserGuide/Japanese/Windows/OmegaDataEditor.md)

[← BanList Editor](../../UserGuide/Japanese/Windows/BanListEditor.md)

[← Filter Cards](../../UserGuide/Japanese/Card/FilterCard/FilterCard.md)

[← Create Images](../../UserGuide/Japanese/Card/CreateImage/CreateImage.md)

[← Item Editor](../../UserGuide/Japanese/Data/ItemEditor/ItemEditor.md)
