# Cấu trúc Rarity List

Tài liệu này mô tả cấu trúc dữ liệu Rarity List được hỗ trợ bởi CardEditorX.

## Rarity List Database

Cơ sở dữ liệu Rarity List là một cơ sở dữ liệu SQLite, bao gồm một bảng duy nhất có tên `RareList`.

### Bảng: `RareList`

| Cột         | Kiểu Dữ Liệu | Ràng Buộc     | Mô tả                       |
|-------------|--------------|---------------|-----------------------------|
| `IdRare`    | `INTEGER`    | `PRIMARY KEY` | Mã định danh duy nhất của mục Rarity. |
| `Name`      | `TEXT`       | Không có      | Tên rarity. |
| `Code`      | `INTEGER`    | Không có      | Vị trí bit được gán cho độ hiếm. Giá trị cờ bit tương ứng được tính bằng công thức: 2<sup>Code</sup>. |
| `ImagePath` | `TEXT`       | Không có      | Đường dẫn đến hình ảnh được sử dụng làm nhãn độ hiếm cho độ hiếm này. |


## Giá trị Code và cờ Bit 

Cột `Code` trong Rarity List Database lưu trữ giá trị cờ bit dưới dạng số thập phân của mỗi cấp độ hiếm.

Tuy nhiên, trong **Quản Lý Độ Hiếm**, giá trị `Code` được hiển thị trên giao diện người dùng đại diện cho vị trí bit, bắt đầu từ `0`.

Khi tải dữ liệu từ database, CardEditorX sẽ chuyển đổi giá trị số thập phân được lưu trữ thành vị trí bit tương ứng.

Khi thêm mới hoặc chỉnh sửa một cấp độ hiếm, vị trí bit trên giao diện người dùng sẽ được chuyển đổi ngược lại thành giá trị cờ bit dạng số thập phân trước khi lưu vào database.

Mối quan hệ giữa các giá trị này được minh họa như sau:

| Tên độ hiếm | Code (Database) | Code (UI) | Giá trị cờ Bit (thập phân) |
|-------------|----------------:|----------:|---------------------------:|
| Normal      | 1               | 0         | 1 (2<sup>0</sup>)          |
| Rare        | 2               | 1         | 2 (2<sup>1</sup>)          |
| Super Rare  | 4               | 2         | 4 (2<sup>2</sup>)          |
| Ultra Rare  | 8               | 3         | 8 (2<sup>3</sup>)          |
| Secret Rare | 16              | 4         | 16 (2<sup>4</sup>)         |

Giá trị cờ bit được tính theo công thức sau:

`Giá trị cờ Bit` = 2<sup>`Code (UI)`</sup>

### Kết hợp nhiều cấp độ hiếm

Một lá bài có thể đồng thời sở hữu nhiều cấp độ hiếm khác nhau. Giá trị `rare` trong **Rarity Card Database** là tổng các giá trị cờ bit tương ứng với những cấp độ hiếm đó.

Ví dụ, nếu một lá bài có cả hai cấp độ hiếm **Normal** và **Super Rare**:

rare = 1 (Normal) + 4 (Super Rare) = 5

Giá trị thập phân `5` có biểu diễn nhị phân là `101`, trong đó các bit tại vị trí `0` và `2` được bật. Hai vị trí bit này lần lượt tương ứng với **Normal** và **Super Rare**.

Do đặc điểm của cấu trúc này, các giá trị `Code` trên giao diện người dùng PHẢI bắt đầu từ 0 và tăng liên tiếp theo thứ tự số nguyên (0, 1, 2, 3, ...).

Mỗi giá trị Code phải là duy nhất, không được trùng lặp.

---

Tiếp theo: 

[Cấu trúc Genesys Card →](./GenesysCardStructure.md)

[Cấu trúc Rarity Card →](./RarityCardStructure.md)

Trước đó:

[← Cấu Trúc Card Database](CardDatabaseStructure.md)

[← Quản Lý Độ Hiếm](../../UserGuide/Vietnamese/Manager/RarityManager.md)
