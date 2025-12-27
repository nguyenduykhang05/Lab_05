# Đề xuất: Thiết kế Giao diện Sáng tạo & Khác biệt

## Tóm tắt (Summary)
Chuyển đổi hoàn toàn giao diện từ phong cách "Admin Dashboard" tiêu chuẩn sang phong cách **"Modern Gradient"** độc đáo. Sử dụng nền gradient, các nút bấm bo tròn (pill-shaped), và bố cục dạng thẻ nổi (floating cards) để tạo dấu ấn riêng biệt, tránh trùng lặp với các thiết kế mẫu thông thường.

## Tại sao (Why)
- **Yêu cầu người dùng**: Cần một thiết kế "khác biệt" để không bị giống bài làm của người khác.
- **Thực trạng**: Thiết kế hiện tại (Flat Blue/Gray) tuy chuyên nghiệp nhưng khá phổ biến và mang tính khuôn mẫu (generic).
- **Cơ hội**: WinForms có khả năng custom painting (GDI+) cho phép tạo ra các hiệu ứng visual độc đáo chưa được khai thác trong thiết kế hiện tại.

## Các thay đổi (What Changes)

### 1. Phong cách Visual "Vibrant"
- **Gradient Sidebar**: Thay màu nền đơn sắc (Solid Color) bằng Linear Gradient 45 độ (Ví dụ: Purple -> Deep Blue, hoặc Orange -> Red).
- **Glass/Floating Effect**: Panel nội dung sẽ có margin và border radius để trông như một tờ giấy nổi trên nền ứng dụng.

### 2. Button Styling Mới
- **Shape**: Thay đổi từ hình chữ nhật trơn (Flat Rectangle) sang hình viên thuốc (Rounded Pill) hoặc Bo tròn một phía.
- **Interaction**: Hiệu ứng "Glow" hoặc trượt màu khi hover thay vì chỉ đổi màu nền đơn giản.

### 3. Layout Adjustments
- **Spacing rộng hơn**: Tăng khoảng cách giữa các phần tử để tạo cảm giác "Breathable".
- **Header trong suốt hoặc Gradient**: Header hòa trộn với Sidebar thay vì bị cắt ngang bởi một dải màu trắng.

## Tác động (Impact)

### Affected Spec
- `main-interface`: Sẽ sửa đổi (MODIFY) các yêu cầu về Color System và Button Styling.

### Technical Requirement
- Cần sử dụng `System.Drawing.Drawing2D` (LinearGradientBrush, GraphicsPath) để vẽ custom controls.
- Cần ghi đè sự kiện `OnPaint` của Panel và Button (hoặc dùng Custom Control inherits Button).

## Rủi ro (Risks)
- **Hiệu năng**: Custom painting nhiều gradient có thể tốn tài nguyên hơn một chút (không đáng kể với ứng dụng QLSV).
- **Độ phức tạp**: Code render giao diện sẽ dài hơn code set properties đơn thuần.
