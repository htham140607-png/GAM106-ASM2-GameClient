# Kiểm thử ASM 2 GAM106

Kiểm thử trên Unity 6000.3.28f1 (6.3 LTS) với API Lab 7 tại `http://localhost:5087`, cơ sở dữ liệu MySQL Lab 7 và web Lab 8 tại `http://localhost:3000`. Các tài khoản trong ảnh được tạo riêng cho kiểm thử. Ảnh Unity lấy trực tiếp từ Game View, ảnh web lấy từ trình duyệt.

| Ca | Kết quả thực tế | Ảnh |
| --- | --- | --- |
| TC-C01 | Mật khẩu sai, Unity báo sai tên đăng nhập hoặc mật khẩu. | [Unity](TC-C01.png) |
| TC-C02 | Tạm dừng API, Unity báo không kết nối được. API đã được bật lại. | [Unity](TC-C02.png) |
| TC-C03 | Đăng nhập đúng, Unity hiển thị đúng tên và số dư 0 Xu như web. | [Unity](TC-C03.png) |
| TC-C04 | Danh sách lớp có Warrior, Mage và Archer. | [Unity](TC-C04.png) |
| TC-C05 | Nhập tên một ký tự, Unity báo tên phải có từ 2 đến 50 ký tự. | [Unity](TC-C05.png) |
| TC-C06 | Arthur thuộc Warrior ở cấp 1, HP 150, Công 12, Thủ 10. | [Unity](TC-C06.png) |
| TC-C07 | Unity thăng Arthur lên cấp 5, HP 230, Công 24, Thủ 22. | [Unity](TC-C07.png) |
| TC-C08 | Sau khi tải lại web, số dư và chỉ số Arthur trùng với Unity. | [Web](TC-C08-Web.png) |
| TC-C09 | Đặt nhân vật kiểm thử riêng lên cấp 99 bằng MySQL. Thăng lên cấp 100 thành công, nút Thăng cấp bị khóa. | [Unity](TC-C09.png) |
| TC-C10 | Admin xóa Delete Probe trên web. Khi thăng cấp nhân vật đó, Unity báo không tìm thấy và tải lại danh sách. | [Unity](TC-C10.png), [Web](TC-C10-Web.png) |
| TC-C11 | Đăng xuất và đăng nhập Player thứ hai. Mật khẩu đã xóa khỏi ô nhập và danh sách nhân vật của phiên trước đã được dọn. | [Unity](TC-C11.png) |

Video ghi lại thao tác Unity và web. Người chơi khởi tạo Arthur ở Unity và lên cấp 5, đối chiếu trên web, đặt đơn nạp demo, Admin duyệt và Unity hiển thị 200 Xu sau khi đăng nhập lại.

Bản Windows được build từ thư mục GameClient dùng để đóng gói, Unity trả mã thoát 0.

