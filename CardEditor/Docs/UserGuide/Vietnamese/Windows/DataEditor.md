# Chỉnh Sửa Dữ Liệu

DataEditor là công cụ chính trong CardEditorX, được sử dụng để quản lý và chỉnh sửa dữ liệu YuGiOh! Card được lưu trữ trong các tệp Card Database.

Công cụ này cung cấp các chức năng duyệt, giải mã, tìm kiếm, lọc, sắp xếp, thêm, chỉnh sửa, xóa, nhập và xuất dữ liệu Card.

Ngoài ra, DataEditor còn cung cấp các công cụ tạo và chọn hình ảnh Card cũng như hình ảnh Artwork.

<details>

<summary><strong><big>&nbsp;&nbsp;Tổng Quan</big></strong></summary>

</br>

![DataEditor](../../../Images/Vietnamese/Windows/DataEditor/DataEditor.png)

DataEditor hoạt động ở một trong hai chế độ: [Chế độ Độc lập](../../../Concepts/Vietnamese/OperatingMode.md#che-do-doc-lap) hoặc [Chế độ Liên Kết](../../../Concepts/Vietnamese/OperatingMode.md#che-do-lien-ket), tùy thuộc vào việc nó có được kết nối với một Tệp [Card Database](../../../Concepts/Vietnamese/CardData.md#card-database) hay không.

DataEditor luôn lưu trữ và quản lý một [Danh sách gốc](../../../Concepts/Vietnamese/ItemList.md#danh-sach-goc) chứa dữ liệu `Card`

>**Giao diện làm việc chính bao gồm:**

- **Khu vực bên trái**

	- **Card List** — Hiển thị các Card có sẵn từ [Danh sách gốc](../../../Concepts/Vietnamese/ItemList.md#danh-sach-goc) hiện tại.
	- **Nút Lọc Card** — Tìm kiếm và lọc danh sách Card dựa trên dữ liệu đang được hiển thị trên giao diện.
		- Nhấp chuột phải vào nút **Lọc Card** để mở menu lọc Card nâng cao.

- **Khu vực bên phải** 
	- **Hàng trên cùng**

		- **Cột bên trái** — Hiển thị hình ảnh của Card đang được chọn.
		- **Cột bên phải** — Hiển thị dữ liệu của Card đang được chọn.

	- **Thanh công cụ** — Chứa các nút thực hiện thao tác đối với Card đang được chọn.
	- **Hàng dưới cùng**

		- **Cột bên trái** — Hiển thị phần mô tả hiệu ứng (`desc`) của Card đang được chọn.
		- **Right Column** — Hiển thị các String (`str`) của Card đang được chọn.

</details>

---

<details>

<summary><strong><big>&nbsp;&nbsp;Cấu trúc Card Database</big></strong></summary>

</br>

Để xem hướng dẫn chi tiết về cấu trúc Danh Sách Card, xem [Cấu Trúc Card Database](../../../Structure/Vietnamese/CardDatabaseStructure.md).

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Mở một Danh Sách Card</big></strong></summary>

### Để bắt đầu làm việc với dữ liệu Thẻ, mở một tệp Danh Sách Thẻ được hỗ trợ bằng một trong những cách sau:

>Nếu bạn đã đăng ký [Khóa Đăng Ký Windows](../Registry/Registry.md), bạn có thể mở một tệp Danh Sách Thẻ bằng một trong những cách sau:

- Nhấp đúp chuột vào tệp Danh Sách Thẻ (`*.db`, `*.cdb`, `*.sqlite`, `*.xlsx`, `*.ceds`).
- Nhấp chuột phải vào tệp và chọn `Open With`, sau đó chọn `CardEditorX`.
- Mở `CardEditorX` và chọn `Tệp` → `Mở` → `Danh Sách Thẻ` và chọn một tệp Danh Sách Thẻ.
- Mở `CardEditorX` và nhấn tổ hợp phím `Ctrl + O + D`.

>Nếu bạn **CHƯA** đăng ký [Khóa Đăng Ký Windows](../Registry/Registry.md), ybạn chỉ có thể mở tệp Danh Sách Thẻ bằng các cách sau:

- Mở `CardEditorX` và chọn `Tệp` → `Mở` → `Danh Sách Thẻ` và chọn một tệp Danh Sách Thẻ.
- Mở `CardEditorX` và nhấn tổ hợp phím `Ctrl + O + D`.

### Mở DataEditor ở chế độ độc lập

- Chọn `Cửa Sổ` → `Chỉnh Sửa Dữ Liệu`

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Các thao tác cơ bản</big></strong></summary>

</br>

> Nếu bạn đã từng sử dụng [**DataEditorX**](https://github.com/247321453/DataEditorX/blob/master/README.md) hoặc bất kỳ phiên bản phát triển nhánh nào của công cụ này, giao diện và các thao tác cơ bản của DataEditor sẽ rất quen thuộc với bạn.

Các mục dưới đây sẽ hướng dẫn những thao tác phổ biến nhất khi làm việc với dữ liệu Thẻ.

### Thêm/Chỉnh Sửa/Đặt Lại/Làm Trống/Xóa Card

Các thao tác này cực kỳ đơn giản, tôi không nghĩ chúng sẽ cần tài liệu hướng dẫn. 😂

### Lọc Thẻ

Tính năng này sử dụng dữ liệu hiện đang được hiển thị trên giao diện để lọc danh sách Card.

Cách thức lọc được quyết định bởi **Chế độ lọc** được thiết lập tại:

[Cài Đặt → Cấu Hình → Xử lý Dữ Liệu → Chế độ Lọc](../Settings/Configuration.md#che-do-loc)

Để xóa toàn bộ quy tắc lọc và khôi phục Card List về trạng thái ban đầu:

1. Nhấp chuột phải vào nút **Lọc Thẻ**
2. Chọn **Xóa Bộ Lọc** từ Menu nội dung

### Sắp xếp Thẻ

Tính năng **Lọc Thẻ** dùng để sắp xếp Card List theo các quy tắc đã được thiết lập tại:

[Cài Đặt → Cấu Hình → Cài đặt Sắp Xếp](../Settings/Configuration.md#L120).

Các quy tắc sắp xếp đã thiết lập sẽ tự động được áp dụng mỗi khi Card List được tải hoặc làm mới.

Các quy tắc sắp xếp được xử lý theo thứ tự từ trên xuống dưới. Một quy tắc nằm bên dưới chỉ được sử dụng như tiêu chí sắp xếp bổ sung khi quy tắc phía trên không thể xác định thứ tự.

Ví dụ: Nếu **ID** được đặt làm quy tắc sắp xếp đầu tiên, Card List sẽ có thứ tự duy nhất dựa trên ID của từng Card. Vì vậy, mọi quy tắc được đặt bên dưới sẽ không còn tác dụng.

Để khôi phục Card List về thứ tự ban đầu, hãy nhấp chuột phải vào nút **Sắp xếp Thẻ**.

### Tập lệnh Thẻ

Nút **Script** sẽ tìm kiếm các tệp Tập lệnh Thẻ tương ứng với Card ID của Card đang được chọn và mở tab **Soạn Thảo Mã**.

Phạm vi tìm kiếm được xác định bởi chế độ hoạt động hiện tại:

- [Chế độ độc lập](../../../Concepts/Vietnamese/OperatingMode.md#che-do-doc-lap): Tìm kiếm trong toàn bộ thư mục [Nguồn Dữ Liệu](../Settings/Configuration.md#nguon-du-lieu).
- [Chế độ liên kết](../../../Concepts/Vietnamese/OperatingMode.md#che-do-lien-ket): Tìm kiếm trong toàn bộ thư mục cha của file [Card Database](../../../Concepts/Vietnamese/CardData.md#card-database) đang mở (bao gồm tất cả các thư mục con bên trong), đồng thời tìm kiếm trong toàn bộ thư mục [Nguồn Dữ Liệu](../Settings/Configuration.md#nguon-du-lieu).

Các tệp Tập lệnh Thẻ được tìm kiếm phải có tên theo định dạng `c{id}.lua`, trong đó `id` là Card ID của Card đang được chọn.

Nếu tìm thấy nhiều tệp Tập Lệnh Thẻ phù hợp, mỗi tệp sẽ được mở trong một tab **Soạn Thảo Mã** riêng biệt.

Nếu không tìm thấy bất kỳ tệp Tập lệnh Thẻ nào phù hợp, **DataEditor** sẽ tự động tạo một tệp Tập lệnh mới trong thư mục `script`, nằm trong thư mục cha của file Card List đang mở. Tên tệp được đặt theo ID của Card đang được chọn:

```text
<Card List Parent Folder>/
├── cards.cdb
└── script/
    └── c<id>.lua
```

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Các thao tác nâng cao</big></strong></summary>

### Lọc Thẻ

Chức năng **Lọc Thẻ** cho phép lọc các Card trong [Danh Sách Gốc](../../../Concepts/Vietnamese/ItemList.md#danh-sach-goc) dựa trên các tùy chọn và dữ liệu được thiết lập trực tiếp trên giao diện Editor.

Cách sử dụng:

- Trên giao diện Editor, chọn một hoặc nhiều tùy chọn làm điều kiện lọc.
- Nhấn nút Lọc Thẻ.
- Ứng dụng sẽ thực hiện lọc các Card trong [Danh Sách Gốc](../../../Concepts/Vietnamese/ItemList.md#danh-sach-goc) theo những điều kiện đã chọn và hiển thị thông báo kết quả.

Để Xóa bộ lọc: Nhấp chuột phải vào nút **Lọc Thẻ**, sau đó chọn **Xóa Bộ Lọc** từ menu ngữ cảnh để xóa điều kiện lọc và khôi phục [Danh Sách Gốc](../../../Concepts/Vietnamese/ItemList.md#danh-sach-goc) về trạng thái ban đầu.

Để mở thiết lập So Sánh Chuỗi: Nhấp chuột phải vào nút **Lọc Thẻ**, sau đó chọn **Cài đặt Lọc** từ menu ngữ cảnh để mở giao diện thiết lập các tùy chọn so sánh chuỗi.

Để xem chi tiết về các chức năng lọc nâng cao khác, chẳng hạn như lọc Card thông qua tham chiếu đến một tệp khác hoặc lọc Card theo ngôn ngữ, xem [Lọc Thẻ](../Card/FilterCard/FilterCard.md).

### Ngôn Ngữ Dao Động

**Ngôn Ngữ Dao Động** tự động chuyển đổi định dạng `Card Desc` của các Pendulum Card giữa những định dạng ngôn ngữ được hỗ trợ. Nó được thiết kế dành riêng cho các Card Pendulum.

Công cụ sẽ tự động nhận diện định dạng ngôn ngữ được sử dụng trong trường `desc` của Card, cho phép chuyển đổi trường `dess` giữa các định dạng ngôn ngữ được hỗ trợ.

Nhấn **Xem trước** để mở cửa sổ **Xem Trước**, hoặc chọn một ngôn ngữ rồi nhấn **Áp dụng** để tự động áp dụng định dạng đã chọn vào trường `desc` của Card.

Để xem hướng dẫn chi tiết về tính năng **Ngôn Ngữ Dao Động**, xem [Chỉnh Sửa Item](../Data/ItemEditor/ItemEditor.md#ngon-ngu-dao-dong)

### Chọn / Tạo Hình Ảnh

#### Chọn Artwork

Cho phép bạn chọn một tệp hình ảnh Artwork và sao chép nó vào thư mục được thiết lập tại:

[Cài Đặt → Cấu Hình → Cài Đặt Hình Ảnh → Thư mục Artwork](../Settings/Configuration.md#thu-muc-artwork).

Hình ảnh được chọn sẽ được sao chép vào thư mục **Thư mục Artwork** đã cấu hình và được lưu với tên tệp theo định dạng `<id>.png`.

#### Chọn Hình Ảnh

Cho phép bạn chọn một tệp hình ảnh Card và sao chép nó đến vị trí lưu trữ đầu ra đã được cấu hình.

Vị trí lưu trữ sẽ phụ thuộc vào chế độ hiện tại của DataEditor:

- **[Chế độ Độc lập](../../../Concepts/Vietnamese/OperatingMode.md#che-do-doc-lap)** - Khi DataEditor hoạt động ở **Chế độ Độc lập**, hình ảnh sẽ được sao chép vào thư mục được thiết lập tại: [Cài Đặt → Cấu Hình → Cài Đặt Hình Ảnh → Thư mục ảnh xuất](../Settings/Configuration.md#thu-muc-anh-xuat).
- **[Chế độ Liên Kết](../../../Concepts/Vietnamese/OperatingMode.md#che-do-lien-ket)** — Khi DataEditor hoạt động ở **Chế độ Liên Kết** vị trí lưu trữ sẽ được xác định bởi thiết lập Output tại: [Cài Đặt → Cấu Hình → Cài Đặt Hình Ảnh → Output](../Settings/Configuration.md#output) setting.

    - Nếu **Output** được đặt là `pics`, hình ảnh sẽ được sao chép vào:
    ```text
    <Database Parent Folder>/pics/<id>.png
    ```
    - Nếu **Output** được đặt là `picsGene`, hình ảnh sẽ được sao chép vào:
    ```text
    <Database Parent Folder>/picsGene/<id>.png
    ```

Hình ảnh được chọn sẽ được lưu với tên tệp chính là Card ID của Card hiện tại.

#### Tạo Hình Ảnh Card

Tính năng này tự động tạo hình ảnh cho Card đang được chọn và lưu vào thư mục đầu ra đã được cấu hình.

Vị trí lưu hình ảnh được xác định theo cùng nguyên tắc với tính năng **Select Image**.

Hình ảnh Card được tạo trực tiếp từ dữ liệu của Cảd đang được chọn. Phần Artwork sẽ được tải từ thư mục được thiết lập tại:

[Cài Đặt → Cấu Hình → Cài Đặt Hình Ảnh → Thư mục Artwork](../Settings/Configuration.md#thu-muc-artwork).

Đối với các thiết lập cho trạng thái **Tràn Viền**, nhấp chuột phải vào nhóm ba nút **Tạo/Chọn Ảnh** ở cạnh phải của giao diện **DataEditor** để mở cửa sổ tùy chọn. 

### Chỉnh Sửa Item

Để xem hướng dẫn chi tiết về cách sử dụng ItemEditor và các tính năng của công cụ này, hãy tham khảo: [Chỉnh Sửa Item](../Data/ItemEditor/ItemEditor.md).

</details>

---

Tiếp theo:

[Soạn Thảo Mã →](./CodeEditor.md)

Trước đó:

[← Cấu Hình](../Settings/Configuration.md)

[← Chỉnh Sửa Item](../Data/ItemEditor/ItemEditor.md).

[← Hướng Dẫn Bắt Đầu](../GettingStarted.md)
