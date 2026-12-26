# Interactive LMS: Mây Game Center

**Ý tưởng:** giáo viên chọn một khóa học có sẵn, AI biến nó thành game, học sinh chơi, hệ thống tìm chỗ yếu và cho ôn lại.

Trang này chỉ nêu **việc phải làm**. Phần tìm hiểu đối thủ nằm ở [Phân tích sản phẩm](phan-tich-san-pham.md).

> Giả định: người dùng là **giáo viên và học sinh**, xây trên LMS mã nguồn mở LearnHouse. Nếu đổi sang doanh nghiệp thì phải xếp lại thứ tự ưu tiên.

## Cần biết trước

LearnHouse **đã có** tính năng game tên là Plays, có AI viết nháp, XP, streak và huy hiệu. Tính năng này nằm trong gói trả phí. Attensi cũng có AI biến tài liệu thành game.

Vì vậy "AI tạo game" chưa đủ khác biệt. Ta nên khác ở **cả vòng khép kín**:

```mermaid
flowchart LR
    A[Khóa học có sẵn] --> B[AI tạo chuỗi màn chơi]
    B --> C[Giáo viên sửa và đăng]
    C --> D[Học sinh chơi]
    D --> E[Tìm chỗ yếu]
    E --> F[Màn ôn riêng]
    F --> D
    E --> G[Báo cho giáo viên]
```

## Đổi khóa học thành game

| Trong LMS | Trong game | Ví dụ: Hành trình của nước |
| --- | --- | --- |
| Khóa học | Thế giới | Hành trình của nước |
| Chương | Hòn đảo | Đảo Đại Dương |
| Bài học | Màn chơi | Nước bay hơi |
| Mục tiêu bài học | Nhiệm vụ | Giúp giọt nước bay lên trời |
| Câu hỏi | Thử thách | Ghép "bay hơi" với "lỏng thành khí" |
| Phần còn yếu | Màn ôn | Chơi lại phần ngưng tụ |

Bài kiểm tra chính thức vẫn để riêng, không trộn vào điểm game.

## Top-down: tính năng và giải pháp

Cột **GĐ** là giai đoạn làm: 1 làm trước, 3 làm sau.

### 1. AI tạo game từ khóa học

| Phải có | Giải pháp | Học từ | GĐ |
| --- | --- | --- | --- |
| Chọn một chương | Đọc nội dung bài học từ LearnHouse, không bắt tải lại tài liệu | 360Learning | 1 |
| AI tạo bản nháp | AI chỉ **chọn mẫu và điền nội dung**; hệ thống chạy game và tính điểm | Duolingo | 1 |
| Ba mẫu game | Ghép cặp, phân loại, tình huống chọn đáp án | Duolingo, Attensi | 1 |
| Chặn nội dung sai | Tự kiểm bản nháp: đủ đáp án, không trùng, mỗi câu ghi rõ lấy từ bài nào | Duolingo | 1 |
| Thêm mẫu game | Sắp thứ tự, điền chỗ trống, chọn trên hình | Duolingo | 2 |

### 2. Giáo viên sửa và đăng

| Phải có | Giải pháp | Học từ | GĐ |
| --- | --- | --- | --- |
| Sửa dễ | Bấm vào câu nào sửa câu đó, xem thử ngay bên cạnh | Articulate | 1 |
| Giáo viên duyệt | Chưa bấm duyệt thì học sinh không thấy | Articulate, 360Learning | 1 |
| Bản cũ vẫn chạy | Sửa trên bản nháp mới, đăng xong mới thay bản cũ | Đề xuất | 2 |
| Giao cho nhiều lớp | Một game, mỗi lớp có hạn nộp và báo cáo riêng | 360Learning | 2 |
| Tự đặt luật chơi | "Khi nào, điều kiện gì, thì làm gì" | Articulate | 3 |

### 3. Học sinh chơi

| Phải có | Giải pháp | Học từ | GĐ |
| --- | --- | --- | --- |
| Màn 3-5 phút | Chạy trên web điện thoại, thoát ra vào lại chơi tiếp được | Duolingo | 1 |
| Phản hồi ngay | Sai thì giải thích ngắn rồi cho làm lại | Duolingo | 1 |
| Không chặn việc học | Hết mạng thì chơi lại màn, không bắt chờ | Đề xuất | 1 |
| Báo câu sai | Nút báo lỗi ngay trên câu hỏi, gửi thẳng cho giáo viên | 360Learning | 2 |
| Bản đồ, streak, huy hiệu | Thêm khi ba mẫu game đã chạy tốt | Duolingo | 2 |

### 4. Tìm chỗ yếu và ôn lại

| Phải có | Giải pháp | Học từ | GĐ |
| --- | --- | --- | --- |
| Lưu mọi lần trả lời | Lưu từng câu, từng lần, không ghi đè | Attensi | 1 |
| Gắn kiến thức | Mỗi câu gắn với một ý kiến thức, ví dụ "ngưng tụ" | Duolingo | 1 |
| Câu sai quay lại | Cho làm lại ở cuối màn | Duolingo | 1 |
| Màn ôn riêng | Đúng thì lâu mới gặp lại, sai thì hôm sau gặp lại | Duolingo | 2 |
| Độ khó tự đổi | Chỉ làm khi đã đủ dữ liệu | Duolingo | 3 |

### 5. Báo cáo cho giáo viên

| Phải có | Giải pháp | Học từ | GĐ |
| --- | --- | --- | --- |
| Câu nào cả lớp hay sai | Xếp từ sai nhiều đến sai ít | Attensi | 1 |
| Ai cần giúp | Danh sách học sinh kèm phần còn yếu | Attensi | 2 |
| Có tiến bộ không | So lần đầu với lần tốt nhất | Attensi | 2 |
| Màn nào có vấn đề | Tỷ lệ qua màn và bỏ giữa chừng | Đề xuất | 2 |

## Dữ liệu phải chốt sớm

Mọi mẫu game dùng chung một khuôn. Ví dụ AI chỉ cần điền như sau:

```json
{
  "mau": "ghep-cap",
  "kienThuc": "bay-hoi",
  "nguon": "Bài 1, đoạn 2",
  "cap": [
    { "trai": "Bay hơi", "phai": "Lỏng thành khí" },
    { "trai": "Ngưng tụ", "phai": "Khí thành lỏng" }
  ]
}
```

| Bảng | Lưu gì | Để làm gì |
| --- | --- | --- |
| Màn chơi | Mẫu game, nội dung, phiên bản | Sửa mà không hỏng bản đang chạy |
| Lần trả lời | Ai, câu nào, đúng hay sai, lúc nào | Mọi báo cáo đều lấy từ đây |
| Mức hiểu | Ai, ý kiến thức nào, mức mấy, bao giờ ôn lại | Tạo màn ôn |

**Tách ba loại điểm:** điểm chơi (XP), tiến độ học, và mức hiểu bài. Nhiều XP không có nghĩa là hiểu bài.

## Thứ tự làm

| Giai đoạn | Làm gì | Xong khi |
| --- | --- | --- |
| **1. Một đường đi trọn vẹn** | Một chương → ba mẫu game → giáo viên sửa → học sinh chơi → xem câu hay sai | Một giáo viên thật tự làm và dùng được trong lớp |
| **2. Khác biệt** | Màn ôn riêng, bản đồ, giao nhiều lớp, thêm mẫu | Học sinh ôn xong thì làm đúng nhiều hơn |
| **3. Mở rộng** | Tự đặt luật chơi, độ khó tự đổi, đóng vai với AI | Giáo viên tự rủ giáo viên khác dùng |

**Chưa làm:** mô phỏng 3D, chơi nhiều người, chợ bán game, đánh boss, nhân vật đại diện.

## Việc cần làm ngay

1. **Dùng thử Plays của LearnHouse** với bài "Nước bay hơi". Ghi lại nó làm được gì và thiếu gì.
2. **Quyết định cách xây:** tự làm phần game trên bản miễn phí, hay mua bản có Plays rồi làm phần tìm chỗ yếu.
3. **Hỏi về giấy phép AGPL-3.0** trước khi sửa mã LearnHouse để bán.
4. **Hỏi 5 giáo viên:** có muốn biến bài thành game không, ngại nhất điều gì.
5. **Làm thử trên giấy** một màn cho mỗi mẫu game, cho học sinh chơi.
6. **Thử AI với 3 bài học khác môn.** Đếm số câu giáo viên phải sửa.
7. **Hỏi quy định về dữ liệu học sinh.** Chỉ lưu thứ thật sự cần.
