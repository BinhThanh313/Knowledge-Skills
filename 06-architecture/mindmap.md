# Architecture & Code Structure

## Nền tảng
- Kiến trúc là các quyết định khó đổi về sau
- Mục tiêu: Separation of Concerns, dễ đổi, dễ test, dễ hiểu
- Coupling thấp, Cohesion cao

## N-tier / N-layer
- Layer là tầng logic, Tier là tầng vật lý
- 3 layer: Presentation, Business Logic, Data Access
- Phụ thuộc trên xuống, mỗi tầng chỉ gọi tầng dưới
- Hợp CRUD nhỏ-vừa; nhược: nghiệp vụ gắn DB, dễ anemic

## Clean Architecture
- Dependency Rule: phụ thuộc chỉ hướng vào trong
- 4 vòng: Domain, Application, Infrastructure, Web API
- Đảo ngược phụ thuộc (DIP): Application định nghĩa interface, Infrastructure cài đặt
- Dễ test không DB; nhược: nhiều package và mapping DTO

## Modular Monolith
- 1 đơn vị deploy, chia module theo nghiệp vụ: Orders, Catalog, Payments
- Code nội bộ đặt tên bắt đầu bằng _, chỉ mở contracts.py
- Mỗi module 1 schema DB riêng, không query chéo
- Đồng bộ qua interface, bất đồng bộ qua event; chặn rò rỉ bằng import-linter

## So sánh và chọn
- N-tier: chia kỹ thuật, hợp CRUD nhỏ
- Clean Architecture: chia kỹ thuật, hợp nghiệp vụ phức tạp
- Modular Monolith: chia lát dọc nghiệp vụ, hợp nhiều team
- Có thể kết hợp Modular Monolith với Clean hoặc N-tier trong từng module
