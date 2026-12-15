# Credit Database Structure

Credit Database は、Credit Management 機能で再利用する Credit 項目を保存するデータベースです。

Credit Database は CardEditor ディレクトリ内に作成された別ファイルに保存されます。

## Credit Entry

各 Credit 項目は、カードの `Desc` セクションに適用できる貢献者のクレジット表記を表します。

Credit 項目は次のデータフィールドで構成されます。

| Field               | Description           |
|---------------------|----------------------|
| **ID**              | Credit 項目を一意に識別する ID。 |
| **Credit Name**     | Credit 項目を識別するための名前。 |
| **Credit Header**   | 適用した Credit セクションの開始位置を示す内容。 |
| **Credit Footer**   | 任意。適用した Credit セクションの終了位置を示す内容。 |
| **Credit Desc**     | Credit セクションに挿入される貢献者のクレジット表記。 |

## Credit Fields

### Credit Header

`Card Desc` 内で Credit セクションの開始位置を示す内容です。

アプリケーションは **Credit Header** を使って適用済みの Credit セクションを検索・識別します。

### Credit Footer

`Card Desc` 内で Credit セクションの終了位置を示す任意の内容です。

指定すると、Credit Footer が Credit セクションの終端を定義します。

省略した場合、Credit セクションは Credit Header から `Card Desc` の末尾までとなります。

### Credit Desc

Credit の適用時に、指定されている場合は `Credit Header` と `Credit Footer` の間へ挿入される貢献者のクレジット表記です。

## Credit Structure

Credit は次の構造で `Card Desc` に適用されます。

**Credit Footer** を指定した場合:

```text
[Credit Header]
Credit Desc
[Credit Footer]
```

**Credit Footer** を省略した場合:

```text
[Credit Header]
Credit Desc
```

**Credit Header** と **Credit Footer** は、アプリケーションが Credit の内容範囲を識別するためのマーカーとして機能します。

## Credit Constraints

Credit Database には、次のルールと制約が適用されます。

- 各 Credit の ID は一意でなければなりません。
- **Credit Header** は `Card Desc` 内の Credit を識別するために使用されます。
- **Credit Footer** は任意項目です。
- **Credit Footer** を省略した場合、Credit セクションは `Card Desc` の末尾までとみなされます。
- 各 Card に同時に適用できる Credit は1つだけです。

---

Back to:

[← Item Editor](../../UserGuide/Japanese/Data/ItemEditor/ItemEditor.md)
