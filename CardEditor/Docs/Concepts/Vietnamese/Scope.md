# Phạm vi

## Tổng quan

**Phạm vi** xác định những item nào sẽ bị ảnh hưởng khi một thao tác được thực thi.

CardEditorX cung cấp các tùy chọn Phạm vi, cho phép người dùng kiểm soát phạm vi item được xử lý mà không cần phải tự chọn hoặc lọc item trước đó.

Phạm vi được xác định dựa trên các tập hợp Item do **Editor** đang hoạt động quản lý.

## Các phạm vi khả dụng

CardEditorX cung cấp ba tùy chọn **Scope**:

| Phạm vi               | Mô tả          |
|-----------------------|----------------|
| **Các Thẻ đã chọn**   | Xử lý tất cả các item hiện đang được chọn trong Lưới Dữ Liệu. |
| **Các Thẻ hiển thị**  | Xử lý tất cả các item hiện đang được hiển thị trong Lưới Dữ Liệu. |
| **Toàn bộ Thẻ**       | Xử lý tất cả các item được lưu trữ trong Item List của Editor đang hoạt động. |

Mỗi **Editor** duy trì Item List riêng của mình. Các thao tác làm việc với Item List sẽ sử dụng tập hợp dữ liệu thuộc về Editor đang hoạt động.

<a id="selected-cards"></a>
### Các Thẻ đã chọn

**Các Thẻ đã chọn** đề cập đến tất cả các item hiện đang được chọn trong Lưới Dữ Liệu.

Tập hợp này chỉ chứa những item đã được chọn, bất kể có bao nhiêu item khác đang được hiển thị.

<a id="found-cards"></a>
### Các Thẻ hiển thị

**Các Thẻ hiển thị** đề cập đến tất cả các item hiện đang được hiển thị trong Lưới Dữ Liệu.

Nội dung của tập hợp này phụ thuộc vào điều kiện lọc hiện tại:

- Khi không có bộ lọc nào được áp dụng, **Các Thẻ hiển thị** chứa toàn bộ item trong Item List.
- Khi có bộ lọc được áp dụng, **Các Thẻ hiển thị** chỉ chứa những item thỏa mãn điều kiện lọc.

<a id="all-cards"></a>
### Toàn bộ Thẻ

**Toàn bộ Thẻ** đề cập đến toàn bộ item hiện đang được lưu trữ trong Item List của **Editor** đang hoạt động.

Tập hợp này độc lập với bộ lọc và lựa chọn hiện tại. Những item không được hiển thị trong Lưới Dữ Liệu vẫn được tính vào tập hợp này.

---

Trở lại:

[← Tạo hình ảnh](../../UserGuide/Vietnamese/Card/CreateImage/CreateImage.md)

[← Chỉnh Sửa Items](../../UserGuide/Vietnamese/Data/ItemEditor/ItemEditor.md)

[← Quản Lý Độ Hiếm](../../UserGuide/Vietnamese/Manager/RarityManager.md)

[← Quản Lý Điểm Genesys](../../UserGuide/Vietnamese/Manager/GenesysManager.md)
