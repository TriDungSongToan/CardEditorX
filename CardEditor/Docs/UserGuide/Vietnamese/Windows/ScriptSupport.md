# Hỗ Trợ Tập Lệnh

**Script Support** là một thư viện tham khảo được thiết kế nhằm giúp người dùng truy cập và tìm hiểu thông tin về Card, Card Script, Scrapi Books và các tài nguyên khác liên quan đến Yu-Gi-Oh! Card Game Engine.

Để xem hướng dẫn thiết lập và xây dựng dự án, xem [Hỗ Trợ Tập Lệnh README](../../../../../ScriptSupport/README.md).

Để xem hướng dẫn đầy đủ về các tính năng và cấu hình, xem [Hướng dẫn sử dụng Hỗ Trợ Tập Lệnh](../../../../../ScriptSupport/Docs/UserGuide/Vietnamese/GettingStarted.md).

## Tổng Quan

![Hỗ Trợ Tập Lệnh](../../../Images/Vietnamese/Windows/ScriptSupport/ScriptSupport.png)

Script Support hỗ trợ hai chế độ hoạt động:

- Chế độ độc lập: Chạy Script Support như một ứng dụng riêng biệt.
- Chế độ nhúng: Truy cập Script Support dưới dạng một module được tích hợp bên trong CardEditorX.

Cả hai chế độ đều cung cấp quyền truy cập vào cùng một nguồn tài nguyên tham khảo và các chức năng tương tự nhau, cho phép người dùng lựa chọn môi trường làm việc phù hợp nhất với quy trình sử dụng của mình.

## Chế độ Nhúng

Script Support có thể được truy cập trực tiếp từ CardEditorX thông qua Chế độ Nhúng.

Để mở Script Support, điều hướng tới:

```
Menu → Cửa Sổ → Hỗ Trợ Tập Lệnh
```

Script Support sẽ xuất hiện dưới dạng một cửa sổ nổi bên trong cửa sổ chính của CardEditorX. Điều này cho phép người dùng sử dụng các tính năng của Script Support mà không cần rời khỏi ứng dụng chính.

## Khắc phục sự cố

CardEditorX và Script Support được xây dựng trên hai môi trường thực thi .NET khác nhau:

- CardEditorX sử dụng .NET Framework 4.8.1.
- Script Support sử dụng .NET 8.

Khi Script Support chạy ở chế độ Chế độ Nhúng, việc tích hợp các thành phần được xây dựng trên hai môi trường thực thi khác nhau này, **về mặt lý thuyết**, có thể gây ra một số vấn đề liên quan đến tương tác giao diện người dùng.

Các vấn đề tiềm ẩn có thể bao gồm:

- Quản lý tiêu điểm (Focus Management): Tiêu điểm cửa sổ có thể hoạt động không như mong đợi khi chuyển đổi giữa Script Support và CardEditorX.

- Nhập liệu bằng bàn phím (Keyboard Input): Các sự kiện bàn phím có thể không được xử lý hoặc chuyển tiếp đúng như mong đợi.

- Tương tác bằng chuột (Mouse Input): Các thao tác chuột có thể hoạt động bất thường bên trong giao diện được tích hợp.

- Tương tác với cửa sổ (Window Interaction): Có thể xảy ra hành vi không mong muốn khi kích hoạt hoặc tương tác với cửa sổ được nhúng.

Những vấn đề tiềm ẩn này đã được xem xét và xử lý cẩn thận trong quá trình phát triển cũng như kiểm thử. Trong phiên bản triển khai hiện tại, chưa ghi nhận trường hợp nào gặp phải các vấn đề kể trên.

Nếu bạn gặp phải hành vi bất thường khi sử dụng Embedded Mode, vui lòng báo cáo sự cố kèm theo các bước cụ thể để có thể tái hiện lỗi.

---

Trước đó:

[← Soạn Thảo Mã](./CodeEditor.md)

[← Hướng Dẫn Bắt Đầu](../GettingStarted.md)
