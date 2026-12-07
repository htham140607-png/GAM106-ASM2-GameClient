# ASM 2 GAM106 · GameClient

Nguyễn Thị Hồng Thắm · PC11667

Ứng dụng Unity đăng nhập bằng tài khoản Lab 7, đọc số dư Xu, tạo nhân vật theo lớp và thăng cấp bằng dữ liệu từ máy chủ. Web Lab 8 dùng chung tài khoản và dữ liệu với Unity.

## Chạy bài

1. Chạy MySQL và API Lab 7 theo README của Lab 7 với địa chỉ `http://localhost:5087`. Mở [Swagger](http://localhost:5087/swagger/index.html) để kiểm tra API.
2. Trong Unity Hub, chọn **Add → Add project from disk** và mở thư mục Unity chứa `Assets`, `Packages`, `ProjectSettings`. Bản dùng để build và kiểm thử là **6000.3.28f1 (Unity 6.3 LTS)**.
3. Mở `Assets/Scenes/Main.unity`. Đặt Game View ở tỷ lệ **16:9**, bấm **Play** và đăng nhập bằng tài khoản Player đã đăng ký trên web hoặc Swagger.
4. Chọn lớp, tạo nhân vật, chọn nhân vật trong danh sách rồi bấm **Thăng cấp**. Mở [web Lab 8](http://localhost:3000/tai-khoan) và tải lại trang để so sánh số dư hoặc chỉ số.
5. Nếu API dùng cổng khác, chọn GameObject **Api** trong scene và cập nhật **Base Url**.

## Các file chính

- `Assets/Scenes/Main.unity` chứa màn hình đăng nhập và màn hình quản lý nhân vật. Canvas và GameUI đã được gắn tham chiếu trong scene.
- `Assets/Scripts/ApiClient.cs` gửi yêu cầu HTTP, thêm bearer token và đặt timeout 10 giây. Token chỉ tồn tại trong bộ nhớ của phiên chơi.
- `Assets/Scripts/GameUI.cs` xử lý trạng thái đăng nhập, danh sách lớp và nhân vật, thăng cấp, thông báo lỗi và đăng xuất. Cấp và chỉ số được lấy từ phản hồi API.
- `Assets/Scripts/Models.cs` chứa DTO dùng để đọc và ghi JSON.
- `Assets/Fonts` chứa font tiếng Việt Be Vietnam Pro và giấy phép OFL.
- Thư mục `Evidence` bên cạnh project chứa kết quả và ảnh chụp từ Unity hoặc trình duyệt.

Các thao tác nạp Xu ở web dùng quy trình giả lập của Lab 8.

