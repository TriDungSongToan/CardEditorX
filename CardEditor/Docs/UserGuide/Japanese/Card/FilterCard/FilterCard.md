# Filter Cards

## Overview

Filter Card は、別のファイル、またはカード自身の `Desc` の内容に使用されている言語に基づいて、現在のタブの [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) 内のカードを絞り込む機能です。

この機能は **DataEditor** と **OmegaDataEditor** でのみ使用できます。

Filter Card は、次の3つの絞り込み方法に対応しています。

- **Filter by Database File**: 別の [Card Database](../../../../Concepts/Japanese/CardData.md#card-database) ファイルのデータを参照元として使用し、[Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) 内のカードを絞り込みます。

- **Filter by Deck File**: [Deck]() のデータを参照元として使用し、[Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) 内のカードを絞り込みます。

- **Filter by Language**: [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) 内のカードの `Desc` の内容から言語を判定し、それに基づいて絞り込みます。

<a id="filter-by-database"></a>
## I. Filter by Database File

![FilterByCDB](../../../../Images/Japanese/Card/FilterCard/FilterByCDB.png)

1. **Filter File Path** テキストボックスに、[Card Database](../../../../Concepts/Japanese/CardData.md#card-database) ファイルのパスを入力します。

- ファイルまたはフォルダーのパスの入力方法については、[Entering Paths](../../../../Concepts/Japanese/PathInput.md) を参照してください。

2. 次の2つの絞り込みモードから1つを選択します。

- **Different Cards**: 手順1で指定した [Card Database](../../../../Concepts/Japanese/CardData.md#card-database) ファイルにカードIDが存在しないカードのみを、[Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) に残します。

- **Duplicate Cards**: 手順1で指定した [Card Database](../../../../Concepts/Japanese/CardData.md#card-database) ファイルにもカードIDが存在するカードのみを、[Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) に残します。

3. **Filter** ボタンをクリックします。

**Filter** をクリックすると、アプリケーションは手順1で選択した [Card Database](../../../../Concepts/Japanese/CardData.md#card-database) ファイルを読み込み、[Supplementary List](../../../../Concepts/Japanese/ItemList.md#supplementary-list) を生成します。その後、生成された [Supplementary List](../../../../Concepts/Japanese/ItemList.md#supplementary-list) を使用して、選択した絞り込みモードに従い、現在のタブの [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) 内のカードを絞り込みます。

<a id="filter-by-deck"></a>
## II. Filter by Deck File

![FilterByCDB](../../../../Images/Japanese/Card/FilterCard/FilterByYDK.png)

1. **Filter File Path** テキストボックスに、**Deck** ファイルのパスを入力します。

- ファイルまたはフォルダーのパスの入力方法については、[Entering Paths](../../../../Concepts/Japanese/PathInput.md) を参照してください。

2. 次の2つの絞り込みモードから1つを選択します。

- **Different Cards**: 手順1で指定した [Deck]() ファイルにカードIDが存在しないカードのみを、[Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) に残します。

- **Duplicate Cards**: 手順1で指定した [Deck]() ファイルにもカードIDが存在するカードのみを、[Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) に残します。

3. **Filter** ボタンをクリックします。

**Filter** をクリックすると、アプリケーションは手順1で選択した [Deck]() ファイルを読み込み、[Supplementary List](../../../../Concepts/Japanese/ItemList.md#supplementary-list) を生成します。その後、生成された [Supplementary List](../../../../Concepts/Japanese/ItemList.md#supplementary-list) を使用して、選択した絞り込みモードに従い、現在のタブの [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) 内のカードを絞り込みます。

<a id="filter-by-language"></a>
## III. Filter by Language

![FilterByCDB](../../../../Images/Japanese/Card/FilterCard/FilterByLang.png)

### 1. Filter by Language

**Filter by Language** は、カードの `Desc` の内容に使用されている言語に基づいて、[Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) 内のカードを絞り込む機能です。

現在、この機能が対応している言語は以下のとおりです。

- English (EN-US)
- Vietnamese (VI-VN)
- Chinese (ZH-CN)
- Japanese (JA-JP)
- Korean (KO-KR)

**Filtering Modes**: 絞り込みモードは次の2種類です。

- **Include Language:** 選択した言語が `Desc` の内容に含まれているカードを残します。
- **Exclude Language:** 選択した言語が `Desc` の内容に含まれていないカードを残します。

**How to Use:**

1. ドロップダウンリストから、絞り込みに使用する言語を選択します。

2. 絞り込みモードを選択します。

- **Include Language:** 選択した言語が `Desc` の内容に含まれているカードを残します。
- **Exclude Language:** 選択した言語が `Desc` の内容に含まれていないカードを残します。

3. **Filter** ボタンをクリックします。

### 2. Filter by Pendulum Language

**Filter by Pendulum Language** は、[Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) 内の **Pendulum Cards** を、`Desc` の内容のフォーマットに基づいて絞り込む機能です。

**Pendulum Cards** の `Desc` のフォーマットは、使用するゲームエンジンと言語によって異なります。この機能を使用すると、それぞれのフォーマットに基づいてカードを識別し、絞り込むことができます。

対応する言語フォーマットは、あらかじめ定義されたセットに限定されません。必要に応じて新しいフォーマットを追加できます。

**Note:** この機能を使用すると、Pendulum ではないカードは絞り込み結果から自動的に非表示になります。

**Filtering Modes:** 絞り込みモードは次の2種類です。

- **Include Language:** 選択した言語が `Desc` の内容に含まれているカードを残します。
- **Exclude Language:** 選択した言語が `Desc` の内容に含まれていないカードを残します。

**How to Use:**

1. ドロップダウンリストから、絞り込みに使用する言語を選択します。

2. 絞り込みモードを選択します。

- **Include Language:** 選択した言語が `Desc` の内容に含まれているカードを残します。
- **Exclude Language:** 選択した言語が `Desc` の内容に含まれていないカードを残します。

3. **Filter** ボタンをクリックします。

## IV. Clear Filters

フィルターを適用した後、すべての絞り込み条件を解除して [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) を初期状態に戻したい場合は、次の手順を実行してください。

- 現在の Item Tab で、**Filter Cards** ボタンを右クリックします。

- コンテキストメニューから **Clear Filters** を選択します。

これらの手順を実行すると、適用されていた絞り込み条件がすべて解除され、[Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) が初期状態に戻ります。

---

Previous:

[← Data Editor](../../Windows/DataEditor.md)

[← Omega Data Editor](../../Windows/OmegaDataEditor.md)
