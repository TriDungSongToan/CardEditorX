# Lọc Thẻ

## Tổng Quan

**Filter Card** là tính năng cho phép lọc các Card nằm trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) của Tab hiện tại bằng một tệp khác, hoặc dựa trên chính ngôn ngữ được sử dụng trong nội dung `Desc` của các Card. 

Tính năng này chỉ khả dụng trong **DataEditor** và **OmegaDataEditor**.

Filter Card hỗ trợ ba phương thức lọc:

- **Filter by Database File**: Sử dụng dữ liệu từ một tệp [Card Database](../../../../Concepts/Vietnamese/CardData.md#card-database) khác làm nguồn tham chiếu để lọc các Card trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list).

- **Filter by Deck File**: Sử dụng dữ liệu từ một tệp [Deck]() làm nguồn tham chiếu để lọc các Card trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list).

- **Filter by Language**: Sử dụng nội dung `Desc` của các Card trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) để xác định ngôn ngữ và thực hiện lọc.

<a id="filter-by-database"></a>
## I. Lọc bằng Tệp Cơ Sở Dữ Liệu

![FilterByCDB](../../../../Images/Vietnamese/Card/FilterCard/FilterByCDB.png)

1. Nhập đường dẫn đến một tệp [Card Database](../../../../Concepts/Vietnamese/CardData.md#card-database) vào hộp văn bản **Đường dẫn tệp lọc**

- Để biết hướng dẫn về cách nhập đường dẫn tệp hoặc thư mục, hãy xem [Nhập Đường Dẫn](../../../../Concepts/Vietnamese/PathInput.md).

2. Chọn một trong hai chế độ lọc:

- **Các Card khác biệt**: Chỉ giữ lại các Card trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) có Card ID không tồn tại trong file [Card Database](../../../../Concepts/Vietnamese/CardData.md#card-database) được chọn ở bước 1.

- **Các Card trùng lặp**: Chỉ giữ lại các Card trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) có Card ID cũng tồn tại trong file [Card Database](../../../../Concepts/Vietnamese/CardData.md#card-database) được chọn ở bước 1.

3. Bấm nút **Lọc**

Sau khi bấm nút **Lọc**, ứng dụng sẽ đọc tệp [Card Database](../../../../Concepts/Vietnamese/CardData.md#card-database) được chọn ở bước 1 để tạo [Danh Sách Bổ Sung](../../../../Concepts/Vietnamese/ItemList.md#supplementary-list), sau đó sử dụng [Danh Sách Bổ Sung](../../../../Concepts/Vietnamese/ItemList.md#supplementary-list) để lọc các Card trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) của Tab hiện tại theo chế độ lọc đã chọn.

<a id="filter-by-deck"></a>
## II. Lọc bằng Tệp Bộ Bài

![FilterByCDB](../../../../Images/Vietnamese/Card/FilterCard/FilterByYDK.png)

1. Nhập đường dẫn đến một tệp **Deck** vào hộp văn bản **Đường dẫn tệp lọc**

- Để biết hướng dẫn về cách nhập đường dẫn tệp hoặc thư mục, hãy xem [Nhập Đường Dẫn](../../../../Concepts/Vietnamese/PathInput.md).

2. Chọn một trong hai chế độ lọc:

- **Các Card khác biệt**: Chỉ giữ lại các Card trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) có Card ID không tồn tại trong file [Deck]() được chọn ở bước 1.

- **Các Card trùng lặp**: Chỉ giữ lại các Card trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) có Card ID cũng tồn tại trong file [Deck]() được chọn ở bước 1.

3. Bấm nút **Lọc**

Sau khi bấm nút **Lọc**, ứng dụng sẽ đọc tệp [Deck]() được chọn ở bước 1 để tạo [Danh Sách Bổ Sung](../../../../Concepts/Vietnamese/ItemList.md#supplementary-list), sau đó sử dụng [Danh Sách Bổ Sung](../../../../Concepts/Vietnamese/ItemList.md#supplementary-list) để lọc các Card trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) của Tab hiện tại theo chế độ lọc đã chọn.

<a id="filter-by-language"></a>
## III. Lọc theo Ngôn ngữ

![FilterByCDB](../../../../Images/Vietnamese/Card/FilterCard/FilterByLang.png)

### 1. Filter by Language

**Filter by Language** là tính năng cho phép lọc các Card trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) dựa trên ngôn ngữ được sử dụng trong nội dung `Desc` của các Card.

Hiện tính năng này chỉ hỗ trợ các ngôn ngữ sau:

- Tiếng Anh (EN-US)
- Tiếng Việt (VI-VN)
- Tiếng Trung (ZH-CN)
- Tiếng Nhật (JA-JP)
- Tiếng Hàn (KO-KR)

**Chế độ lọc:** Có hai chế độ lọc:

- **Bao gồm ngôn ngữ:** Giữ lại các Card có nội dung `Desc` chứa ngôn ngữ được chọn.
- **Loại trừ ngôn ngữ:** Giữ lại các Card có nội dung `Desc` không chứa ngôn ngữ được chọn.

**Cách Sử Dụng:**

1. Chọn một ngôn ngữ muốn sử dụng để lọc trong danh sách thả xuống.

2. Chọn chế độ lọc:

- **Bao gồm ngôn ngữ:** Chỉ giữ lại các Card có nội dung `Desc` chứa ngôn ngữ được chọn.
- **Loại trừ ngôn ngữ:** Chỉ giữ lại các Card có nội dung `Desc` không chứa ngôn ngữ được chọn.

3. Bấm nút **Lọc**.

### 2. Lọc theo Ngôn ngữ Dao Động

**Filter by Pendulum Language** là tính năng cho phép lọc các **Card Pendulum** trong [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) dựa trên định dạng nội dung `Desc` của chúng.

Các **Card Pendulum** có định dạng `Desc` riêng tùy theo Game Engine và ngôn ngữ, tính năng này cho phép xác định và lọc Card dựa trên các định dạng tương ứng.

Các định dạng ngôn ngữ được hỗ trợ không bị giới hạn cố định. Có thể tùy ý bổ sung các định dạng mới.

**Lưu ý:** Khi sử dụng tính năng này, các Card không phải Pendulum sẽ mặc định bị ẩn khỏi kết quả lọc.

**Chế độ lọc:** Có hai chế độ lọc:

- **Bao gồm ngôn ngữ:** Giữ lại các Card có nội dung `Desc` chứa ngôn ngữ được chọn.
- **Loại trừ ngôn ngữ:** Giữ lại các Card có nội dung `Desc` không chứa ngôn ngữ được chọn.

**Cách Sử Dụng:**

1. Chọn một ngôn ngữ muốn sử dụng để lọc trong danh sách thả xuống.

2. Chọn chế độ lọc:

- **Bao gồm ngôn ngữ:** Chỉ giữ lại các Card có nội dung `Desc` chứa ngôn ngữ được chọn.
- **Loại trừ ngôn ngữ:** Chỉ giữ lại các Card có nội dung `Desc` không chứa ngôn ngữ được chọn.

3. Bấm nút **Lọc**.

## IV. Xóa Bộ Lọc

Sau khi thực hiện lọc, nếu muốn khôi phục [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) về trạng thái ban đầu (loại bỏ tất cả các điều kiện lọc đã áp dụng), hãy thực hiện các bước sau:

- Tại Tab Item hiện tại, nhấn chuột phải vào nút **Lọc Thẻ**.

- Chọn **Xóa bộ lọc** trong menu ngữ cảnh.

Sau khi thực hiện, các điều kiện lọc đã áp dụng sẽ được xóa và [Danh Sách Gốc](../../../../Concepts/Vietnamese/ItemList.md#primary-list) được khôi phục về trạng thái ban đầu.

---

Trước đó:

[← Chỉnh Sửa Dữ Liệu](../../Windows/DataEditor.md)

[← Chỉnh Sửa Dữ Liệu Omega](../../Windows/OmegaDataEditor.md)
