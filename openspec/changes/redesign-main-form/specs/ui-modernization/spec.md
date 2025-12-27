# Spec: UI Modernization

## ADDED Requirements

#### Requirement: Visual State Feedback
The application MUST clearly indicate which module is currently active in the sidebar.

#### Scenario: Switching Modules
- **Given** the user is viewing the "Dashboard".
- **When** the user clicks "Quản Lý Sinh Viên" in the sidebar.
- **Then**:
  - The "Quản Lý Sinh Viên" button changes appearance (e.g., specific background color or accent bar).
  - The "Dashboard" button reverts to the default inactive style.
  - The Header Title updates to "QUẢN LÝ SINH VIÊN".
  - The content area loads the Student form.

#### Requirement: Modern Typography & Spacing
The navigation buttons MUST use a clean sans-serif font (Segoe UI), at least 11pt, with consistent padding to avoid a "cramped" look.

#### Scenario: Sidebar Readability
- **Given** the sidebar is rendered.
- **Then** all buttons have `TextAlign = MiddleLeft` and `Padding-Left` of at least 15px to separate text from the edge.
