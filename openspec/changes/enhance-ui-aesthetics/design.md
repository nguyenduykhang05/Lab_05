# Thiết kế: Cửa sổ Tùy chỉnh & Đồ họa

## 1. Kiến trúc Cửa sổ Không viền
- **FormBorderStyle**: `None`.
- **Logic Kéo thả**: Cài đặt sự kiện `MouseDown`, `MouseMove` trên `pnlHeader` (hoặc override `WndProc` để bắt `HTCAPTION`).
- **Nút điều khiển**: Tự tạo `btnMinimize`, `btnClose` ở góc trên bên phải của `pnlHeader`.

## 2. Hệ thống Biểu tượng (Icon System)
Thay vì load hình ảnh bitmap (dễ bị vỡ hạt), chúng ta sẽ sử dụng font `Segoe MDL2 Assets`.
- **Bản đồ ký tự**:
  - Dashboard: `\uE80F` (Home)
  - Sinh viên: `\uE77B` (User)
  - Khoa: `\uE71D` (Shop/Building)
  - Báo cáo: `\uE9F9` (Print/Report)
- **Triển khai**: 
  - Ghi đè phương thức `OnPaint` của Button Sidebar.
  - Vẽ Icon (bên trái) bằng Font `Segoe MDL2 Assets` và Text (bên phải) bằng Font `Segoe UI`.
  - Hoặc tạo phương thức `DrawIcon` helper để chuyển ký tự Font thành Bitmap nhỏ và gán vào thuộc tính `Image` của Button.

## 3. Dashboard Bắt mắt
- Nâng cấp `ucDashboard` sử dụng các Panel có sự kiện `Paint` để vẽ nền Gradient.
- Màu sắc:
  - Thẻ Sinh viên: Gradient Xanh dương.
  - Thẻ Khoa: Gradient Cam.
  - Thẻ Điểm TB: Gradient Xanh lá.
