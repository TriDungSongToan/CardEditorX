# Getting Started

このガイドでは、CardEditorX の初回セットアップ方法と、カードデータを扱うための基本的なワークフローについて説明します。

プロジェクトのビルド方法については、[README](../../../README.md) を参照してください。

## Prerequisites

開始する前に、お使いのコンピューターが以下の要件を満たしていることを確認してください。

- **OS:** Windows 7, 10 or 11
- **Runtime:** .NET Framework 4.8
- **Internet connection:** 初回セットアップ時に必要なデータパッケージをダウンロードするために必要です。

## Download Data Package

CardEditorX を初めて起動すると、必要なデータパッケージのダウンロードと初期化が行われます。
インターネットに接続されていることを確認し、アプリケーションを使用する前に初期化処理が完了するまでお待ちください。

初回のデータパッケージのダウンロード中は、アプリケーションを終了しないでください。
必要なパッケージのインストールが完了すると、CardEditorX の設定を行う準備が整います。

## Initial Setup

必要なデータパッケージのダウンロードが完了したら、**Settings** -> **Configuration** を開き、アプリケーションの初期設定を行ってください。

各設定項目の詳細については、[Configuration](./Settings/Configuration.md) を参照してください。

Windows レジストリキーの設定方法については、[Registry Key](./Registry/Registry.md) を参照してください。

**Windows Registry keys** の登録が正常に完了すると、対応するファイル形式をダブルクリックするか、コンテキストメニューから **Open With** を選択することで、ファイルを開けるようになります。

---

## I. Card Archive

詳しい Yu-Gi-Oh! Card Pack の使用方法およびカードアーカイブの取り扱いについては、[Card Archive](./File/Open/Archive/Archive.md) を開く を参照してください。

## II. Image Editor

カード作成ツールをお探しですか？ [Image Editor](./Windows/ImageEditor.md) をご覧ください。.

## III. Data Editor

Card Database ファイルの操作方法や、最初のカスタムカードの追加方法については、[Data Editor](./Windows/DataEditor.md) を参照してください。

YuGiOh! Omega 専用の Card Database ファイルの操作方法や、最初のカスタムカードの追加方法については、[Omega Data Editor](./Windows/OmegaDataEditor.md) を参照してください。

## IV. Code Editor

組み込みの CodeEditor を使用した Card Script の作成および編集方法については、[Code Editor](./Windows/CodeEditor.md) を参照してください。

スクリプトの開発中に Card Text、Card Data、Card Scripts を検索するための Script Support の使用方法については、[Script Support](./Windows/ScriptSupport.md) を参照してください。

## V. BanList Editor

組み込みの BanListEditor を使用した BanList の作成および編集方法については、[BanList Editor](./Windows/BanListEditor.md) を参照してください。

## VI. Deck Editor

組み込みの DeckEditor を使用した Deck の作成および編集方法については、[Deck Editor](./Windows/DeckEditor.md) を参照してください。

## VII. Translation Editor

ゲームの翻訳の管理、翻訳ファイルと最新のソースファイルとの同期、および翻訳設定の更新方法については、[Translation Config Editor](Translations/TranslationConf.md) を参照してください。

ゲーム内の文字列の管理、文字列ファイルと最新のソースファイルとの同期、および文字列設定の更新方法については、[Strings Config Editor](Translations/StringsConf.md) を参照してください。

## VIII. Manager

**Rarity Manager:** レアリティレベルの管理、各カードへのレアリティの割り当て、およびレアリティラベル付き画像の生成方法については、[Rarity Manager](./Manager/RarityManager.md) を参照してください。

**Genesys Manager:** 各カードの Genesys ポイントの管理、および Genesys ポイントを DeckEditor に統合する方法については、[Genesys Manager](./Manager/GenesysManager.md) を参照してください。

<details>

<summary>IX. Developer Tools</summary>



</details>
