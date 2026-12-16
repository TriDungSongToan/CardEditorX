# Omega Data Editor

*Omega DataEditor** は、Card Database ファイルに保存されているカードデータを管理・編集するための CardEditorX の主要なツールです。

カードデータの閲覧、デコード、検索、フィルタリング、並べ替え、追加、編集、削除、インポート、エクスポートを行うための機能を提供します。

さらに、カード画像およびアートワーク画像の作成・選択機能も提供します。

## Overview

![DataEditor](../../../Images/Japanese/Windows/DataEditor/OmegaDataEditor.png)

Omega DataEditor は、[Card Database](../../../Concepts/Japanese/CardData.md#card-database) ファイルに接続されているかどうかに応じて、[Standalone Mode](../../../Concepts/Japanese/OperatingMode.md#standalone-mode) または [Linked Mode](../../../Concepts/Japanese/OperatingMode.md#linked-mode) のいずれかのモードで動作します。

Omega DataEditor は常に、`CardOmega` データを格納する [Primary List](../../../Concepts/Japanese/ItemList.md#primary-list) を保持・管理します。

>**メインワークスペースは以下の要素で構成されています：**

- **Left Area**

	- **Card List** — [Primary List](../../../Concepts/Japanese/ItemList.md#primary-list) に含まれる利用可能なカードを表示します。
	- **Filter Card Button** — インターフェース上に現在表示されているデータに基づいて、カードリストを検索・絞り込みます。
		- **Filter Card** ボタンを右クリックすると、詳細フィルタメニューが開きます。

- **Right Area**
	- **Top Row**

		- **Left Column** — 現在選択されているカードの画像を表示します。
		- **Right Column** — 現在選択されているカードのデータを表示します。

	- **Action Bar** — 現在選択されているカードに対する操作を実行するためのボタンが配置されています。
	- **Bottom Row**

		- **Left Column** — 現在選択されているカードの Card Description (`desc`) を表示します。
		- **Right Column** — 現在選択されているカードの Card Strings (`str`) を表示します。

---

## Card Database Structure

Card Database Structure の詳細な手順については、[Card List Structure](../../../Structure/Japanese/CardDatabaseStructure.md) を参照してください。

## Open A Database

## To Open a Card Database File

カードデータの編集を開始するには、以下のいずれかの方法で、対応する Card Database File を開いてください。

>[Windows Registry Keys](../Registry/Registry.md) を登録済みの場合、以下のいずれかの方法で Card Database File を開くことができます。

- Card Database File (`*.db`, `*.cdb`, `*.sqlite`, `*.xlsx`, `*.ceds`) をダブルクリックします。
- ファイルを右クリックして `Open With` を選択し、`CardEditorX` を選択します。
- CardEditorX を起動し、`File` → `Open` → `Card Database` を選択して、Card Database File を指定します。
- CardEditorX を起動し、キーの組み合わせ `Ctrl` + `O` + `D` を押します。

>[Windows Registry Keys](../Registry/Registry.md) を登録していない場合、Card Database File を開くには以下の方法のみ使用できます。

- CardEditorX を起動し、`File` → `Open` → `Card Database` を選択して、Card Database File を指定します。
- CardEditorX を起動し、キーの組み合わせ `Ctrl` + `O` + `D` を押します。

### To open Omega DataEditor in standalone mode

- `Windows` → `DataEditor` を選択します。

---

## Basic Operations

> 以前に [**DataEditorX**](https://github.com/247321453/DataEditorX/blob/master/README.md) またはそのフォーク版を使用したことがある場合、Omega DataEditor のインターフェースや基本操作にはすぐに馴染めるはずです。

以下のセクションでは、カードデータを扱う際によく使用される操作について説明します。

### Adding/Modifying/Resetting/Clearing/Deleting a Card

これらの操作は非常に簡単なので、説明書は必要ないと思います 😂

### Filter Card

この機能は、インターフェース上に現在表示されているデータを使用して、カードリストをフィルタリングします。

フィルタリングの動作は、以下で設定されている **Filter Mode** によって決まります。

[Setting → Configuration → Data Handling → Filter Mode](../Settings/Configuration.md#filter-mode)

すべてのフィルタ条件をクリアし、Card List を元の状態に戻すには、以下の手順を実行してください。

1. **Filter Card** ボタンを右クリックします。
2. **Clear Filter** を選択します。

### Sort Card

**Sort Card** 機能は、以下で設定されている並べ替えルールに従って Card List を並べ替えます。

[Setting → Configuration → Sort Settings](../Settings/Configuration.md#sort-settings).

設定された並べ替えルールは、Card List の読み込み時または更新時に自動的に適用されます。

並べ替えルールは上から順番に処理されます。下位のルールは、上位のルールだけでは順序を決定できない場合にのみ、追加の並べ替え条件として使用されます。

例えば、**ID** が最初の並べ替えルールに設定されている場合、Card List はカード ID に基づいて一意の順序に並べ替えられます。そのため、それより下に設定されているルールは効果を持ちません。

Card List を元の順序に戻すには、**Sort Card** ボタンを右クリックします。

### Script Card

**Script** ボタンをクリックすると、Code Editor タブが開き、Card List で現在選択されている CardOmega の `script` フィールドの内容が表示されます。

さらに、**Omega DataEditor** は **DataEditor** と同じ検索プロセスに従い、現在選択されている Card の Card ID に対応する `c<id>.lua` という名前の外部 Card Script ファイルも検索します。

検索範囲は、現在の動作モードによって決まります。

- [Standalone Mode](../../../Concepts/Japanese/OperatingMode.md#standalone-mode): [Data Source](../Settings/Configuration.md#data-source) ディレクトリ全体を検索します。
- [Linked Mode](../../../Concepts/Japanese/OperatingMode.md#linked-mode): 現在開いている [Card Database](../../../Concepts/Japanese/CardData.md#card-database) ファイルの親ディレクトリ全体（すべてのサブディレクトリを含む）と、[Data Source](../Settings/Configuration.md#data-source) ディレクトリ全体を検索します。

検索対象となる Card Script ファイルは、`c{id}.lua` という命名形式に従う必要があります。ここで、`id` は現在選択されている Card の Card ID を表します。

条件に一致する Card Script ファイルが複数見つかった場合、Card List の `script` フィールドの内容を表示する Code Editor タブに加えて、各ファイルがそれぞれ個別の **CodeEditor** タブで開かれます。

---

## Advanced Operations

### Card Filtering

Card Filter 機能を使用すると、Editor インターフェース上で直接設定したオプションやデータに基づいて、[Primary List](../../../Concepts/Japanese/ItemList.md#primary-list) 内の Cards をフィルタリングできます。

使用方法：

- Editor インターフェースで、フィルタ条件として使用するオプションを1つ以上選択します。
- **Card Filter** ボタンをクリックします。
- アプリケーションは、選択された条件に従って [Primary List](../../../Concepts/Japanese/ItemList.md#primary-list) 内の Cards をフィルタリングし、結果を通知します。

フィルタを解除するには、**Card Filter** ボタンを右クリックし、コンテキストメニューから **Clear Filter** を選択します。これにより、フィルタ条件が削除され、[Primary List](../../../Concepts/Japanese/ItemList.md#primary-list) が元の状態に戻ります。

String Comparison Settings を開くには、**Card Filter** ボタンを右クリックし、コンテキストメニューから **Filter Settings** を選択します。これにより、文字列比較オプションを設定するためのインターフェースが開きます。

他の高度なフィルタリング機能（別のファイルを参照した Cards のフィルタリングや、言語による Cards のフィルタリングなど）の詳細については、[Card Filter](../Card/FilterCard/FilterCard.md) を参照してください。

### Pendulum Language

**Pendulum Language** は、Pendulum Cards の `Card Desc` 形式を、対応する言語形式間で自動的に変換する機能です。Pendulum Cards 専用に設計されています。

このツールは、Card の `desc` フィールドで使用されている言語形式を自動的に検出し、対応する言語形式間で `desc` フィールドを変換できます。

**Preview** をクリックすると **Preview window** が開きます。または、言語を選択して **Apply** をクリックすると、選択した形式が Card の `desc` フィールドに自動的に適用されます。

Pendulum Language 機能の使用方法の詳細については、[Item Editor](../Data/ItemEditor/ItemEditor.md#pendulum-language) を参照してください。

### Select / Create Image

#### Select Artwork

Artwork Image File を選択し、以下の場所にコピーできます。

[Setting → Configuration → Image Settings → Artwork Image Folder](../Settings/Configuration.md#artwork-image-folder).

選択した画像は、設定されている **Artwork Image Folder** にコピーされ、`<id>.png` という名前で保存されます。

#### Select Image

Card 画像ファイルを選択し、設定されている出力先にコピーできます。

出力先は、現在の Omega DataEditor の動作モードによって異なります。

- **[Standalone Mode](../../../Concepts/Japanese/OperatingMode.md#standalone-mode)** — Omega DataEditor が **Standalone Mode** で動作している場合、画像は以下で設定されているディレクトリにコピーされます：[Settings → Configuration → Image Settings → Export Image Folder](../Settings/Configuration.md#export-image-folder)。
- **[Linked Mode](../../../Concepts/Japanese/OperatingMode.md#linked-mode)** - Omega DataEditor が **Linked Mode** で動作している場合、出力先は以下の **Output** 設定によって決まります：[Settings → Configuration → Image Settings → Output](../Settings/Configuration.md#output)。

    - **Output** が `pics` に設定されている場合、画像は以下にコピーされます。
    ```text
    <Database Parent Folder>/pics/<id>.png
    ```
    - **Output** が `picsGene` に設定されている場合、画像は以下にコピーされます。
    ```text
    <Database Parent Folder>/picsGene/<id>.png
    ```

選択した画像は、Card ID をファイル名として保存されます。

#### Create Image Card

この機能は、現在選択されている Card の画像を自動的に生成し、設定されている出力ディレクトリに保存します。

画像の出力先は、**Select Image** 機能と同じルールに従って決定されます。

Card 画像は、現在選択されている Card のデータから直接生成されます。Artwork は、以下で設定されているディレクトリから読み込まれます。

[Setting → Configuration → Image Settings → Artwork Image Folder](../Settings/Configuration.md#artwork-image-folder).

**Full Artwork** のオプションを設定するには、**DataEditor** インターフェースの右側にある3つの **Create/Select Image** ボタンのグループを右クリックし、オプションウィンドウを開きます。

### ItemEditor

ItemEditor およびその機能の詳細な使用方法については、[ItemEditor](../Data/ItemEditor/ItemEditor.md) を参照してください。

---

Next:

[CodeEditor →](./CodeEditor.md)

Previous:

[← Configuration](../Settings/Configuration.md)

[← ItemEditor](../Data/ItemEditor/ItemEditor.md)

[← Getting Started](../GettingStarted.md)
