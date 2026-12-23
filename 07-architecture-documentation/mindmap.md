# Architecture Documentation

## Tổng quan
- Sơ đồ tĩnh: C4, Component, Class, ER
- Sơ đồ động: Sequence, State
- ADR: Title, Context, Decision, Consequences

## C4 Model
- Level 1 Context: hệ thống, user, hệ thống ngoài
- Level 2 Container: app, API, DB, queue (không phải Docker)
- Level 3 Component: module bên trong container
- Level 4 Classes: class diagram chi tiết
- Hộp ghi tên, loại, công nghệ, mô tả kèm legend; mũi tên ghi động từ và giao thức

## Sequence Diagram
- Tương tác theo trục thời gian từ trên xuống
- Participant trái sang phải: user, FE, BE, DB, ngoài
- Đồng bộ đầu đặc, bất đồng bộ đầu hở, trả về nét đứt
- Activation bar và khung alt, opt, loop, par

## ER Diagram
- 3 mức: Conceptual, Logical, Physical
- Crow's Foot: ||, o|, |{, o{
- Tách quan hệ N-N thành bảng trung gian có PK, FK

## Component Diagram
- Backend: API Layer, Modules, Shared, schema DB riêng
- Frontend: Router, Pages, UI Components thuần hiển thị
- Frontend: State Store, API Client và interceptor

## State Diagram
- Vòng đời một đối tượng, không nhầm với Flowchart
- Hộp là trạng thái kéo dài, không ghi hành động
- Nhãn mũi tên: sự kiện [điều kiện] / hành động
- Mỗi mũi tên tương ứng một test case
