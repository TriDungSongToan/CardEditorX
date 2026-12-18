# Kho Lưu Trữ Thẻ

CardEditorX cho phép người dùng mở các tệp lưu trữ nén sử dụng định dạng ZIP, bất kể phần mở rộng của tệp là gì (ví dụ: `.ypk`, `.zip` hoặc các phần mở rộng khác).

Sau khi mở, ứng dụng hiển thị danh sách các mục (entry) bên trong tệp, cho phép người dùng trực tiếp xem, chỉnh sửa, lưu và tìm kiếm/tra cứu các mục mà không cần giải nén hoặc nén lại thủ công.

## Tổng Quan

![Archive](../../../../../Images/Vietnamese/File/Open/Archive/Archive.png)

Chức năng **Kho Lưu Trữ Thẻ** cung cấp giao diện làm việc tập trung, cho phép người dùng quản lý các mục bên trong tệp lưu trữ.

Các mục được tự động nhận diện và phân loại theo nhóm dữ liệu dựa trên phần mở rộng. Người dùng có thể tìm kiếm, xem và thực hiện các thao tác tương ứng với từng loại mục ngay trên giao diện.

## Mở một Kho Lưu Trữ Thẻ

Để bắt đầu làm việc với gói dữ liệu Thẻ, mở một tệp Kho Lưu Trữ Thẻ được hỗ trợ bằng một trong những cách sau:

>Nếu bạn đã đăng ký [Khóa Đăng Ký Windows](../../../Registry/Registry.md), bạn có thể mở một tệp Kho Lưu Trữ Thẻ bằng một trong những cách sau:

- Nhấp chuột phải vào một tệp Kho Lưu Trữ Thẻ (`*.ypk`, `*.zip`) và chọn `Open With`, sau đó chọn `CardEditorX`.
- Mở `CardEditorX` và chọn `Tệp` → `Mở` → `Kho Lưu Trữ Thẻ` và chọn một tệp Kho Lưu Trữ Thẻ.
- Mở `CardEditorX` và nhấn tổ hợp phím `Ctrl + O + A`.

>Nếu bạn **CHƯA** đăng ký [Khóa Đăng Ký Windows](../../../Registry/Registry.md), bạn chỉ có thể mở tệp Kho Lưu Trữ Thẻ bằng các cách sau:

- Mở `CardEditorX` và chọn `Tệp` → `Mở` → `Kho Lưu Trữ Thẻ` và chọn một tệp Kho Lưu Trữ Thẻ.
- Mở `CardEditorX` và nhấn tổ hợp phím `Ctrl + O + A`.

## Giao diện làm việc chính

Giao diện làm việc chính của chức năng **Kho Lưu Trữ Thẻ** bao gồm hai khu vực:

### 1. Khu vực chọn tệp lưu trữ

Nằm ở hàng trên của giao diện, bao gồm:

- Hộp văn bản **Kho Lưu Trữ Thẻ**: Hiển thị đường dẫn đến tệp lưu trữ.
- Nút **Tải**: Thực hiện đọc và tải nội dung tệp đã chọn.

Sau khi tải thành công, ứng dụng sẽ phân tích nội dung tệp và phân loại các mục theo từng nhóm dữ liệu được hỗ trợ.

### 2. Khu vực danh sách Mục

Nằm ở hàng dưới của giao diện, chia thành các Tab để hiển thị danh sách các mục hợp lệ trong tệp lưu trữ.

Các mục được tự động phân loại thành bốn nhóm tương ứng với bốn TabItem:

- **Card Database:** Hiển thị các mục Cơ Sở Dữ Liệu Thẻ có phần mở rộng thuộc một trong các định dạng sau:

`.db`, `.cdb`, `.bytes`, `.sqlite`, `.xlsx`, `.xlsm`, `.xltx`, `.xltm`, `.ceds`, `.json`

- **Card Script:** Hiển thị các mục Tập Lệnh Thẻ có phần mở rộng thuộc một trong các định dạng sau:

`.lua`, `.txt`, `.md`, `.log`, `.yml`, `.conf`

- **Deck:** Hiển thị các mục Bộ Bài có phần mở rộng thuộc một trong các định dạng sau:

`.ydk`

- **BanList:** Hiển thị các mục Danh Sách Cấm có phần mở rộng thuộc một trong các định dạng sau:

`.lflist.conf`

**Quy tắc phân loại Mục**

CardEditorX chỉ hiển thị các mục hợp lệ thuộc các nhóm dữ liệu được hỗ trợ.

- Mục có phần mở rộng phù hợp sẽ được phân loại và hiển thị trong TabItem tương ứng.
- Mục không thuộc bất kỳ nhóm dữ liệu được hỗ trợ nào được xem là không hợp lệ và sẽ bị bỏ qua.
- Mục không chứa dữ liệu (có nội dung rỗng) được xem là Thư Mục và cũng sẽ bị bỏ qua.

### 3. Tìm kiếm và lọc các Mục

Mỗi TabItem cung cấp chức năng tìm kiếm và lọc các Mục độc lập theo tên.

Chức năng tìm kiếm hỗ trợ khớp một phần tên (Partial Match) và không phân biệt chữ hoa, chữ thường (Case-insensitive). Người dùng không cần nhập chính xác toàn bộ tên Mục để tìm kiếm.

Từ khóa tìm kiếm sẽ tự động loại bỏ khoảng trắng ở đầu và cuối. Khi từ khóa trống, toàn bộ các Mục hợp lệ thuộc nhóm tương ứng sẽ được hiển thị.

Kết quả tìm kiếm được cập nhật mỗi khi từ khóa thay đổi. Việc tìm kiếm tại một TabItem không ảnh hưởng đến danh sách hiển thị ở các TabItem khác.

## Thao tác với các mục

Sau khi tải thành công tệp Kho Lưu Trữ Thẻ, người dùng có thể lựa chọn một hoặc nhiều Mục để mở và làm việc trên giao diện chính của CardEditorX.

1. Chọn Mục

- Trong cửa sổ **Kho Lưu Trữ Thẻ**, chọn TabItem tương ứng với loại dữ liệu cần mở.
- Tìm và chọn Mục mong muốn trong danh sách.

CardEditorX hỗ trợ lựa chọn nhiều Mục cùng lúc bằng các thao tác sau:

- `Ctrl` + `Click`: Chọn hoặc bỏ chọn từng Mục riêng lẻ.
- `Shift` + `Click`: Chọn một nhóm Mục liên tiếp trong danh sách.

2. Mở Mục

Sau khi hoàn tất việc lựa chọn, nhấn nút **Mở** trong cửa sổ **Kho Lưu Trữ Thẻ**.
CardEditorX sẽ mở các Mục đã chọn thành các Tab tương ứng trên giao diện chính.

Mỗi Mục được mở trong một Tab riêng biệt và sử dụng trình chỉnh sửa tương ứng với loại dữ liệu.

**Xử lý Mục đã được mở**

Nếu Mục được chọn đã tồn tại trên MainWindow, CardEditorX sẽ không tạo thêm Tab mới:

- Nếu Tab đang được chọn chính là Mục đó, ứng dụng giữ nguyên trạng thái hiện tại.
- Nếu Tab đang được chọn không phải là Mục đó, ứng dụng chuyển đến Tab chứa Mục đã được mở trước đó.

**Tiếp tục mở các Mục khác**

Sau khi nhấn **Mở**, cửa sổ **Kho Lưu Trữ Thẻ** vẫn được giữ mở. Người dùng có thể tiếp tục lựa chọn và mở các Mục khác mà không cần mở lại cửa sổ này.

Nếu một Mục không thể mở, CardEditorX vẫn tiếp tục xử lý các Mục còn lại trong danh sách đã chọn.

---

Tiếp theo:

[Chỉnh Sửa Hình Ảnh →](../../../Windows/ImageEditor.md)

Trước đó:

[← Cấu Hình](../../../Settings/Configuration.md)

[← Hướng Dẫn Bắt Đầu](../../../GettingStarted.md)
