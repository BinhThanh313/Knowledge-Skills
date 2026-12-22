# 05 · API Documentation (OpenAPI)

> Cheatsheet ôn thi tự luận: **OpenAPI là gì → Cấu trúc file → Code-first vs Design-first → Trong ASP.NET Core → Viết tài liệu API tốt.**

## Mục lục

1. [Vì sao cần tài liệu API?](#1-vì-sao-cần-tài-liệu-api)
2. [OpenAPI là gì?](#2-openapi-là-gì)
3. [Cấu trúc một file OpenAPI](#3-cấu-trúc-một-file-openapi)
4. [Code-first vs Design-first](#4-code-first-vs-design-first)
5. [OpenAPI trong ASP.NET Core](#5-openapi-trong-aspnet-core)
6. [Thiết kế & viết tài liệu REST API tốt](#6-thiết-kế--viết-tài-liệu-rest-api-tốt)
7. [Câu hỏi tự luận thường gặp](#7-câu-hỏi-tự-luận-thường-gặp)
8. [Bài luyện viết tay](#8-bài-luyện-viết-tay)

---

## 1. Vì sao cần tài liệu API?

API là **hợp đồng** giữa bên cung cấp (backend) và bên sử dụng (frontend, mobile, đối tác). Không có tài liệu:
- Frontend phải đọc code backend hoặc hỏi liên tục.
- Mỗi người hiểu một kiểu → tích hợp sai.
- Đổi API làm hỏng client mà không ai biết.

Tài liệu tốt cho phép: **làm song song** FE và BE, **sinh code client** tự động, **test** và **mock** API, onboarding người mới nhanh.

---

## 2. OpenAPI là gì?

**Định nghĩa:** **OpenAPI Specification (OAS)** là **chuẩn mô tả REST API** dạng máy đọc được (**YAML** hoặc **JSON**), không phụ thuộc ngôn ngữ lập trình. Từ một file OpenAPI có thể: hiển thị tài liệu, sinh code client/server, tạo mock server, kiểm thử.

**OpenAPI vs Swagger (rất hay bị hỏi):**

| | |
|-|-|
| **Swagger** | Tên gốc của đặc tả (đến **Swagger 2.0**), do SmartBear phát triển |
| **OpenAPI** | Năm 2015 đặc tả được tặng cho Linux Foundation, đổi tên thành **OpenAPI** từ **3.0** (hiện có 3.1) |
| **Swagger ngày nay** | Tên **bộ công cụ** làm việc với OpenAPI: **Swagger UI** (giao diện xem/thử API), **Swagger Editor**, **Swagger Codegen** |

> Tóm lại: **OpenAPI là đặc tả, Swagger là công cụ.**

---

## 3. Cấu trúc một file OpenAPI

```mermaid
flowchart TD
    R[OpenAPI document] --> O[openapi: phiên bản]
    R --> I[info: tên, mô tả, version API]
    R --> S[servers: URL gốc]
    R --> P[paths: các endpoint]
    R --> C[components: thành phần dùng lại]
    R --> SE[security: yêu cầu xác thực]
    R --> T[tags: nhóm endpoint]
    P --> OP[operation: get/post/put/delete]
    OP --> PA[parameters]
    OP --> RB[requestBody]
    OP --> RS[responses]
    C --> SC[schemas]
    C --> SS[securitySchemes]
```

| Phần | Vai trò |
|------|---------|
| `openapi` | Phiên bản đặc tả (`3.0.3`, `3.1.0`) |
| `info` | Tiêu đề, mô tả, **phiên bản của API**, liên hệ |
| `servers` | URL các môi trường (dev, staging, production) |
| `paths` | Danh sách endpoint, mỗi endpoint có các **operation** (HTTP method) |
| `parameters` | Tham số: `in: path`, `query`, `header`, `cookie` |
| `requestBody` | Dữ liệu gửi lên (POST/PUT) |
| `responses` | Kết quả theo **mã trạng thái HTTP** |
| `components/schemas` | Mô hình dữ liệu dùng lại, tham chiếu bằng `$ref` |
| `components/securitySchemes` | Cách xác thực: API key, HTTP Bearer (JWT), OAuth2 |
| `tags` | Nhóm endpoint để hiển thị gọn |

### Ví dụ đầy đủ (YAML)

```yaml
openapi: 3.0.3
info:
  title: Shop API
  description: API quản lý đơn hàng
  version: 1.0.0
servers:
  - url: https://api.shop.vn/v1

paths:
  /orders/{orderId}:
    get:
      tags: [Orders]
      summary: Lấy chi tiết đơn hàng
      operationId: getOrderById
      parameters:
        - name: orderId
          in: path
          required: true
          schema:
            type: integer
      responses:
        '200':
          description: Thành công
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/Order'
        '404':
          description: Không tìm thấy đơn hàng
      security:
        - bearerAuth: []

  /orders:
    post:
      tags: [Orders]
      summary: Tạo đơn hàng mới
      requestBody:
        required: true
        content:
          application/json:
            schema:
              $ref: '#/components/schemas/CreateOrderRequest'
      responses:
        '201':
          description: Đã tạo
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/Order'
        '400':
          description: Dữ liệu không hợp lệ

components:
  schemas:
    Order:
      type: object
      properties:
        id:          { type: integer, example: 101 }
        customerId:  { type: integer, example: 7 }
        totalAmount: { type: number, format: double, example: 250000 }
        status:
          type: string
          enum: [Pending, Paid, Shipped, Cancelled]
    CreateOrderRequest:
      type: object
      required: [customerId, items]
      properties:
        customerId: { type: integer }
        items:
          type: array
          minItems: 1
          items:
            type: object
            properties:
              productId: { type: integer }
              quantity:  { type: integer, minimum: 1 }
  securitySchemes:
    bearerAuth:
      type: http
      scheme: bearer
      bearerFormat: JWT
```

> **`$ref`** giúp định nghĩa schema **một lần**, dùng lại nhiều nơi (DRY).

---

## 4. Code-first vs Design-first

| | **Code-first** | **Design-first** (API-first) |
|-|----------------|------------------------------|
| Cách làm | Viết code trước, **sinh** OpenAPI từ code | Viết file OpenAPI trước, rồi **code theo** |
| Ưu | Nhanh, tài liệu luôn khớp code | FE/BE làm **song song** từ đầu (dùng mock server); thống nhất hợp đồng sớm; review API trước khi code |
| Nhược | FE phải chờ BE; thiết kế API bị ảnh hưởng bởi code | Tốn công viết spec; phải giữ code khớp với spec |
| Phù hợp | Team nhỏ, API nội bộ | API công khai, nhiều team, đối tác bên ngoài |

```mermaid
flowchart LR
    subgraph Code-first
        A1[Viết code] --> A2[Sinh OpenAPI] --> A3[FE đọc tài liệu]
    end
    subgraph Design-first
        B1[Viết OpenAPI] --> B2[Review hợp đồng]
        B2 --> B3[BE code theo spec]
        B2 --> B4[FE dùng mock server]
    end
```

---

## 5. OpenAPI trong ASP.NET Core

| Công cụ | Ghi chú |
|---------|---------|
| **Microsoft.AspNetCore.OpenApi** | Có sẵn từ **.NET 9**: `AddOpenApi()` + `MapOpenApi()` sinh `/openapi/v1.json` |
| **Swashbuckle** | Thư viện phổ biến trước đây, kèm Swagger UI |
| **NSwag** | Sinh OpenAPI + sinh code client C#/TypeScript |
| **Scalar**, **Swagger UI** | Giao diện xem và thử API |

**Code-first với .NET 9+**

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var app = builder.Build();
app.MapOpenApi();                        // GET /openapi/v1.json

app.MapGet("/orders/{id:int}", (int id) => Results.Ok(new Order(id, 250_000)))
   .WithName("GetOrderById")
   .WithSummary("Lấy chi tiết đơn hàng")
   .WithTags("Orders")
   .Produces<Order>(StatusCodes.Status200OK)
   .Produces(StatusCodes.Status404NotFound);

app.Run();
```

**Với Controller: mô tả bằng attribute và XML comment**

```csharp
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    /// <summary>Lấy chi tiết đơn hàng</summary>
    /// <param name="id">Mã đơn hàng</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType<OrderDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> Get(int id) { ... }
}
```

---

## 6. Thiết kế & viết tài liệu REST API tốt

### Quy ước đặt URL

| ✅ Nên | ❌ Không nên |
|--------|-------------|
| `GET /orders` | `GET /getAllOrders` |
| `GET /orders/101` | `GET /order?id=101` (cho tài nguyên cụ thể) |
| `POST /orders` | `POST /createOrder` |
| `GET /customers/7/orders` | `GET /getOrdersOfCustomer?cid=7` |
| Danh từ số nhiều, kebab-case: `/order-items` | Động từ trong URL |

### HTTP method

| Method | Ý nghĩa | Idempotent? |
|--------|---------|-------------|
| `GET` | Đọc | ✅ |
| `POST` | Tạo mới | ❌ |
| `PUT` | Thay thế toàn bộ | ✅ |
| `PATCH` | Sửa một phần | ❌ (thường) |
| `DELETE` | Xóa | ✅ |

**Idempotent:** gọi nhiều lần cho cùng kết quả như gọi một lần.

### Mã trạng thái HTTP cần nhớ

| Mã | Ý nghĩa | Khi nào |
|----|---------|---------|
| `200 OK` | Thành công | GET, PUT, PATCH |
| `201 Created` | Đã tạo | POST (kèm header `Location`) |
| `204 No Content` | Thành công, không có body | DELETE |
| `400 Bad Request` | Dữ liệu sai | Validate thất bại |
| `401 Unauthorized` | **Chưa xác thực** | Thiếu / sai token |
| `403 Forbidden` | **Không có quyền** | Đã đăng nhập nhưng không đủ quyền |
| `404 Not Found` | Không tìm thấy | |
| `409 Conflict` | Xung đột | Email đã tồn tại |
| `422 Unprocessable Entity` | Đúng định dạng nhưng sai nghiệp vụ | |
| `500 Internal Server Error` | Lỗi server | |

### Định dạng lỗi thống nhất: Problem Details (RFC 9457)

```json
{
  "type": "https://api.shop.vn/errors/validation",
  "title": "Dữ liệu không hợp lệ",
  "status": 400,
  "errors": { "items": ["Đơn hàng phải có ít nhất 1 sản phẩm"] }
}
```

ASP.NET Core hỗ trợ sẵn: `builder.Services.AddProblemDetails();`

### Versioning

| Cách | Ví dụ |
|------|-------|
| URL (phổ biến nhất) | `/v1/orders` |
| Query string | `/orders?api-version=1.0` |
| Header | `X-Api-Version: 1` |

Thay đổi **phá vỡ** (breaking change: xóa field, đổi kiểu, đổi nghĩa) → tăng version chính.

### Checklist một endpoint được tài liệu hóa tốt

- [ ] `summary` + `description` rõ ràng
- [ ] Mọi tham số có kiểu, bắt buộc/không, mô tả
- [ ] Request/response có **schema** + **ví dụ** (`example`)
- [ ] Liệt kê **tất cả** mã lỗi có thể trả về, không chỉ `200`
- [ ] Ghi rõ yêu cầu xác thực
- [ ] Ràng buộc: `minLength`, `minimum`, `enum`, `format`
- [ ] Phân trang cho danh sách: `?page=1&pageSize=20`

---

## 7. Câu hỏi tự luận thường gặp

<details><summary><b>Câu 1.</b> OpenAPI là gì? Phân biệt OpenAPI và Swagger.</summary>

Định nghĩa + lợi ích (tài liệu, sinh code, mock, test) + bảng phân biệt (đặc tả vs bộ công cụ, đổi tên từ 3.0).
</details>

<details><summary><b>Câu 2.</b> Trình bày cấu trúc của một file OpenAPI. Viết đặc tả cho một endpoint.</summary>

Vẽ sơ đồ cây các phần chính → giải thích từng phần → viết YAML cho một `GET /resource/{id}` có tham số path, response 200 tham chiếu schema, response 404, security.
</details>

<details><summary><b>Câu 3.</b> So sánh Code-first và Design-first.</summary>

Bảng so sánh + sơ đồ luồng + nêu khi nào chọn cách nào.
</details>

<details><summary><b>Câu 4.</b> Thiết kế API cho chức năng X (vd. quản lý sản phẩm).</summary>

Bảng endpoint (method, URL, mô tả, mã trạng thái) → schema request/response → định dạng lỗi → phân trang → xác thực.
</details>

<details><summary><b>Câu 5.</b> Phân biệt 401 và 403; PUT và PATCH; idempotent là gì?</summary>

401 = chưa biết bạn là ai; 403 = biết bạn là ai nhưng không cho phép. PUT thay toàn bộ, PATCH sửa một phần. Idempotent: gọi n lần = gọi 1 lần.
</details>

---

## 8. Bài luyện viết tay

1. Thiết kế bảng endpoint cho **quản lý sản phẩm**: liệt kê, xem chi tiết, tạo, sửa, xóa, tìm theo danh mục có phân trang. Ghi method, URL, mã trạng thái thành công và lỗi.
2. Viết YAML OpenAPI cho `POST /products`: request có `name` (bắt buộc, 3–100 ký tự), `price` (> 0), `categoryId`; response `201`, `400`, `409` (trùng tên); xác thực bằng JWT.
3. Viết body lỗi dạng Problem Details khi `price = -5`.

Tiếp theo: [06 · Architecture & Code Structure](../06-architecture/)
