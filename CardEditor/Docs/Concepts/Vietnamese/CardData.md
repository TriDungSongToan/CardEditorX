<a id="card-data"></a>
# Dữ Liệu Thẻ

Tài liệu này định nghĩa hai khái niệm cốt lõi trong hệ thống quản lý dữ liệu thẻ của CardEditorX: **Card Database** và **Card List**.
Hai khái niệm này đại diện cho hai giai đoạn khác nhau trong quá trình lưu trữ, tải và xử lý dữ liệu thẻ.

<a id="database"></a>
## Cơ Sở Dữ Liệu

Database là một tập hợp dữ liệu được tổ chức và lưu trữ theo một cấu trúc nhất định, nhằm phục vụ việc truy xuất, quản lý, cập nhật và xử lý thông tin.

Database không bị giới hạn bởi một định dạng lưu trữ hoặc phần mở rộng tệp cụ thể. Tùy thuộc vào hệ thống và mục đích sử dụng, dữ liệu có thể được lưu trữ dưới nhiều hình thức khác nhau, chẳng hạn như cơ sở dữ liệu quan hệ, bảng tính hoặc các tài liệu có cấu trúc.

<a id="card-database"></a>
## Cơ Sở Dữ Liệu Thẻ

**Card Database** (Cơ Sở Dữ Liệu Thẻ) là nguồn dữ liệu chứa thông tin về các thẻ bài, được tổ chức theo một cấu trúc mà CardEditorX có thể nhận diện và xử lý.

Trong phạm vi CardEditorX, **Card Database** không đồng nghĩa là, và không bắt buộc phải là, một cơ sở dữ liệu SQLite hay một định dạng tệp cụ thể. Bất kỳ tệp nào có khả năng cung cấp đầy đủ dữ liệu thẻ theo cấu trúc được hỗ trợ đều có thể được xem là một **Card Database**.

Các định dạng được hỗ trợ bao gồm:

- SQLite: Các tệp cơ sở dữ liệu SQLite, chẳng hạn như `.cdb`, `.db`, `.bytes` và `.sqlite`.
- Excel: Các tệp bảng tính, chẳng hạn như `.xlsx`, `.xlsm`, `.xltx` và `.xltm`.
- Text: Các tệp văn bản có cấu trúc và tuân theo định dạng dữ liệu được hỗ trợ.
- JSON: Các tệp dữ liệu JSON, chẳng hạn như `.json`, `.ceds` và các tệp `.txt` sử dụng cấu trúc JSON.

Do đó, khái niệm **Card Database** được xác định dựa trên khả năng cung cấp dữ liệu thẻ tương thích, thay vì định dạng hoặc phần mở rộng của tệp.

<a id="card-list"></a>
## Danh Sách Thẻ

**Card List** (Danh Sách Thẻ) là thuật ngữ tổng quát được sử dụng trong CardEditorX để chỉ các cấu trúc dữ liệu dạng danh sách chứa thông tin thẻ bài.

**Card List** không đại diện cho một kiểu dữ liệu cụ thể hay một cấu trúc dữ liệu duy nhất. Đây là khái niệm tổng quát bao hàm nhiều kiểu danh sách dữ liệu thẻ khác nhau, được xây dựng từ các class tương ứng với mục đích xử lý của từng module.

Khác với **Card Database**, **Card List** không đại diện cho một tệp dữ liệu nguồn. Đây là các cấu trúc dữ liệu được hình thành sau khi **Card Database** được tải và chuyển đổi thành công vào ứng dụng.

Các module trong CardEditorX sử dụng những kiểu dữ liệu **Card List** tương ứng như sau:

| Module             | Kiểu dữ liệu               |
|--------------------|----------------------------|
| DataEditor         | `List<Card>`               |
| Omega DataEditor   | `List<CardOmega>`          |
| BanListEditor      | `List<CardBanList>`        |
| Rarity Manager     | `List<RarityCard>`         |
| Genesys Manager    | `List<GenesysCarrd>`       |

Mặc dù sử dụng các class và cấu trúc dữ liệu khác nhau, những danh sách này đều được gọi chung là **Card List** trong phạm vi tài liệu và kiến trúc của CardEditorX.

Bất kể dữ liệu nguồn được lưu trữ dưới định dạng **SQLite**, **Excel**, **Text** hay **JSON**, CardEditorX đều chuyển đổi dữ liệu đó sang cấu trúc **Card List** cần thiết phù hợp với Module hiện tại trước khi thực hiện các thao tác xử lý.

<a id="conversion"></a>
## Chuyển đổi giữa các kiểu dữ liệu

Một số kiểu dữ liệu **Card List** có những thuộc tính chung hoặc tương thích với nhau, cho phép chuyển đổi dữ liệu qua lại với nhau thông qua quá trình ánh xạ và chuyển đổi dữ liệu giữa các kiểu đối tượng tương ứng.

Tuy nhiên, khả năng chuyển đổi không đồng nghĩa với việc các kiểu dữ liệu có cấu trúc và thông tin hoàn toàn tương đương.

Mỗi kiểu dữ liệu có thể chứa những thuộc tính riêng, phục vụ cho mục đích xử lý của module tương ứng. Vì vậy, trong quá trình chuyển đổi:

- Các thuộc tính có cùng ý nghĩa và tương thích có thể được ánh xạ sang kiểu dữ liệu đích.
- Những thuộc tính không tồn tại trong kiểu dữ liệu đích có thể không được giữ lại.
- Những thông tin đặc thù của một kiểu dữ liệu có thể bị mất khi chuyển đổi sang kiểu dữ liệu khác.
- Không phải tất cả các kiểu dữ liệu đều có thể chuyển đổi trực tiếp cho nhau.

<a id="relationship"></a>
## Mối quan hệ

**Card Database** và **Card List** có mối quan hệ theo trình tự tải và xử lý dữ liệu:

**Card Database** đóng vai trò là nguồn dữ liệu đầu vào. Sau khi được tải và phân tích, dữ liệu sẽ được ánh xạ sang kiểu dữ liệu **Card List** phù hợp với module hoặc chức năng cần sử dụng.

Quy trình tổng quát:

- **Card Database**: Nguồn dữ liệu chứa thông tin thẻ, được lưu trữ dưới một trong các định dạng mà CardEditorX hỗ trợ.
- Tải: CardEditorX đọc và phân tích dữ liệu từ **Card Database**.
- Ánh xạ và Chuyển đổi: Dữ liệu được ánh xạ và chuyển đổi sang kiểu dữ liệu tương ứng.
- **Card List**: Danh sách dữ liệu thẻ được tạo ra và sử dụng bởi module tương ứng.
- Xử lý Dữ liệu: Module thực hiện các thao tác xử lý, chỉnh sửa và quản lý dữ liệu.

Có thể biểu diễn mối quan hệ này như sau:

```text
  Card Database
        |
      Loading              +----- List<Card> ---------- DataEditor
        |                  |
  Data Parsing             +----- List<CardOmega> ----- Omega DataEditor
        |                  |
Mapping & Conversion ----- +----- List<CardBanList> --- BanListEditor
                           |
                           +----- List<RarityCard> ---- Rarity Manager
                           |
                           +----- List<GenesysCarrd> -- Genesys Manager
```

Ngoài quá trình chuyển đổi từ **Card Database** sang các kiểu dữ liệu **Card List**, một số kiểu dữ liệu **Card List** còn có thể chuyển đổi qua lại với nhau khi cần thiết.
Quá trình này phụ thuộc vào khả năng tương thích giữa các cấu trúc dữ liệu và có thể dẫn đến mất một số thông tin.

Tóm lại:

- **Card Database** là nguồn dữ liệu thẻ, được lưu trữ trong một định dạng tệp bất kỳ mà CardEditorX hỗ trợ.
- **Card List**là cấu trúc dữ liệu thống nhất được tạo ra trong ứng dụng sau khi Card Database được tải và chuyển đổi thành công.

Hai khái niệm này phân biệt rõ giữa định dạng lưu trữ dữ liệu nguồn và cấu trúc dữ liệu được sử dụng trong ứng dụng.

---

Trở lại:

[← Cấu Hình](../../UserGuide/Vietnamese/Settings/Configuration.md)

[← Chỉnh Sửa Dữ Liệu](../../UserGuide/Vietnamese/Windows/DataEditor.md)

[← Chỉnh Sửa Dữ Liệu Omega](../../UserGuide/Vietnamese/Windows/OmegaDataEditor.md)

[← Chỉnh Sửa Items](../../UserGuide/Vietnamese/Data/ItemEditor/ItemEditor.md)

[← Lọc Thẻ](../../UserGuide/Vietnamese/Card/FilterCard/FilterCard.md)

[← Tạo hình ảnh](../../UserGuide/Vietnamese/Card/CreateImage/CreateImage.md)

[← Quản Lý Độ Hiếm](../../UserGuide/Vietnamese/Manager/RarityManager.md)

[← Quản Lý Điểm Genesys](../../UserGuide/Vietnamese/Manager/GenesysManager.md)

[← Cấu Trúc Card Database](../../Structure/Vietnamese/CardDatabaseStructure.md)

[← Cấu trúc Rarity Card](../../Structure/Vietnamese/RarityCardStructure.md)

[← Cấu trúc Genesys Card](../../Structure/Vietnamese/GenesysCardStructure.md)
