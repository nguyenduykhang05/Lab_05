# Đề xuất: Trải nghiệm Giao diện Cao cấp (Premium UI)

## Tóm tắt
Nâng tầm chất lượng hình ảnh của ứng dụng từ mức "Chức năng" lên mức "Cao cấp" bằng cách triển khai cửa sổ tùy chỉnh không viền (frameless), biểu tượng vector sắc nét và kỹ thuật render đồ họa tinh tế.

## Động lực
Người dùng cảm thấy thiết kế phẳng ban đầu vẫn còn quá đơn giản. Để tạo hiệu ứng "wow" ấn tượng cho ứng dụng WinForms, chúng ta cần vượt qua các control và khung cửa sổ mặc định của Windows.

## Các tính năng
- **Cửa sổ không viền (Frameless Window)**: Loại bỏ khung cửa sổ mặc định của OS để tạo cảm giác tràn viền, hiện đại.
- **Biểu tượng hiện đại (Modern Iconography)**: Sử dụng font `Segoe MDL2 Assets` để cung cấp các biểu tượng vector chất lượng cao cho thanh sidebar.
- **Hiệu ứng thị giác (Visual Polish)**: Thêm đổ bóng (giả lập), bo tròn các góc và hiệu ứng chuyển đổi mượt mà hơn.

## Rủi ro
- **Độ phức tạp**: Việc tùy chỉnh kéo thả và thay đổi kích thước cửa sổ yêu cầu xử lý Windows Messages (`WndProc`), làm tăng độ phức tạp của code.
- **Tương thích**: `Segoe MDL2 Assets` là chuẩn trên Windows 10/11. Cần phương án dự phòng cho Windows 7 (như dùng Wingdings hoặc Text thường).
