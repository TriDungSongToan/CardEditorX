# Cấu Hình

Tài liệu này mô tả các tùy chọn Cấu Hình có sẵn trong CardEditorX.

Để mở cửa sổ Cấu Hình, hãy chọn **Cài Đặt** → **Cấu Hình** từ menu chính hoặc nhấn tổ hợp phím `Alt` + `S`.

Các thiết lập cấu hình được chia thành nhiều mục khác nhau dựa trên chức năng và mục đích sử dụng.
Những thay đổi được thực hiện trong cửa sổ Settings sẽ được áp dụng cho các thành phần tương ứng của ứng dụng.

<details>

<summary><strong><big>&nbsp;&nbsp;Cài đặt người dùng</big></strong></summary>

</br>

![Cài đặt người dùng](../../../Images/Vietnamese/Configuration/UserSettings.png)

**Cài đặt người dùng** cho phép người dùng thiết lập các thông tin cơ bản và nguồn dữ liệu cần thiết để ứng dụng hoạt động.

### Tên người dùng

Ứng dụng không yêu cầu đăng nhập, tuy nhiên vẫn cần có tên người dùng khi thực hiện các thao tác Tạo/Sửa/Lưu Bộ Bài và khi sử dụng ChatBot.

### Ngôn ngữ

Thiết lập **Ngôn ngữ** quyết định ngôn ngữ được sử dụng để hiển thị giao diện và nội dung của ứng dụng.

Cách thay đổi ngôn ngữ:

1. Mở mục **Cài đặt người dùng**.
2. Chọn ngôn ngữ mong muốn trong danh sách ngôn ngữ thả xuống.
3. Nhấn nút **Lưu** để lưu thay đổi.

Các ngôn ngữ hiện có sẵn: Tiếng Anh, Tiếng Việt, Tiếng Nhật.

Cách thêm ngôn ngữ mới:
1. Sao chép một thư mục con bất kỳ nằm tại đường dẫn `CardEditor/data/CardData/Language/`, ví dụ `English`.
2. Dán thư mục vừa sao chép vào cùng thư mục `Language`.
3. Đổi tên thư mục vừa dán thành tên của ngôn ngữ mới.
4. Dịch nội dung các tệp bên trong thư mục mới sang ngôn ngữ mới.
5. Mở lại cửa sổ **Cấu Hình** và chọn ngôn ngữ vừa thêm.

**Lưu ý:** Bạn không cần khởi động lại ứng dụng. CardEditorX được thiết kế để cho phép thay đổi tất cả các thiết lập cấu hình ngay cả khi ứng dụng đang chạy.

### Nguồn Dữ Liệu

CardEditorX sử dụng thư mục **Nguồn Dữ Liệu** làm thư mục gốc chứa dữ liệu Card và các tài nguyên liên quan, bao gồm:

- Dữ Liệu Card
- Tập Lệnh
- Hình Ảnh
- Bộ Bài
- Danh Sách Cấm

Thư mục được chọn phải là thư mục gốc của **Nguồn Dữ Liệu**. Trong hầu hết trường hợp, đây nên là thư mục cha của thư mục game.

Ứng dụng vẫn có thể hoạt động ngay cả khi chưa thiết lập **Nguồn Dữ Liệu**. Tuy nhiên, phần lớn các tính năng phụ thuộc vào việc tra cứu dữ liệu, tìm kiếm hoặc xác định tài nguyên sẽ không hoạt động chính xác.

Để biết hướng dẫn về cách nhập đường dẫn tệp hoặc thư mục, hãy xem [Nhập Đường Dẫn](../../../Concepts/Vietnamese/PathInput.md).

**Lưu ý:** Tránh chọn những thư mục có dung lượng quá lớn hoặc chứa nhiều dữ liệu không liên quan. Nguồn dữ liệu càng lớn thì ứng dụng càng mất nhiều thời gian để quét và lập chỉ mục nội dung bên trong.

### Trò Chơi

Thiết lập này chỉ quyết định nguồn hiển thị được sử dụng cho tính năng Thực Hóa Dữ Liệu lấy dữ liệu từ [Card Database](../../../Concepts/Vietnamese/CardData.md#card-database).

Thiết lập này không ảnh hưởng đến logic xử lý dữ liệu bên trong hoặc các thao tác trên [Card Database](../../../Concepts/Vietnamese/CardData.md#card-database).

Nếu chưa cấu hình mục này, CardEditorX vẫn có thể thực hiện các thao tác [Card Database](../../../Concepts/Vietnamese/CardData.md#card-database) như bình thường. Tuy nhiên, những tính năng phụ thuộc vào Thực Hóa Dữ Liệu có thể không hiển thị được các thông tin liên quan đến Trò chơi như mong đợi.

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Cài đặt Hiển thị</big></strong></summary>

</br>

![Cài đặt Hiển thị](../../../Images/Vietnamese/Configuration/DisplaySettings.png)

**Cài đặt Hiển thị** cho phép tùy chỉnh giao diện và cách bố trí văn bản của CardEditorX.

### Màu sắc

- **Màu Nền** — Thiết lập màu nền được sử dụng trong ứng dụng.
- **Màu Chữ** — Thiết lập màu mặc định cho văn bản và các thành phần hiển thị.
- **Chủ Đề** — Thiết lập màu sắc được sử dụng cho tiêu đề, đường viền và hiệu ứng chọn trong giao diện người dùng.

### Hình nền

- **Đường dẫn ảnh nền** — Chỉ định đường dẫn đến tệp hình ảnh được sử dụng làm hình nền. Nếu đường dẫn để trống hoặc tệp được chỉ định không tồn tại, ứng dụng sẽ sử dụng Màu nền để thay thế.
- **Sử dụng ảnh nền** — Khi bật, ứng dụng sẽ sử dụng hình ảnh được chỉ định trong **Đường dẫn ảnh nền** làm hình nền cho toàn bộ ứng dụng. Khi tắt, ứng dụng sẽ sử dụng Màu nền thay thế. Nếu hình ảnh được chỉ định không khả dụng, Màu nền sẽ được sử dụng làm phương án dự phòng.
- **Sử dụng anh nền Mã** — Khi bật, chỉ sử dụng hình ảnh được chỉ định trong **Đường dẫn ảnh nền** làm nền cho **Trình Soạn Thảo Mã**. Khi tắt, trình **Trình Soạn Thảo Mã** sẽ sử dụng Màu nền thay thế. Nếu hình ảnh được chỉ định không khả dụng, Màu nền sẽ được sử dụng làm phương án dự phòng.

Để biết hướng dẫn về cách nhập đường dẫn tệp hoặc thư mục, hãy xem [Nhập Đường Dẫn](../../../Concepts/Vietnamese/PathInput.md).

### Font Chữ

- **Font Chữ** — Chọn họ font chữ được sử dụng trong ứng dụng.
- **Cỡ Chữ** — Thiết lập kích thước font chữ mặc định.
- **Tô Sáng** — Cấu hình màu sắc dùng để tô sáng cú pháp trong **Trình Soạn Thảo Mã**.

### Bố cục văn bản

- **Hướng hiển thị** — Điều khiển hướng hiển thị và sắp xếp của văn bản cũng như các thành phần giao diện người dùng.
- **Căn chỉnh văn bản** — Điều khiển cách căn chỉnh văn bản trong các thành phần giao diện có hỗ trợ.

Lưu ý: Một số cài đặt hiển thị có thể chỉ áp dụng cho những thành phần giao diện hoặc trình chỉnh sửa cụ thể.

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Cài đặt Sắp xếp</big></strong></summary>

</br>

![Cài đặt Sắp xếp](../../../Images/Vietnamese/Configuration/SortSettings.png)

**Cài đặt Sắp xếp** dùng để điều chỉnh cách sắp xếp danh sách Card được hiển thị trong ứng dụng.

Các tùy chọn sắp xếp đã cấu hình sẽ tự động được áp dụng mỗi khi danh sách Card được tải hoặc làm mới.

CardEditorX hỗ trợ sắp xếp nhiều cấp độ. Các quy tắc sắp xếp được thực hiện theo thứ tự từ trên xuống dưới:

- Quy tắc ở vị trí đầu tiên có độ ưu tiên cao nhất.
- Mỗi quy tắc bên dưới sẽ được sử dụng để sắp xếp bổ sung khi quy tắc trước đó cho ra kết quả bằng nhau.
- Vì vậy, các quy tắc phía sau đóng vai trò phân định thứ tự khi các Card có cùng kết quả ở quy tắc phía trước.

Ví dụ:

- Quy tắc 1: Loại Thẻ
- Quy tắc 2: Cấp Độ
- Quy tắc 3: Tên

Các Card sẽ được sắp xếp theo **Loại Thẻ** trước tiên.
Những Card có cùng **Loại Thẻ** sẽ tiếp tục được sắp xếp theo **Cấp Độ**. Nếu các Card vẫn có cùng **Cấp Độ**, chúng sẽ được sắp xếp tiếp theo theo **Tên**.

**Lưu ý:** Vì các quy tắc sắp xếp được thực hiện từ trên xuống dưới, nếu đặt **ID** làm quy tắc sắp xếp đầu tiên thì tất cả các quy tắc phía dưới sẽ thành vô nghĩa.

Cách thêm quy tắc sắp xếp:

- Kéo một quy tắc từ cột bên trái và thả vào cột bên phải.
- Sử dụng công tắc để thay đổi chiều sắp xếp của từng quy tắc (tăng dần hoặc giảm dần).

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Xử lý dữ liệu</big></strong></summary>

</br>

![Xử lý dữ liệu](../../../Images/Vietnamese/Configuration/DataHandling.png)

**Xử lý dữ liệu** kiểm soát cách ứng dụng ghi dữ liệu, đánh giá các điều kiện lọc và xác nhận những thao tác có khả năng gây mất hoặc thay đổi dữ liệu.

### Chế độ ghi

**Chế độ ghi** xác định cách CardEditorX xử lý dữ liệu khi ghi hoặc nhập các bản ghi.

| Chế độ             | Mô tả                 |
|--------------------|-----------------------|
| Ghi đè trùng       | Ghi đè lên các bản ghi hiện có khi phát hiện dữ liệu trùng lặp. |
| Ghi đè hết         | Ghi đè lên tất cả các bản ghi hiện có bị ảnh hưởng bởi thao tác. |
| Ghi nối            | Thêm các bản ghi mới mà không ghi đè lên những bản ghi đã tồn tại. |
| Tạo mới            | Tự động tạo một tab mới và thêm các bản ghi vào tab đó.|
| Bỏ qua             | Bỏ qua việc cập nhật nếu nội dung đích đã tồn tại. |

### Chế độ lọc

**Chế độ lọc** xác định cách kết hợp nhiều điều kiện lọc với nhau trong quá trình lọc dữ liệu.

| Chế độ           | Mô tả                 |
|------------------|-----------------------|
| Thuần AND        | Một thẻ phải thỏa mãn tất cả các điều kiện lọc.|
| Thuần OR         | Một thẻ chỉ cần thỏa mãn ít nhất một điều kiện lọc.|
| Hỗn hợp AND-OR   | Sử dụng AND giữa các nhóm và OR giữa các điều kiện trong cùng một nhóm.|
| Hỗn hợp OR-AND   | Sử dụng OR giữa các nhóm và AND giữa các điều kiện trong cùng một nhóm.|

**Ví dụ:** Giả sử có hai nhóm điều kiện lọc:

- Nhóm A: Điều Kiện 1 + Điều Kiện 2
- Nhóm B: Điều Kiện 3 + Điều Kiện 4

Với Kết hợp **AND-OR**, một Thẻ phải thỏa mãn biểu thức:

`(Điều Kiện 1 OR Điều Kiện 2) AND (Điều Kiện 3 OR Điều Kiện 4)`

Với Kết hợp **OR-AND**, các Nhóm được kết hợp theo biểu thức:

`(Điều Kiện 1 AND Điều Kiện 2) OR (Điều Kiện 3 AND Điều Kiện 4)`

### Cài đặt xác nhận

Các tùy chọn dưới đây kiểm soát việc ứng dụng có yêu cầu xác nhận trước khi thực hiện những thao tác có khả năng gây mất hoặc thay đổi dữ liệu hay không:

- Xác nhận làm trống: Xác nhận trước khi xóa sạch dữ liệu.
- Xác nhận xóa: Xác nhận trước khi xóa.
- Xác nhận đặt lại: Xác nhận trước khi đặt lại dữ liệu hoặc cài đặt.
- Xác nhận tải lại: Xác nhận trước khi tải lại.

Khi được bật, ứng dụng sẽ hiển thị hộp thoại yêu cầu xác nhận trước khi thực hiện thao tác tương ứng.

Khi bị tắt, thao tác sẽ được thực hiện ngay lập tức mà không hiển thị hộp thoại xác nhận.

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Cài đặt hình ảnh</big></strong></summary>

</br>

![Cài đặt hình ảnh](../../../Images/Vietnamese/Configuration/ImageSettings.png)

**Cài đặt hình ảnh** xác định cấu hình mà ứng dụng sẽ sử dụng khi thực hiện các thao tác liên quan đến xử lý hình ảnh Card.

### Thư mục Artwork

**Thư mục Artwork** là thư mục lưu trữ các hình ảnh Artwork của Card.

- Khi sử dụng chức năng **Chọn Artwork**, hình ảnh Artwork được chọn sẽ được sao chép vào thư mục này.
- Khi sử dụng chức năng **Tạo Ảnh**, ứng dụng sẽ sử dụng các hình ảnh Artwork được lưu trong thư mục này để tạo hình ảnh Card tại Thư mục xuất.

### Thư mục ảnh xuất

**Thư mục ảnh xuất** chỉ định thư mục đích để lưu các hình ảnh Card được tạo hoặc được chọn khi **DataEditor** / **Omega DataEditor** hoạt động ở [Chế độ độc lập](../../../Concepts/Vietnamese/OperatingMode.md#che-do-doc-lap) (Không kết nối với Card Database).

Thư mục này được sử dụng làm nơi xuất kết quả cho các chức năng:

- Chọn Hình Ảnh
- Tạo Hình Ảnh

Ngoài ra, **Thư mục ảnh xuất** cũng được sử dụng làm thư mục đích khi thực hiện chức năng Tạo Ảnh Độ hiếm.

Để biết hướng dẫn về cách nhập đường dẫn tệp hoặc thư mục, hãy xem [Nhập Đường Dẫn](../../../Concepts/Vietnamese/PathInput.md).

### Output

**Output** chỉ định thư mục lưu các hình ảnh Card được tạo hoặc được chọn khi **DataEditor** / **Omega DataEditor** hoạt động ở [Chế độ liên kết](../../../Concepts/Vietnamese/OperatingMode.md#che-do-lien-ket) với Database.

### Lưu ý:

- Vị trí lưu hình ảnh ở [Chế độ liên kết](../../../Concepts/Vietnamese/OperatingMode.md#che-do-lien-ket) được xác định bởi tùy chọn **Output** đã chọn, chứ không phải bởi cài đặt **Thư mục xuất**.
- Cần phải thiết lập cả **Thư mục Artwork** và **Thư mục ảnh xuất** để có thể tạo hình ảnh.

### Thư mục ảnh gốc

**Thư mục ảnh gốc** là thư mục chứa các hình ảnh nguồn được sử dụng bởi chức năng **Tạo Ảnh Độ Hiếm**.

Những hình ảnh này đóng vai trò là ảnh gốc để phần hình ảnh nhãn độ hiếm được vẽ lên.

### Thư mục tải xuống

**Thư mục tải xuống** chỉ định thư mục đích để lưu các hình ảnh được tải xuống thông qua tab **Chỉnh Sửa Hình Ảnh**.

Trang web được chọn trong **Card Maker** sẽ được sử dụng làm trang đích khi mở **Chỉnh Sửa Hình Ảnh**.

- **Lưu ý**: Hãy đảm bảo rằng các thư mục đã được thiết lập có thể truy cập được và CardEditorX có đủ quyền đọc cũng như ghi dữ liệu vào những thư mục đó.

---

### Tạo hình ảnh

Các thiết lập dưới đây kiểm soát giao diện và bố cục của hình ảnh được tạo bằng chức năng **Tạo hình ảnh**.

#### Kích thước và vị trí

- Kích Thước Ảnh — Thiết lập kích thước của hình ảnh chính của Card.
- Kích Thước Tem — Thiết lập kích thước của nhãn độ hiếm của Card.
- Vị Trí Tem — Xác định vị trí hiển thị của nhãn độ hiếm trên hình ảnh chính.
- Căn Lề Tem — Thiết lập khoảng cách lề giữa nhãn độ hiếm và các cạnh của hình ảnh chính.

#### Định dạng văn bản

- Format Name — Xác định định dạng font chữ được sử dụng cho `Card Name` khi thực hiện chức năng **Tạo Ảnh**.
- Format Effect — Xác định định dạng font chữ được sử dụng cho `Card Desc` khi thực hiện chức năng **Tạo Ảnh**.

#### Các thành phần hình ảnh

Các thành phần dưới đây được sử dụng làm tài nguyên hình ảnh bổ trợ khi hiện chức năng **Tạo Ảnh**:

- Đô Hiếm (Rarity)
- Bí mật (Secret)
- Foil (Hiệu ứng ánh kim)
- Background Artwork (Hình nền Artwork)

Đối với **Foil** và **Background Artwork**, bạn có thể sử dụng các hình ảnh được cung cấp sẵn hoặc tự thêm tài nguyên của riêng mình.
Đặt các tài nguyên tùy chỉnh vào thư mục tương ứng:

```
CardEditor/data/CardImage/<Current Series>/BackgroundArt/
CardEditor/data/CardImage/<Current Series>/Foild/
```

- Lưu ý: **Background Artwork** chỉ hiển thị khi hình ảnh Artwork được chọn có chứa vùng trong suốt.

#### Các tùy chọn tạo hình ảnh

- Tràn Viền — Cho phép **Tạo Ảnh** xử lý hình ảnh Artwork đã chọn theo dạng tràn viền. Các tùy chọn bổ sung có thể được thiết lập thông qua popup menu trong **DataEditor** / **Omega DataEditor** bằng cách click chuột phải vào nhóm 3 nút Hình ảnh.
- Gồm Độ Hiếm — Thêm hình ảnh nhãn độ hiếm lên trên hình ảnh Card được tạo.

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

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Cài đặt viết mã</big></strong></summary>

</br>

![Cài đặt viết mã](../../../Images/Vietnamese/Configuration/CodeEditorSettings.png)

Các cài đặt này điều chỉnh trải nghiệm chỉnh sửa khi viết và chỉnh sửa Tập Lệnh Thẻ.

Những tùy chọn này cho phép bạn tùy chỉnh giao diện của trình soạn thảo, bố cục văn bản, cách nhập liệu, thao tác điều hướng, thụt lề, tự động xuống dòng, thu gọn mã lệnh và các tùy chọn chỉnh sửa khác.

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Cài đặt bộ bài</big></strong></summary>

</br>

![Cài đặt bộ bài](../../../Images/Vietnamese/Configuration/DeckSettings.png)

**Cài đặt bộ bài** cung cấp các tùy chọn cấu hình trải nghiệm chỉnh sửa Deck, bao gồm bố cục bộ bài, cách hiển thị thẻ, sắp xếp, lọc và các tùy chọn khác liên quan đến việc xây dựng Deck.

</details>

---

Tiếp theo:

[Chỉnh Sửa Dữ Liệu →](../Windows/DataEditor.md)

[Chỉnh Sửa Dữ Liệu Omega →](../Windows/OmegaDataEditor.md)

Trước đó:

[← Hướng Dẫn Bắt Đầu](../GettingStarted.md)
