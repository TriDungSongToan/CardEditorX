# Chỉnh Sửa BanList

BanListEditor là giao diện dùng để xem và chỉnh sửa tệp BanList (`*.lflist.conf`).

<details>

<summary><strong><big>&nbsp;&nbsp;Tổng Quan</big></strong></summary>

</br>

![BanList Editor](../../../Images/Vietnamese/Windows/BanListEditor/BanListEditor.png)

**Không gian làm việc chính bao gồm:**

- **Khu vực bên trái**
	- **BanList Information** - Hiển thị thông tin của BanList đang được chọn.
	- **Card BanList Information** - Hiển thị thông tin của Card đang được chọn.
	- **Function Button** - Chứa các nút thực hiện thao tác trên BanList và Card được chọn.
- **Khu vực bên phải** - Giao diện được chia thành bốn khu vực, mỗi khu vực đại diện cho một trạng thái giới hạn của BanList:
	- Card bị cấm
	- Card bị giới hạn
	- Card bị bán giới hạn
	- Card không bị giới hạn

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Mở một BanList</big></strong></summary>

### Để bắt đầu làm việc với dữ liệu lá bài, hãy mở một tệp BanList được hỗ trợ bằng một trong các phương pháp sau:

>Nếu bạn đã đăng ký [Khóa Đăng Ký Windows](../Registry/Registry.md), bạn có thể mở tệp BanList bằng một trong những cách sau:

- Nhấp đúp chuột vào tệp BanList (`*.lflist.conf`).
- Nhấp chuột phải vào tệp, chọn `Open With`, sau đó chọn `CardEditorX`.
- Mở `CardEditorX` và chọn `Tệp` → `Mở` → `Danh Sách Cấm` để chọn tệp BanList.
- Mở `CardEditorX` và nhấn tổ hợp phím `Ctrl + O + B`.

>Nếu bạn **CHƯA** đăng ký [Khóa Đăng Ký Windows](../Registry/Registry.md), bạn chỉ có thể mở tệp BanList bằng các cách sau:

- Mở `CardEditorX` và chọn `Tệp` → `Mở` → `Danh Sách Cấm` để chọn tệp BanList.
- Mở `CardEditorX` và nhấn tổ hợp phím `Ctrl + O + B`.

### Mở một BanListEditor trống:

- Từ Cửa sổ chính của ứng dụng, chọn `Cửa Sổ` → `Danh Sách Cấm`

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Các thao tác cơ bản</big></strong></summary>

### Làm việc với BanList
- Chọn một BanList từ danh sách thả xuống **BanList** để tải thông tin và danh sách các lá bài của BanList đó.
- Chỉnh sửa **Tên BanList** hoặc bật/tắt tùy chọn **Danh Sách Trắng** khi cần.
- Sử dụng các nút trong khu vực BanList để quản lý tệp:
	- **Mới**: Tạo một BanList mới.
	- **Mở**: Mở một tệp BanList khác.
	- **Lưu**: Lưu các thay đổi vào BanList hiện tại.
	- **Xóa**: Xóa BanList đang được chọn.
	- **Làm Trống**: Xóa toàn bộ lá bài và làm trống thông tin BanList.
	- **Duyệt**: Chọn một tệp BanList từ thư mục.
- Sử dụng menu bên cạnh **Save** để tạo tệp mới, đổi tên tệp hiện tại, lưu một bản sao bằng chức năng **Save As** hoặc chọn thư mục **Save**.

**Lưu ý:** Các thay đổi trong trình chỉnh sửa sẽ chưa được ghi vào tệp cho đến khi bạn nhấn **Lưu**.

### Thêm một BanList mới

1. Chọn nút **Mới**, một cửa sổ Popup sẽ xuất hiện.
2. Nhập tên tệp mới.
3. Nhấn **Duyệt** để chọn vị trí muốn lưu tệp.
4. Nhấn nút **Mới** trong cửa sổ Popup để tạo BanList mới.

Các thao tác **Đổi Tên** và **Lưu Như** cũng được thực hiện theo quy trình tương tự như tạo tệp mới.

### Thêm một Card

1. Nhập ID của lá bài vào trường **Card ID**.
2. Nhập tên lá bài vào trường **Tên Card** nếu cần.
3. Chọn cấp độ giới hạn trong danh sách **Limit**

	- **Bị Cấm**: Không được phép sử dụng bản sao nào.
	- **Giới Hạn**:Chỉ được sử dụng tối đa 1 bản sao.
	- **Bán Giới Hạn**: Được sử dụng tối đa 2 bản sao.
	- **Không Giới Hạn**: Được sử dụng từ 3 bản sao trở lên.

4. Chọn **Thêm**.

Card sẽ được thêm vào danh sách trạng thái tương ứng ở khu vực bên phải.

### Chỉnh sửa Card

1. Chọn một Card từ bất kỳ danh sách trạng thái nào.
2. Cập nhật ID, tên hoặc cấp độ giới hạn của Card trong khu vực **Thông tin Thẻ BanList**.
3. Chọn **Sửa**.

Bạn cũng có thể chỉnh sửa trực tiếp các cột **ID**, **Tên** và **Trạng Thái** trong danh sách trạng thái.

Sau khi thay đổi **Trạng Thái** của một Card, hãy chọn **Làm Mới** để đưa Card vào đúng danh sách trạng thái tương ứng.

### Xóa Card

- Chọn một hoặc nhiều Card trong danh sách trạng thái. Bấm giữ phím `Ctrl` hoặc `Shift` để chọn nhiều Card cùng lúc.
- Nhấp chuột phải vào vùng đã chọn và chọn **Xóa**.

### Tìm kiếm và sắp xếp Cards

- Nhập **ID** và/hoặc **Tên Card**, sau đó chọn **Lọc** để lọc và hiển thị những Card phù hợp trong tất cả danh sách trạng thái.
- Chọn **Sắp Xếp** để áp dụng các thiết lập sắp xếp hiện tại.
- Chọn **Làm Mới** để cập nhật các danh sách trạng thái sau khi chỉnh sửa trực tiếp trạng thái của Card.

### Lưu thay đổi

Chọn **Lưu** sau khi hoàn tất các chỉnh sửa.

Khi làm việc với một **BanList** mới hoặc chưa được lưu, ứng dụng sẽ yêu cầu bạn chọn tên tệp và vị trí lưu.

</details>

<details>

<summary><strong><big>&nbsp;&nbsp;Các thao tác nâng cao</big></strong></summary>

### Trình Chỉnh Sửa Item

Để xem hướng dẫn chi tiết về cách sử dụng ItemEditor và các tính năng của nó, hãy tham khảo [Trình Chỉnh Sửa Item](../Data/ItemEditor/ItemEditor.md).

</details>

### Ghi chú: Tôi không chắc tính năng này sẽ được sử dụng thường xuyên tới mức nào, nhưng cứ để nó ở đây phòng khi cần. 😄

ㄟ( ▔, ▔ )ㄏ

---

Tiếp theo:

[Chỉnh Sửa Bộ Bài →](./DeckEditor.md)

Trước đó:

[← Soạn Thảo Mã](./CodeEditor.md)

[← Chỉnh Sửa Items](../Data/ItemEditor/ItemEditor.md)

[← Hướng Dẫn Bắt Đầu](../GettingStarted.md)
