# Cấu Trúc Card Database

Tài liệu này xác định các cấu trúc dữ liệu thẻ được CardEditorX hỗ trợ và những định dạng tệp có thể sử dụng để lưu trữ và trao đổi dữ liệu thẻ.

Các module **DataEditor**, **Omega DataEditor**, ... là các module quản lý dữ liệu thuộc CardEditorX.
Chúng được thiết kế để tải, xử lý và trao đổi dữ liệu thẻ bằng nhiều định dạng [Card Database](../../Concepts/Vietnamese/CardData.md#card-database) được hỗ trợ.

Mặc dù các Yu-Gi-Oh! Card Game Engines thường sử dụng Database SQLite với phần mở rộng `.cdb`, CardEditorX không bị giới hạn trong định dạng này.
Thay vào đó, phần mềm hỗ trợ nhiều định dạng tệp khác nhau, tất cả đều có thể được gọi là [Card Database](../../Concepts/Vietnamese/CardData.md#card-database).

Do đó, tệp [Card Database](../../Concepts/Vietnamese/CardData.md#card-database) không nhất thiết phải sử dụng một phần mở rộng cụ thể.
Tệp đầu vào chỉ cần cung cấp đầy đủ các trường dữ liệu thẻ bắt buộc và tuân theo cấu trúc được quy định cho định dạng tương ứng.

CardEditorX sử dụng cấu trúc [Card List](../../Concepts/Vietnamese/CardData.md#card-list) thống nhất làm phương thức biểu diễn dữ liệu thẻ trong ứng dụng.
Bất kể định dạng tệp gốc là gì, dữ liệu thẻ đều phải được chuyển đổi sang cấu trúc **Card List** Phù hợp trước khi có thể được ứng dụng xử lý.

## Các định dạng được hỗ trợ

Hiện tại, CardEditorX hỗ trợ những định dạng [Card Database](../../Concepts/Vietnamese/CardData.md#card-database) sau:

| Định dạng    | Phần mở rộng được hỗ trợ             |
|--------------|--------------------------------------|
| SQLite       |`*.cdb`, `*.db`, `*.bytes`, `*.sqlite`|
| Excel        |`*.xlsx`, `*.xlsm`, `*.xltx`, `*.xltm`|
| JSON         |`*.ceds`, `*.json`, `*.txt`           |

Bản thân định dạng tệp không phải là yêu cầu quan trọng nhất. Chỉ cần tệp có thể cung cấp một cấu trúc dữ liệu tương thích, CardEditorX có thể sử dụng nó làm nguồn dữ liệu thẻ.

Mỗi định dạng có cấu trúc và yêu cầu riêng, sẽ được mô tả trong các phần bên dưới.

## Cấu trúc Card Database bắt buộc

## I. Card Database SQLite

Phần mở rộng tệp: `*.db`, `*.cdb`, `*.sqlite`

Hiện tại, **Editor** hỗ trợ ba định dạng **Card Database SQLite**:

- YGO without Flag
- YGO with Flag
- OMEGA 

Mặc dù cả ba định dạng này đều có chung khái niệm **Card Database SQLite**, nhưng cấu trúc **table** của chúng KHÔNG hoàn toàn giống nhau.
Cụ thể, bảng `texts` sử dụng cùng một cấu trúc trong cả ba định dạng, trong khi bảng `datas` có cấu trúc khác nhau tùy theo từng định dạng.

### Bảng `texts`

Cả ba định dạng SQLite được hỗ trợ — `YGO Without Flag`, `YGO With Flag` và `OMEGA` — đều sử dụng chung một cấu trúc bảng texts.

![SQLite Text Structure](../../Images/Structure/SQLiteTextsStructure.png)

Bảng texts phải chứa ít nhất các cột sau:

| Tên cột       | Kiểu dữ liệu  | Mô tả                     |
|---------------|---------------|---------------------------|
| id            | INTEGER       | Mã định danh Card duy nhất|
| name          | TEXT          | Tên Card                  |
| desc          | TEXT          | Mô tả Hiệu ứng Card       |
| str1 ~ str16  | TEXT          | Card String               |

### Bảng `datas`

Mỗi định dạng SQLite được hỗ trợ sử dụng một cấu trúc bảng `datas` khác nhau.

### 1. YGO Without Flag

![SQLite YGO No Flag Structure](../../Images/Structure/SQLiteDatasNoFlagStructure.png)

Định dạng **YGO Without Flag** sử dụng cấu trúc bảng `datas` YGO nguyên bản.

Bảng phải chứa các cột sau:

| Tên cột       | Kiểu dữ liệu  | Mô tả                   |
|---------------|---------------|-------------------------|
| id            | INTEGER       | Mã định danh            |
| ot            | INTEGER       | Phạm vi                 |
| alias         | INTEGER       | Bí Danh                 |
| setcode       | INTEGER       | Nguyên Mẫu              |
| type          | INTEGER       | Loại                    |
| atk           | INTEGER       | Tấn Công                |
| def           | INTEGER       | Phòng Thủ               |
| level         | INTEGER       | Cấp Độ                  |
| race          | INTEGER       | Chủng Tộc               |
| attribute     | INTEGER       | Thuộc tính              |
| category      | INTEGER       | Danh mục                |

### 2. YGO With Flag

![SQLite YGO Has Flag Structure](../../Images/Structure/SQLiteDatasHasFlagStructure.png)

Định dạng YGO With Flag sử dụng cấu trúc bảng `datas` YGO nguyên bản, nhưng được bổ sung thêm một cột `flag` nằm ngay sau cột `category`.

Bảng phải chứa các cột sau:

| Tên cột       | Kiểu dữ liệu  | Mô tả                   |
|---------------|---------------|-------------------------|
| id            | INTEGER       | Mã định danh            |
| ot            | INTEGER       | Phạm vi                 |
| alias         | INTEGER       | Bí Danh                 |
| setcode       | INTEGER       | Nguyên Mẫu              |
| type          | INTEGER       | Loại                    |
| atk           | INTEGER       | Tấn Công                |
| def           | INTEGER       | Phòng Thủ               |
| level         | INTEGER       | Cấp Độ                  |
| race          | INTEGER       | Chủng Tộc               |
| attribute     | INTEGER       | Thuộc tính              |
| category      | INTEGER       | Danh mục                |
| flag          | INTEGER       | Cờ                      |

### 3. OMEGA

![SQLite OMEGA Structure](../../Images/Structure/SQLiteDatasOMEGAStructure.png)

Định dạng này được thiết kế dành riêng cho YGO OMEGA.

Bảng phải chứa các cột sau:

| Tên cột       | Kiểu dữ liệu  | Mô tả                   |
|---------------|---------------|-------------------------|
| id            | INTEGER       | Mã định danh            |
| ot            | INTEGER       | Phạm vi                 |
| alias         | INTEGER       | Bí Danh                 |
| setcode       | BLOB          | Nguyên Mẫu              |
| type          | INTEGER       | Loại                    |
| atk           | INTEGER       | Tấn Công                |
| def           | INTEGER       | Phòng Thủ               |
| level         | INTEGER       | Cấp Độ                  |
| race          | INTEGER       | Chủng Tộc               |
| attribute     | INTEGER       | Thuộc tính              |
| category      | INTEGER       | Cờ                      |
| genre         | INTEGER       | Danh mục OMEGA          |
| script        | BLOB          | Tập Lệnh (Text)         |
| support       | BLOB          | Hỗ Trợ (Integer)        |

Bảng `datas` có thêm các cột sau:

- `genre` (YGO OMEGA Category)
- `script` (YGO OMEGA lưu trực tiếp Tập Lệnh Thẻ của Card trong Database thay vì tách chúng thành các tệp `c<id>.lua` bên ngoài
- `support` ( Các mã hỗ trợ bổ sung dành cho thẻ)
- Ngoài ra, trong định dạng này, cột `category` được sử dụng với chức năng tương đương cột `flag`.

### Liên kết bản ghi thẻ

Đối với tất cả các định dạng SQLite được hỗ trợ, trường `id` được sử dụng để liên kết các bản ghi giữa hai bảng `texts` và `datas`.

Ví dụ:

```text
texts.id = 611000000
datas.id = 611000000

Cả hai bản ghi đều đại diện cho cùng một thẻ.
```

Một cơ sở dữ liệu SQLite được xem là tương thích với Editor nếu nó cung cấp đầy đủ hai bảng `texts` và `datas` với cấu trúc phù hợp với một trong những định dạng SQLite được hỗ trợ.

Các bảng và cột bổ sung vẫn được phép tồn tại, miễn là chúng không gây xung đột với những bảng và cột bắt buộc.

Những thành phần bổ sung này không ảnh hưởng đến khả năng tương thích với Editor.

## II. Card Database Excel

Phần mở rộng tệp: `.xlsx`, `.xlsm`, `.xltx`, `.xltm`

Đối với Card Database sử dụng định dạng Excel, Editor yêu cầu dữ liệu thẻ phải được lưu trong Worksheet đầu tiên (trang tính đầu tiên) và tuân theo một cấu trúc cột cố định.

Hàng đầu tiên của Worksheet được xem là Hàng Tiêu Đề. Editor sử dụng hàng tiêu đề này để xác định xem Worksheet có tuân thủ cấu trúc được yêu cầu hay không.

Các bản ghi Card bắt đầu từ hàng thứ 2.

Hiện tại, Editor hỗ trợ ba định dạng **Card Database Excel**:

- YGO without Flag
- YGO with Flag
- OMEGA 

### **1. YGO Without Flag**

![SQLite OMEGA Structure](../../Images/Structure/ExcelNoFlagStructure.png)

> **Ánh xạ cột**

Mỗi cột trong Excel tương ứng với một trường dữ liệu trong **Card Database SQLite**:

| Cột Excel    | Card Database Field |
|--------------|---------------------|
| A            | `id`                |
| B            | `name`              |
| C            | `desc`              |
| D            | `ot`                |
| E            | `alias`             |
| F            | `setcode`           |
| G            | `type`              |
| H            | `atk`               |
| I            | `def`               |
| J            | `level`             |
| K            | `race`              |
| L            | `attribute`         |
| M            | `category`          |
| N            | `str1`              |
| O            | `str2`              |
| P            | `str3`              |
| Q            | `str4`              |
| R            | `str5`              |
| S            | `str6`              |
| T            | `str7`              |
| U            | `str8`              |
| V            | `str9`              |
| W            | `str10`             |
| X            | `str11`             |
| Y            | `str12`             |
| Z            | `str13`             |
| AA           | `str14`             |
| AB           | `str15`             |
| AC           | `str16`             |

> **Cấu trúc hàng tiêu đề**

Hàng đầu tiên của tệp Excel phải chứa chính xác các tiêu đề sau:

| Ô    | Tiêu đề      |
|------|--------------|
|  A1  | `CardEditorX`|
|  B1  | `name`       |
|  C1  | `desc`       |
|  D1  | `ot`         |
|  E1  | `alias`      |
|  F1  | `setcode`    |
|  G1  | `type`       |
|  H1  | `atk`        |
|  I1  | `def`        |
|  J1  | `level`      |
|  K1  | `race`       |
|  L1  | `attribute`  |
|  M1  | `category`   |
|  N1  | `str1`       |
|  O1  | `str2`       |
|  P1  | `str3`       |
|  Q1  | `str4`       |
|  R1  | `str5`       |
|  S1  | `str6`       |
|  T1  | `str7`       |
|  U1  | `str8`       |
|  V1  | `str9`       |
|  W1  | `str10`      |
|  X1  | `str11`      |
|  Y1  | `str12`      |
|  Z1  | `str13`      |
|  AA1 | `str14`      |
|  AB1 | `str15`      |
|  AC1 | `str16`      |

### **2. YGO With Flag**

![SQLite OMEGA Structure](../../Images/Structure/ExcelHasFlagStructure.png)

> **Ánh xạ cột**

Mỗi cột trong Excel tương ứng với một trường dữ liệu trong **Card Database SQLite**:

| Cột Excel    | Card Database Field |
|--------------|---------------------|
| A            | `id`                |
| B            | `name`              |
| C            | `desc`              |
| D            | `ot`                |
| E            | `alias`             |
| F            | `setcode`           |
| G            | `type`              |
| H            | `atk`               |
| I            | `def`               |
| J            | `level`             |
| K            | `race`              |
| L            | `attribute`         |
| M            | `category`          |
| N            | `flag`              |
| O            | `str1`              |
| P            | `str2`              |
| Q            | `str3`              |
| R            | `str4`              |
| S            | `str5`              |
| T            | `str6`              |
| U            | `str7`              |
| V            | `str8`              |
| W            | `str9`              |
| X            | `str10`             |
| Y            | `str11`             |
| Z            | `str12`             |
| AA           | `str13`             |
| AB           | `str14`             |
| AC           | `str15`             |
| AD           | `str16`             |

> **Cấu trúc hàng tiêu đề**

Hàng đầu tiên của tệp Excel phải chứa chính xác các tiêu đề sau:

| Ô    | Tiêu đề      |
|------|--------------|
|  A1  | `CardEditorX`|
|  B1  | `name`       |
|  C1  | `desc`       |
|  D1  | `ot`         |
|  E1  | `alias`      |
|  F1  | `setcode`    |
|  G1  | `type`       |
|  H1  | `atk`        |
|  I1  | `def`        |
|  J1  | `level`      |
|  K1  | `race`       |
|  L1  | `attribute`  |
|  M1  | `category`   |
|  N1  | `flag`       |
|  O1  | `str1`       |
|  P1  | `str2`       |
|  Q1  | `str3`       |
|  R1  | `str4`       |
|  S1  | `str5`       |
|  T1  | `str6`       |
|  U1  | `str7`       |
|  V1  | `str8`       |
|  W1  | `str9`       |
|  X1  | `str10`      |
|  Y1  | `str11`      |
|  Z1  | `str12`      |
|  AA1 | `str13`      |
|  AB1 | `str14`      |
|  AC1 | `str15`      |
|  AD1 | `str16`      |

### **3. OMEGA**

![SQLite OMEGA Structure](../../Images/Structure/ExcelOMEGAStructure.png)

> **Ánh xạ cột**

Mỗi cột trong Excel tương ứng với một trường dữ liệu trong **Card Database SQLite**:

| Cột Excel    | Card Database Field |
|--------------|---------------------|
| A            | `id`                |
| B            | `name`              |
| C            | `desc`              |
| D            | `ot`                |
| E            | `alias`             |
| F            | `setcode`           |
| G            | `type`              |
| H            | `atk`               |
| I            | `def`               |
| J            | `level`             |
| K            | `race`              |
| L            | `attribute`         |
| M            | `category`          |
| N            | `genre`             |
| O            | `script`            |
| P            | `support`           |
| Q            | `str1`              |
| R            | `str2`              |
| S            | `str3`              |
| T            | `str4`              |
| U            | `str5`              |
| V            | `str6`              |
| W            | `str7`              |
| X            | `str8`              |
| Y            | `str9`              |
| Z            | `str10`             |
| AA           | `str11`             |
| AB           | `str12`             |
| AC           | `str13`             |
| AD           | `str14`             |
| AE           | `str15`             |
| AF           | `str16`             |

> **Cấu trúc hàng tiêu đề**

Hàng đầu tiên của tệp Excel phải chứa chính xác các tiêu đề sau:

| Ô    | Tiêu đề      |
|------|--------------|
|  A1  | `CardEditorX`|
|  B1  | `name`       |
|  C1  | `desc`       |
|  D1  | `ot`         |
|  E1  | `alias`      |
|  F1  | `setcode`    |
|  G1  | `type`       |
|  H1  | `atk`        |
|  I1  | `def`        |
|  J1  | `level`      |
|  K1  | `race`       |
|  L1  | `attribute`  |
|  M1  | `category`   |
|  N1  | `genre`      |
|  O1  | `script`     |
|  P1  | `support`    |
|  Q1  | `str1`       |
|  R1  | `str2`       |
|  S1  | `str3`       |
|  T1  | `str4`       |
|  U1  | `str5`       |
|  V1  | `str6`       |
|  W1  | `str7`       |
|  X1  | `str8`       |
|  Y1  | `str9`       |
|  Z1  | `str10`      |
|  AA1 | `str11`      |
|  AB1 | `str12`      |
|  AC1 | `str13`      |
|  AD1 | `str14`      |
|  AE1 | `str15`      |
|  AF1 | `str16`      |

---

> **Lưu ý:** Hàng tiêu đề phải tuân theo chính xác cấu trúc được quy định ở trên. Ô `A1` bắt buộc phải chứa `CardEditorX`.

Giá trị này được sử dụng để nhận diện Worksheet là một Card Database tương thích với CardEditorX.

---

## III. Card Database Text 

Phần mở rộng tệp: `*.txt`, `*.ceds`

CardEditorX hỗ trợ các tệp Card Database dạng văn bản, sử dụng định dạng `*.txt` và `*.ceds`.

Tệp chứa một mảng JSON gồm các đối tượng Card. Mỗi đối tượng đại diện cho một bản ghi Card.

Cả hai định dạng `.txt` và `.ceds` đều sử dụng chung một cấu trúc dựa trên JSON.

Ví dụ cơ bản:

```json
{
  "Format": "YGONoFlag",
  "CardList": [
    {
      "id": 611000000,
      "name": "Card Name",
      "desc": "Card Desc",
      "str1": "",
      "str2": "",
      "str3": "",
      "str4": "",
      "str5": "",
      "str6": "",
      "str7": "",
      "str8": "",
      "str9": "",
      "str10": "",
      "str11": "",
      "str12": "",
      "str13": "",
      "str14": "",
      "str15": "",
      "str16": "",
      "ot": 1,
      "alias": 1000000,
      "setcode": 0,
      "type": 33,
      "atk": 0,
      "def": 0,
      "level": 1,
      "race": 1,
      "attribute": 1,
      "category": 0,
      "flag": 0
    }
  ],
  "CardOmegaList": [],
  "CardBanlistList": []
}
```

- Lưu ý: Trường `flag` là trường tùy chọn, không bắt buộc phải có để đảm bảo khả năng tương thích.

Mỗi đối tượng JSON sẽ được chuyển đổi thành một đối tượng dữ liệu Card khi được Editor tải lên. Khi cơ sở dữ liệu được lưu lại, dữ liệu sẽ được chuyển đổi ngược về định dạng JSON.

Định dạng này có thể chứa thêm các trường dữ liệu khác không thuộc cấu trúc tối thiểu của **Card Database**.

### Khả năng tương thích

Editor không yêu cầu một định dạng tệp cụ thể, miễn là dữ liệu đầu vào cung cấp cấu trúc Card List tương thích.

Các Database tùy chỉnh và những trường dữ liệu bổ sung đều được cho phép, với điều kiện phải có đầy đủ cấu trúc bắt buộc tương ứng với định dạng đó.

Điều này cho phép dữ liệu thẻ được trao đổi giữa CardEditorX và các công cụ bên ngoài mà không cần phải lưu trữ dữ liệu theo một định dạng cố định nào.

---

Để biết hướng dẫn chi tiết về cấu trúc Rarity Card Database, tham khảo [Cấu trúc Rarity Card](RarityCardStructure.md).

Để biết hướng dẫn chi tiết về cấu trúc Genesys Card Database, tham khảo [Cấu trúc Genesys Card](GenesysCardStructure.md).

---

Trở lại:

[← Chỉnh Sửa Dữ Liệu](../../UserGuide/Vietnamese/Windows/DataEditor.md)

[← Chỉnh Sửa Dữ Liệu Omega](../../UserGuide/Vietnamese/Windows/OmegaDataEditor.md)

[← Quản Lý Độ Hiếm](../../UserGuide/Vietnamese/Manager/RarityManager.md)

[← Quản Lý Điểm Genesys](../../UserGuide/Vietnamese/Manager/GenesysManager.md)
