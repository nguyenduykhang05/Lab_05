# Design: Modern UI Architecture

## Theme System
Instead of hardcoding colors in `SetupUI`, we will introduce a lightweight `ThemeColor` struct or static class in the GUI layer.
- **Primary**: `#2C3E50` (Midnight Blue) - Sidebar Background
- **Secondary**: `#2ECC71` (Emerald) - Active Button / Highlights
- **ActiveText**: `#ECF0F1` (Clouds)
- **InactiveText**: `#95A5A6` (Concrete)
- **Header**: `#FFFFFF` (White) with subtle border/shadow.

## Layout Structure
- **Sidebar (`pnlSidebar`)**:
  - Dock: Left
  - Fixed Width: 220px
  - Content: Flat Buttons with left-aligned icons (text) and a padding offset.
  - **Active State**: When a button is clicked, it highlights (lighter background or left colored strip) to indicate the active page.
- **Header (`pnlHeader`)**:
  - Dock: Top
  - Height: 60px
  - Content: Dynamic title label.
- **Content (`pnlContent`)**:
  - Dock: Fill
  - Behavior: Standard container for UserControls and embedded child forms.

## Navigation Logic
Enhance `btn_Click` handlers to:
1. Reset all sidebar buttons to "Inactive" state.
2. Set clicked button to "Active" state.
3. Loosely couple the "Navigate" command to swap views.
