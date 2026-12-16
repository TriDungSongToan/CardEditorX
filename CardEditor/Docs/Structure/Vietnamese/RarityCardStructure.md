# Cấu trúc Rarity Card

Tài liệu này mô tả cấu trúc dữ liệu **Rarity Card** được hỗ trợ bởi CardEditorX, cũng như các định dạng tệp có sẵn để lưu trữ và trao đổi dữ liệu Rarity Card.

**Rarity Manager** là một module quản lý dữ liệu Độ hiếm của Card trong CardEditorX. Module này được thiết kế để tải, xử lý, lưu trữ và trao đổi dữ liệu độ hiếm của Card bằng các định dạng [Card Database](../../Concepts/Vietnamese/CardData.md#card-database) được hỗ trợ.

Rarity Manager hỗ trợ hai loại nguồn dữ liệu:

- [Card Rarity Database](#rarity-card-database): Một cấu trúc dữ liệu chuyên biệt được thiết kế dành riêng cho **Rarity Manager**, bao gồm thông tin thẻ bài (ID, Name) và dữ liệu về độ hiếm của chúng.

- [Card Database](../../Concepts/Vietnamese/CardData.md#card-database): Cấu trúc Cơ Sở Dữ Liệu Thẻ tương thích với CardEditorX. Các tệp này chỉ cần cung cấp Card ID và Card Name của mỗi Card. Để biết thêm chi tiết, tham khảo [Cấu Trúc Card Database](CardDatabaseStructure.md).

<a id="rarity-card-database"></a>
## Rarity Card Database

Rarity Card Database là một cơ sở dữ liệu SQLite, chứa một bảng duy nhất có tên là `RareCard`.

Bảng: `RareCard`

| Tên cột   | Kiểu dữ liệu | Ràng buộc   | Mô tả                       |
|-----------|--------------|-------------|-----------------------------|
| id        | INTEGER      | PRIMARY KEY | Mã định danh duy nhất.      |
| name      | TEXT         | Không có    | Tên card.                   |
| rare      | INTEGER      | NOT NULL    | Giá trị độ hiếm của Card.   |

### Các cờ bit độ hiếm

Cột	`rare` lưu trữ dữ liệu độ hiếm dưới dạng cờ bit (bit flag), trong đó mỗi bit đại diện cho một cấp độ hiếm.

Một thẻ bài có thể sở hữu nhiều cấp độ hiếm cùng lúc bằng cách kết hợp các giá trị cờ bit tương ứng thông qua phép toán OR trên bit (Bitwise OR).

Mỗi cấp độ hiếm được gán một vị trí bit duy nhất và giá trị cờ bit của nó được tính theo công thức: 2<sup>Code</sup>.

Ví dụ:

| Độ hiếm    | Giá trị cờ bit | Biểu diễn nhị phân |
|------------|---------------:|-------------------:|
| Thường     | 1              | 001                |
| Hiếm       | 2              | 010                |
| Siêu Hiếm  | 4              | 100                |

Nếu rare = 5, biểu diễn nhị phân của nó là 101, điều này có nghĩa là thẻ bài sở hữu đồng thời hai cấp độ hiếm `Super Rare` và `Normal`

Để biết thêm thông tin về cấu trúc Rarity List và các mã (Code) được gán cho từng cấp độ hiếm, tham khảo [Cấu trúc Rarity List](RarityListStructure.md).

---

Tiếp theo: 

[Cấu trúc Genesys Card →](./GenesysCardStructure.md)

[Cấu trúc Rarity List →](./RarityListStructure.md)

Trở lại:

[← Cấu Trúc Card Database](RarityListStructure.md)

[← Quản Lý Độ Hiếm](../../UserGuide/Vietnamese/Manager/RarityManager.md)
