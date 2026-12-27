# Interactive LMS

## 1. Tổng quan sản phẩm

### Vấn đề

Nội dung trên LMS (hệ thống quản lý học tập) chủ yếu là tài liệu, video, slide và câu hỏi kiểm tra. Người học ít được thực hành, ít được tự quyết định và thấy hệ quả của quyết định đó.

Giáo viên muốn làm bài học tương tác thì phải tự nghĩ kịch bản và dựng bài, rất tốn thời gian.

> Đây là giả định ban đầu, cần hỏi giáo viên và người học để xác nhận.

### Giải pháp

Interactive LMS lấy nội dung có sẵn trong LMS, dùng AI giúp giáo viên chuyển thành bài học tương tác, tình huống mô phỏng và trò chơi học tập.

### Giá trị cốt lõi

- **Với giáo viên:** có bài tương tác từ tài liệu sẵn có, không phải dựng từ đầu.
- **Với người học:** được thử, được sai và biết vì sao sai.
- **Với đơn vị đào tạo:** biết người học hay quyết định sai ở đâu để sửa nội dung.

### Mục tiêu

- Giảm thời gian xây dựng bài học tương tác.
- Tăng cơ hội thực hành và vận dụng kiến thức.
- Giúp người học nhận ra và cải thiện phần kiến thức còn yếu.
- Giúp giáo viên đánh giá và cải thiện nội dung giảng dạy.

## 2. Đối tượng sử dụng

| Đối tượng | Nhu cầu chính |
| --- | --- |
| Giáo viên | Tạo, chỉnh sửa và xuất bản bài học tương tác |
| Người thiết kế game | Tạo, cấu hình và xuất bản trò chơi học tập |
| Người học | Học, thực hành, chơi và ôn tập |
| Quản lý đào tạo | Theo dõi và đánh giá hiệu quả đào tạo |
| Quản trị viên | Quản lý hệ thống, phân quyền và dữ liệu |

Một người có thể giữ nhiều vai trò. Ví dụ, giáo viên cũng có thể là người thiết kế game.

## 3. Mô hình hoạt động tổng thể

![Sơ đồ tính năng Interactive LMS](so-do-interactive-lms.png)

**Trình soạn bài tương tác (Editor)** là trung tâm của sản phẩm.

| Từ | Sang | Nội dung được chuyển |
| --- | --- | --- |
| Chuyển đổi nội dung | Editor soạn bài | Câu hỏi đã chuẩn hóa |
| Editor soạn bài | Học tương tác | Bài học đã xuất bản |
| Editor soạn bài | Game Center | Bộ câu hỏi, game đã xuất bản |
| Báo cáo | Editor soạn bài | Câu cần sửa, điểm hay chọn sai |

Bốn mối nối này tạo thành vòng lặp: **soạn bài → học → báo cáo → cải thiện nội dung**.

### Kết quả lựa chọn (Outcome)

Mỗi lựa chọn của người học dẫn tới một kết quả riêng. Trên sơ đồ, phần này ghi là "output". Một kết quả có thể gồm bốn thành phần:

| Thành phần | Ý nghĩa |
| --- | --- |
| Phản hồi | Lời giải thích đúng, sai và lý do |
| Hậu quả | Điều xảy ra trong tình huống |
| Điểm | Cộng hoặc trừ điểm |
| Màn tiếp theo | Tình huống được chuyển tới |

**Ví dụ:** khách báo hàng giao tới bị vỡ, bạn làm gì?

| Lựa chọn | Phản hồi | Hậu quả | Điểm | Màn tiếp theo |
| --- | --- | --- | --- | --- |
| Xin lỗi, hỏi mã đơn | Đúng, cần có thông tin trước khi xử lý | Khách bình tĩnh lại | Cộng | Kiểm tra đơn hàng |
| Bảo khách tự gọi bên giao hàng | Chưa đúng, đây là việc của cửa hàng | Khách bực hơn | Trừ | Khách đòi gặp quản lý |
| Hứa đổi hàng ngay | Hơi vội, chưa kiểm tra đơn | Khách vui, nhưng có thể không đổi được | Không đổi | Phát hiện đơn đã quá hạn đổi |

## 4. Luồng sử dụng chính

### Giáo viên tạo bài học

1. Chọn nội dung có sẵn và kiểu bài. AI gợi ý kiểu bài phù hợp.
2. AI tạo bản nháp gồm tình huống, lựa chọn và kết quả của từng lựa chọn.
3. Giáo viên chỉnh sửa trong Editor.
4. AI kiểm tra và báo phần còn thiếu.
5. Giáo viên xem trước, duyệt và xuất bản.

AI chỉ tạo bản nháp. **Người học chỉ thấy nội dung đã được giáo viên duyệt.**

### Người học tham gia bài học

1. Mở bài từ LMS, không phải đăng nhập lại.
2. Đọc tình huống, xem video hoặc slide, rồi chọn cách xử lý.
3. Nhận kết quả của lựa chọn và đi tiếp.
4. Quay lại điểm đã chọn để thử hướng khác.
5. Ôn phần còn yếu bằng bài ôn hoặc game.

### Giáo viên đánh giá và cải thiện nội dung

1. Xem báo cáo về lựa chọn hay sai và câu hỏi gây nhầm.
2. Mở nội dung đó trong Editor để sửa.
3. Xuất bản lại và so sánh kết quả trước, sau khi sửa.

## 5. Các nhóm chức năng

| Nhóm | Thành phần |
| --- | --- |
| **1. Xây dựng nội dung** | Chuyển đổi nội dung, Editor soạn bài |
| **2. Trải nghiệm học tập** | Học tương tác, Game Center, Thực hành với AI |
| **3. Cá nhân hóa và tạo động lực** | Ôn tập cá nhân hóa, Tạo động lực |
| **4. Quản lý và vận hành** | Kết nối LMS, Báo cáo, Quản trị |

### Nhóm 1. Xây dựng nội dung

#### Chuyển đổi nội dung

Biến nội dung có sẵn trong LMS thành nguyên liệu để soạn bài.

| Đầu vào | AI xử lý | Bản nháp tạo ra |
| --- | --- | --- |
| Tài liệu | Phân tích kiến thức chính | Quiz, tình huống |
| Video | Phân tích lời thoại và nội dung | Video tương tác |
| Slide | Xác định nội dung và điểm tương tác | Slide tương tác |
| Ngân hàng câu hỏi | Phân loại, chuẩn hóa | Bộ câu hỏi, game |
| Khóa học | Phân tích cấu trúc và mục tiêu học tập | Game hoặc hành trình học tập |

Riêng câu hỏi có sẵn cần thêm hai bước:

| Tính năng | Mô tả | AI hỗ trợ |
| --- | --- | --- |
| Chuẩn hóa câu hỏi | Định dạng chung, báo câu trùng, báo câu thiếu đáp án | |
| Gắn thẻ | Chủ đề, kỹ năng, độ khó, loại kiến thức | Gợi ý thẻ, giáo viên xác nhận |

#### Editor soạn bài

Nơi giáo viên tạo, chỉnh sửa và xuất bản bài học.

| Tính năng | Giáo viên thực hiện | AI hỗ trợ |
| --- | --- | --- |
| Tạo bài từ mẫu | Chọn câu hỏi, chọn kiểu bài, xem trước | Gợi ý kiểu bài phù hợp với bài giảng |
| Editor tình huống rẽ nhánh | Kéo thả sơ đồ nhánh, nhập kết quả cho từng lựa chọn, nối sang màn tiếp theo | Sinh tình huống, sinh lựa chọn, sinh kết quả cho từng lựa chọn |
| Editor video tương tác | Đặt mốc dừng, gắn lựa chọn, chọn đoạn phát tiếp | Gợi ý mốc dừng và câu hỏi từ lời thoại |
| Editor slide tương tác | Gắn nút chọn lên slide, nối sang slide khác | Gợi ý điểm tương tác theo nội dung slide |
| Editor quiz và game | Soạn câu hỏi, chọn bộ câu hỏi, chọn kiểu chơi | Sinh câu hỏi, đáp án nhiễu, giải thích từng đáp án |
| Duyệt và xuất bản | Xem trước, sửa, duyệt nội dung AI, gắn vào bài học gốc | Báo nhánh cụt, báo lựa chọn chưa có kết quả |

*Đáp án nhiễu là đáp án sai nhưng dễ nhầm với đáp án đúng. Nhánh cụt là lựa chọn chưa nối tới màn nào.*

### Nhóm 2. Trải nghiệm học tập

#### Học tương tác

Người học đưa ra lựa chọn và thấy kết quả ngay trong bài.

| Tính năng | Mô tả |
| --- | --- |
| Tình huống rẽ nhánh | Tình huống, các lựa chọn, kết quả riêng cho từng lựa chọn, nhiều kết thúc |
| Kết quả theo lựa chọn | Phản hồi riêng, hậu quả, điểm, màn tiếp theo |
| Video tương tác | Chọn tại mốc thời gian, mỗi lựa chọn phát một đoạn khác |
| Slide tương tác | Chọn ngay trên slide, mỗi lựa chọn mở một slide khác |
| Quiz trong bài học | Mỗi đáp án có giải thích riêng, gợi ý xem lại đoạn liên quan |
| Thử lại lựa chọn | Quay lại điểm đã chọn, thử hướng khác, so sánh kết quả |

#### Game Center

Không gian để người học chơi và củng cố kiến thức đã học.

| Tính năng | Mô tả |
| --- | --- |
| Trang chủ game | Game theo khóa đang học, nhiệm vụ hôm nay, streak |
| Kho game | Nhập vai xử lý tình huống, quiz tốc độ, ghép cặp, sắp xếp thứ tự |
| Chế độ chơi | Luyện một mình, thử thách nhóm, đấu 1-1 |
| Thi đua | Bảng xếp hạng theo lớp, bảng xếp hạng theo nhóm |
| Giải đấu | Thăng/rớt hạng theo tuần |
| Lịch sử chơi | Kết quả từng lượt, kỷ lục cá nhân, câu hay sai |
| Quản lý game | Chọn bộ câu hỏi, bật/tắt theo khóa, đặt thời gian mở |
| Luật chơi | Mở game theo bài đã học, số câu hỏi tối thiểu, giảm XP khi chơi lại |

#### Thực hành với AI

Người học luyện tập trực tiếp với AI và nhận góp ý.

| Tính năng | Mô tả |
| --- | --- |
| Giải thích lỗi sai | Trả lời dựa trên bài giảng gốc |
| Role-play (đóng vai) văn bản | Nhân vật phản ứng theo từng câu trả lời, kịch bản, chấm theo tiêu chí |
| Role-play giọng nói | Hội thoại nói, xem lại lượt tập |

### Nhóm 3. Cá nhân hóa và tạo động lực

#### Ôn tập cá nhân hóa

Chọn nội dung ôn dựa trên mức độ nắm vững của từng người học.

| Tính năng | Mô tả |
| --- | --- |
| Ôn câu sai | Tự gom câu sai, làm lại |
| Ôn ngắt quãng | Lịch ôn tự động, bài ôn hôm nay 3-5 phút |
| Kiểm tra đầu vào | Bỏ qua phần đã biết |
| Lộ trình thích ứng | Gợi ý bài tiếp theo, chỉnh độ khó |

#### Tạo động lực

Khuyến khích người học duy trì việc học.

| Tính năng | Mô tả |
| --- | --- |
| Điểm và thành tích | XP (điểm kinh nghiệm), huy hiệu |
| Thói quen | Streak (số ngày học liên tiếp), bảo vệ streak, nhắc học |
| Nhiệm vụ | Mục tiêu ngày/tuần, nhiệm vụ nhóm |

XP phản ánh **mức độ tham gia**, không phản ánh mức độ hiểu bài. Hai chỉ số này cần tách riêng trong báo cáo.

### Nhóm 4. Quản lý và vận hành

#### Kết nối LMS

Nhận dữ liệu từ LMS đang dùng và trả kết quả học tập về.

| Tính năng | Mô tả |
| --- | --- |
| Lấy dữ liệu | Tài khoản, khóa học, video, slide, bài giảng, câu hỏi, đáp án |
| Trả kết quả | Điểm, trạng thái hoàn thành |
| Hiển thị trong LMS | Đăng nhập một lần, nút mở bài, widget (ô nhỏ) hiện XP/streak |

#### Báo cáo

Xác định người học cần hỗ trợ và nội dung cần cải thiện.

| Tính năng | Mô tả |
| --- | --- |
| Ghi nhận hoạt động | Lựa chọn đã chọn, kết quả nhận được, thời gian, điểm đạt được |
| Báo cáo học viên | Tiến độ, điểm mạnh/yếu |
| Báo cáo lớp/nhóm | Mức tham gia, kỹ năng còn thiếu |
| Chất lượng câu hỏi | Câu quá dễ, câu quá khó, câu hay gây nhầm |
| Phân tích lựa chọn | Tỷ lệ chọn từng phương án, đường đi phổ biến, điểm hay chọn sai |
| Hiệu quả game | Lượt chơi tự nguyện, so sánh điểm kiểm tra |

#### Quản trị

Phân quyền, đặt luật chung và bảo vệ dữ liệu.

| Tính năng | Mô tả |
| --- | --- |
| Phân quyền | Theo vai trò, theo lớp, theo đơn vị |
| Cấu hình luật | Mức XP, giới hạn XP/ngày, bật/tắt theo khóa |
| Bảo vệ dữ liệu | Đồng ý, xóa dữ liệu, nhật ký truy cập |
| Quản lý AI | Hạn mức chi phí, lọc dữ liệu cá nhân, nhật ký |

## 6. Lộ trình triển khai

| Giai đoạn | Phạm vi | Tiêu chí hoàn thành |
| --- | --- | --- |
| **1. Kiểm chứng giá trị cốt lõi** | Tải lên tài liệu có sẵn, AI tạo bản nháp, Editor tình huống rẽ nhánh, duyệt và xuất bản, màn học, ghi nhận hoạt động | Giáo viên tự tạo và xuất bản được một bài từ tài liệu của mình. Người học hoàn thành bài và hệ thống ghi lại từng lựa chọn |
| **2. Dùng với khóa học thật** | Kết nối LMS, video tương tác, slide tương tác, quiz, báo cáo | Nhập được nội dung từ LMS, xuất bản bài tương tác và đồng bộ kết quả về LMS |
| **3. Duy trì việc học** | Game Center, tạo động lực, ôn tập cá nhân hóa | Đo được tỷ lệ người học tự nguyện quay lại ôn trong 7 ngày |
| **4. Nâng cao** | Role-play với AI, giải đấu, lộ trình thích ứng, chuyển cả khóa học thành hành trình học tập | Người học hoàn thành phiên thực hành với AI và nhận đánh giá theo tiêu chí xác định |

Phân quyền và bảo vệ dữ liệu được làm dần từ giai đoạn 1.

## 7. Chỉ số đánh giá hiệu quả

| Mục tiêu | Chỉ số | Cách đo |
| --- | --- | --- |
| Giảm thời gian soạn bài | Thời gian từ lúc chọn tài liệu đến lúc xuất bản | So với cách làm hiện tại của giáo viên |
| AI hỗ trợ hiệu quả | Tỷ lệ nội dung AI được giữ lại sau khi duyệt | So bản nháp với bản xuất bản |
| Tăng thực hành | Tỷ lệ hoàn thành bài, số lần thử lại lựa chọn | Dữ liệu ghi nhận hoạt động |
| Cải thiện kiến thức yếu | Tỷ lệ làm đúng khi gặp lại câu từng sai, điểm kiểm tra trước và sau | So trên cùng người học, cùng phần kiến thức |
| Cải thiện nội dung | Tỷ lệ chọn sai trước và sau khi giáo viên sửa | So hai phiên bản của cùng nội dung |
| Duy trì việc học | Tỷ lệ tự nguyện quay lại ôn trong 7 ngày | Chỉ tính lượt không bắt buộc |

Chưa đặt con số mục tiêu. Giai đoạn 1 dùng để đo mức ban đầu, sau đó mới đặt mục tiêu cho từng chỉ số.

## Tài liệu liên quan

- [Các sản phẩm phân tích](cac-san-pham-phan-tich.md): Duolingo, Attensi, Articulate 360, 360Learning, LearnHouse.
