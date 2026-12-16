# Tạo hình ảnh

## 1. Tổng Quan

![Create Image](../../../../Images/Vietnamese/Card/CreateImage/CreateImage.png)

**Create Image** là tính năng tạo hình ảnh hàng loạt, tự động tạo các tệp hình ảnh cho các Card nằm trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) của Tab hiện tại.

Tính năng này chỉ khả dụng trong **DataEditor** và **OmegaDataEditor**. Nó sử dụng dữ liệu từ [Card Database](../../../../Concepts/Vietnamese/CardData.md#card-database) cùng với các tệp hình ảnh Artwork bên ngoài để tự động tạo hình ảnh cho nhiều Card, dựa trên [Phạm Vi](../../../../Concepts/Vietnamese/Scope.md) được lựa chọn.

**Create Image** dựa vào thông tin được lưu trữ trong [Card Database](../../../../Concepts/Vietnamese/CardData.md#card-database) để xác định nội dung và diện mạo của hình ảnh được tạo ra.
[Card Database](../../../../Concepts/Vietnamese/CardData.md#card-database) đã được mở rộng mã hóa để hỗ trợ thêm các dữ liệu và trạng thái của Card ngoài những thông số kỹ thuật ban đầu của OCG-Core, bao gồm cả giá trị DEF và Level dành cho Link Monster.

Những phần mở rộng này là các quyết định có chủ đích trong thiết kế, nhằm mang lại sự linh hoạt hơn trong việc quản lý dữ liệu Card và tạo hình ảnh. Chúng không nhằm mục đích định nghĩa lại hoặc thay thế các thông số kỹ thuật chính thức của Card do Konami thiết lập.

Tuy nhiên, không phải mọi trạng thái của Yu-Gi-Oh! Card đều có thể được biểu diễn trong [Card Database](../../../../Concepts/Vietnamese/CardData.md#card-database).
Vì vậy, những loại Card đặc biệt không thể được định nghĩa trong [Card Database](../../../../Concepts/Vietnamese/CardData.md#card-database) sẽ nằm ngoài phạm vi hỗ trợ của tính năng này.

# Lưu Ý Quan Trọng

**CardEditorX** tuân theo các quyết định thiết kế riêng về cách biểu diễn dữ liệu Card và tạo hình ảnh Card. Cụ thể, mặc dù các quy chuẩn chính thức của Yu-Gi-Oh! không gán chỉ số DEF hay Level cho các Card Link Monster, CardEditorX vẫn cho phép người dùng thiết lập các giá trị này để sử dụng trong quá trình tạo hình ảnh.

Đây là một lựa chọn thiết kế có chủ đích, không phải do hiểu lầm hay cố ý thay đổi các quy chuẩn thẻ bài chính thức từ phía Konami.

**Nếu bạn cho rằng việc cho phép thiết lập DEF và Level cho các Card Link Monster khiến tính năng này - hoặc chính ứng dụng này - trở thành "rác rưởi" chỉ vì các Card Link Monster chính thức không có những thuộc tính đó, thì ứng dụng này KHÔNG dành cho bạn. Vui lòng cân nhắc sử dụng một công cụ khác phù hợp hơn với kỳ vọng của bạn.**

Các quyết định thiết kế này không phải là vấn đề để tranh luận, và tính năng này cũng không nhằm mục đích đáp ứng những người dùng yêu cầu sự tuân thủ nghiêm ngặt các quy chuẩn thẻ bài chính thức. Nếu bạn không đồng tình với cách tiếp cận này, bạn hoàn toàn có thể chọn một ứng dụng khác.

---

## 2. Các yêu cầu

**Create Image** yêu cầu dữ liệu từ gói Dữ liệu Card Image để tạo hình ảnh cho các Card.

Nếu bạn gặp thông báo lỗi **"Nguồn dữ liệu bị thiếu"** khi cố gắng sử dụng các tính năng của Image Generator, hãy kiểm tra và đảm bảo rằng gói dữ liệu Card Image đã được tải xuống đầy đủ.

Tải xuống gói dữ liệu Card Image

Để tải xuống gói dữ liệu cần thiết, hãy thực hiện theo các bước sau:

1. Mở menu **Giúp đỡ**.
2. Chọn **Kiểm tra cập nhật**.
3. Chọn **Hình Ảnh Thẻ**.

Dung lượng tải xuống khoảng 250 MB. Hãy đảm bảo thiết bị có đủ dung lượng lưu trữ trống trước khi bắt đầu tải xuống.

**Lưu ý:**
- Duy trì kết nối Internet ổn định trong suốt quá trình tải xuống.
- Không đóng ứng dụng khi gói dữ liệu đang được tải xuống hoặc cài đặt.
- Chờ cho đến khi quá trình hoàn tất trước khi sử dụng các tính năng của Image Generator.

## 3. Cấu hình

Phần Cấu hình cung cấp các thiết lập để xác định nguồn hình ảnh, vị trí xuất tệp, kích thước, vị trí của hình ảnh, nhãn độ hiếm và các thành phần khác được sử dụng trong quá trình tạo hình ảnh.

### Cài đặt chung

#### Thư mục Artwork

Thư mục Artwork là thư mục lưu trữ các hình ảnh Artwork của Card.

- Khi sử dụng chức năng **Chọn Artwork**, hình ảnh Artwork được chọn sẽ được sao chép vào thư mục này.
- Khi sử dụng chức năng **Tạo Ảnh**, ứng dụng sẽ sử dụng các hình ảnh Artwork được lưu trong thư mục này để tạo hình ảnh Card tại Thư mục xuất.

#### Thư mục ảnh xuất

**Thư mục ảnh xuất** chỉ định thư mục đích để lưu các hình ảnh Card được tạo hoặc được chọn khi **DataEditor** / **Omega DataEditor** hoạt động ở [Chế độ độc lập](../../../../Concepts/Vietnamese/OperatingMode.md#standalone-mode) (Không kết nối với Card Database).

Thư mục này được sử dụng làm nơi xuất kết quả cho các chức năng:

- Chọn Hình Ảnh
- Tạo Hình Ảnh

Ngoài ra, **Thư mục ảnh xuất** cũng được sử dụng làm thư mục đích khi thực hiện chức năng Tạo Ảnh Độ hiếm.

Để biết hướng dẫn về cách nhập đường dẫn tệp hoặc thư mục, hãy xem [Nhập Đường Dẫn](../../../../Concepts/Vietnamese/PathInput.md).

#### Output

**Output** chỉ định thư mục lưu các hình ảnh Card được tạo hoặc được chọn khi **DataEditor** / **Omega DataEditor** hoạt động ở [Chế độ liên kết](../../../../Concepts/Vietnamese/OperatingMode.md#linked-mode) với [Card Database](../../../../Concepts/Vietnamese/CardData.md#card-database).

### Lưu ý: 

- Vị trí lưu hình ảnh ở [Chế độ liên kết](../../../../Concepts/Vietnamese/OperatingMode.md#linked-mode) được xác định bởi tùy chọn **Output** đã chọn, chứ không phải bởi cài đặt **Thư mục ảnh xuất**.
- Cần phải thiết lập cả **Thư mục Artwork** và **Thư mục ảnh xuất** để có thể tạo hình ảnh.

### Cài đặt tạo ảnh

Các thiết lập này kiểm soát kích thước, bố cục, định dạng văn bản và định dạng đầu ra của hình ảnh Card được tạo.

<a id="size-and-position"></a>
#### Kích thước và Vị trí

- **Kích Thước Ảnh** — Thiết lập kích thước cho hình ảnh chính của Card.
- **Kích Thước Tem** — Thiết lập kích thước cho nhãn tem độ hiếm.
- **Vị Trí Tem** — Xác định vị trí hiển thị tem độ hiếm trên hình ảnh chính.
- **Căn Lề Tem** — Thiết lập khoảng cách (lề) giữa tem độ hiếm và các cạnh của hình ảnh.

#### Định dạng

- **Format Name** — Chỉ định định dạng font chữ cho phần tên Card.
- **Format Effect** — Chỉ định định dạng font chữ cho phần văn bản mô tả Effect.
- **Image Format** - Xác định định dạng tệp được sử dụng cho các hình ảnh được tạo, ví dụ PNG, JPEG.

#### Loạt

Xác định loạt Card được sử dụng trong quá trình tạo hình ảnh.

Các tùy chọn bao gồm:

- Series 1
- Series 2
- Series 3~8
- Series 9
- Series 10
- Rush
- For Kid
- Manga

Hiện tại, tính năng **Tạo Ảnh** chỉ hỗ trợ Series 10.

Đối với các Series khác, những tài nguyên hình ảnh cần thiết đã có sẵn, nhưng chúng vẫn chưa được tích hợp.

Tại sao ư?

Tôi quá lười (~~Không có tiền gia hạn Photoshope~~) để triển khai chúng. ¯\\_(ツ)_/¯

Bạn muốn có nhiều Series được tích hợp hơn?

Vậy thì hãy cân nhắc ủng hộ nhà phát triển (chính là tôi đây)!

Một khoản đóng góp nhỏ có thể giúp tôi có thêm động lực (~~Gia hạn gói đăng ký Photoshop~~)

☕ Hỗ trợ nhà phát triển

Nếu bạn yêu thích dự án này và muốn thấy nhiều Series được hỗ trợ hơn, hãy cân nhắc donate nhé.

- [Donate qua PayPal](https://www.youtube.com/watch?v=xvFZjo5PgG0)
- [Mời tôi một tách cà phê](https://www.youtube.com/watch?v=dQw4w9WgXcQ)

#### Các thành phần hình ảnh

Các thiết lập này kiểm soát các thành phần hình ảnh và tài nguyên hỗ trợ được sử dụng khi tạo hình ảnh Card.

**Độ hiếm:** Xác định màu viền của Card.

Các tùy chọn bao gồm:

- Thường (Đường viền mặc định màu đen bóng)
- Vàng (Đường viền màu nhũ vàng bóng)
- Bạch Kim (Đường viền màu nhũ bạch kim)

**Card Foild:** Xác định lớp phủ lá kim được áp dụng lên bề mặt Card.

Có thể đặt thêm các tệp tài nguyên cho Card Foild tùy chỉnh vào thư mục tương ứng:

```text
CardEditor/data/CardImage/<Series>/Foild/
```

**Secret**

Áp dụng một lớp phủ "Secret Rare" bên dưới Artworkk.

Hiệu ứng này chỉ hiển thị khi hình minh họa được chọn có chứa các phần trong suốt.
Ngoài ra, tùy chọn "Extra Secret" cũng có thể được sử dụng để áp dụng hiệu ứng này lên toàn bộ bề mặt Card.

**Nền Ảnh ArtWork**

Xác định nền được hiển thị phía sau Artwork.

Thành phần này chỉ hiển thị khi Artwork được chọn có chứa độ trong suốt.

Có thể đặt thêm các tệp tài nguyên cho Background Artowrk tùy chỉnh vào thư mục tương ứng:

```text
CardEditor/data/CardImage/<Current Series>/BackgroundArt/
```

Đối với cả phần Card Foild và Nền Ảnh ArtWork, bạn có thể sử dụng các tài nguyên được cung cấp sẵn hoặc thêm tài nguyên của riêng mình.

### Create Image Options

Các nút chuyển đổi dưới đây cung cấp thêm quyền kiểm soát đối với quá trình tạo hình ảnh.

#### Tràn Viền

Khi được bật, tính năng Create Image sẽ xử lý Artwork được chọn dưới dạng hình ảnh toàn khung, cho phép nó chiếm trọn không gian Card thay vì bị giới hạn trong khung hình tiêu chuẩn.

Bạn có thể định cấu hình các tùy chọn bổ sung thông qua menu bật lên trong **DataEditor** bằng cách nhấp chuột phải vào khu vực nhóm ba nút Tạo hình ảnh.

#### Gồm độ hiếm

Khi được bật, các Card có thiết lập độ hiếm thì hình ảnh Card được tạo ra sẽ hiển thị Nhãn độ hiếm đè lên trên Card.

Vị trí và kích thước của Nhãn độ hiếm được cấu hình ở [Kích thước và Vị trí](#size-and-position)

Khi bị tắt, Nhãn độ hiếm sẽ không xuất hiện trên hình ảnh được tạo.

## 4. Tạo Hình Ảnh

### 4.1. Chuẩn bị tạo ảnh

Trước khi tạo hình ảnh, hãy đảm bảo rằng các thiết lập sau đã được cấu hình:

- **Thư mục Artwork:** Chỉ định thư mục chứa các hình ảnh Artwork được sử dụng trong quá trình tạo hình ảnh.
- **Thư mục ảnh xuất:** Chỉ định thư mục đích để lưu các hình ảnh được tạo ra.

Cả hai thư mục này đều bắt buộc phải được thiết lập, bất kể Editor đang chạy ở [Chế độ độc lập](../../../../Concepts/Vietnamese/OperatingMode.md#standalone-mode) hay [Chế độ liên kết](../../../../Concepts/Vietnamese/OperatingMode.md#linked-mode).

- **Scope:** [Phạm Vi](../../../../Concepts/Vietnamese/Scope.md) để xác định những Card nào trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) của Tab hiện tại sẽ được xử lý.

Nút **Tạo hình ảnh** chỉ được kích hoạt sau khi cả hai thư mục đã được cấu hình và một Phạm vi đã được chọn.

> **Lưu ý:** Các thiết lập cấu hình khác đã có sẵn giá trị mặc định và không cần thay đổi trừ khi bạn muốn tùy chỉnh thêm.

### 4.2. Tạo ảnh

Sau khi đã cấu hình các thiết lập cần thiết và chọn Phạm vi, hãy click vào **Tạo hình ảnh** để bắt đầu quá trình tạo hình ảnh.

Một thanh tiến trình sẽ xuất hiện bên dưới cửa sổ **Create Image**, hiển thị tiến độ thực hiện hiện tại.

Quá trình tạo hình ảnh được xử lý đa luồng song song để cải thiện hiệu suất xử lý.
Số lượng luồng được sử dụng bằng một nửa tổng số luồng CPU logic tối đa hiện có trên thiết bị.

### 4.3. Kết quả tạo hình ảnh

Sau khi quá trình tạo hoàn tất, ứng dụng sẽ hiển thị bản tóm tắt bao gồm:

- **Tổng số:** Tổng số Card có trong [Phạm Vi](../../../../Concepts/Vietnamese/Scope.md) đã chọn.
- **Đã hoàn tất:** Số lượng Card đã được tạo hình ảnh thành công.
- **ID thất bại:** ID của các Card mà quá trình tạo hình ảnh không thành công.

Mỗi Card nằm trong [Phạm Vi](../../../../Concepts/Vietnamese/Scope.md) đã chọn đều sẽ tạo ra một hình ảnh đầu ra. Nếu một số dữ liệu hình ảnh không khả dụng, các thành phần hình ảnh tương ứng sẽ sử dụng giá trị mặc định là `0`. Do đó, hình ảnh được tạo ra có thể hoàn toàn trong suốt hoặc chứa các vùng trong suốt, tùy thuộc vào dữ liệu hiện có.

Việc tạo hình ảnh thất bại là trường hợp hiếm gặp. Lỗi này có thể xảy ra, chẳng hạn như khi ứng dụng không thể xóa tệp hình ảnh cũ trước khi lưu tệp mới. ID của các Card bị ảnh hưởng sẽ được liệt kê trong mục **ID thất bại** để bạn có thể xác định và kiểm tra lại.

---

Trước đó:

[← Chỉnh Sửa Dữ Liệu](../../Windows/DataEditor.md)

[← Chỉnh Sửa Dữ Liệu Omega](../../Windows/OmegaDataEditor.md)
