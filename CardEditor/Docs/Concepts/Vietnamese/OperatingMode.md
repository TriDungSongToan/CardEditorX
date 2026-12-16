# Chế Độ Hoạt Động

**DataEditor** và **Omega DataEditor** hỗ trợ hai chế độ hoạt động: **Chế độ độc lập (Standalone Mode)** và **Chế độ liên kết (Linked Mode)**.

<a id="standalone-mode"></a>
## Chế độ độc lập

Trong chế độ độc lập, **Editor** hoạt động hoàn toàn độc lập và chỉ giữ dữ liệu trong bộ nhớ RAM. **Editor** không thiết lập kết nối đến bất kỳ file Database nào.

#### Xử lý dữ liệu

- Các thao tác thêm, sửa, xóa và các thao tác dữ liệu khác được thực hiện trực tiếp trên View.
- Mọi thay đổi được cập nhật ngay lập tức trên giao diện.
- Dữ liệu chỉ tồn tại trong bộ nhớ RAM của Editor và không được lưu trữ vào bất kỳ file nào.
- Toàn bộ dữ liệu sẽ bị mất khi Editor đóng.

#### Xử lý hình ảnh

Đối với các chức năng **Chọn Ảnh** và **Tạo Ảnh**, Editor sẽ xuất hình ảnh vào thư mục **Thư mục ảnh xuất**.

Thư mục này được cấu hình tại:

```text
Cài đặt → Cấu hình → Cài đặt Hình ảnh → Thư mục ảnh xuất
```

<a id="linked-mode"></a>
## Chế độ liên kết

Trong chế độ liên kết, **Editor** duy trì kết nối với một file Database.

Dữ liệu được lưu trữ trong bộ nhớ RAM của **Editor** và thông thường sẽ luôn được đồng bộ với dữ liệu trong Database.

#### Xử lý dữ liệu

Đối với các thao tác thêm, sửa, xóa và các thao tác dữ liệu khác, **Editor** thực hiện theo trình tự:

- **Xử lý Database:** **Editor** thực hiện thao tác trên Database trước.
- **Xác thực kết quả:** **Editor** kiểm tra kết quả thực hiện thao tác tại Database.
- **Cập nhật View:** Chỉ khi thao tác trên Database thành công, **Editor** mới tiến hành cập nhật dữ liệu tương ứng trên View.

Cơ chế này giúp đảm bảo dữ liệu hiển thị trên View được cập nhật theo kết quả xử lý tại Database.

#### Xử lý hình ảnh

Đối với các chức năng **Chọn Ảnh** và **Tạo Ảnh**, **Editor** sẽ xuất hình ảnh vào thư mục **OutPut** được xác định theo tùy chọn trong phần cấu hình:

```text
Cài đặt → Cấu hình → Cài đặt Hình ảnh → Output
```

Có hai tùy chọn **Output**:

- pics: Lưu trữ các hình ảnh được tạo ra trong thư mục `pics`.
- picsGene: Lưu trữ các hình ảnh được tạo ra trong thư mục `picsGene`.

Cả hai thư mục này đều nằm trong thư mục gốc của tệp Card Database được liên kết.

#### Tùy chọn mặc định: `pics`.

Khi sử dụng tùy chọn này, nếu thư mục `pics` chưa tồn tại, ứng dụng sẽ tự động tạo thư mục `pics` trong thư mục gốc của file Card Database đang được liên kết.

Ví dụ dưới đây minh họa cấu trúc thư mục:

```text
Root Folder/
├── cards.cdb
├── pics/
│   ├── 100001.png
│   ├── 100002.png
│   └── ...
|
└── picsGene/
    ├── 100001.png
    ├── 100002.png
    └── ...
```

**Lưu ý:** Nếu không muốn các hình ảnh được xuất ra ghi đè lên những hình ảnh đã tồn tại trong thư mục `pics`, hãy chuyển tùy chọn **Output** sang `picsGene`.

Khi đó, các hình ảnh được xuất ra sẽ được lưu trong thư mục `picsGene`, giúp tách biệt hình ảnh mới với hình ảnh đang được lưu trữ trong thư mục `pics`.

---

Trở lại:

[← Cấu Hình](../../UserGuide/Vietnamese/Settings/Configuration.md)

[← Chỉnh Sửa Dữ Liệu](../../UserGuide/Vietnamese/Windows/DataEditor.md)

[← Chỉnh Sửa Dữ Liệu Omega](../../UserGuide/Vietnamese/Windows/OmegaDataEditor.md)

[← Tạo hình ảnh](../../UserGuide/Vietnamese/Card/CreateImage/CreateImage.md)

[← Quản Lý Độ Hiếm](../../UserGuide/Vietnamese/Manager/RarityManager.md)

[← Quản Lý Điểm Genesys](../../UserGuide/Vietnamese/Manager/GenesysManager.md)
