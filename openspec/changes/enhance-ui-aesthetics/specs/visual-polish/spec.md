# Spec: Hiệu ứng Thị giác

## Yêu cầu ĐƯỢC SỬA ĐỔI (MODIFIED Requirements)

#### Requirement: Cửa sổ Ứng dụng Không viền
Cửa sổ ứng dụng KHÔNG ĐƯỢC sử dụng giao diện cửa sổ mặc định của Windows (OS chrome).
- **Kịch bản: Khởi động**: Khi chạy, ứng dụng xuất hiện dưới dạng hình chữ nhật sạch sẽ, không có thanh tiêu đề xám/trắng mặc định.
- **Kịch bản: Kéo thả**: Người dùng có thể nhấn và kéo vùng header phía trên để di chuyển cửa sổ.
- **Kịch bản: Đóng**: Một nút "X" tùy chỉnh ở góc trên bên phải để đóng ứng dụng.

## Yêu cầu THÊM MỚI (ADDED Requirements)

#### Requirement: Biểu tượng Vector
Các nút điều hướng PHẢI hiển thị biểu tượng dạng vector phù hợp.
- **Kịch bản**: Nút "Sinh Viên" hiển thị icon Hình người (User/Person).
- **Kịch bản**: Nút "Báo cáo" hiển thị icon Tài liệu/Máy in.

#### Requirement: Dashboard Gradient
Các thẻ tóm tắt trên Dashboard PHẢI sử dụng nền gradient để phân biệt các chỉ số.
- **Kịch bản**: "Tổng số Sinh viên" được hiển thị trên thẻ có nền gradient từ Xanh dương sang Xanh lơ.
