# Translation Config Editor

**Translation Config Editor** は、ゲームの翻訳ファイルを管理・比較し、翻訳の一貫性を維持するためのツールです。

ゲームがアップデートされると、開発者によって元の **translation** ファイルが変更される場合があります。翻訳をゲームの最新バージョンと同期した状態に保つため、ユーザーは **Translation Config Editor** を使用して、更新されたソース **translation** ファイルと既存の translation ファイルを比較できます。

このエディターは、新しく追加された **Translation** エントリー、変更されていないエントリー、および削除されたエントリーを識別するのに役立ちます。これにより、ユーザーは数千行ものテキストを手動で確認することなく、**Translation** ファイルを簡単に管理・更新できます。

## Overview

![Translation Config Editor](../../../Images/Japanese/Translations/TranslationConf.png)

**Translation Config Editor** は、Translation.conf ファイルに保存された翻訳エントリーを表示、比較、編集できるテーブル形式のインターフェースを提供します。

各言語には、それぞれ独自の Translation.conf ファイルがあります。エディターはソースファイル（通常は EN-US）を参照元として使用し、対応する翻訳ファイルと比較することで、確認や更新が必要なエントリーを特定します。

## 1. File Format

Translation.conf ファイルは複数の個別行で構成されており、各行は以下の形式に従います。

```conf
[Original Content]->[Translated Content]
```

管理を容易にするため、翻訳エントリーは複数の Section に分けて整理されています。

例：

```conf

# Adventures / Duel Expedition
Add one bundle to your run collection, then refine your deck.->Add one bundle to your run collection, then refine your deck.
Add WATER and FIRE allies with their matching Fusion Monsters.->Add WATER and FIRE allies with their matching Fusion Monsters.

# Adventures / Hub and campaigns
Adventure content is missing.->Adventure content is missing.
All Solo Gates are now completed.->All Solo Gates are now completed.

```

## 2. Data Loading and Comparison

1. **Source File** のテキストボックスに、ソース **Translation.conf** ファイルのパスを入力します。

2. **Translation File** のテキストボックスに、翻訳済み **Translation.conf** ファイルのパスを入力します。

3. **Merge** ボタンをクリックします。

ファイルまたはディレクトリのパスの入力方法については、[Path Input](../../../Concepts/Japanese/PathInput.md) を参照してください。

翻訳データを読み込む際、エディターは **Source File** と対応する **Translation File** の各行を順番に読み取ります。

有効な各エントリーは、`->` 区切り文字を使用して2つの部分に分割されます。

- **左側：** Original Content。2つのファイル間でエントリーを照合するためのキーとして使用されます。
- **右側**： Original Content に対応するテキスト。読み込んでいるファイルに応じて、**Source Content** または **Translated Content** として使用されます。

エディターは、各ファイルから以下のようにデータを抽出します。

- Source File:

  - **Original Content:**  `->` 区切り文字の左側にあるテキスト。
  - **Source Content:** `->` 区切り文字の右側にあるテキスト。

- Translation File:

  - **Translated Content:** `->` 区切り文字の右側にあるテキスト。

その後、エディターは **Original Content** を基準にエントリーを照合し、抽出したデータを統合します。

この仕組みにより、既存の翻訳を保持しながら最新のソーステキストを表示し、追加・変更・削除されたエントリーを特定できます。

## 3. Editor Layout

エディターのインターフェースは、主に2つの領域で構成されています。

- Section List （左パネル）：翻訳データ内に存在するすべての Section を表示します。Section を選択すると、対応するエントリーが Translation Data Grid に表示されます。

- Translation Data Grid（右パネル）：現在選択されている Section に属する翻訳エントリーを表示します。

Data Grid は以下の列で構成されています。

| Column             |    Description     |
|--------------------|--------------------|
| Original Content   | **Source File** と **Translation File** の間でエントリーを照合するためのキーです。読み取り専用です。|
| Source Content     | Source File に含まれる、開発者が提供した原文テキストです。読み取り専用です。|
| Translation Content| Translation File から取得した翻訳済みテキストです。編集可能です。|
| Status             | 翻訳エントリーの現在のステータスを示します。各ステータスは異なる色で表示されます。|

## 4. Translation Status

各翻訳エントリーには、以下のいずれかのステータスが割り当てられます。

| Status        | Color    | Description       |
|---------------|----------|-------------------|
| Translated    | Green    | 既存の翻訳があり、追加の対応は必要ありません。
| UnTranslated  | Orange   | 翻訳が存在せず、翻訳が必要です。|
| Deleted       | Red      | Strings File には存在しますが、Source File には存在しなくなったエントリーです。|
| New           | Blue     | Source File に新しく追加され、翻訳が必要なエントリーです。|

**Important:** 緑色（Translated）で表示されるエントリーは、翻訳が完了しているものとみなされます。それ以外の色で表示されるすべてのエントリーは対応が必要なため、適切に確認・処理してください。

## 5. Saving Files

デフォルトでは、エディターは現在の内容を Translation File に保存します。Source File は参照用としてのみ使用され、変更されることはありません。

翻訳済みの内容を新しいファイルとして保存するには、以下のいずれかの方法で Save As 機能を使用してください。

- メニューバーから `File` → `Save As` を選択します。
- `Ctrl` + `Shift` + `S` を押します。

---

[Strings Config Editor →](../Translations/StringsConf.md)

Next:

[Rarity Manager →](../Manager/RarityManager.md)

[Genesys Manager →](../Manager/GenesysManager.md)

Previous:

[← Deck Editor](../Windows/DeckEditor.md)

[← Getting Started](../GettingStarted.md)
