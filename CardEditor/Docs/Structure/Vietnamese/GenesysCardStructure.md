# Cấu trúc Genesys Card

Tài liệu này mô tả cấu trúc dữ liệu Genesys Card được hỗ trợ bởi CardEditorX, cũng như các định dạng tệp có sẵn để lưu trữ và trao đổi dữ liệu Genesys Point.

**Genesys Manager** là một module quản lý dữ liệu điểm Genesys của Card trong CardEditorX. Module này cho phép người dùng quản lý giá trị Điểm Genesys được gán cho từng Card riêng.

## Genesys Card Database

Genesys Card Database là một cơ sở dữ liệu SQLite, bao gồm một bảng duy nhất có tên là `GenesysCard`.

### Bảng: `GenesysCard`

| Cột       | Kiểu Dữ Liệu | Ràng buộc     | Mô tả                          |
|-----------|--------------|---------------|--------------------------------|
| `id`      | `INTEGER`    | `PRIMARY KEY` | Mã định danh duy nhất.         |
| `name`    | `TEXT`       | Optional      | Tên Card                       |
| `point`   | `INTEGER`    | `NOT NULL`    | Giá trị Genesys Point của Card |

### Ghi chú

- Mỗi bản ghi đại diện cho một thẻ và giá trị Genesys Point tương ứng của Card đó.
- Trường `name` là không bắt buộc, có thể để trống.
- Trường `point` là trường bắt buộc và lưu trữ giá trị Genesys Point của Card dưới dạng số nguyên.

---

Tiếp theo:

[Cấu trúc Rarity Card →](./RarityCardStructure.md)

Trở lại:

[← Quản Lý Điểm Genesys](../../UserGuide/Vietnamese/Manager/GenesysManager.md)
