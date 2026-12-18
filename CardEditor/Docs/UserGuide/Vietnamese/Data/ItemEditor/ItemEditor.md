# Chỉnh Sửa Items

## Tổng Quan

Item Editor cung cấp một tập hợp các công cụ dùng để quản lý và chỉnh sửa dữ liệu Card trong CardEditorX.

Công cụ này cho phép người dùng thực hiện các thao tác thay thế văn bản, cập nhật các trường dữ liệu được chỉ định, nhập dữ liệu và xử lý chuyên biệt đối với phần mô tả của Card. Các thao tác này có thể được áp dụng đồng thời cho nhiều Card, giúp giảm thiểu việc phải chỉnh sửa thủ công từng Card.

Truy cập **Quản Lý Item** thông qua menu **Dữ Liệu** → **Quản Lý Item**.

Tính năng này chỉ khả dụng khi một trong các Tab chỉnh sửa dữ liệu được hỗ trợ đang hoạt động.

<a id="supported-tabs"></a>
## Các Tab được hỗ trợ

**Item Editor** chỉ khả dụng trong các tab sau:

- **[Chỉnh Sửa Dữ Liệu](../../Windows/DataEditor.md)** –  Làm việc với dữ liệu Card của YGO (YGOPro, EDOPro, MDPro).
- **[Chỉnh Sửa Dữ Liệu Omega](../../Windows/OmegaDataEditor.md)** – Làm việc với dữ liệu Card của Omega (YGO OMEGA).
- **[Chỉnh Sửa BanList](../../Windows/BanListEditor.md)** – Làm việc với dữ liệu Card của BanList.

Hai chức năng [Ngôn Ngữ Dao Động](#pendulum-language) và [Quản lý ghi công](#credit-team) chỉ khả dụng trong [Chỉnh Sửa Dữ Liệu](../../Windows/DataEditor.md) và [Chỉnh Sửa Dữ Liệu Omega](../../Windows/OmegaDataEditor.md).

<a id="filter-settings"></a>
## Cài Đặt Lọc

![Cài Đặt Lọc](../../../../Images/Vietnamese/Data/ItemEditor/FilterSettings.png)

**Cài đặt lọc** cung cấp các tùy chọn cấu hình cho những thao tác tìm kiếm và so khớp văn bản.

Các cài đặt này xác định cách văn bản được so khớp khi thực hiện những thao tác như **[Thay thế Văn Bản](#replace-text)**.

Các tùy chọn khả dụng bao gồm:

| Tùy chọn                  | Mô tả       |
|---------------------------|-------------|
| **Nâng cao**              | Bật các quy tắc lọc nâng cao. |
| **Khác hoa/thường**       | Phân biệt chữ hoa và chữ thường khi so khớp văn bản. |
| **Khớp tiền tố**          | So khớp văn bản ở đầu một từ hoặc một đoạn văn bản. |
| **Khớp hậu tố**           | So khớp văn bản ở cuối một từ hoặc một đoạn văn bản. |
| **Từ hoàn chỉnh**         | Chỉ so khớp các từ hoàn chỉnh thay vì những phần xuất hiện bên trong từ. |
| **Dùng ký tự đại diện**   | Cho phép sử dụng các ký tự đại diện (Wildcard) trong mẫu tìm kiếm. |
| **Bỏ qua dấu câu**        | Bỏ qua các dấu câu khi so khớp văn bản. |
| **Bỏ qua khoảng trắng**   | Bỏ qua các ký tự khoảng trắng khi so khớp văn bản. |

Các cài đặt này giúp người dùng kiểm soát quá trình so khớp văn bản một cách linh hoạt và chính xác hơn mà không cần phải chỉnh sửa thủ công phần mô tả gốc của Card.

<a id="replace-text"></a>
## Thay thế Văn Bản

![Thay thế Văn Bản](../../../../Images/Vietnamese/Data/ItemEditor/ReplaceText.png)

**Thay thế văn bản** tìm kiếm một đoạn văn bản được chỉ định trong phần mô tả của các Card trong [Danh sách gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) và thay thế những vị trí khớp với một nội dung văn bản khác.

Giao diện cung cấp các trường sau:

- **Tìm gì** – Văn bản cần tìm kiếm.
- **Thay thế với** – Văn bản dùng để thay thế.
- **[Phạm Vi](../../../../Concepts/Vietnamese/Scope.md)** – Xác định những Card sẽ được xử lý.

Khi được thực thi, thao tác sẽ thực hiện các bước sau:

1. Lấy danh sách các item thuộc [Phạm Vi](../../../../Concepts/Vietnamese/Scope.md) đã chọn.
2. Đọc nội dung phần mô tả (`Item.desc`) của từng item.
3. Tìm kiếm những vị trí có nội dung khớp với giá trị **Tìm gì** được chỉ định.
4. Thay thế những vị trí khớp bằng nội dung **Thay thế với**.

Quá trình so khớp văn bản tuân theo cấu hình được thiết lập trong [Cài đặt lọc](#filter-settings).

<a id="replace-field"></a>
## Thay thế Trường

![Thay thế Trường](../../../../Images/Vietnamese/Data/ItemEditor/ReplaceField.png)

**Thay thế trường** thay thế dữ liệu của các Item trong [Danh sách gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) theo từng trường được chọn bằng dữ liệu được nhập từ bên ngoài.

Ngoài ra, tính năng này cũng cho phép thêm các item mới chưa tồn tại trong [Danh sách gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) nếu người dùng bật tùy chọn **Thêm Card mới**.

**Cách Sử Dụng:**

1. Nhập đường dẫn đến một tệp [Card Database](../../../../Concepts/Vietnamese/CardData.md#card-database) vào hộp văn bản **Đường dẫn tệp thay thế**

2. Chọn định dạng dữ liệu từ danh sách **Định Dạng**

3. Danh sách các trường dữ liệu ứng với **Định dạng** vừa chọn sẽ hiển thị, chọn một hoặc nhiều trường dữ liệu cần thay thế

4. Bật hoặc tắt tùy chọn **Thêm Card mới**

5. Bấm nút **Thay Thế**

Phải chọn định dạng và chọn ít nhất một trường dữ liệu trước khi thực hiện thao tác này.

Ứng dụng sẽ đọc dữ liệu từ tệp được nhập vào một tập hợp riêng biệt, được gọi là [Danh sách bổ sung](../../../../Concepts/Vietnamese/ItemList.md#supplementary-list),
sau đó so sánh các item trong [Danh sách bổ sung](../../../../Concepts/Vietnamese/ItemList.md#supplementary-list) với [Danh sách gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) dựa trên ID của chúng.

Quá trình xử lý tuân theo các quy tắc sau:

**Các item hiện có**

Nếu một item được nhập vào có ID đã tồn tại trong [Danh sách gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list), chỉ những trường dữ liệu được chọn mới được thay thế bằng dữ liệu tương ứng từ item được nhập vào.

Các trường không được chọn sẽ được giữ nguyên, không bị thay đổi.

**Các item mới**

Nếu một item được nhập vào có ID chưa tồn tại trong [Danh sách gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list):

- Khi **Thêm Card mới** được bật, item đó sẽ được thêm vào [Danh sách gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) cùng với toàn bộ các trường dữ liệu của nó.
- Khi **Thêm Card mới** bị tắt, item đó sẽ bị bỏ qua.

**Thay thế trường** không sử dụng [Phạm Vi](../../../../Concepts/Vietnamese/Scope.md).

<a id="import-data"></a>
## Nhập dữ liệu

![Nhập dữ liệu](../../../../Images/Vietnamese/Data/ItemEditor/ImportData.png)

**Nhập dữ liệu** cho phép nhập dữ liệu từ tệp bên ngoài vào [Danh sách gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list).

Ngoài ra, tính năng nào cũng cho phép thay thế dữ liệu của các item đã tồn tại trong [Danh sách gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) theo từng trường được chọn.

**Cách Sử Dụng:**

1. Nhập đường dẫn đến một tệp [Card Database](../../../../Concepts/Vietnamese/CardData.md#card-database) vào hộp văn bản **Đường dẫn tệp Import**

2. Chọn định dạng dữ liệu từ danh sách **Định Dạng**

3. Danh sách các trường dữ liệu ứng với **Định dạng** vừa chọn sẽ hiển thị, có thể tùy chọn một hoặc nhiều trường dữ liệu bất kỳ

4. Bấn nút **Nhập**

Khác với chức năng **Thay thế Trường**, việc lựa chọn các trường là không bắt buộc.
Người dùng có thể thực hiện **Nhập dữ liệu** mà không cần chọn bất kỳ trường nào.

Ứng dụng sẽ đọc dữ liệu từ tệp được nhập vào một tập hợp riêng biệt, được gọi là [Danh sách bổ sung](../../../../Concepts/Vietnamese/ItemList.md#supplementary-list),
sau đó so sánh các item trong [Danh sách bổ sung](../../../../Concepts/Vietnamese/ItemList.md#supplementary-list) với [Danh sách gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) dựa trên ID của chúng.

Quá trình xử lý tuân theo các quy tắc sau:

**Các item mới**

Nếu một item được nhập vào có ID chưa tồn tại trong [Danh sách gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list), item đó sẽ được thêm vào [Danh sách gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) cùng với tất cả các trường dữ liệu của nó.

**Item đã tồn tại**

Nếu một item được nhập vào có ID đã tồn tại trong [Danh sách gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list), chỉ những trường dữ liệu được chọn mới được thay thế bằng dữ liệu tương ứng từ item được nhập vào.
Nếu không có trường nào được chọn, các mục đã tồn tại sẽ không bị thay đổi.

**Nhập dữ liệu** không sử dụng [Phạm Vi](../../../../Concepts/Vietnamese/Scope.md).

<a id="pendulum-language"></a>
## Ngôn Ngữ Dao Động

![Ngôn Ngữ Dao Động](../../../../Images/Vietnamese/Data/ItemEditor/PendulumLanguage.png)

**Ngôn Ngữ Dao Động** tự động chuyển đổi định dạng `Card Desc` của các Pendulum Card giữa những định dạng ngôn ngữ được hỗ trợ.

Tính năng này chỉ khả dụng trong **[Chỉnh Sửa Dữ Liệu](../../Windows/DataEditor.md)** và **[Chỉnh Sửa Dữ Liệu Omega](../../Windows/OmegaDataEditor.md)**.

Các Game Engine khác nhau sử dụng những cơ chế khác nhau để hiển thị hình ảnh và văn bản của Card.

Ví dụ, YGOPro/EDOPro hiển thị trực tiếp các tệp hình ảnh vật lý của Card và render nội dung `Card Desc` dưới dạng văn bản thuần.

Tuy nhiên, các Engine khác như MDPro tự động render hình ảnh và văn bản của Card bằng cách sử dụng Artwork (tệp hình ảnh vật lý) và dữ liệu từ Database.
Đối với những Engine này, mỗi ngôn ngữ yêu cầu một định dạng `Card Desc` riêng. Việc sai khác định dạng sẽ khiến quá trình render giao diện của Engine gặp lỗi.

**Ngôn Ngữ Dao Động** tự động nhận diện định dạng ngôn ngữ hiện tại của `Card Desc` và chuyển đổi sang định dạng tương ứng với ngôn ngữ đích được chọn.
Người dùng không cần xác định ngôn ngữ nguồn hoặc lọc Pendulum Card trước khi thực hiện.

### Chuyển đổi Định dạng Ngôn Ngữ

Để chuyển đổi định dạng ngôn ngữ:

- Chọn ngôn ngữ đích từ hộp chọn Ngôn ngữ
- Chọn [Phạm Vi](../../../../Concepts/Vietnamese/Scope.md)
- Nhấn **Áp Dụng Ngôn Ngữ**

Ứng dụng sẽ xác định các Pendulum Card nằm trong [Phạm Vi](../../../../Concepts/Vietnamese/Scope.md) đã chọn và chuyển đổi phần `Card Desc` của chúng sang định dạng ngôn ngữ tương ứng.

Thao tác này chỉ chuyển đổi định dạng phần `Card Desc`, không dịch nội dung văn bản thực tế của lá bài.

### Hoàn tác

**Ngôn Ngữ Dao Động** hỗ trợ Hoàn tác, cho phép người dùng khôi phục phần `Card Desc` về trạng thái trước lần thực hiện Áp dụng gần nhất.

**Hoàn tác** chỉ hỗ trợ một cấp. Người dùng chỉ có thể hoàn tác thao tác áp dụng gần nhất.

Dữ liệu hoàn tác chỉ được lưu trữ tạm thời và sẽ bị mất khi CardEditorX đóng.

<a id="credit-team"></a>
## Quản lý ghi công

![Quản lý ghi công](../../../../Images/Vietnamese/Data/ItemEditor/CreditTeam.png)

**Quản lý ghi công** quản lý thông tin ghi nhận đóng góp (attribution) được thêm vào phần `Desc` của các Card.

Tính năng này chỉ khả dụng trong **[Chỉnh Sửa Dữ Liệu](../../Windows/DataEditor.md)** và **[Chỉnh Sửa Dữ Liệu Omega](../../Windows/OmegaDataEditor.md)**.

Thay vì phải thêm thủ công nội dung ghi nhận đóng góp vào phần mô tả của từng Card, người dùng có thể tạo và quản lý các mục Credit có thể tái sử dụng trong **Credit Database**.

### Credit Database

Thông tin về cấu trúc và các trường dữ liệu của Credit Database được mô tả tại [Cấu trúc Credit Database](../../../../Structure/Vietnamese/CreditStructure.md).

### Áp Dụng Credit

Để áp dụng một Credit:

1. Tạo hoặc chọn một mục Credit từ Credit Database.
2. Chọn [Phạm Vi](../../../../Concepts/Vietnamese/Scope.md).
3. Nhấn **Áp Dụng**.

Credit được chọn sẽ được thêm vào phần mô tả của tất cả các lá bài nằm trong [Phạm Vi](../../../../Concepts/Vietnamese/Scope.md) đã chọn.

Credit được áp dụng theo cấu trúc sau:

Trường hợp có chỉ định Credit Footer:

```text
[Credit Header]
Credit Desc
[Credit Footer]
```

Trường hợp không chỉ định Credit Footer: Credit sẽ kéo dài từ Credit Header đến cuối phần mô tả của lá bài.

Mỗi lá bài chỉ có thể chứa một Credit được áp dụng tại một thời điểm. Khi áp dụng một Credit mới, Credit đã được áp dụng trước đó sẽ bị xóa trước khi Credit mới được thêm vào.

### Xóa Credit

Xóa Credit sẽ xóa Credit đã được áp dụng khỏi các lá bài nằm trong [Phạm Vi](../../../../Concepts/Vietnamese/Scope.md) được chọn.

Ứng dụng xác định Credit dựa trên Credit Header:

- Nếu có chỉ định Credit Footer, vùng Credit sẽ kéo dài từ Credit Header đến hết Credit Footer.
- Nếu không chỉ định Credit Footer, vùng Credit sẽ kéo dài từ Credit Header đến cuối phần mô tả của lá bài.

Chỉ những lá bài nằm trong [Phạm Vi](../../../../Concepts/Vietnamese/Scope.md) được chọn mới bị ảnh hưởng.

### Hoàn tác

**Credit Team** hỗ trợ Hoàn tác, cho phép người dùng khôi phục phần `Card Desc` về trạng thái trước lần thực hiện áp dụng gần nhất.

**Hoàn tác** chỉ hỗ trợ một cấp. Người dùng chỉ có thể hoàn tác thao tác áp dụng gần nhất.

Dữ liệu Hoàn tác chỉ được lưu trữ tạm thời và sẽ bị mất khi CardEditorX đóng.

---

Trở lại:

[← Chỉnh Sửa Dữ Liệu](../../Windows/DataEditor.md)

[← Chỉnh Sửa Dữ Liệu Omega](../../Windows/OmegaDataEditor.md)

[← Chỉnh Sửa BanList](../../Windows/BanListEditor.md)

[← Hướng Dẫn Bắt Đầu](../../GettingStarted.md)
