# Item List

## Tổng quan

CardEditorX sử dụng hai loại Danh sách Item khi thực hiện các thao tác quản lý dữ liệu: **Danh sách gốc** và **Danh sách bổ sung**.

Các thuật ngữ này giúp phân biệt một cách nhất quán giữa dữ liệu hiện có do **Editor** quản lý và dữ liệu bên ngoài được nhập vào để xử lý.

<a id="primary-list"></a>
## Danh sách gốc

**Danh sách gốc** là tập hợp các item đang được lưu trữ và quản lý bởi **Editor** hiện đang hoạt động.

Mỗi Tab Item được hỗ trợ sẽ duy trì một Danh sách gốc riêng:

| Tab Item        | Loại Item     |
|-----------------|---------------|
| DataEditor      | `Card`        |
| OmegaDataEditor | `CardOmega`   |
| BanListEditor   | `CardBanList` |

**Danh sách gốc** chứa dữ liệu chính hiện đang được quản lý bởi **Editor** đang hoạt động.

Các thao tác chỉnh sửa item hiện có hoặc thêm item mới nhìn chung đều áp dụng những thay đổi lên danh sách này.

<a id="supplementary-list"></a>
## Danh sách bổ sung

**Danh sách bổ sung** là một tập hợp item riêng biệt, được tải từ nguồn dữ liệu bên ngoài để phục vụ các thao tác quản lý dữ liệu.

Danh sách này được sử dụng bởi các tính năng như:

- **Nhập dữ liệu**
- **Thay thế trường**
- **Lọc**

**Danh sách bổ sung** đóng vai trò là nguồn dữ liệu được nhập vào. Các item trong danh sách này sẽ được so sánh với **Danh sách gốc**, thường dựa trên ID của chúng, nhằm xác định xem cần cập nhật các item hiện có hay thêm các item mới.

**Danh sách bổ sung** hoàn toàn độc lập với **Danh sách gốc** và không đại diện cho tập dữ liệu chính được quản lý bởi **Editor** đang hoạt động.

<a id="usage-of-lists"></a>
## Cách sử dụng các danh sách

Bảng dưới đây tóm tắt mục đích của từng loại danh sách:

| Danh sách              | Mục đích          |
|------------------------|-------------------|
| **Danh sách gốc**      | Lưu trữ các item hiện đang được quản lý bởi **Editor** đang hoạt động. |
| **Danh sách bổ sung**  | Lưu trữ các item được tải từ nguồn dữ liệu bên ngoài để phục vụ các thao tác quản lý dữ liệu. |

Các thuật ngữ **Danh sách gốc** và **Danh sách bổ sung** được sử dụng xuyên suốt các tài liệu nhằm phân biệt hai tập hợp dữ liệu nói trên.

---

Trở lại:

[← Chỉnh Sửa Dữ Liệu](../../UserGuide/Vietnamese/Windows/DataEditor.md)

[← Chỉnh Sửa Dữ Liệu Omega](../../UserGuide/Vietnamese/Windows/OmegaDataEditor.md)

[← Chỉnh Sửa BanList](../../UserGuide/Vietnamese/Windows/BanListEditor.md)

[← Lọc Thẻ](../../UserGuide/Vietnamese/Card/FilterCard/FilterCard.md)

[← Tạo hình ảnh](../../UserGuide/Vietnamese/Card/CreateImage/CreateImage.md)

[← Chỉnh Sửa Items](../../UserGuide/Vietnamese/Data/ItemEditor/ItemEditor.md)
