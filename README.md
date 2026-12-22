# Knowledge & Skills

Lộ trình kiến thức nền cho lập trình viên backend: từ viết code sạch, design pattern, thiết kế database, tới kiến trúc và tài liệu hóa kiến trúc.

## Lộ trình

| # | Chủ đề | Nội dung chính |
|---|--------|----------------|
| 01 | [Clean Code](01-clean-code/) | Đặt tên, hàm, comment, xử lý lỗi |
| 02 | [SOLID](02-solid/) | 5 nguyên lý thiết kế hướng đối tượng |
| 03 | [Design Patterns](03-design-patterns/) | 10 pattern, mỗi pattern 3 output |
| 04 | [Database Design](04-database-design/) | Normalization, Denormalization, Fact & Dimension tables |
| 05 | [API Documentation](05-api-documentation/) | OpenAPI |
| 06 | [Architecture & Code Structure](06-architecture/) | N-tier, Clean Architecture, Modular Monolith |
| 07 | [Architecture Documentation](07-architecture-documentation/) | C4 model, Sequence, ER, State, Component diagram |

```mermaid
flowchart LR
    A[01 Clean Code] --> B[02 SOLID] --> C[03 Design Patterns]
    C --> F[06 Architecture]
    D[04 Database Design] --> F
    E[05 API Documentation] --> F
    F <-.-> G[07 Architecture Documentation]
```

> [!TIP]
> Phần 06 và 07 dùng chung **một app mẫu**: phần 06 xây app, phần 07 vẽ tài liệu kiến trúc cho chính app đó.

## Cấu trúc repo

```text
NN-chu-de/        # Mỗi chủ đề một thư mục, README.md là trang chính
_templates/       # Mẫu bài viết
src/              # Code C# chạy được + unit test (xUnit)
```

## Quy ước

- Tên file/thư mục: `kebab-case`, không dấu.
- Link nội bộ dùng đường dẫn tương đối.
- Ảnh đặt trong thư mục `img/` cạnh bài viết.
- Sơ đồ ưu tiên viết bằng Mermaid.
- Code nằm trong `src/` và có unit test; bài viết link tới file code thay vì chép lại cả đoạn dài.

## Chạy code

```bash
dotnet test src/KnowledgeSkills.sln
```
