# Trình Chỉnh Sửa Bản Dịch

**Translation Config Editor** được thiết kế để giúp người dùng quản lý, so sánh và duy trì tính nhất quán giữa các tệp bản dịch trong trò chơi.

Khi trò chơi được cập nhật, tệp **bản dịch** gốc có thể được các nhà phát triển chỉnh sửa. Để đảm bảo bản dịch luôn đồng bộ với phiên bản mới nhất của trò chơi, người dùng có thể sử dụng **Translation Config Editor** để so sánh tệp **bản dịch** nguồn đã cập nhật với tệp **bản dịch** hiện có.

Trình chỉnh sửa này giúp xác định các mục **Bản Dịch** mới được thêm vào, các mục vẫn được giữ nguyên và những mục đã bị xóa. Nhờ đó, người dùng có thể dễ dàng quản lý và cập nhật tệp **Bản Dịch** mà không cần phải kiểm tra thủ công hàng nghìn dòng.

## Tổng quan

![Translation Config Editor](../../../Images/Vietnamese/Translations/TranslationConf.png)

**Translation Config Editor** cung cấp giao diện dạng bảng, cho phép người dùng xem, so sánh và chỉnh sửa các mục bản dịch được lưu trong những tệp Translation.conf.

Mỗi ngôn ngữ sẽ có một tệp Translation.conf riêng. Trình chỉnh sửa sử dụng một tệp nguồn (thường là EN-US) làm cơ sở tham chiếu, sau đó so sánh với tệp bản dịch tương ứng để xác định những mục cần được xem xét và cập nhật.

## 1. Định dạng tệp

Tệp Translation.conf bao gồm nhiều dòng riêng biệt, mỗi dòng tuân theo định dạng sau:

```conf
[Nội dung gốc]->[Nội dung đã dịch]
```

Để thuận tiện cho việc quản lý, các mục bản dịch được sắp xếp thành từng Section (nhóm).

Ví dụ:

```conf

# Adventures / Duel Expedition
Add one bundle to your run collection, then refine your deck.->Add one bundle to your run collection, then refine your deck.
Add WATER and FIRE allies with their matching Fusion Monsters.->Add WATER and FIRE allies with their matching Fusion Monsters.

# Adventures / Hub and campaigns
Adventure content is missing.->Adventure content is missing.
All Solo Gates are now completed.->All Solo Gates are now completed.

```

## 2. Tải dữ liệu và So Sánh

1. Nhập đường dẫn đến tệp **Strings.conf** nguồn vào hộp văn bản **Tệp Nguồn**

2. Nhập đường dẫn đến tệp **Strings.conf** dịch vào hộp văn bản **Tệp Dịch**

3. Bấm nút **Hợp Nhất**

- Để biết hướng dẫn về cách nhập đường dẫn tệp hoặc thư mục, hãy xem [Nhập Đường Dẫn](../../../Concepts/Vietnamese/PathInput.md).

Khi tải dữ liệu bản dịch, trình chỉnh sửa sẽ đọc lần lượt từng dòng trong cả **Tệp nguồn** và **Tệp bản dịch** tương ứng.

Mỗi mục hợp lệ sẽ được chia thành hai phần bằng dấu phân cách `->`:

- **Phần bên trái:** Nội dung gốc, được sử dụng làm khóa để đối chiếu các mục giữa hai tệp.

- **Phần bên phải:** Nội dung tương ứng với Nội dung gốc, được sử dụng làm **Nội dung nguồn** hoặc **Nội dung bản dịch**, tùy thuộc vào tệp đang được đọc.

Trình chỉnh sửa trích xuất dữ liệu từ mỗi tệp như sau:

- Tệp nguồn:

  - **Nội Dung Gốc:** Văn bản nằm bên trái dấu phân cách `->`
  - **Nội Dung Nguồn:** Văn bản nằm bên phải dấu phân cách `->`

- Tệp bản dịch:

  - **Nội Dung Dịch:** Văn bản nằm bên phải dấu phân cách `->`

Sau đó, trình chỉnh sửa kết hợp dữ liệu đã trích xuất bằng cách đối chiếu các mục dựa trên **Nội Dung Gốc**.

Cơ chế này cho phép giữ lại những bản dịch hiện có, đồng thời hiển thị nội dung nguồn mới nhất và xác định các mục đã được thêm mới, chỉnh sửa hoặc xóa bỏ.

## 3. Bố cục trình chỉnh sửa

Giao diện trình chỉnh sửa bao gồm hai khu vực chính:

- Danh sách Section (Bảng bên trái): Hiển thị tất cả các Section được tìm thấy trong dữ liệu Translation. Khi chọn một Section, các mục tương ứng thuộc Section đó sẽ được hiển thị trong Lưới Dữ Liệu.

- Lưới Dữ Liệu Translation (Bảng bên phải): Hiển thị các mục Translation thuộc Section đang được chọn.

Lưới Dữ Liệu bao gồm các cột sau:

| Cột                | Mô tả              |
|--------------------|--------------------|
| Nội Dung Gốc       | Khóa dùng để đối chiếu các mục giữa **Tệp nguồn** và **Tệp bản dịch**. Chỉ đọc, không thể chỉnh sửa. |
| Nội Dung Nguồn     | Văn bản gốc do nhà phát triển cung cấp trong Tệp nguồn. Chỉ đọc, không thể chỉnh sửa. |
| Nội Dung Dịch      | Văn bản dịch được lấy từ Tệp bản dịch. Có thể chỉnh sửa.|
| Trạng Thái         | Cho biết trạng thái hiện tại của mục bản dịch. Mỗi trạng thái được biểu thị bằng một màu sắc riêng. |

## 4. Trạng thái Translation

Mỗi mục bản dịch sẽ được gán một trong các trạng thái sau:

| Trạng thái    | Màu sắc  | Mô tả             |
|---------------|----------|-------------------|
| Translated    | Lục      | Mục đã có bản dịch và không cần thực hiện thêm thao tác nào.|
| UnTranslated  | Cam      | Mục chưa có bản dịch và cần được dịch.|
| Deleted       | Đỏ       | Mục vẫn tồn tại trong TệpBản Dịch nhưng không còn xuất hiện trong Tệp Nguồn.|
| New           | Lam      | Mục mới được thêm vào Tệp nguồn và cần được dịch.|

**Quan trọng:** Các mục có màu **Lục** (Translated – Đã dịch) được xem là đã hoàn tất. Tất cả các mục hiển thị bằng những màu sắc khác đều cần được chú ý và nên được kiểm tra hoặc xử lý tương ứng.

## 5. Lưu tệp

Theo mặc định, công cụ sẽ lưu nội dung hiện tại vào Tệp bản dịch. Tệp nguồn chỉ được sử dụng để tham chiếu và sẽ không bị chỉnh sửa.

Để lưu nội dung bản dịch thành một tệp mới, hãy sử dụng chức năng Save As (Lưu thành tệp mới) theo một trong hai cách sau:

- Chọn `File` → `Save As` trên thanh menu.
- Sử dụng tổ hợp phím `Ctrl` + `Shift` + `S`.

---

[Trình Chỉnh Sửa Chuỗi →](../Translations/StringsConf.md)

Tiếp theo:

[Quản Lý Độ Hiếm →](../Manager/RarityManager.md)

[Quản Lý Điểm Genesys →](../Manager/GenesysManager.md)

Trước đó:

[← Chỉnh Sửa Bộ Bài](../Windows/DeckEditor.md)

[← Hường Dẫn Bắt Đầu](../GettingStarted.md)
