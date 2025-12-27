# Tasks: Triển khai Giao diện Premium

## Giai đoạn 1: Cửa sổ Không viền
- [x] Thiết lập `frmMain.FormBorderStyle` thành `None`. <!-- id: 0 -->
- [x] Cài đặt logic Kéo-để-Di chuyển trên `pnlHeader`. <!-- id: 1 -->
- [x] Thêm nút `btnClose` và `btnMinimize` vào `pnlHeader` với hiệu ứng hover (Đỏ khi đóng). <!-- id: 2 -->

## Giai đoạn 2: Sidebar Hiện đại (Iconography)
- [x] Tạo class `ModernButton` kế thừa từ `Button`. <!-- id: 3 -->
- [x] Ghi đè `OnPaint` để vẽ icon `Segoe MDL2` bên trái và Text bên phải. <!-- id: 4 -->
- [x] Thay thế các nút trong `frmMain` bằng `ModernButton` (hoặc tạo Helper tạo Image từ Font để gán vào nút hiện tại cho đơn giản).

## Giai đoạn 3: Dashboard Eye-Candy
- [x] Cập nhật `ucDashboard` sử dụng Panel với sự kiện `Paint` để vẽ nền Gradient. <!-- id: 5 -->
- [x] Layout dạng "Thẻ" (Card): Tổng sinh viên, Tổng khoa, Điểm TB. <!-- id: 6 -->
