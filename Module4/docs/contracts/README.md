# Module 4 API Contracts

Sample JSON payloads for each response DTO are located in this directory (`<DtoName>.json`).

## Endpoints

| Method & Path | Request DTO | Response DTO |
| --- | --- | --- |
| `POST /api/checkout/preview` | `CheckoutRequest` | `CheckoutPreviewResponse` |
| `POST /api/checkout` | `CheckoutRequest` | `CheckoutResponse` |
| `GET /api/checkout/{sessionId}` | - | `CheckoutSessionDto` |
| `GET /api/orders?status&page&pageSize` | - | `PagedResult<OrderListItemDto>` |
| `GET /api/orders/{id}` | - | `OrderDetailDto` |
| `POST /api/orders/{id}/cancel` | `CancelOrderRequest` | `204 No Content` |
| `PUT /api/orders/{id}/status` | `UpdateOrderStatusRequest` | `OrderDetailDto` |

## Error Codes

Errors are returned as RFC 7807 `ProblemDetails` with an additional `"code"` property matching `ErrorCode`:

| `ErrorCode` | HTTP Status |
| --- | --- |
| `Validation` | 400 |
| `Unauthorized` | 401 |
| `Forbidden` | 403 |
| `NotFound` | 404 |
| `OutOfStock` | 409 |
| `VoucherInvalid` | 422 |
| `InvalidTransition` | 409 |
| `ForbiddenTransition` | 403 |
| `Conflict` | 409 |
| `PaymentDeadlinePassed` | 409 |
| `NotImplemented` | 501 |
