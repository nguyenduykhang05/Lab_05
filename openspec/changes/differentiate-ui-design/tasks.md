# Tasks: Triển khai Giao diện Sáng tạo

## 1. Update Theme System
- [x] 1.1 Cập nhật `ThemeColors.cs` với bộ màu Gradient mới (Color1, Color2) <!-- id: 0 -->
- [x] 1.2 Thêm constants cho Gradient direction và Border Radius <!-- id: 1 -->

## 2. Implement Custom Rendering Logic
- [x] 2.1 Tạo helper method `DrawGradientSidebar(Panel pnl, PaintEventArgs e)` <!-- id: 2 -->
- [x] 2.2 Tạo helper method `DrawRoundedButton(Button btn, PaintEventArgs e)` <!-- id: 3 -->
- [x] 2.3 Gắn sự kiện `Paint` cho `pnlSidebar` và các buttons trong `SetupUI` <!-- id: 4 -->

## 3. Layout & Styling Adjustments
- [x] 3.1 Update `frmMain.Designer.cs`: Thêm `Padding` cho Form hoặc margin cho `pnlContent` <!-- id: 5 -->
- [x] 3.2 Update `pnlContent` styling: Bo tròn góc (Rounded corners region) <!-- id: 6 -->
- [x] 3.3 Thay đổi kiểu Active State: Dùng indicator bar hoặc shape fill thay vì đổi màu toàn bộ <!-- id: 7 -->

## 4. Verification
- [x] 4.1 Verify Gradient render mượt mà khi resize <!-- id: 8 -->
- [x] 4.2 Verify Buttons có hình dáng "Pill" (viên thuốc) <!-- id: 9 -->
- [x] 4.3 Check độ tương phản text trên nền Gradient <!-- id: 10 -->
