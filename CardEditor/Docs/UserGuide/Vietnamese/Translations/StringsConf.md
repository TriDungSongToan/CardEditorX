# Trình Chỉnh Sửa Chuỗi

**Strings Config Editor** được thiết kế nhằm hỗ trợ người dùng quản lý, so sánh và duy trì tính nhất quán giữa các tệp **chuỗi** trong trò chơi.

Khi trò chơi được cập nhật, tệp **chuỗi** gốc có thể được các nhà phát triển chỉnh sửa. Để đảm bảo bản dịch luôn đồng bộ với phiên bản mới nhất của trò chơi, người dùng có thể sử dụng **Strings Config Editor** để so sánh tệp **chuỗi** nguồn đã cập nhật với tệp **chuỗi** hiện có.

Trình chỉnh sửa này giúp xác định các mục **chuỗi** mới được thêm vào, các mục vẫn được giữ nguyên và những mục đã bị xóa. Nhờ đó, người dùng có thể dễ dàng quản lý và cập nhật tệp **chuỗi** mà không cần phải kiểm tra thủ công hàng nghìn dòng.

## Tổng Quan

![Trình Chỉnh Sửa Chuỗi](../../../Images/Vietnamese/Translations/StringsConf.png)

**Trình Chỉnh Sửa Chuỗi** cung cấp giao diện dạng bảng, cho phép người dùng xem, so sánh và chỉnh sửa các mục bản dịch được lưu trữ trong những tệp Strings.conf.

Mỗi ngôn ngữ sẽ có một tệp Strings.conf riêng. Công cụ sử dụng một tệp nguồn (thường là EN-US) làm tài liệu tham chiếu và so sánh với tệp bản dịch tương ứng để xác định những mục cần được kiểm tra hoặc chỉnh sửa.

## 1. Định dạng Tệp

Tệp `Strings.conf` bao gồm nhiều dòng riêng biệt, mỗi dòng tuân theo định dạng sau:

```conf
![type] [ID] [Content]
```

Để thuận tiện cho việc quản lý, các mục chuỗi được sắp xếp thành từng **Section** (phần). Mỗi Section bắt đầu bằng một dòng có ký tự `#` ở đầu. Tất cả các mục hợp lệ nằm sau dòng tiêu đề này sẽ thuộc Section đó cho đến khi gặp một tiêu đề Section khác.

Ví dụ:

```conf
!system 1 Normal Summon
!system 2 Special Summon
!system 3 Flip Summon
!system 4 Normal Summoned
#!system 5 Special Summoned
!system 6 Flip Summoned
!system 7 Activate
!system 10 Remove Counter(s)
#!system 11 Pay LP
!system 12 Remove Material(s)
!system 20 During the Draw Phase.
!system 21 During the Standby Phase.
```

Các mục bắt đầu bằng ký tự `#` sẽ được xem là đã bị vô hiệu hóa (Disabled).

## 2. Tải dữ liệu và So Sánh

1. Nhập đường dẫn đến tệp **Strings.conf** nguồn vào hộp văn bản **Tệp Nguồn**

2. Nhập đường dẫn đến tệp **Strings.conf** dịch vào hộp văn bản **Tệp Dịch**

3. Bấm nút **Hợp Nhất**

- Để biết hướng dẫn về cách nhập đường dẫn tệp hoặc thư mục, hãy xem [Nhập Đường Dẫn](../../../Concepts/Vietnamese/PathInput.md).

Khi tải dữ liệu chuỗi, công cụ sẽ đọc cả **Tệp nguồn** và **Tệp bản dịch** tương ứng.

### Nhận diện mục

Mỗi dòng sẽ được kiểm tra để xác định xem đó là một mục hợp lệ, một mục đã bị vô hiệu hóa, một tiêu đề (Section) hay một dòng không hợp lệ.

Các định dạng sau được nhận diện:

| Định dạng                 | Mô tả              |
|---------------------------|--------------------|
| ![type] [ID] [Content]    | Một mục hợp lệ đang được kích hoạt. |
| #![type] [Any Text]       | Một mục hợp lệ đã bị vô hiệu hóa. |
| #[type] [Any Text]        | Một mục hợp lệ đã bị vô hiệu hóa. |
| #[Any Text]               | Một tiêu đề Section. |

Một chuỗi chỉ được nhận diện là `[type]` hợp lệ nếu nó đã từng xuất hiện với vai trò `type` của một mục hợp lệ khác trước đó.

Những dòng không khớp với bất kỳ định dạng nào được hỗ trợ sẽ được xem là không hợp lệ và bị bỏ qua.

Lưu ý: Các mục bắt đầu bằng ký tự `#` không nhất thiết đều là tiêu đề **Section**. Tùy thuộc vào định dạng và nội dung, chúng có thể là những mục đã bị vô hiệu hóa.

### Phân tích và hợp nhất dữ liệu

**Trình Chỉnh Sửa Chuỗi** sẽ xử lý cả hai tệp và trích xuất những thông tin sau từ mỗi mục hợp lệ:

- **Loại**: Loại của mục.
- **ID**: Mã định danh của mục.
- **Nội dung**: Nội dung văn bản tương ứng với mục.
- **Tắt**: Trạng thái kích hoạt hoặc vô hiệu hóa của mục.

Các mục trong hai tệp được ghép nối với nhau dựa trên sự kết hợp của `[Type]` và `[ID]` làm khóa đối chiếu.

Sau khi đối chiếu, **Trình Chỉnh Sửa Chuỗi** sẽ hiển thị dữ liệu đã hợp nhất trong các cột riêng biệt:

- **Tắt**: Trạng thái bật/tắt của CheckBox lấy từ **Tệp nguồn**. Khi được đánh dấu nghĩa là mục đã bị vô hiệu hóa.
- **Loại**: Loại của mục.
- **ID**: Mã định danh của mục.
- **Nội Dung Nguồn**: Nội dung từ Tệp nguồn.
- **Nội Dung Dịch**: Nội dung từ Tệp bản dịch.
- **Trạng Thái**: Trạng thái bản dịch của mục.

Phương pháp này giúp giữ nguyên các bản dịch hiện có, đồng thời cho phép người dùng so sánh nội dung nguồn và nội dung bản dịch song song, từ đó dễ dàng xác định những mục cần được chú ý hoặc chỉnh sửa.

## 3. Bố cục trình chỉnh sửa

Giao diện của **Trình chỉnh sửa chuỗi** bao gồm hai khu vực chính:

- Danh sách Section (Bảng bên trái): Hiển thị tất cả các Section được tìm thấy trong dữ liệu Strings. Khi chọn một Section, các mục tương ứng thuộc Section đó sẽ được hiển thị trong Lưới Dữ Liệu.

- Lưới Dữ Liệu String (Bảng bên phải): Hiển thị các mục String thuộc Section đang được chọn.

Lưới Dữ Liệu bao gồm các cột sau:

| Cột                   | Mô tả              |
|-----------------------|--------------------|
| Tắt                   | Hộp CheckBox cho biết mục đang được kích hoạt hay vô hiệu hóa. Có thể chỉnh sửa.|
| Loại                  | Hiển thị kiểu của mục chuỗi (ví dụ: system, victory, counter, v.v.). Chỉ đọc, không thể chỉnh sửa. |
| ID                    | Hiển thị mã định danh duy nhất của mục chuỗi. Chỉ đọc, không thể chỉnh sửa. |
| Nội Dung Nguồn        | Hiển thị nội dung gốc được lấy từ Tệp nguồn. Chỉ đọc, không thể chỉnh sửa. |
| Nội Dung Dịch         | Hiển thị nội dung bản dịch được lấy từ Tệp bản dịch. Có thể chỉnh sửa. |
| Trạng Thái            | Cho biết trạng thái hiện tại của mục bản dịch. Mỗi trạng thái được biểu thị bằng một màu sắc riêng. |

## 4. Trạng thái Strings

Mỗi mục Strings sẽ được gán một trong các trạng thái sau:

| Trạng thái    | Màu sắc  | Mô tả             |
|---------------|----------|-------------------|
| Translated    | Lục      | Mục đã có bản dịch và không cần thực hiện thêm thao tác nào.|
| UnTranslated  | Cam      | Mục chưa có bản dịch và cần được dịch.|
| Deleted       | Đỏ       | Mục vẫn tồn tại trong TệpBản Dịch nhưng không còn xuất hiện trong Tệp Nguồn.|
| New           | Lam      | Mục mới được thêm vào Tệp nguồn và cần được dịch.|

**Quan trọng:** Các mục có màu **Lục** (Đã dịch) được xem là đã hoàn tất. Tất cả các mục hiển thị bằng những màu sắc khác đều cần được chú ý và nên được kiểm tra hoặc xử lý tương ứng.

## 5. Lưu tệp

Theo mặc định, công cụ sẽ lưu nội dung hiện tại vào Tệp bản dịch. Tệp nguồn chỉ được sử dụng để tham chiếu và sẽ không bị chỉnh sửa.

Để lưu nội dung bản dịch thành một tệp mới, hãy sử dụng chức năng Save As (Lưu thành tệp mới) theo một trong hai cách sau:

- Chọn `File` → `Save As` trên thanh menu.
- Sử dụng tổ hợp phím `Ctrl` + `Shift` + `S`.

---

[Trình Chỉnh Sửa Bản Dịch →](../Translations/TranslationConf.md)

Tiếp theo:

[Quản Lý Độ Hiếm →](../Manager/RarityManager.md)

[Quản Lý Điểm Genesys →](../Manager/GenesysManager.md)

Trước đó:

[← Chỉnh Sửa Bộ Bài](../Windows/DeckEditor.md)

[← Hường Dẫn Bắt Đầu](../GettingStarted.md)
