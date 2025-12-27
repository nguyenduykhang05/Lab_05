# Thiết kế Kỹ thuật: Giao diện Chuyên nghiệp frmMain

## Bối cảnh (Context)
Hiện tại `frmMain` sử dụng WinForms controls mặc định với minimal styling. Cần một hệ thống thiết kế toàn diện để nâng cao trải nghiệm người dùng mà không phá vỡ kiến trúc 3-layer hiện có.

## Mục tiêu (Goals)
- Tạo một hệ thống theme có thể tái sử dụng
- Cải thiện visual hierarchy và user feedback
- Maintain backward compatibility với .NET Framework 4.7.2
- Keep code maintainable và dễ mở rộng

## Phi mục tiêu (Non-Goals)
- Không thay đổi business logic hoặc data flow
- Không migrate sang WPF hoặc .NET Core
- Không implement custom window chrome (frameless window) - giữ đơn giản

## Quyết định Kỹ thuật (Technical Decisions)

### 1. Theme System Architecture

**Decision**: Tạo static class `ThemeColors` để centralize color definitions

**Rationale**:
- Dễ dàng maintain và update colors
- Consistent color usage across the app
- Có thể mở rộng thành theme switching sau này

**Implementation**:
```csharp
public static class ThemeColors
{
    // Primary colors
    public static Color Primary = Color.FromArgb(41, 128, 185);      // Blue
    public static Color PrimaryDark = Color.FromArgb(31, 97, 141);
    public static Color PrimaryLight = Color.FromArgb(52, 152, 219);
    
    // Sidebar
    public static Color SidebarBackground = Color.FromArgb(44, 62, 80);  // Dark blue-gray
    public static Color SidebarText = Color.White;
    public static Color SidebarButtonActive = Color.FromArgb(52, 73, 94);
    public static Color SidebarButtonHover = Color.FromArgb(52, 152, 219);
    
    // Header
    public static Color HeaderBackground = Color.White;
    public static Color HeaderText = Color.FromArgb(44, 62, 80);
    public static Color HeaderAccent = Color.FromArgb(41, 128, 185);
    
    // Content
    public static Color ContentBackground = Color.FromArgb(236, 240, 241);
    
    // States
    public static Color Success = Color.FromArgb(39, 174, 96);
    public static Color Warning = Color.FromArgb(243, 156, 18);
    public static Color Danger = Color.FromArgb(231, 76, 60);
}
```

### 2. Button State Management

**Decision**: Implement helper method `SetActiveButton(Button activeBtn)` để manage button states

**Rationale**:
- Centralized state management
- Consistent behavior across all navigation
- Easy to maintain và extend

**Implementation**:
```csharp
private Button currentActiveButton = null;

private void SetActiveButton(Button activeBtn)
{
    // Reset all buttons to default state
    foreach (Control ctrl in pnlSidebar.Controls)
    {
        if (ctrl is Button btn && btn != btnExit)
        {
            btn.BackColor = ThemeColors.SidebarBackground;
            btn.ForeColor = ThemeColors.SidebarText;
            btn.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        }
    }
    
    // Set active button state
    if (activeBtn != null)
    {
        activeBtn.BackColor = ThemeColors.SidebarButtonActive;
        activeBtn.ForeColor = ThemeColors.PrimaryLight;
        activeBtn.Font = new Font("Segoe UI", 11F, FontStyle.Semibold);
        currentActiveButton = activeBtn;
    }
}
```

### 3. Icon System

**Decision**: Sử dụng Segoe MDL2 Assets font cho icons với fallback

**Rationale**:
- Native Windows 10/11 font - không cần external dependencies
- Scalable vector icons
- Consistent với Windows design language

**Unicode mapping**:
- Dashboard: `\uE80F` (Home)
- Students: `\uE77B` (Contact)
- Faculties: `\uE821` (Library)
- Majors: `\uE8F1` (Education)
- Register: `\uE8FA` (Add Friend)
- Search: `\uE721` (Search)
- Report: `\uE8A5` (Document/Report)
- Exit: `\uE8BB` (Sign Out)

**Implementation approach**:
```csharp
private void SetButtonWithIcon(Button btn, string iconCode, string text)
{
    btn.Text = $"  {iconCode}  {text}";
    btn.Font = new Font("Segoe UI", 11F);
    // Icon part uses MDL2
    // This is a simplified approach; more complex: use DrawString in Paint event
}
```

### 4. Hover Effects

**Decision**: Implement MouseEnter/MouseLeave events cho smooth hover transitions

**Rationale**:
- Better user feedback
- Modern interaction pattern
- Simple to implement

**Implementation**:
```csharp
private void SetupButtonHoverEffects(Button btn)
{
    btn.MouseEnter += (s, e) => {
        if (btn != currentActiveButton)
        {
            btn.BackColor = ThemeColors.SidebarButtonHover;
            btn.Cursor = Cursors.Hand;
        }
    };
    
    btn.MouseLeave += (s, e) => {
        if (btn != currentActiveButton)
        {
            btn.BackColor = ThemeColors.SidebarBackground;
        }
    };
}
```

### 5. Visual Enhancements

**Decision**: Sử dụng FlatStyle và custom properties cho modern look

**Properties to set**:
- `FlatStyle = FlatStyle.Flat`
- `FlatAppearance.BorderSize = 0`
- `TextAlign = ContentAlignment.MiddleLeft`
- `Padding = new Padding(15, 0, 0, 0)` (for icon spacing)
- Custom `Font` với appropriate sizes và weights

### 6. Header Enhancement

**Decision**: Add subtle accent bar và improve title display

**Implementation**:
- Add 3px colored bar at bottom of header (accent)
- Larger, bold title font
- Potential: add icon/breadcrumb

### 7. Layout Improvements

**Measurements**:
- Sidebar width: `240px` (increased from 220px for better breathing room)
- Header height: `65px` (increased from 60px)
- Button height: `55px` (increased from 50px)
- Logo panel: `100px` height
- Consistent 5px spacing between buttons

## Alternatives Considered

### Alternative 1: Custom Control Library
**Rejected**: Too complex for current needs, hard to maintain

### Alternative 2: Third-party UI Framework (DevExpress, Telerik)
**Rejected**: Adds dependencies, licensing costs, overkill for simple needs

### Alternative 3: Frameless Custom Window
**Deferred**: Adds significant complexity, can be future enhancement

## Risks and Mitigations

### Risk 1: Designer.cs Conflicts
**Mitigation**: Make programmatic changes in `SetupUI()` method, minimal Designer changes

### Risk 2: Font Compatibility (Segoe MDL2)
**Mitigation**: Add fallback to Unicode symbols or text-only mode for older Windows

### Risk 3: Performance
**Mitigation**: Use simple Color assignments, avoid complex Paint events unless necessary

## Migration Plan

### Phase 1: Theme System
1. Create `ThemeColors.cs` static class
2. Test color definitions

### Phase 2: Core Layout
1. Update sidebar button sizes và spacing
2. Update header size
3. Apply theme colors

### Phase 3: Interactive States
1. Implement `SetActiveButton()` helper
2. Add hover effects
3. Update all click handlers

### Phase 4: Icons
1. Add icon codes to buttons
2. Test on Windows 10/11
3. Add fallback for Windows 7 (if needed)

### Phase 5: Polish
1. Add header accent bar
2. Fine-tune spacing
3. Add any final visual touches

## Verification Strategy

### Visual Testing
1. Run application và navigate through all menu items
2. Verify active states work correctly
3. Check hover effects on all buttons
4. Verify colors match design

### Compatibility Testing
1. Test on Windows 10
2. Test on Windows 11
3. Test on different screen resolutions (1920x1080, 1366x768)
4. Test with different DPI settings (100%, 125%, 150%)

### Code Review
1. Verify no Designer.cs conflicts
2. Check theme consistency
3. Ensure maintainability

## Open Questions
- ¿Có cần thêm user profile/settings button ở header không?
- ¿Có cần implement theme switching (dark mode) trong phase này không?
- ¿Có cần custom window controls (minimize, maximize, close) không?
