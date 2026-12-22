# API Documentation (OpenAPI)

**OpenAPI Specification (OAS)**: chuẩn mô tả REST API dạng YAML/JSON, độc lập ngôn ngữ. Dùng để hiển thị tài liệu, sinh client/server, mock server, test, giúp FE và BE làm song song.

| Tên | Nghĩa |
| --- | --- |
| Swagger 2.0 | Tên cũ của đặc tả (trước 2015, SmartBear) |
| OpenAPI (3.0 / 3.1) | Tên mới sau khi chuyển cho Linux Foundation |
| Swagger UI / Editor / Codegen | Bộ công cụ làm việc với OpenAPI |

Dễ nhầm: OpenAPI là đặc tả, Swagger là công cụ.

## Cấu trúc file OpenAPI
- `openapi`: phiên bản đặc tả (`3.0.3`, `3.1.0`).
- `info`: tên, mô tả, version của API. `servers`: URL các môi trường. `tags`: nhóm endpoint.
- `paths`: các endpoint, mỗi endpoint gồm operation (`get`/`post`/`put`/`delete`), `parameters` (`path`, `query`, `header`, `cookie`), `requestBody`, `responses` (theo mã HTTP), `security`.
- `components`: `schemas` (dùng lại qua `$ref`), `securitySchemes` (API key, Bearer JWT, OAuth2).

```yaml
openapi: 3.0.3
info: { title: Shop API, version: 1.0.0 }
servers: [{ url: https://api.shop.vn/v1 }]
paths:
  /orders/{orderId}:
    get:
      tags: [Orders]
      summary: Lấy chi tiết đơn hàng
      parameters:
        - { name: orderId, in: path, required: true, schema: { type: integer } }
      responses:
        '200':
          description: OK
          content:
            application/json:
              schema: { $ref: '#/components/schemas/Order' }
        '404': { description: Không tìm thấy }
      security: [{ bearerAuth: [] }]
components:
  schemas:
    Order:
      type: object
      properties:
        id: { type: integer, example: 101 }
        totalAmount: { type: number, example: 250000 }
        status: { type: string, enum: [Pending, Paid, Shipped, Cancelled] }
  securitySchemes:
    bearerAuth: { type: http, scheme: bearer, bearerFormat: JWT }
```

## Code-first vs Design-first

| Tiêu chí | Code-first | Design-first (API-first) |
| --- | --- | --- |
| Cách làm | Viết code trước, sinh OpenAPI từ code | Viết OpenAPI trước, code theo spec |
| Ưu | Nhanh, tài liệu luôn khớp code | FE/BE làm song song (mock), review hợp đồng sớm |
| Nhược | FE phải chờ BE | Tốn công viết và giữ code khớp spec |
| Phù hợp | Team nhỏ, API nội bộ | API công khai, nhiều team, đối tác |

## Trong ASP.NET Core
Công cụ: `Microsoft.AspNetCore.OpenApi` (có sẵn từ .NET 9, sinh `/openapi/v1.json`), Swashbuckle, NSwag (sinh client C#/TS), Scalar hoặc Swagger UI (giao diện xem/thử).

```csharp
builder.Services.AddOpenApi();
var app = builder.Build();
app.MapOpenApi();
app.MapGet("/orders/{id:int}", (int id) => Results.Ok(new Order(id, 250_000)))
   .WithSummary("Lấy chi tiết đơn hàng").WithTags("Orders")
   .Produces<Order>(200).Produces(404);
```

Với Controller dùng `[ProducesResponseType<OrderDto>(200)]` và XML comment `/// <summary>`.

## Thiết kế REST API và tài liệu
- URL: danh từ số nhiều, kebab-case (`/orders`, `/orders/101`, `/customers/7/orders`, `/order-items`), không dùng động từ (`/getAllOrders`, `/createOrder`).
- Versioning: URL (`/v1/orders`, phổ biến nhất), query (`?api-version=1.0`), hoặc header (`X-Api-Version: 1`). Breaking change (xóa field, đổi kiểu) thì tăng version chính.
- Checklist endpoint: `summary`/`description`, kiểu và bắt buộc của tham số, schema kèm `example`, liệt kê đủ mã lỗi, yêu cầu xác thực, ràng buộc (`minLength`, `minimum`, `enum`), phân trang (`?page=1&pageSize=20`).

**Idempotent**: gọi nhiều lần cho cùng kết quả như gọi một lần.

| Method | Ý nghĩa | Idempotent |
| --- | --- | --- |
| GET | Đọc | Có |
| POST | Tạo mới | Không |
| PUT | Thay thế toàn bộ | Có |
| PATCH | Sửa một phần | Không (thường) |
| DELETE | Xóa | Có |

| Mã | Nghĩa / Dùng khi |
| --- | --- |
| 200 OK / 201 Created / 204 No Content | Thành công / Đã tạo (POST, kèm `Location`) / Không có body (DELETE) |
| 400 Bad Request | Dữ liệu sai (validate lỗi) |
| 401 Unauthorized | Chưa xác thực (thiếu/sai token) |
| 403 Forbidden | Đã đăng nhập nhưng không có quyền |
| 404 Not Found / 409 Conflict | Không tìm thấy / Xung đột (vd. trùng email) |
| 422 Unprocessable Entity / 500 | Đúng định dạng nhưng sai nghiệp vụ / Lỗi server |

Lỗi thống nhất theo Problem Details (RFC 9457), bật trong ASP.NET Core bằng `AddProblemDetails()`:
```json
{ "type": "https://api.shop.vn/errors/validation", "title": "Dữ liệu không hợp lệ", "status": 400, "errors": { "items": ["Cần ít nhất 1 sản phẩm"] } }
```

## Câu hỏi hay ra
1. OpenAPI là gì? Phân biệt OpenAPI và Swagger.
   - Chuẩn mô tả REST API YAML/JSON (lợi ích: tài liệu, sinh code, mock, test); OpenAPI là đặc tả, Swagger là bộ công cụ (Swagger 2.0 là tên cũ).
2. Trình bày cấu trúc file OpenAPI và viết YAML cho một endpoint.
   - Nêu `openapi`, `info`, `servers`, `paths`, `components` (`schemas`, `securitySchemes`), `$ref`, kèm một endpoint `GET /resource/{id}` có 200/404 và security.
3. So sánh Code-first và Design-first.
   - Kẻ bảng cách làm, ưu/nhược, trường hợp phù hợp.
4. Phân biệt 401 và 403; PUT và PATCH; idempotent là gì?
   - 401 chưa xác thực, 403 thiếu quyền; PUT thay toàn bộ, PATCH sửa một phần; idempotent là gọi n lần như gọi 1 lần.

## Bài tập
1. Thiết kế bảng endpoint quản lý sản phẩm (liệt kê, xem, tạo, sửa, xóa, tìm theo danh mục có phân trang) kèm method, URL và mã trạng thái.
2. Viết YAML OpenAPI cho `POST /products` (`name` bắt buộc 3–100 ký tự, `price` > 0, `categoryId`; response 201, 400, 409; JWT).
3. Viết body lỗi Problem Details khi `price = -5`.
