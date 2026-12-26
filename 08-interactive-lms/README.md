# Interactive LMS: ta phải làm gì

Rút ra từ ba sản phẩm: Duolingo, Attensi, Articulate 360. Mục này chỉ nêu **việc phải làm**, chưa phân tích chi tiết. Thông tin lấy vào tháng 12/2026.

**Bài toán:** LMS thường chỉ biết ai đã *xem xong* bài. Ta cần một LMS giúp người học **luyện được**, **tự quay lại**, và cho quản lý thấy ai **làm được việc**.

> Giả định: khách hàng là doanh nghiệp đào tạo nhân viên. Nếu là trường học hoặc người học tự do thì phải xếp lại thứ tự ưu tiên.

## Học gì từ ba đối thủ

| Sản phẩm | Là gì | Mạnh nhất ở | Ta học | Ta không chép |
| --- | --- | --- | --- | --- |
| **Duolingo** | Ứng dụng tự học | Tạo thói quen, chọn bài hợp sức từng người | Bài ngắn, streak, ôn đúng lúc, thử nghiệm A/B liên tục | Ép học mỗi ngày: nhân viên học theo ca, theo tuần |
| **Attensi** | Nền tảng đào tạo doanh nghiệp, có LMS riêng (Engage) | Luyện tình huống thật, đóng vai với AI, đo năng lực | Luyện nhiều lần, chấm điểm từng lần, so lần đầu với lần tốt nhất | Mô phỏng 3D: tốn công, để sau |
| **Articulate 360** | Bộ công cụ soạn bài, kèm LMS nhẹ (Reach) | Soạn bài nhanh, dễ dùng | Soạn bằng khối kéo thả, AI viết nháp, góp ý ngay trên bài | Để tình huống nằm ngoài bài học: Scenario mới của họ chưa chèn được vào khóa Rise [[9]](#nguồn) |

**Attensi là đối thủ gần nhất**, vì đã có đủ soạn bài, luyện tập, LMS và phân tích. Có thêm tính năng AI thôi thì chưa đủ khác biệt, vì cả ba đều đã có AI.

**Hướng đi đề xuất:** dễ soạn như Articulate, luyện thật như Attensi, muốn quay lại như Duolingo, tất cả trong **một bài học liền mạch**.

## Top-down: từ mục tiêu xuống tính năng

```mermaid
flowchart TD
    G[Người học làm được việc] --> A[Soạn bài nhanh]
    G --> B[Luyện tập tương tác]
    G --> C[Muốn quay lại]
    G --> D[Học đúng chỗ yếu]
    G --> E[Giao và quản lý]
    G --> F[Đo năng lực]
    N["Nền tảng: dữ liệu, kết nối, bảo mật"] --- G
```

Cột **GĐ** là giai đoạn làm: 1 làm trước, 3 làm sau.

### 1. Soạn bài nhanh
*Người có chuyên môn tự soạn được, không cần biết thiết kế hay lập trình.*

| Phải có | Giải pháp | Học từ | GĐ |
| --- | --- | --- | --- |
| Soạn bằng khối | Mỗi bài là danh sách khối: chữ, ảnh, video, câu hỏi, tình huống | Articulate | 1 |
| Xem thử và góp ý | Gửi link, người duyệt bình luận ngay trên từng khối | Articulate | 2 |
| AI viết nháp | Tải tài liệu lên, AI tạo bài nháp có ghi nguồn; **người duyệt xong mới được đăng** | Articulate, Attensi | 2 |
| Dịch bài | AI dịch, giữ bản gốc và bản dịch đi cùng nhau khi sửa | Attensi, Articulate | 3 |

### 2. Luyện tập tương tác
*Đây là phần cốt lõi, phải làm tốt nhất.*

| Phải có | Giải pháp | Học từ | GĐ |
| --- | --- | --- | --- |
| Bài tập ngắn | Bắt đầu với 5 dạng: chọn đáp án, ghép cặp, sắp thứ tự, điền chỗ trống, chọn trên ảnh | Duolingo, Attensi | 1 |
| Phản hồi ngay | Sai thì giải thích vì sao, cho làm lại liền | Duolingo | 1 |
| Tình huống rẽ nhánh | Mỗi lựa chọn dẫn tới một kết quả khác; soạn bằng sơ đồ kéo thả | Attensi, Articulate | 1 |
| Đóng vai với AI | AI làm khách hàng, chấm theo **tiêu chí người soạn đặt sẵn**; làm bản chat trước, giọng nói sau | Attensi, Duolingo | 2 |
| Video có câu hỏi | Dừng video ở mốc đã đặt để hỏi | Articulate | 2 |

### 3. Muốn quay lại
*Tạo thói quen, không ép buộc.*

| Phải có | Giải pháp | Học từ | GĐ |
| --- | --- | --- | --- |
| Bài 3-5 phút | Chia bài dài thành chặng, thoát ra vào lại học tiếp được | Duolingo | 1 |
| Điểm và tiến độ | Thấy rõ đã được gì, còn thiếu gì | Duolingo, Attensi | 1 |
| Streak theo tuần | Chỉ cần một bài là giữ được chuỗi, tách khỏi mục tiêu học | Duolingo | 2 |
| Nhắc đúng lúc | Nhắc qua email, điện thoại; cho người học chọn giờ và tắt được | Duolingo, Attensi | 2 |
| Thi đua theo nhóm | Xếp hạng theo đội hoặc cửa hàng, không nêu tên người cuối bảng | Attensi, Duolingo | 3 |

### 4. Học đúng chỗ yếu
*Người đã biết thì không phải học lại từ đầu.*

| Phải có | Giải pháp | Học từ | GĐ |
| --- | --- | --- | --- |
| Gắn kỹ năng | Mỗi câu hỏi gắn với một kỹ năng, làm ngay từ đầu để có dữ liệu | Duolingo, Attensi | 1 |
| Ôn lại đúng lúc | Câu sai và câu sắp quên được đưa ra lại; dùng thuật toán lặp lại ngắt quãng có sẵn | Duolingo | 2 |
| Kiểm tra đầu vào | Làm đúng thì được bỏ qua phần đã biết | Duolingo | 2 |
| Độ khó tự đổi | Chỉ làm khi đã đủ dữ liệu | Duolingo | 3 |

### 5. Giao và quản lý
*Phần LMS cơ bản. Thiếu thì doanh nghiệp không mua, nhưng không cần làm khác biệt.*

| Phải có | Giải pháp | Học từ | GĐ |
| --- | --- | --- | --- |
| Người dùng, nhóm, quyền | Bốn vai trò: người học, người soạn, quản lý, quản trị | Articulate, Attensi | 1 |
| Giao bài, hạn nộp | Giao theo nhóm hoặc vai trò, tự nhắc khi gần hạn | Articulate, Attensi | 1 |
| Lộ trình và chứng chỉ | Xếp thứ tự khóa, đặt điều kiện, cấp chứng chỉ có ngày hết hạn | Articulate, Attensi | 2 |
| Xác nhận làm thật | Nhân viên gửi ảnh hoặc ghi chú, quản lý duyệt | Attensi | 3 |

### 6. Đo năng lực
*Trả lời được "ai làm được việc", không chỉ "ai học xong".*

| Phải có | Giải pháp | Học từ | GĐ |
| --- | --- | --- | --- |
| Lưu mọi lần làm | Ghi từng câu, từng lần thử, thời gian; không ghi đè lần cũ | Attensi | 1 |
| Báo cáo cho quản lý | Ai xong, ai trễ, câu nào nhiều người sai | Articulate, Attensi | 1 |
| Bản đồ kỹ năng | So lần đầu với lần tốt nhất, theo người và theo nhóm | Attensi | 2 |
| Nối với kết quả công việc | Đặt số liệu học cạnh doanh số, lỗi, tỷ lệ nghỉ việc | Attensi | 3 |

### 7. Nền tảng

| Phải có | Giải pháp | GĐ |
| --- | --- | --- |
| Chạy tốt trên điện thoại | Làm web cho điện thoại trước, chưa cần app riêng | 1 |
| Dễ tiếp cận | Theo chuẩn WCAG 2.2 mức AA: dùng được bằng bàn phím, đủ tương phản, có phụ đề | 1 |
| Dùng lại bài cũ | Nhập gói SCORM 1.2 và 2004 | 2 |
| Kết nối hệ thống khác | Đăng nhập chung (SSO), xuất dữ liệu học theo chuẩn xAPI | 2 |
| Kiểm soát AI | Giới hạn chi phí theo khách hàng, ghi lại câu trả lời, không dùng dữ liệu khách để huấn luyện | 2 |
| Thử nghiệm A/B | Bật tắt tính năng theo nhóm người dùng rồi so kết quả | 2 |

## Thứ tự làm

| Giai đoạn | Mục tiêu | Xong khi |
| --- | --- | --- |
| **1. Chạy được** | Soạn một bài tương tác, giao cho nhóm, xem báo cáo | Một khách hàng thật tự soạn và giao bài mà không cần ta giúp |
| **2. Khác biệt** | Đóng vai với AI, AI viết nháp, ôn đúng lúc | Người học tự làm lại bài khi không bị bắt buộc |
| **3. Mở rộng** | Nối với kết quả công việc, thi đua, nhiều ngôn ngữ | Khách hàng chứng minh được học xong thì làm việc tốt hơn |

**Chưa làm:** mô phỏng 3D, app điện thoại riêng, chợ bán khóa học, công cụ thiết kế tự do kiểu Storyline.

## Việc cần làm ngay

1. **Chốt khách hàng đầu tiên**: ngành nào, bao nhiêu người, đang dùng gì.
2. **Phỏng vấn 5 người phụ trách đào tạo**: họ mất thời gian nhất ở đâu.
3. **Dùng thử ba sản phẩm** và soạn cùng một bài trên mỗi bên có công cụ soạn, ghi lại chỗ khó chịu.
4. **Vẽ thử một bài học** gồm: nội dung ngắn, 3 câu hỏi, 1 tình huống rẽ nhánh. Cho người thật bấm thử.
5. **Chốt cấu trúc dữ liệu** cho khối bài học, kỹ năng và lần làm bài, vì sau này sửa rất tốn công.

## Số liệu đáng nhớ

- Duolingo tách streak khỏi mục tiêu ngày: tỷ lệ còn học sau 14 ngày tăng **3,3%**, nhưng số người đạt mục tiêu ngày giảm. [[1]](#nguồn)
- Người có streak chung với bạn bè có khả năng hoàn thành bài trong ngày cao hơn **22%**. Đây là tương quan, chưa chắc là nguyên nhân. [[2]](#nguồn)
- Thuật toán ôn đúng lúc của Duolingo giúp tỷ lệ quay lại hôm sau tăng **12%** tính trên mọi hoạt động; mã nguồn được công khai. Đây là kết quả cũ, công bố khoảng năm 2016. [[3]](#nguồn)
- Chi phí một cuộc gọi AI của Duolingo giảm từ 0,30 USD xuống dưới **0,01 USD**, nên họ đưa tính năng này xuống gói rẻ hơn. Đóng vai với AI giờ không còn là thứ xa xỉ. [[4]](#nguồn)
- Reach nhận bài từ công cụ khác bằng SCORM 1.2 và 2004, không nhận xAPI. [[8]](#nguồn)

## Nguồn

1. [Duolingo: Improving the streak](https://blog.duolingo.com/improving-the-streak/)
2. [Duolingo: Friend Streak](https://blog.duolingo.com/product-lessons-friend-streak/)
3. [Duolingo: How we learn how you learn](https://blog.duolingo.com/how-we-learn-how-you-learn/)
4. [Yahoo Finance: tóm tắt kết quả quý 3/2026 của Duolingo](https://finance.yahoo.com/markets/stocks/articles/duolingo-inc-q3-2026-earnings-133000135.html)
5. Attensi: [AI LMS](https://www.attensi.com/platform/ai-lms/), [AI Roleplay](https://www.attensi.com/platform/ai-roleplay/), [Content Creation](https://www.attensi.com/platform/content-creation/), [Insights & Analytics](https://www.attensi.com/platform/insights-analytics/), [Experiential Learning](https://www.attensi.com/platform/experiential-learning/)
6. [Articulate: cập nhật quý 3/2026](https://www.articulate.com/blog/new-articulate-features-and-updates-q3-2026/) (*)
7. [Articulate: hướng dẫn Reach 360](https://community.articulate.com/kb/user-guide-series/reach-360-user-guide/1193805) (*)
8. [Articulate: nhập bài từ công cụ khác vào Reach 360](https://community.articulate.com/kb/user-guides/reach-360-import-third-party-training/1078377) (*)
9. [Articulate: hỏi đáp về các định dạng mới](https://community.articulate.com/discussions/discuss/qa-new-content-formats-%E2%80%94-guides-decks-interactive-video--scenarios/1270752) (*)

(*) Trang này chặn đọc tự động, nên thông tin lấy qua kết quả tìm kiếm, chưa đọc trực tiếp. Thông tin về Attensi là do chính họ công bố. Chưa dùng thử sản phẩm nào.
