# Proposal: Modern Dashboard UI Upgrade

## Summary
Redesign the main application window (`frmMain`) to feature a modern, flat dashboard aesthetic with centralized theming, interactive navigation states, and improved visual hierarchy.

## Goals
- **Visual Upgrade**: Move away from default WinForms gray control styles to a fast, modern "Flat UI" look.
- **Improved UX**: Clear indication of active current view in the sidebar.
- **Maintainability**: Centralize color definitions to make future theming easier.

## Non-Goals
- Changing the underlying 3-layer architecture.
- Rewriting child forms (other than resizing/docking adjustments if needed).

## Impact
- **Form**: `Lab05.GUI/frmMain.cs` + Designer
- **User Control**: `Lab05.GUI/ucDashboard.cs` (minor visual tweaks)
