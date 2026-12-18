# BanList Editor

BanListEditorは、BanListファイル（`*.lflist.conf`）を表示および編集するためのインターフェースです。

## Overview

![BanList Editor](../../../Images/Japanese/Windows/BanListEditor/BanListEditor.png)

**メインワークスペースは、以下の要素で構成されています：**

- **Left Area**
	- **BanList Information** - 選択した BanList の情報を表示します。
	- **Card BanList Information** - 現在選択されているカードの情報を表示します。
	- **Function Button** - 選択したBanListおよびカードに対する操作を実行するためのボタンが含まれています。
- **Right Area** - インターフェースは4つのエリアに分かれており、それぞれ異なるBanListのステータスを表します。
	- Forbidden Card
	- Limited Card
	- Semi-Limited Card
	- Unlimited Card

---

## Open A BanList

### To open a BanList File

>[Windows Registry Keys](../Registry/Registry.md) を登録している場合、以下のいずれかの方法でBanListファイルを開くことができます。

- BanList ファイル (`*.lflist.conf`) をダブルクリックします。
- ファイルを右クリックし、Open With を選択してから CardEditorX を選択します。
- CardEditorXを開き、`File` → `Open` → `BanList` を選択して、BanList ファイルを指定します。
- CardEditorX を開き、`Ctrl` + `O` + `B` のキーの組み合わせを押します。

>[Windows Registry Keys](../Registry/Registry.md) を登録していない場合、以下の方法でのみBanListファイルを開くことができます。

- CardEditorXを開き、`File` → `Open` → `BanList` を選択して、BanList ファイルを指定します。
- CardEditorX を開き、`Ctrl` + `O` + `B` のキーの組み合わせを押します。

### To open an empty BanListEditor

- `Windows` → `BanListEditor` を選択します。

---

## Basic Operations

### Working with a BanList

- **BanList** のドロップダウンリストから BanList を選択すると、その情報とカード一覧が読み込まれます。
- 必要に応じて **BanList Name** を編集するか、**WhiteList** を有効または無効にします。
- BanListセクションのボタンを使用して、ファイルを管理します。
	- **New**: 新しいBanListを作成します。
	- **Open**: 別のBanListファイルを開きます。
	- **Save**: 現在のBanListへの変更を保存します。
	- **Delete**: 選択したBanListを削除します。
	- **Clear**: すべてのカードを削除し、BanListの情報をクリアします。
	- **Browse**: フォルダーからBanListファイルを選択します。
- **Save**の横にあるメニューから、新しいファイルの作成、現在のファイルの名前変更、**Save As**によるコピーの保存、または保存先フォルダーの選択ができます。

**Note:** エディターで行った変更は、**Save**を選択するまでファイルに書き込まれません。

### Adding a new BanList

1. **New** ボタンを選択すると、ポップアップウィンドウが表示されます。
2. 新しいファイル名を入力します。
3. **Browse** をクリックし、ファイルを保存する場所を選択します。
4. ポップアップウィンドウ内の **New** ボタンをクリックして、新しい BanList を作成します。

**Rename** および **Save As** の操作も、新しいファイルを作成する場合と同様の手順で行います。

### Adding a Card

1. **Card ID** フィールドにカードIDを入力します。
2. 必要に応じて、**Card Name** フィールドにカード名を入力します。
3. **Limit** リストから制限レベルを選択します。

	- **Forbidden**: 使用可能枚数は0枚です。
	- **Limited**: 使用可能枚数は1枚です。
	- **Semi-Limited**: 使用可能枚数は2枚です。
	- **Unlimited**: 使用可能枚数は3枚以上です。

4. **Add** を選択します。

カードは右側の該当するステータスリストに追加されます。

### Editing a Card

1. いずれかのステータスリストからカードを選択します。
2. **Card BanList Information** セクションで、カードID、名前、または制限レベルを更新します。
3. **Modify** を選択します。

ステータスリスト内の **ID**、**Name**、**Status** の各列を直接編集することもできます。

カードの **Status** を変更した後、**Refresh** を選択すると、カードが正しいステータスリストに移動します。

### Removing Cards

- ステータスリストから1枚または複数のカードを選択します。`Ctrl`または`Shift`を使用すると、複数のカードを選択できます。
- 選択したカードを右クリックし、**Delete** を選択します。

### Finding and Organizing Cards

- カードの **ID** および/または **Card Name** を入力し、**Filter** を選択すると、すべてのステータスリストから一致するカードが表示されます。
- **Sort** を選択すると、現在の並べ替え設定が適用されます。
- カードのステータスを直接編集した後、**Refresh** を選択すると、ステータスリストが更新されます。

### Saving Changes

変更が完了したら、Saveを選択して保存します。

新規作成した、またはまだ保存されていない **BanList** を操作している場合、アプリケーションからファイル名と保存先を指定するよう求められます。

---

## Advanced Operations

### ItemEditor

ItemEditorの使用方法および各機能の詳細については、[Item Editor](../Data/ItemEditor/ItemEditor.md) を参照してください。

---

### 注記: この機能がどれくらい使われるかは分かりませんが、念のため用意しておきました。😄

ㄟ( ▔, ▔ )ㄏ

---

Next:

[Deck Editor →](./DeckEditor.md)

Previous:

[← Code Editor](./CodeEditor.md)

[← Item Editor](../Data/ItemEditor/ItemEditor.md)

[← Getting Started](../GettingStarted.md)
