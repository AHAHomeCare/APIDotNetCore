# Hướng dẫn sử dụng ESAPAPI

Tài liệu này dành cho dev tích hợp ứng dụng và người kiểm thử bằng Bruno. URL gốc của API đang chạy trên Somee là `https://sona.somee.com/api/v1`. Các đường dẫn bên dưới được nối vào URL này.

## Kết nối và xác thực

- Dùng `GET` để đọc dữ liệu và `POST` cho các thao tác ghi.
- Gửi `Accept: application/json`. Khi gửi body JSON, thêm `Content-Type: application/json`.
- API đổi mật khẩu, sửa task và xóa task cần header `Authorization: Bearer <accessToken>`. Lấy token từ `data.accessToken` sau khi đăng nhập qua HTTPS.

| Phương thức và đường dẫn | Dữ liệu gửi | Kết quả thành công |
| --- | --- | --- |
| `POST /Account/Register` | `email`, `password` | `201`, trả ID và email |
| `POST /Account/Login` | `email`, `password` | `200`, trả Bearer token trong `data` |
| `POST /Account/ChangePassword` | `currentPassword`, `newPassword` và Bearer token | `200`, `data: null` |

Email phải hợp lệ. Mật khẩu mới dài 8–128 ký tự. Sau khi đổi mật khẩu, đăng nhập lại để lấy token mới.

## Định dạng phản hồi

API trả một object JSON gồm `result` và `data`. Dùng mã HTTP và `result.code` để xử lý lỗi, `result.message` để hiển thị thông báo. Ví dụ khi xóa task thành công:

```json
{
  "result": { "status": 200, "message": "Task deleted.",
              "code": null, "fields": null },
  "data": null
}
```

Các mã thường gặp gồm `400` dữ liệu không hợp lệ, `401` sai thông tin đăng nhập hoặc thiếu xác thực, `403` quyền truy cập bị từ chối hoặc token cũ, `404` không tìm thấy bản ghi, và `409` email đã tồn tại. Lỗi kiểm tra trường có thể kèm `result.fields`.

## Công việc

| Phương thức và đường dẫn | Dữ liệu gửi | Bearer |
| --- | --- | --- |
| `GET /SonaTask/GetAll` | Không | Không |
| `GET /SonaTask/GetTaskByStatus?status=0` | Query `status=0` hoặc `status=1` | Không |
| `POST /SonaTask/CreateTask` | JSON `name`, `description` | Không |
| `POST /SonaTask/UpdateStatusTask` | JSON `{"id":7,"status":1}` | Không |
| `POST /SonaTask/Update` | JSON `id`, `name`, `description` | Có |
| `POST /SonaTask/Delete` | JSON `{"id":7}` | Có |

`POST /SonaTask/Create` là đường dẫn bổ sung cho thao tác tạo. Tên task bắt buộc, tối đa 100 ký tự. Mô tả có thể bỏ qua hoặc đặt `null`, tối đa 500 ký tự. Gửi ID thật từ `data.id` trong trường `id` của JSON. Tất cả thao tác task thành công trả `200`.

Task mới có `status: 0` (chưa thực hiện). Giá trị `1` là đã hoàn thành. Gửi số nguyên trong JSON. API sửa chỉ cập nhật tên và mô tả. Dùng API cập nhật trạng thái riêng khi cần đổi trạng thái.

## Personal Task

| Phương thức và đường dẫn | Dữ liệu gửi | Bearer |
| --- | --- | --- |
| `GET /PersonalTask/GetAll` | Không | Không |
| `GET /PersonalTask/GetTaskByStatus?status=0` | Query `status=0` hoặc `status=1` | Không |
| `POST /PersonalTask/Create` | JSON `name`, `description`, `createdBy` | Không |
| `POST /PersonalTask/UpdateStatusTask` | JSON `{"id":7,"status":1}` | Không |
| `POST /PersonalTask/UpdateTask` | JSON `id`, `name`, `description` | Có |

`/Personal` và `/PersonalTask` dùng cùng hợp đồng. Có thể tạo bằng `Create` hoặc `CreateTask`. `createdBy` là tên người lập do biểu mẫu gửi và có thể để trống. Máy chủ ghi `createdAt` khi tạo.

## Ngày tạo và ngày cập nhật

Mỗi task, tin và danh mục tin trả `createdAt` và `updatedAt` theo ISO 8601. Với bản ghi mới, server ghi `createdAt` theo UTC. `updatedAt` có thể là `null` khi chưa cập nhật. Khi sửa nội dung hoặc trạng thái task, server ghi `updatedAt`.

Các API tải danh sách xếp giảm dần theo `updatedAt ?? createdAt`. Khi các mốc bằng nhau hoặc không có ngày, ID lớn hơn đứng trước. Các task cũ đã được bổ sung mốc ngày theo thời điểm cập nhật dữ liệu trên server.

```bash
curl -sS 'https://sona.somee.com/api/v1/SonaTask/GetAll'
```

## Tin tức và thông tin đơn vị

| Phương thức và đường dẫn | Dữ liệu gửi | Kết quả |
| --- | --- | --- |
| `GET /News/GetAll` | Không | `200`, danh sách tin |
| `POST /News/Create` | `name`, `description`, `content` | `201`, tin vừa tạo |
| `GET /NewsCategory/GetAll` | Không | `200`, danh mục tin |
| `POST /NewsCategory/Create` | `name`, `description` | `201`, danh mục vừa tạo |
| `GET /Unit/GetInfo` | Không | `200`, tên đơn vị |

Với tin tức và danh mục tin, `name` bắt buộc và tối đa 100 ký tự, `description` tối đa 500 ký tự. `content` của tin tức tối đa 5.000 ký tự. Các API trong bảng này không yêu cầu Bearer token.

## Kiểm thử trong Bruno

1. Giải nén `ESAPAPI-Somee-Bruno.zip` trong thư mục `Manual`. Trong Bruno, chọn **Open Collection** và mở thư mục chứa `bruno.json`.
2. Chọn môi trường **Somee**. Điền email và biến bí mật `password`, rồi chạy **05 Login**. Bruno lưu token cho các request tiếp theo.
3. Đặt `allowTaskWrites=true` để chạy các bước **06 → 09**. Luồng tạo một task thử, đổi trạng thái, sửa mô tả và xóa chính task đó. Nếu dừng giữa luồng, chạy bước **09** trong cùng phiên để dọn task thử.
4. Muốn đăng ký tài khoản mới, mở riêng request **10 Register account (manual)**, điền thông tin mới và đặt `allowAccountRegistration=true` trước khi gửi. Sau khi tạo, đặt lại thành `false`.

File `ESAPAPI-api-v2.xlsx` trong thư mục `Manual` có bảng tra cứu URL, header và lệnh gọi mẫu.
