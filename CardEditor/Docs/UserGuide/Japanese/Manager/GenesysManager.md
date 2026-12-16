# Genesys Manager

**Genesys Manager** は、Genesys Point システムを管理し、個々のカードに Genesys Point を割り当てるための機能です。

遊戯王カードゲームの **Genesys Format** では、OCG / TCG フォーマットのように禁止・制限カードリストによって規制する代わりに、各カードにポイント値が設定されます。デッキの Genesys Point の合計は、大会で定められたポイント上限を超えてはなりません。

**Genesys Manager** は、これらのポイント値を一元管理するためのインターフェースを提供します。

## Overview

![Genesys Manager](../../../Images/Japanese/Managers/Genesys/Genesys.png)

**Genesys Manager** は、個々のカードに割り当てられた Genesys Point の値を管理します。このデータは [Genesys Card Database](../../../Structure/Japanese/GenesysCardStructure.md) に保存されます。

1. Data Management

- Load: データベースから Genesys Card データを読み込み、View に表示します。
- Add: 新しい Genesys Card エントリーを View に追加し、その項目を直ちにデータベースに保存します。
- Modify: 既存の Genesys Card エントリーを View 上で編集し、変更した項目を直ちにデータベースに保存します。
- Save: View に表示されているリスト全体をデータベースに保存します。**Browse** 機能を使用してデータをインポートした後は、この操作が必要です。
- Reset: 選択した Genesys Card の表示データを元の状態に戻します。
- Clear: View に現在表示されているデータをすべて消去します。

**Note:** **Add** と **Modify** の操作では、それぞれの項目が直ちに保存されます。一方、**Browse** 機能からインポートしたデータは自動的には保存されません。

2. Sorting and Filtering

- Sort: Configuration で設定された並び順に従って、Genesys Card リストを並べ替えます。
- Filter/Search: 指定された検索条件に基づいて、View に表示されている Genesys Card リストを絞り込みます。

フィルタリングによって表示されるエントリーが変更されます。また、Delete [Found Card](../../../Concepts/Japanese/Scope.md#found-cards) などの操作を実行する前に、リストを絞り込むためにも使用できます。

3. Deleting Genesys Cards

Genesys Card Manager には、対象範囲が異なる4種類の削除操作が用意されています。

|  Operation            |          Description            |
|-----------------------|---------------------------------|
| Delete                | 現在選択されている項目を削除します。複数の項目が選択されている場合、最後に選択された項目のみが削除されます。 |
| Delete [Selected Card](../../../Concepts/Japanese/Scope.md#selected-cards) | Genesys Card リストで現在選択されているすべての項目を削除します。 |
| Delete [Found Card](../../../Concepts/Japanese/Scope.md#found-cards)       | 有効なフィルタリングまたは検索条件が適用された後、リストに表示されているすべての項目を削除します。 |
| Delete [All Card](../../../Concepts/Japanese/Scope.md#all-cards)           | D現在のフィルタリングや検索条件に関係なく、すべての Genesys Card エントリーを削除します。 |

>**Warning**: これらの操作では、複数のエントリーが一度に削除される場合があります。
特に、Delete [Found Card](../../../Concepts/Japanese/Scope.md#found-cards) または Delete [All Card](../../../Concepts/Japanese/Scope.md#all-cards) を使用する場合は、削除対象の [Scope](../../../Concepts/Japanese/Scope.md) に十分注意してください。

4. Browse Card Data

ファイルを選択して、カードデータを View にインポートします。

対応ファイル形式：

- Card Database (SQLite): `*.cdb`, `*.db`, `*.bytes`, `*.sqlite`
- Excel: `*.xlsx`, `*.xlsm`, `*.xltx`, `*.xltm`
- Text: `*.ceds`, `*.json`, `*.txt`

インポートされるデータは、選択したファイル形式によって異なります。

- Card List (`SQLite`, `Excel`, `JSON`): 各カードの Card ID と Card Name のみをインポートします。Card Genesys Point は 0 に設定されます。
- Genesys Card List (`.cdb` `.txt`): 各カードの Card ID、Card Name、および Card Genesys Point をインポートします。

ファイル構造については、以下を参照してください。

- [Card List Structure](../../../Structure/Japanese/CardListStructure.md)
- [Genesys Card Structure](../../../Structure/Japanese/GenesysCardStructure.md)

Genesys Point の値を含めてカードをインポートするには：

- 公式の Yu-Gi-Oh! Genesys ウェブサイト [Here](https://www.yugioh-card.com/en/genesys/) にアクセスします。
- ウェブサイトから Genesys Point の値のリストをコピーします。
- コピーしたデータをテキストファイル (.txt) に貼り付けます。
- Browse を使用してテキストファイルを選択し、データを View にインポートします。

インポートしたデータを確認した後、Save をクリックして、View に現在表示されているリスト全体を Rarity Card Database に保存します。

>**Important**: Browse 操作では View のみが更新されます。インポートされたエントリーはデータベースに自動保存されません。

---

Next:

[Rarity Manager →](../Manager/RarityManager.md)

Previous:

[← Translation Config Editor](../Translations/TranslationConf.md)

[← Strings Config Editor](../Translations/StringsConf.md)

[← Getting Started](../GettingStarted.md)
