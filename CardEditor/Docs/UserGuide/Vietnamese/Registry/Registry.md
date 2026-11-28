# Khóa Đăng Ký

## Tổng quan

CardEditorX có thể tích hợp với Windows File Explorer thông qua việc đăng ký các định dạng tệp được hỗ trợ.

Sau khi đăng ký, các tệp được hỗ trợ có thể được mở trực tiếp bằng CardEditorX hoặc được lựa chọn từ menu **Open with**.

### Các định dạng tệp được hỗ trợ

| Định dạng tệp | Integration                  |
|---------------|------------------------------|
| `.ypk`        | Double click / Mở trực tiếp  |
| `.cdb`        | Double click / Mở trực tiếp  |
| `.ceds`       | Double click / Mở trực tiếp  |
| `.lua`        | Double click / Mở trực tiếp  |
| `.ydk`        | Double click / Mở trực tiếp  |
| `.zip`        | Open with                    |
| `.db`         | Open with                    |
| `.bytes`      | Open with                    |
| `.sqlite`     | Open with                    |
| `.xlsx`       | Open with                    |
| `.txt`        | Open with                    |
| `.md`         | Open with                    |
| `.log`        | Open with                    |
| `.yml`        | Open with                    |
| `.conf`       | Open with                    |

> **Lưu ý**
>
> Các tệp được liệt kê với tùy chọn **Double click** / **Mở trực tiếp** có thể được liên kết với CardEditorX để mở trực tiếp từ Windows File Explorer.
>
> Các tệp được liệt kê với tùy chọn **Open with** chỉ được thêm vào danh sách Open with của Windows. CardEditorX sẽ không tự động trở thành ứng dụng mặc định để mở các định dạng tệp này.
---

## Đăng Ký CardEditorX

Việc đăng ký CardEditorX sẽ thêm các định dạng tệp được hỗ trợ vào Windows File Explorer.

### Bước 1: Tạo tệp Registry

Trong giao diện cửa sổ chính, nhấp vào:

```text
Giúp Đỡ -> Registry -> Register Registry
```

Chọn vị trí lưu tệp Registry, sau đó nhấp vào Lưu.
CardEditorX sẽ tạo một tệp `.reg` tại vị trí đã chọn.

### Step 2: Nhập tệp Registry

Tìm đến tệp `.reg` đã được tạo ở Bước 1 và nhấp đúp vào tệp đó.

Windows sẽ hiển thị thông báo xác nhận bảo mật. Chọn `Yes` để cho phép Windows thêm thông tin Registry.

Sau khi tệp Registry được nhập thành công, CardEditorX sẽ được đăng ký với Windows.

Lưu ý: Bạn chỉ cần nhập tệp `.reg` đã tạo một lần duy nhất. Sau khi đăng ký thành công, bạn có thể xóa tệp `.reg` này.

## Hủy đăng ký CardEditorX

Để xóa các liên kết định dạng tệp của CardEditor X khỏi Windows, hãy sử dụng tùy chọn Unregister Registry tại:

```text
Giúp Đỡ -> Registry -> Unregister Registry
```

Thao tác này sẽ xóa các thiết lập liên kết định dạng tệp được tạo bởi CardEditorX.

Việc hủy đăng ký CardEditorX không đồng nghĩa với việc gỡ cài đặt hoặc xóa ứng dụng.

---

Trước đó:

[← Hướng Dẫn Bắt Đầu](../GettingStarted.md)

[← Chỉnh Sửa Dữ Liệu](../Windows/DataEditor.md)

[← Chỉnh Sửa Dữ Liệu Omega](../Windows/OmegaDataEditor.md)

[← Soạn Thảo Mã](../Windows/CodeEditor.md)

[← Chỉnh Sửa BanList](../Windows/BanListEditor.md)

[← Chỉnh Sửa Bộ Bài](../Windows/DeckEditor.md)
