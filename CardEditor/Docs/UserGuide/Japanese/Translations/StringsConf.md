# Strings Config Editor

**Strings Config Editor** は、ゲーム内の **strings** ファイルを管理・比較し、一貫性を維持するためのツールです。

ゲームがアップデートされると、開発者によって元の **strings** ファイルが変更される場合があります。翻訳をゲームの最新バージョンと同期した状態に保つため、ユーザーは **Strings Config Editor** を使用して、更新されたソース **strings** ファイルと既存の strings ファイルを比較できます。

このエディターは、新しく追加された string エントリ、変更されていないエントリ、および削除されたエントリを識別するのに役立ちます。これにより、何千行もの内容を手動で確認することなく、strings ファイルを簡単に管理・更新できます。

## Overview

![String Config Editor](../../../Images/Japanese/Translations/StringsConf.png)

**Strings Config Editor** は、Strings.conf ファイルに保存された翻訳エントリを表示・比較・編集できる、テーブル形式のインターフェースを提供します。

各言語には、それぞれ独自の Strings.conf ファイルがあります。エディターはソースファイル（通常は EN-US）を基準として使用し、対応する翻訳ファイルと比較することで、対応が必要な翻訳エントリを特定します。

## 1. File Format

Strings.conf ファイルは個々の行で構成されており、各行は次の形式に従います。

```conf
![type] [ID] [Content]
```

管理を容易にするため、文字列エントリは個別の Sections に分類されています。各 Section は、`#` 文字で始まる行から開始されます。このヘッダー以降にあるすべての有効なエントリは、次の **Section** ヘッダーが現れるまで、その Section に属します。

例：

```conf
!system 1 Normal Summon
!system 2 Special Summon
!system 3 Flip Summon
!system 4 Normal Summoned
#!system 5 Special Summoned
!system 6 Flip Summoned
!system 7 Activate
!system 10 Remove Counter(s)
#!system 11 Pay LP
!system 12 Remove Material(s)
!system 20 During the Draw Phase.
!system 21 During the Standby Phase.
```

`#` 文字で始まるエントリは、無効化されたものとして扱われます。

## 2. Data Loading and Comparison

1. **Source File** テキストボックスに、ソース **Strings.conf** ファイルのパスを入力します。

2. **Translation File** テキストボックスに、翻訳済み **Strings.conf** ファイルのパスを入力します。

3. **Merge** ボタンをクリックします。

ファイルまたはディレクトリのパスの入力方法については、[Path Input](../../../Concepts/Japanese/PathInput.md) を参照してください。

文字列データを読み込む際、エディターは **Source File** と対応する **Translation File** の両方を読み込みます。

### Entry Recognition

各行は、有効なエントリ、無効化されたエントリ、Section ヘッダー、または無効な行のいずれに該当するかを判定するために解析されます。

以下の形式が認識されます。

| Format                    | Description        |
|---------------------------|--------------------|
| ![type] [ID] [Content]    | 有効なエントリ（有効状態）。|
| #![type] [Any Text]       | 有効なエントリ（無効状態）。|
| #[type] [Any Text]        | 有効なエントリ（無効状態）。|
| #[Any Text]               | Section ヘッダー。|

文字列が有効な `[type]` として認識されるのは、以前に別の有効なエントリの `type` として登場している場合です。

対応する形式のいずれにも一致しない行は無効な行とみなされ、無視されます。

Note: `#` で始まるエントリが、必ずしも Section ヘッダーであるとは限りません。形式や内容によっては、無効化されたエントリを表している場合があります。

### Data Parsing and Merging

**Strings Editor** は両方のファイルを処理し、各有効なエントリから以下の情報を抽出します。

- **Type**: エントリの種類。
- **ID**: エントリの識別子。
- **Content**: エントリに関連付けられたテキスト。
- **Off**: エントリが有効か無効かを示します。

両方のファイルのエントリは、`[Type]` と `[ID]` の組み合わせを照合キーとしてマッチングされます。

マッチング後、**Strings Editor** は統合されたデータを個別の DataGrid 列に表示します。

- **Disabled**: Source File から取得した CheckBox の状態です。チェックされている場合、そのエントリが無効であることを示します。
- **Type**: エントリの種類。
- **ID**: エントリの識別子。
- **Source** Content: ソースファイルに含まれるコンテンツ。
- **Translation Content**: 翻訳ファイルに含まれるコンテンツ。
- **Status**: エントリの翻訳状態。

この仕組みにより、既存の翻訳を保持しながら、ソースと翻訳の内容を並べて比較できます。そのため、対応や修正が必要なエントリを簡単に特定できます。

## 3. Editor Layout

**Strings Editor** のインターフェースは、主に2つの領域で構成されています。

- Section List (Left Panel): Strings データ内に存在するすべての Section を表示します。Section を選択すると、対応するエントリが Data Grid に表示されます。

- String Data Grid (Right Panel): 現在選択されている Section に属する String エントリを表示します。

Data Grid は、以下の列で構成されています。

| Column              |    Description     |
|---------------------|--------------------|
| Off                 | エントリが有効か無効かを示す CheckBox。編集可能。|
| Type                | String エントリの種類（例：system、victory、counter など）を表示します。読み取り専用。|
| ID                  | String エントリの一意の識別子を表示します。読み取り専用。|
| Source Content      | Source File から取得した元の内容を表示します。読み取り専用。|
| Translation Content | Translation File から取得した翻訳内容を表示します。編集可能。 |
| Status              | エントリの現在の翻訳状態を示します。各ステータスは異なる色で表示されます。 |

## 4. String Status

各 String エントリには、以下のいずれかのステータスが割り当てられます。

| Status        | Color    | Description       |
|---------------|----------|-------------------|
| Translated    | Green    | 既存の翻訳があり、追加の対応は必要ありません。|
| UnTranslated  | Orange   | 翻訳が存在せず、翻訳が必要です。|
| Deleted       | Red      | Strings File には存在しますが、Source File には存在しなくなったエントリです。|
| New           | Blue     | Source File に新しく追加されたエントリで、翻訳が必要です。|

**Important:** 緑色（Translated）で表示されるエントリは、完了済みとみなされます。それ以外の色で表示されるすべてのエントリは、確認や対応が必要です。

## 5. Saving Files

デフォルトでは、エディターは現在の内容を Translation File に保存します。Source File は参照専用として使用され、変更されることはありません。

翻訳済みの内容を新しいファイルとして保存するには、以下のいずれかの方法で Save As 機能を使用します。

- メニューバーから `File` → `Save As` を選択します。
- `Ctrl` + `Shift` + `S` を押します。

---

[Translation Config Editor →](../Translations/TranslationConf.md)

Next:

[Rarity Manager →](../Manager/RarityManager.md)

[Genesys Manager →](../Manager/GenesysManager.md)

Previous:

[← Deck Editor](../Windows/DeckEditor.md)

[← Getting Started](../GettingStarted.md)
