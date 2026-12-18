# Item Editor

## Overview

Item Editor は、CardEditorX で Card データを管理および編集するための各種ツールを提供します。

このツールを使用すると、テキストの置換、指定されたデータフィールドの更新、データのインポート、および Card の説明文に対する特殊な処理を実行できます。これらの操作は複数の Card に対して一括で適用できるため、各 Card を手動で編集する手間を軽減できます。

メニュー **Data** → **Item Editor** から **Item Editor** にアクセスできます。

この機能は、対応するデータ編集タブのいずれかがアクティブな場合にのみ使用できます。

<a id="supported-tabs"></a>
## Supported Tabs

Item Editor は、以下のタブでのみ使用できます。

- **[Data Editor](../../Windows/DataEditor.md)** – YGO Card データ (YGOPro, EDOPro, MDPro) を編集します。
- **[Omega Data Editor](../../Windows/OmegaDataEditor.md)** – Omega Card データ (YGO OMEGA) を編集します。
- **[BanList Editor](../../Windows/BanListEditor.md)** – BanList Card データを編集します。

[Pendulum Language](#pendulum-language) と [Credit Team](#credit-team) の2つの機能は、[Data Editor](../../Windows/DataEditor.md) および [Omega Data Editor](../../Windows/OmegaDataEditor.md) でのみ使用できます。

<a id="filter-settings"></a>
## Filter Settings

![FilterSettings](../../../../Images/Japanese/Data/ItemEditor/FilterSettings.png)

**Filter Settings** では、テキスト検索および照合操作に関する設定を行えます。

これらの設定は、**[Replace Text](#replace-text)** などの操作を実行する際に、テキストをどのように照合するかを決定します。

利用可能なオプションは以下のとおりです。

| Option                 | Description |
|------------------------|-------------|
| **Advanced Filter**    | 高度なフィルタリングルールを有効にします。 |
| **Match Case**         | 大文字と小文字を区別してテキストを照合します。 |
| **Match Prefix**       | 単語またはテキスト部分の先頭に一致するテキストを検索します。 |
| **Match Suffix**       | 単語またはテキスト部分の末尾に一致するテキストを検索します。 |
| **Whole Words**        | 単語の一部分ではなく、単語全体を照合します。 |
| **User Wildcards**     | 検索パターンでワイルドカード文字を使用できるようにします。 |
| **Ignore Punctuation** | テキストの照合時に句読点を無視します。 |
| **Ignore White-Space** | テキストの照合時に空白文字を無視します。 |

これらの設定を使用することで、元の Card の説明文を手動で編集することなく、テキストの照合方法をより柔軟かつ正確に制御できます。

<a id="replace-text"></a>
## Replace Text

![FilterSettings](../../../../Images/Japanese/Data/ItemEditor/ReplaceText.png)

**Replace Text** は、[Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) 内の Card の説明文から指定したテキストを検索し、一致した箇所を別のテキストに置き換えます。

インターフェースには、以下のフィールドがあります。

- **Find what** – 検索するテキストを指定します。
- **Replace with** – 置換後のテキストを指定します。
- **[Scope](../../../../Concepts/Japanese/Scope.md)** – 処理対象となる Card を指定します。

実行すると、以下の手順で処理が行われます。

1. 選択した [Scope](../../../../Concepts/Japanese/Scope.md) 内のアイテム一覧を取得します。
2. 各アイテムの説明文 (`Item.desc`) を読み取ります。
3. 指定された **Find what** の値に一致する箇所を検索します。
4. 一致した箇所を **Replace with** の内容に置き換えます。

テキストの照合処理には、[Filter Settings](#filter-settings) で設定された内容が適用されます。

<a id="replace-field"></a>
## Replace Field

![FilterSettings](../../../../Images/Japanese/Data/ItemEditor/ReplaceField.png)

**Replace Fields** は、外部ソースからインポートしたデータを使用して、[Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) 内のアイテムの指定フィールドのデータを置き換えます。

さらに、**Add New Cards** オプションを有効にすることで、[Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) にまだ存在しない新しいアイテムを追加することもできます。

**使用方法:**

1. **Replace File Path** テキストボックスに、[Card Database](../../../../Concepts/Japanese/CardData.md#card-database) ファイルのパスを入力します。

2. **Format** リストからデータ形式を選択します。

3. 選択した **Format** に対応するデータフィールドの一覧が表示されます。置き換えるフィールドを1つ以上選択します。

4. **Add New Cards** オプションを有効または無効にします。

5. **Replace** ボタンをクリックします。

この操作を実行するには、Format と少なくとも1つのデータフィールドを選択する必要があります。

アプリケーションは、指定されたファイルからデータを読み込み、[Supplementary List](../../../../Concepts/Japanese/ItemList.md#supplementary-list) という独立したコレクションに格納します。
その後、[Supplementary List](../../../../Concepts/Japanese/ItemList.md#supplementary-list) 内のアイテムと [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) 内のアイテムを、それぞれの ID に基づいて比較します。

処理は以下のルールに従います。

**既存のアイテム**

インポートしたアイテムの ID が [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) にすでに存在する場合、選択したデータフィールドのみが、インポートしたアイテムの対応するデータで置き換えられます。

選択されていないフィールドは変更されません。

**新しいアイテム**

インポートしたアイテムの ID が [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) に存在しない場合:

- **Add New Cards** が有効な場合、そのアイテムはすべてのデータフィールドとともに [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) に追加されます。
- **Add New Cards** が無効な場合、そのアイテムは無視されます。

**Replace Fields** では [Scope](../../../../Concepts/Japanese/Scope.md) は使用されません。

<a id="import-data"></a>
## Import Data

![FilterSettings](../../../../Images/Japanese/Data/ItemEditor/ImportData.png)

**Import Data** を使用すると、外部ファイルから [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) にデータをインポートできます。

さらに、この機能では、個別に選択したフィールドについて、[Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) にすでに存在するアイテムのデータを置き換えることもできます。

**使用方法:**

1. **Import File Path** テキストボックスに、[Card Database](../../../../Concepts/Japanese/CardData.md#card-database) ファイルのパスを入力します。

2. **Format** リストからデータ形式を選択します。

3. 選択した **Format** に対応するデータフィールドの一覧が表示されます。必要に応じて、1つ以上のフィールドを選択できます。

4. **Import** ボタンをクリックします。

**Replace Fields** とは異なり、データフィールドの選択は任意です。
フィールドを1つも選択せずに **Import Data** を実行することもできます。

アプリケーションは、指定されたファイルからデータを読み込み、[Supplementary List](../../../../Concepts/Japanese/ItemList.md#supplementary-list) という独立したコレクションに格納します。
その後、[Supplementary List](../../../../Concepts/Japanese/ItemList.md#supplementary-list) 内のアイテムと [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) 内のアイテムを、それぞれの ID に基づいて比較します。

処理は以下のルールに従います。

**新しいアイテム**

インポートしたアイテムの ID が [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) に存在しない場合、そのアイテムはすべてのデータフィールドとともに [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) に追加されます。

**既存のアイテム**

インポートしたアイテムの ID が [Primary List](../../../../Concepts/Japanese/ItemList.md#primary-list) にすでに存在する場合、選択したデータフィールドのみが、インポートしたアイテムの対応するデータで置き換えられます。
フィールドが選択されていない場合、既存のアイテムは変更されません。

**Import Data** では [Scope](../../../../Concepts/Japanese/Scope.md) は使用されません。

<a id="pendulum-language"></a>
## Pendulum Language

![FilterSettings](../../../../Images/Japanese/Data/ItemEditor/PendulumLanguage.png)

**Pendulum Language** は、ペンデュラムカードの `Card Desc` 形式を、対応する言語形式間で自動的に変換します。

この機能は **[Data Editor](../../Windows/DataEditor.md)** および **[Omega Data Editor](../../Windows/OmegaDataEditor.md)** でのみ利用できます。

ゲームエンジンによって、カード画像やテキストの表示方法は異なります。

例えば、YGOPro/EDOPro はカードの物理画像ファイルを直接表示し、`Card Desc` の内容をプレーンテキストとして描画します。

一方、MDPro などの他のエンジンでは、Artwork (physical image files) とデータベースの情報を使用して、カード画像やテキストを自動的に描画します。
これらのエンジンでは、言語ごとに独自の Card Desc 形式が必要です。正しくない形式を使用すると、エンジンのインターフェース描画処理でエラーが発生します。

**Pendulum Language** は、現在の `Card Desc` の言語形式を自動的に検出し、選択した対象言語に対応する形式へ変換します。
この操作を実行する前に、ユーザーが元の言語を指定したり、ペンデュラムカードを事前にフィルタリングしたりする必要はありません。

### Language Format Conversion

言語形式を変換するには、以下の手順に従ってください。

- Language ドロップダウンから対象言語を選択します。
- [Scope](../../../../Concepts/Japanese/Scope.md) を選択します。
- Apply Language をクリックします。

アプリケーションは、選択した [Scope](../../../../Concepts/Japanese/Scope.md) 内のペンデュラムカードを識別し、それぞれの `Card Desc` セクションを対応する言語形式に変換します。

この操作では、Card Desc セクションの形式のみが変換されます。カードの実際のテキスト内容は翻訳されません。

### Rollback

**Pendulum Language** は Rollback に対応しており、直前の Apply Language 操作を実行する前の状態に `Card Desc` セクションを復元できます。

**Rollback** は1段階のみ対応しています。直前に適用した操作のみを取り消すことができます。

**Rollback** のデータは一時的に保存され、CardEditorX を終了すると失われます。

<a id="credit-team"></a>
## Credit Team

![FilterSettings](../../../../Images/Japanese/Data/ItemEditor/CreditTeam.png)

**Credit Team** は、カードの `Desc` セクションに追加されるクレジット情報を管理します。

この機能は **[Data Editor](../../Windows/DataEditor.md)** および **[Omega DataEditor](../../Windows/OmegaDataEditor.md)** でのみ利用できます。

各カードの説明文にクレジット情報を手動で追加する代わりに、ユーザーは **Credit Database** で再利用可能な Credit エントリを作成および管理できます。

### Credit Database

Credit Database の構造およびデータフィールドに関する情報については、[Credit Database Structure](../../../../Structure/Japanese/CreditStructure.md) を参照してください。

### Apply Credit

Credit を適用するには、以下の手順に従ってください。

1. Credit Database から Credit エントリを作成または選択します。
2. [Scope](../../../../Concepts/Japanese/Scope.md) を選択します。
3. **Apply** をクリックします。

選択した Credit は、選択した [Scope](../../../../Concepts/Japanese/Scope.md) 内のすべてのカードの説明文に追加されます。

Credit は、以下の構造で適用されます。

Credit Footer が指定されている場合：

```text
[Credit Header]
Credit Desc
[Credit Footer]
```

Credit Footer が指定されていない場合、Credit は Credit Header からカードの説明文の末尾まで適用されます。

各カードに同時に適用できる Credit は1つのみです。新しい Credit を適用すると、以前に適用された Credit が削除されてから、新しい Credit が追加されます。

### Remove Credit

Credit を削除すると、選択した [Scope](../../../../Concepts/Japanese/Scope.md) 内のカードから、適用済みの Credit が削除されます。

アプリケーションは、Credit Header に基づいて対象の Credit を識別します。

- Credit Footer が指定されている場合、Credit の範囲は Credit Header から Credit Footer の末尾までとなります。
- Credit Footer が指定されていない場合、Credit の範囲は Credit Header からカードの説明文の末尾までとなります。

選択した [Scope](../../../../Concepts/Japanese/Scope.md) 内のカードのみが影響を受けます。

### Rollback

**Credit Team** は Rollback に対応しており、直前の Apply 操作を実行する前の状態に `Card Desc` セクションを復元できます。

**Rollback** は1段階のみ対応しています。直前に適用した操作のみを取り消すことができます。

Rollback データは一時的に保存され、CardEditorX を終了すると失われます。

---

Back to:

[← Data Editor](../../Windows/DataEditor.md)

[← Omega Data Editor](../../Windows/OmegaDataEditor.md)

[← BanList Editor](../../Windows/BanListEditor.md)

[← Getting Started](../../GettingStarted.md)
