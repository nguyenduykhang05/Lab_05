# Thiết kế Kỹ thuật: Custom Gradient & Rounded UI

## Bối cảnh
Để tạo sự khác biệt, chúng ta không thể chỉ dựa vào properties có sẵn của WinForms (vốn chỉ hỗ trợ hình chữ nhật và màu đơn sắc). Cần can thiệp vào tầng GDI+ để vẽ lại giao diện.

## Quyết định Kỹ thuật

### 1. Custom Painting Helper
Tạo class `ArtanPanel` (hoặc helper methods) kế thừa `Panel` để hỗ trợ vẽ Gradient và Border Radius.

```csharp
public class ArtanPanel : Panel
{
    public Color GradientTop { get; set; }
    public Color GradientBottom { get; set; }
    public float BorderRadius { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        // Sử dụng LinearGradientBrush để vẽ nền
        // Sử dụng GraphicsPath để tạo vùng bo tròn
    }
}
```

### 2. Rounded Buttons
Thay vì dùng `Button` chuẩn, ta sẽ customize lại sự kiện `Paint` của các nút hiện có hoặc tạo `Region` hình viên thuốc cho chúng.

**Phương án chọn**: Sử dụng `Region` clipping cho đơn giản, hoặc custom `OnPaint` để có antialiasing tốt hơn.
*Design Decision*: Custom `Paint` handler cho các button trong `SetupUI` để vẽ bo tròn.

### 3. Color Palette "Cyber/Creative"
Thay bộ màu `ThemeColors` hiện tại bằng palette mới táo bạo hơn:
- **Sidebar Gradient**: `#667db6` (Left) đến `#0082c8` (Right) (Cool Blues) hoặc `#8E2DE2` đến `#4A00E0` (Cyber Purple).
- **Text**: White.
- **Active State**: Semi-transparent White styling (`Color.FromArgb(50, 255, 255, 255)`).

### 4. Layout Structure
- **Frame**: Form chính sẽ giữ nguyên kích thước.
- **Sidebar**: Full height, Gradient.
- **Content Panel**: Thay vì dock `Fill` dính sát lề, sẽ set `Padding` cho Form và dock Content panel vào giữa, bo tròn 4 góc, tạo cảm giác "Floating Card".

## Implementation Strategy
Chúng ta sẽ tiếp tục method `SetupUI()` nhưng thay đổi logic bên trong để:
1. Gán `Resize` event cho Form để vẽ lại Gradient khi resize.
2. Thay thế logic tô màu đơn sắc (`BackColor`) bằng logic vẽ Gradient (`Paint` event handler).
