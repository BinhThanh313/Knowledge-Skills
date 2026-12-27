# Information Architecture

**Information Architecture (IA)**: cách tổ chức, đặt tên và liên kết nội dung để người dùng tìm được thứ họ cần và biết mình đang ở đâu. Áp dụng cho website, app và cả bộ tài liệu kỹ thuật.

IA tốt cân bằng ba yếu tố: Users (người dùng cần gì, gọi tên thế nào), Content (có nội dung gì, bao nhiêu), Context (mục tiêu kinh doanh, giới hạn kỹ thuật).

Dễ nhầm:
- IA không phải menu: menu là phần nhìn thấy, IA là cấu trúc phía sau. Một IA có thể hiện ra qua menu, breadcrumb, tìm kiếm và URL.
- IA không phải kiến trúc phần mềm: IA sắp xếp thông tin cho người dùng, [C4](../07-architecture-documentation/README.md#c4-model) mô tả cấu trúc hệ thống cho người xây dựng.

## Bốn thành phần
Theo Rosenfeld và Morville (ví dụ hệ thống Shop Online):

| Thành phần | Câu hỏi | Ví dụ |
| --- | --- | --- |
| Organization (tổ chức) | Nhóm nội dung thế nào? | Sản phẩm chia theo danh mục: Điện thoại, Laptop, Phụ kiện |
| Labeling (đặt tên) | Gọi mỗi nhóm là gì? | "Đơn hàng của tôi", không dùng "Quản lý Order" |
| Navigation (điều hướng) | Di chuyển thế nào? | Menu chính, breadcrumb, sản phẩm liên quan |
| Search (tìm kiếm) | Tìm trực tiếp thế nào? | Ô tìm kiếm, bộ lọc theo giá và hãng, gợi ý từ khóa |

## Cách tổ chức nội dung
Tiêu chí nhóm:
- Chính xác (mỗi mục chỉ có một chỗ đúng): bảng chữ cái, thời gian, địa lý. Hợp khi người dùng đã biết tên thứ cần tìm.
- Mơ hồ (cần phán đoán): chủ đề, tác vụ, đối tượng người dùng. Hợp khi người dùng còn đang khám phá, nhưng phải kiểm chứng với người dùng thật.

Cấu trúc:

| Cấu trúc | Đặc điểm | Ví dụ |
| --- | --- | --- |
| Phân cấp (Hierarchy) | Cây từ tổng quát đến chi tiết, phổ biến nhất | Danh mục sản phẩm |
| Tuần tự (Sequence) | Đi theo từng bước | Giỏ hàng → Địa chỉ → Thanh toán |
| Ma trận (Matrix) | Tới cùng nội dung qua nhiều chiều | Lọc laptop theo hãng, giá, RAM |

Cây rộng và nông thì mỗi màn hình nhiều lựa chọn; cây hẹp và sâu thì phải bấm nhiều lần. Nên ưu tiên để mỗi bước chọn đều rõ ràng, thay vì cố giữ một số lần bấm cố định.

## Sitemap
Sitemap vẽ cây các trang, là kết quả dễ thấy nhất của IA.

```mermaid
flowchart TB
    home["Trang chủ"]
    home --> products["Sản phẩm"]
    home --> cart["Giỏ hàng"]
    home --> account["Tài khoản"]
    home --> help["Hỗ trợ"]
    products --> category["Danh mục"]
    category --> detail["Chi tiết sản phẩm"]
    cart --> checkout["Thanh toán"]
    account --> orders["Đơn hàng của tôi"]
    account --> profile["Thông tin cá nhân"]
    orders --> order["Chi tiết đơn hàng"]
    help --> faq["Câu hỏi thường gặp"]
    help --> returns["Đổi trả"]
```

Dev dùng sitemap để đặt route và breadcrumb khớp với cấu trúc:

| Trang | Route | Breadcrumb |
| --- | --- | --- |
| Danh mục | `/products/laptop` | Trang chủ / Sản phẩm / Laptop |
| Chi tiết đơn hàng | `/account/orders/101` | Trang chủ / Tài khoản / Đơn hàng của tôi / #101 |

Dễ nhầm: Sitemap cho biết có những trang nào và trang nào nằm trong trang nào; User flow cho biết người dùng đi qua các trang theo thứ tự nào để xong một việc.

## Quy trình thiết kế
1. **Content inventory**: liệt kê nội dung đang có; giữ, sửa, gộp hoặc xóa.
2. **Card sorting**: người dùng tự xếp các thẻ nội dung thành nhóm. Open: tự đặt tên nhóm (tìm ý tưởng cấu trúc). Closed: xếp vào nhóm có sẵn (kiểm tra nhóm đã hợp lý chưa).
3. **Sitemap**: dựng cây và đặt tên nhãn từ kết quả trên.
4. **Tree testing**: giao việc ("Tìm chỗ đổi trả hàng") trên cây chỉ có chữ, chưa có giao diện; đo tỉ lệ tìm đúng và chỗ bị lạc.
5. **Điều chỉnh**: sửa nhãn hoặc vị trí rồi kiểm tra lại; sau khi chạy thật thì theo dõi từ khóa tìm kiếm không ra kết quả.

Dễ nhầm: Card sorting chủ yếu để tạo cấu trúc, Tree testing để kiểm tra cấu trúc.

## Áp dụng cho tài liệu kỹ thuật
Bộ tài liệu cũng cần IA. Khung Diátaxis chia theo nhu cầu người đọc:

| Loại | Người đọc muốn | Ví dụ |
| --- | --- | --- |
| Tutorial | Học từ đầu | Chạy Shop Online lần đầu |
| How-to guide | Làm xong một việc | Thêm cổng thanh toán mới |
| Reference | Tra cứu | Tài liệu OpenAPI, bảng cấu hình |
| Explanation | Hiểu lý do | ADR, sơ đồ C4 kèm giải thích |

C4 cũng theo một nguyên tắc của IA là mở dần chi tiết (progressive disclosure): người đọc bắt đầu từ Context, chỉ xuống Container và Component khi cần.

## Lỗi thường gặp

| Lỗi | Sửa |
| --- | --- |
| Menu chia theo phòng ban công ty | Chia theo việc người dùng cần làm |
| Nhãn là thuật ngữ nội bộ ("SKU", "Order Mgmt") | Dùng từ người dùng hay nói, lấy từ card sorting và từ khóa tìm kiếm |
| Mục "Khác" ngày càng phình to | Xem lại tiêu chí nhóm, tách nhóm mới |
| Hai nhãn gần nghĩa ("Trợ giúp" và "Hỗ trợ") | Gộp lại, mỗi khái niệm một tên |

## Câu hỏi hay ra
1. IA là gì, khác gì với menu và sitemap?
   - IA là cấu trúc tổ chức, đặt tên và liên kết nội dung; menu là một cách hiển thị, sitemap là bản vẽ của cấu trúc đó.
2. Nêu các thành phần của IA kèm ví dụ.
   - Organization, Labeling, Navigation, Search; mỗi thành phần một ví dụ trên cùng một hệ thống.
3. Làm sao biết một IA tốt?
   - Kiểm chứng bằng tree testing (tỉ lệ tìm đúng, chỗ bị lạc) và dữ liệu tìm kiếm thật, không dựa vào cảm tính của team.
4. Phân biệt card sorting và tree testing.
   - Card sorting đi từ nội dung ra cấu trúc, làm trước; tree testing đi từ cấu trúc có sẵn để kiểm tra, làm sau.
