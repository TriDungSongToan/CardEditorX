# Quản Lý Độ Hiếm

**Rarity Manager** cho phép người dùng quản lý các định nghĩa độ hiếm, gán độ hiếm cho từng Card và tạo hình ảnh Card có kèm nhãn độ hiếm.

Giao diện bao gồm ba khu vực chính:

- Bảng cấu hình (Bên trái): Cấu hình các thư mục hình ảnh và những thiết lập khác được sử dụng trong quá trình tạo hình ảnh.
- Trình quản lý Rarity Card (Ở giữa): Quản lý danh sách các lá bài và dữ liệu độ hiếm tương ứng của chúng.
- Trình quản lý danh sách Rarity (Bên phải): Định nghĩa và quản lý thông tin độ hiếm, bao gồm tên độ hiếm, mã (code) và hình ảnh nhãn độ hiếm.

<a id="configuration-panel"></a>
## Bảng Cấu hình

![Bảng Cấu hình](../../../Images/Vietnamese/Managers/Rarity/Left.png)

**Bảng cấu hình** chứa các thiết lập được sử dụng bởi Rarity Manager và các tính năng tạo hình ảnh của nó.

**Đường dẫn thư mục:**

- **Thư mục hình ảnh gốc:** Chỉ định thư mục chứa hình ảnh gốc của các lá bài, được sử dụng bởi tính năng Tạo Ảnh.

- **Thư mục xuất:** Chỉ định thư mục đích để lưu trữ các hình ảnh Card được tạo ra.

**Cài đặt tạo ảnh:**

### Kích thước và Vị trí

- **Kích Thước Ảnh** — Thiết lập kích thước cho hình ảnh chính của Card.
- **Kích Thước Tem** — Thiết lập kích thước cho nhãn tem độ hiếm.
- **Vị Trí Tem** — Xác định vị trí hiển thị tem độ hiếm trên hình ảnh chính.
- **Căn Lề Tem** — Thiết lập khoảng cách (lề) giữa tem độ hiếm và các cạnh của hình ảnh.

### Định dạng

- **Image Format** - Xác định định dạng tệp được sử dụng cho các hình ảnh được tạo, ví dụ PNG, JPEG.

### Các thành phần hình ảnh

Các thiết lập này kiểm soát các thành phần hình ảnh và tài nguyên hỗ trợ được sử dụng khi tạo hình ảnh Card.

**Card Foild**

Xác định lớp phủ lá kim được áp dụng lên bề mặt Card.

Có thể đặt thêm các tệp tài nguyên cho Card Foild tùy chỉnh vào thư mục tương ứng:

```text
CardEditor/data/CardImage/<Series>/Foild/
```

**Secret**

Áp dụng một lớp phủ **Secret Rare** bên dưới Artworkk.

Hiệu ứng này chỉ hiển thị khi hình minh họa được chọn có chứa các phần trong suốt.
Ngoài ra, tùy chọn "Extra Secret" cũng có thể được sử dụng để áp dụng hiệu ứng này lên toàn bộ bề mặt Card.

**Nền Artwork**

Xác định nền cho hình ảnh Artwork của Card.

Có thể đặt thêm các tệp tài nguyên cho nền Artwork tùy chỉnh vào thư mục tương ứng:

```text
CardEditor/data/CardImage/<Current Series>/BackgroundArt/
```

Đối với cả phần Card Foild và Nền Ảnh ArtWork, bạn có thể sử dụng các tài nguyên được cung cấp sẵn hoặc thêm tài nguyên của riêng mình.

>Lưu ý: Bật tùy chọn **Gồm Độ Hiếm** nếu bạn muốn tính năng Create Image chèn Rarity Labels lên các hình ảnh lá bài được tạo ra.

<a id="rarity-list-manager"></a>
## Trình quản lý danh sách Độ hiếm

![Rarity List Manager](../../../Images/Vietnamese/Managers/Rarity/Right.png)

**Trình quản lý danh sách Độ hiếm** cho phép xác định các cấp độ hiếm có thể được gán cho các Card.

Mỗi mục độ hiếm bao gồm các trường sau:

### Các trường độ hiếm

|  Trường           |  Mô tả                               |
|-------------------|--------------------------------------|
| STT               | Thứ tự của cấp độ hiếm trong danh sách. Có thể sử dụng bất kỳ giá trị số nguyên nào, miễn là giá trị đó không bị trùng lặp trong danh sách. Khuyến nghị bắt đầu từ `1`. |
| Tên độ hiếm       | Tên hiển thị của cấp độ hiếm. Có thể sử dụng bất kỳ tên nào. |
| Mã                | Vị trí bit được gán cho cấp độ hiếm, tính từ 0. Vị trí bit đầu tiên BẮT BUỘC phải là `0`. Giá trị cờ bit tương ứng được tính bằng công thức 2<sup>code</sup>. |
| Đường dẫn ảnh     | Đường dẫn đến tệp hình ảnh được sử dụng làm Nhãn Độ hiếm. Trường này không bắt buộc. Nếu không chỉ định hình ảnh, tính năng **Tạo Ảnh** sẽ không vẽ Nhãn Độ hiếm cho cấp độ hiếm đó. |

### Tìm hiểu về mã Độ hiếm

Trường `code` biểu thị vị trí của bit, được đánh số đếm bắt đầu từ `0`, chứ không phải bản thân giá trị cờ bit.

Mỗi cấp độ hiếm được gán một vị trí bit riêng biệt, cho phép kết hợp nhiều cấp độ hiếm bằng các phép toán bitwise.

Giá trị cờ bit tương ứng được tính theo công thức:

Giá trị cờ bit = 2<sup>Code</sup>

Ví dụ:

| Tên độ hiếm   | Code  | Cờ nhị phân       | Giá trị thập phân       |
|---------------|------:|------------------:|------------------------:|
| Normal        | `0`   | `1` (`01`)        | (2<sup>0</sup> = 1)     |
| Rare          | `1`   | `10` (`10`)       | (2<sup>1</sup> = 2)     |
| Super Rare    | `2`   | `100` (`100`)     | (2<sup>2</sup> = 4)     |
| Ultra Rare    | `3`   | `1000` (`1000`)   | (2<sup>3</sup> = 8)     |
| Secret Rare   | `4`   | `10000` (`10000`) | (2<sup>4</sup> = 16)    |

**Quan trọng**: Mỗi cấp độ hiếm phải sử dụng một vị trí bit riêng biệt. Không sử dụng giá trị cờ bit thập phân làm `Code`; hãy nhập vị trí của bit, được đánh số đếm bắt đầu từ 0.

Để biết hướng dẫn chi tiết về cấu trúc cơ sở dữ liệu Danh sách Độ hiếm, vui lòng tham khảo [Cấu trúc Rarity List](../../../Structure/Vietnamese/RarityListStructure.md).

#### Nhãn Độ hiếm

Nhãn Độ hiếm là một hình ảnh được phủ lên trên hình ảnh Card nhằm thể hiện cấp độ hiếm của Card. Hình thức hiển thị và vị trí của nhãn phụ thuộc vào hình ảnh nhãn được cấu hình cũng như các thiết lập hình ảnh có liên quan.

Nếu một cấp độ hiếm không có hình ảnh được liên kết, Card vẫn có thể được liệt kê và quản lý bình thường. Tuy nhiên, Nhãn Độ hiếm sẽ không được vẽ cho cấp độ hiếm đó trong quá trình tạo hình ảnh.

<a id="rarity-card-manager"></a>
## Trình quản lý Thẻ Hiếm

![Rarity List Manager](../../../Images/Vietnamese/Managers/Rarity/Center.png)

**Trình quản lý Rarity Card** được sử dụng để quản lý dữ liệu độ hiếm được liên kết với từng Card.

Dữ liệu được lưu trữ trong [Rarity Card Database](../../../Structure/Vietnamese/RarityCardStructure.md). Trình quản lý cung cấp các thao tác tải, chỉnh sửa, lọc, sắp xếp, nhập và lưu dữ liệu độ hiếm của thẻ bài.

1. Quản lý dữ liệu

- **Tải:** Tải dữ liệu Rarity Card từ Database và hiển thị trong View.
- **Thêm:** Thêm một mục Rarity Card mới vào View và lập tức lưu mục đó vào Database.
- **Sửa:** Chỉnh sửa một mục Rarity Card hiện có trong View và lập tức lưu mục đã chỉnh sửa vào Database.
- **Lưu:** Lưu toàn bộ danh sách hiện có trong View vào Database. Thao tác này là bắt buộc sau khi nhập dữ liệu thông qua một trong hai tính năng **Duyệt**.
- **Khôi Phục:** Khôi phục dữ liệu đang hiển thị của Rarity Card được chọn về trạng thái ban đầu.
- **Làm Sạch:** Làm trống toàn bộ dữ liệu hiện đang được hiển thị trong View.

>Lưu ý: Các thao tác **Thêm** và **Sửa** sẽ lưu ngay mục dữ liệu tương ứng vào Database. Ngược lại, dữ liệu được nhập thông qua các tính năng **Duyệt** sẽ không được tự động lưu.

2. Sắp xếp và Lọc dữ liệu

- **Sắp Xếp:** Sắp xếp danh sách Rarity Card theo thứ tự sắp xếp được thiết lập trong Settings.
- **Lọc/Tìm Kiếm:** Lọc danh sách Rarity Card hiển thị trong View dựa trên các tiêu chí tìm kiếm được chỉ định.

Việc lọc dữ liệu chỉ ảnh hưởng đến những mục được hiển thị và có thể được sử dụng để thu hẹp danh sách trước khi thực hiện các thao tác như Xóa [Thẻ hiển thị](../../../Concepts/Vietnamese/Scope.md#found-cards).

3. Xóa Rarity Card

Trình quản lý Rarity Card cung cấp bốn thao tác xóa với [Phạm Vi](../../../Concepts/Vietnamese/Scope.md) tác động khác nhau.


|  Thao tác             |          	Mô tả                 |
|-----------------------|---------------------------------|
| Xóa                   | Xóa mục hiện đang được chọn. Nếu có nhiều mục được chọn, chỉ mục được chọn cuối cùng sẽ bị xóa. |
| Xóa [Các Thẻ đã chọn](../../../Concepts/Vietnamese/Scope.md#selected-cards)   | Xóa tất cả các mục hiện đang được chọn trong danh sách Rarity Card. |
| Xóa [Các Thẻ hiển thị](../../../Concepts/Vietnamese/Scope.md#found-cards) | Xóa tất cả các mục đang được hiển thị trong danh sách sau khi áp dụng các điều kiện lọc hoặc tìm kiếm hiện tại. |
| Xóa [Toàn bộ Thẻ](../../../Concepts/Vietnamese/Scope.md#all-cards)           | Xóa toàn bộ các mục Rarity Card, bất kể các điều kiện lọc hoặc tìm kiếm hiện tại. |

**Cảnh báo:** Các thao tác này có thể xóa nhiều mục cùng một lúc.
Hãy đặc biệt chú ý đến [Phạm Vi](../../../Concepts/Vietnamese/Scope.md) xóa, nhất là khi sử dụng Xóa [Các Thẻ hiển thị](../../../Concepts/Vietnamese/Scope.md#found-cards) hoặc Xóa [Toàn bộ Thẻ](../../../Concepts/Vietnamese/Scope.md#all-cards) để tránh xóa nhầm dữ liệu.

4. Duyệt Dữ Liệu Card

Chọn một tệp danh sách Card để nhập dữ liệu Card vào View.

Các định dạng tệp được hỗ trợ:

- Card Database (SQLite): `*.cdb`, `*.db`, `*.bytes`, `*.sqlite`
- Excel: `*.xlsx`, `*.xlsm`, `*.xltx`, `*.xltm`
- Text: `*.ceds`, `*.json`, `*.txt`

Dữ liệu được nhập sẽ phụ thuộc vào loại tệp được chọn:

- Card List (`SQLite`, `Excel`, `JSON`): Chỉ nhập Card ID và Card Name của mỗi Card. Giá trị độ hiếm của Card sẽ được đặt thành 0.
- Rarity Card List (`.cdb`): Nhập Card ID, Card Name và Card Rarity của mỗi Card.

Để tìm hiểu về cấu trúc các tệp, vui lòng tham khảo:

- [cấu trúc Card Database](../../../Structure/Vietnamese/CardDatabaseStructure.md)
- [cấu trúc Rarity Card List](../../../Structure/Vietnamese/RarityCardStructure.md)

**Lưu ý:** Sau khi sử dụng **Duyệt Danh sách Card** để nhập Card List, hãy tiếp tục sử dụng **Duyệt Độ Hiếm** để nhập dữ liệu độ hiếm tương ứng.

5. Nhập dữ liệu độ hiếm

Chọn một tệp JSON chứa danh sách dữ liệu độ hiếm (Rarity) để nhập vào View.

Mỗi mục dữ liệu phải chứa các trường sau:

- Card ID
- Card Name
- Card Rarity

Sau khi kiểm tra dữ liệu đã nhập, nhấn **Lưu** để lưu toàn bộ danh sách hiện đang hiển thị trong View vào Rarity Card Database.

**Quan trọng:** Các thao tác Duyệt chỉ cập nhật dữ liệu trong View. Những mục được nhập sẽ không tự động được lưu vào Database.

6. Tạo hình ảnh Card

Tính năng Create Image tạo hình ảnh Card bằng cách sử dụng hình ảnh gốc của Card, dữ liệu Rarity Card và cấu hình độ hiếm.

Đối với mỗi mục Rarity Card, tính năng này sẽ thực hiện các bước sau:

- Tìm hình ảnh Card gốc tương ứng trong thư mục **Thư mục hình ảnh gốc**.
- Tải hình ảnh gốc và xử lý theo các thiết lập hình ảnh đã được cấu hình.
- Phủ Nhãn Độ hiếm tương ứng lên hình ảnh tại vị trí đã thiết lập, nếu tính năng hiển thị nhãn độ hiếm được bật và hình ảnh nhãn có sẵn.
- Lưu hình ảnh đã tạo vào thư mục **Thư mục xuất**.

Các hình ảnh sau khi được tạo có thể được sử dụng ở bất kỳ vị trí nào trong dự án yêu cầu hình minh họa thẻ bài theo từng cấp độ hiếm.

**Lưu ý:** Hình ảnh được tạo ra phụ thuộc vào sự tồn tại của hình ảnh thẻ bài gốc, dữ liệu độ hiếm tương ứng, hình ảnh Nhãn Độ hiếm và các thiết lập cấu hình có liên quan.

---

Tiếp theo:

[Quản Lý Điểm Genesys →](../Manager/GenesysManager.md)

Trước đó:

[← Chỉnh Sửa Bản Dịch](../Translations/TranslationConf.md)

[← Chỉnh Sửa Chuỗi](../Translations/StringsConf.md)

[← Hướng dẫn bắt đầu](../GettingStarted.md)
