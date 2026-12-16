# Scope

## Overview

**Scope** は、操作を実行したときに影響を受ける項目の範囲を決定します。

CardEditorX には複数の Scope オプションがあり、事前に項目を手動で選択したり絞り込んだりせずに、処理対象の範囲を指定できます。

Scope は、現在アクティブな **Editor** が管理する Item コレクションに基づいて決まります。

## Available Scopes

CardEditorX には次の3つの **Scope** オプションがあります。

| Scope                | Description    |
|----------------------|----------------|
| **Selected Cards**   | Data Grid で現在選択されているすべての項目を処理します。 |
| **Found Cards**      | Data Grid に現在表示されているすべての項目を処理します。 |
| **All Cards**        | 現在アクティブな Editor の Item List に保存されているすべての項目を処理します。 |

各 **Editor** は独自の Item List を管理します。Item List に対して動作する操作は、現在アクティブな **Editor** に属するデータコレクションを使用します。

<a id="selected-cards"></a>
### Selected Cards

**Selected Cards** は、Data Grid で現在選択されているすべての項目を指します。

このコレクションには、画面にほかの項目が何件表示されているかに関係なく、選択中の項目だけが含まれます。

<a id="found-cards"></a>
### Found Cards

**Visible Cards** は、Data Grid に現在表示されているすべての項目を指します。

このコレクションの内容は、現在適用されているフィルターによって変わります。

- フィルターが適用されていない場合、**Found Cards** には Item List の全項目が含まれます。
- フィルターが適用されている場合、**Found Cards** には条件に一致する項目のみが含まれます。

<a id="all-cards"></a>
### All Cards

**All Cards** は、アクティブな **Editor** の Item List に現在保存されているすべての項目を指します。

このコレクションは、現在のフィルターや選択状態の影響を受けません。Data Grid に表示されていない項目も含まれます。

---

Back to:

[← Create Image](../../UserGuide/Japanese/Card/CreateImage/CreateImage.md)

[← Item Editor](../../UserGuide/Japanese/Data/ItemEditor/ItemEditor.md)

[← Rarity Manager](../../UserGuide/Japanese/Manager/RarityManager.md)

[← Genesys Manager](../../UserGuide/Japanese/Manager/GenesysManager.md)
