# Quản Lý Điểm Genesys

**Quản Lý Điểm Genesys** cho phép người dùng quản lý hệ thống Điểm Genesys và phân bổ điểm Genesys cho từng Card.

Trong Card Game Yu-Gi-Oh! định dạng **Genesys**, các Card được gán giá trị điểm thay vì bị giới hạn bởi Banlist như trong các định dạng OCG / TCG. Tổng số Điểm Genesys của một Deck không được vượt quá giới hạn điểm do giải đấu quy định.

**Genesys Manager** cung cấp một giao diện tập trung, giúp người dùng quản lý các giá trị điểm này.

## Overview

![Quản Lý Điểm Genesys](../../../Images/Vietnamese/Managers/Genesys/Genesys.png)

**Quản Lý Điểm Genesys** quản lý các giá trị Điểm Genesys được gán cho từng lá bài. Dữ liệu này được lưu trữ trong [Cấu trúc Genesys Card](../../../Structure/Vietnamese/GenesysCardStructure.md).

1. Quản lý dữ liệu

- Tải: Tải dữ liệu Genesys Card từ Database và hiển thị trong View.
- Thêm: Thêm một mục Genesys Card mới vào View và lưu ngay mục đó vào Database.
- Sửa: Chỉnh sửa một mục Genesys Card đã tồn tại trong View và lưu ngay mục đã chỉnh sửa vào Database.
- Lưu: Lưu toàn bộ danh sách hiện có trong View vào Database. Thao tác này là bắt buộc sau khi nhập dữ liệu thông qua một trong hai chức năng **Duyệt**.
- Đặt Lại: Khôi phục dữ liệu đang hiển thị của Genesys Card được chọn về trạng thái ban đầu.
- Làm Sạch: Xóa toàn bộ dữ liệu hiện đang được hiển thị trong View.

**Lưu ý:** Các thao tác **Thêm** và **Sửa** sẽ lưu ngay mục tương ứng vào Database. Ngược lại, dữ liệu được nhập thông qua các chức năng **Duyệt** sẽ không được tự động lưu.

2. Sắp xếp và Lọc

- Sắp Xếp: Sắp xếp danh sách Genesys Card theo thứ tự sắp xếp được thiết lập trong Cấu Hình.
- Lọc/Tìm Kiếm: Lọc danh sách Genesys Card hiển thị trong View dựa trên các tiêu chí tìm kiếm được chỉ định.

Việc Lọc ảnh hưởng đến các mục được hiển thị và có thể được sử dụng để thu hẹp danh sách trước khi thực hiện các thao tác như Xóa [Các Thẻ hiển thị](../../../Concepts/Vietnamese/Scope.md#cac-the-hien-thi).

3. Xóa Genesys Card

Genesys Card Manager cung cấp bốn thao tác xóa với phạm vi khác nhau.

| Thao tác      |          Mô tả                  |
|---------------|---------------------------------|
| Xóa           | Xóa mục hiện đang được chọn. Nếu có nhiều mục được chọn, chỉ mục được chọn sau cùng sẽ bị xóa. |
| Xóa [Các Thẻ đã chọn](../../../Concepts/Vietnamese/Scope.md#cac-the-da-chon)   | Xóa tất cả các mục hiện đang được chọn trong danh sách Genesys Card. |
| Xóa [Các Thẻ hiển thị](../../../Concepts/Vietnamese/Scope.md#cac-the-hien-thi) | Xóa tất cả các mục đang hiển thị trong danh sách sau khi áp dụng các điều kiện lọc hoặc tìm kiếm hiện tại. |
| Xóa [Toàn bộ Thẻ](../../../Concepts/Vietnamese/Scope.md#toan-bo-the)           | Xóa toàn bộ các mục Genesys Card, bất kể các điều kiện lọc hoặc tìm kiếm hiện tại. |

>**Cảnh báo**: Các thao tác này có thể xóa nhiều mục cùng một lúc.
Cần đặc biệt chú ý đến [Phạm Vi](../../../Concepts/Vietnamese/Scope.md) xóa, nhất là khi sử dụng Xóa [Các Thẻ hiển thị](../../../Concepts/Vietnamese/Scope.md#cac-the-hien-thi) hoặc Xóa [Toàn bộ Thẻ](../../../Concepts/Vietnamese/Scope.md#toan-bo-the) để tránh xóa nhầm dữ liệu.

4. Duyệt dữ liệu Card

Chọn một tệp để nhập dữ liệu Card vào View.

Các định dạng tệp được hỗ trợ:

- Card Database (SQLite): `*.cdb`, `*.db`, `*.bytes`, `*.sqlite`
- Excel: `*.xlsx`, `*.xlsm`, `*.xltx`, `*.xltm`
- Text: `*.ceds`, `*.json`, `*.txt`

Dữ liệu được nhập sẽ phụ thuộc vào loại tệp được chọn:

- Card List (`SQLite`, `Excel`, `JSON`): Chỉ nhập Card ID và Card Name của mỗi Card. Điểm Genesys được đặt mặc định bằng 0.
- Genesys Card List (`.cdb` `.txt`): Nhập Card ID, Card Name và Genesys Point của mỗi Card.

Tham khảo cấu trúc tệp tại:

- [Cấu trúc Card Database](../../../Structure/Vietnamese/CardDatabaseStructure.md)
- [Cấu trúc Genesys Card](../../../Structure/Vietnamese/GenesysCardStructure.md)

Để nhập các Card kèm theo giá trị Genesys Point:

- Truy cập trang web chính thức của Yu-Gi-Oh! Genesys [Tại Đây](https://www.yugioh-card.com/en/genesys/).
- Sao chép danh sách giá trị Genesys Point từ trang web.
- Dán dữ liệu đã sao chép vào một tệp văn bản (.txt).
- Sử dụng **Duyệt** để chọn tệp văn bản và nhập dữ liệu vào View.

Sau khi kiểm tra dữ liệu đã nhập, nhấn Save để lưu toàn bộ danh sách hiện đang hiển thị trong View vào Rarity Card Database.

>**Quan trọng**: Các thao tác Browse chỉ cập nhật dữ liệu trong View. Những mục được nhập sẽ không tự động lưu vào cơ sở dữ liệu.

---

Tiếp theo:

[Quản Lý Độ Hiếm →](../Manager/RarityManager.md)

Trước đó:

[← Trình Chỉnh Sửa Bản Dịch](../Translations/TranslationConf.md)

[← Trình Chỉnh Sửa Chuỗi](../Translations/StringsConf.md)

[← Hướng dẫn bắt đầu](../GettingStarted.md)
