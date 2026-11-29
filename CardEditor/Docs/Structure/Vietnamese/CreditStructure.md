# Cấu trúc Credit Database

Credit Database là cơ sở dữ liệu lưu trữ các mục Credit có thể tái sử dụng trong tính năng Quản lý ghi công.

Credit Database được lưu trữ trong một tệp riêng, được tạo bên trong thư mục CardEditor.

## Credit Entry

Mỗi mục Credit đại diện cho một nội dung ghi nhận đóng góp có thể được áp dụng vào phần `Desc` của các Card.

Một mục Credit bao gồm các trường dữ liệu sau:

| Trường              | Mô tả                |
|---------------------|----------------------|
| **ID**              | Mã định danh duy nhất của mục Credit. |
| **Credit Name**     | Tên dùng để nhận diện mục Credit. |
| **Credit Header**   | Nội dung đánh dấu vị trí bắt đầu của Credit được áp dụng. |
| **Credit Footer**   | Nội dung tùy chọn đánh dấu vị trí kết thúc của Credit được áp dụng. |
| **Credit Desc**     | Nội dung ghi nhận đóng góp được đưa vào Credit. |

## Credit Fields

### Credit Header

Nội dung đánh dấu vị trí bắt đầu của Credit trong `Card Desc`.

Ứng dụng sử dụng **Credit Header** để xác định vị trí và nhận diện Credit đã được áp dụng.

### Credit Footer

Nội dung tùy chọn đánh dấu vị trí kết thúc của **Credit** trong `Card Desc`.

Khi được chỉ định, **Credit Footer** xác định giới hạn kết thúc của vùng Credit.

Khi không được chỉ định, vùng Credit kéo dài từ **Credit Header** đến cuối `Card Desc`.

### Credit Desc

Nội dung ghi nhận đóng góp được chèn vào giữa **Credit Header** và **Credit Footer** (nếu có) khi Credit được áp dụng.

## Credit Structure

Một Credit được áp dụng vào `Card Desc` theo cấu trúc sau:

Khi có **Credit Footer**:

```text
[Credit Header]
Credit Desc
[Credit Footer]
```

Khi không có **Credit Footer**:

```text
[Credit Header]
Credit Desc
```

**Credit Header** và **Credit Footer** đóng vai trò là các dấu mốc để ứng dụng nhận diện vùng nội dung Credit.

## Credit Constraints

Các quy tắc và giới hạn của Credit Database:

- Mỗi Credit phải có một ID duy nhất.
- **Credit Header** được sử dụng để nhận diện Credit trong `Card Desc`.
- **Credit Footer** là trường tùy chọn.
- Khi không có **Credit Footer**, vùng Credit được xác định kéo dài đến cuối `Card Desc`.
- Mỗi Card chỉ có thể chứa một Credit được áp dụng tại một thời điểm.

---

Trở lại:

[← Chỉnh Sửa Items](../../UserGuide/Vietnamese/Data/ItemEditor/ItemEditor.md)

