using System.Drawing;

namespace Lab05.GUI
{
    /// <summary>
    /// Centralized theme color system for consistent professional styling across the application.
    /// All UI colors should reference this class to ensure maintainability and future theme switching capability.
    /// </summary>
    public static class ThemeColors
    {
        // ============================================================
        // PRIMARY COLORS
        // ============================================================

        /// <summary>Primary brand color - Professional Blue</summary>
        public static readonly Color Primary = Color.FromArgb(41, 128, 185);

        /// <summary>Darker shade of primary color for accents and depth</summary>
        public static readonly Color PrimaryDark = Color.FromArgb(31, 97, 141);

        /// <summary>Lighter shade of primary color for highlights</summary>
        public static readonly Color PrimaryLight = Color.FromArgb(52, 152, 219);

        // ============================================================
        // SIDEBAR GRADIENT COLORS (Cyber Purple Theme)
        // ============================================================

        /// <summary>Starting color for sidebar gradient (Top-Left)</summary>
        public static readonly Color SidebarGradientStart = Color.FromArgb(142, 45, 226); // #8E2DE2

        /// <summary>Ending color for sidebar gradient (Bottom-Right)</summary>
        public static readonly Color SidebarGradientEnd = Color.FromArgb(74, 0, 224);   // #4A00E0

        /// <summary>Sidebar text color - White for high contrast</summary>
        public static readonly Color SidebarText = Color.White;

        /// <summary>Active button overlay color (Semi-transparent white)</summary>
        public static readonly Color SidebarButtonActiveOverlay = Color.FromArgb(40, 255, 255, 255);

        /// <summary>Hover button overlay color (Lighter semi-transparent)</summary>
        public static readonly Color SidebarButtonHoverOverlay = Color.FromArgb(20, 255, 255, 255);

        /// <summary>Standard border radius for rounded elements</summary>
        public const int BorderRadius = 20;

        // ============================================================
        // HEADER COLORS
        // ============================================================

        /// <summary>Header panel background - Clean white</summary>
        public static readonly Color HeaderBackground = Color.White;

        /// <summary>Header text/title color</summary>
        public static readonly Color HeaderText = Color.FromArgb(44, 62, 80);

        /// <summary>Header accent color for visual elements</summary>
        public static readonly Color HeaderAccent = Color.FromArgb(41, 128, 185);

        // ============================================================
        // CONTENT AREA COLORS
        // ============================================================

        /// <summary>Main content area background - Light gray for reduced eye strain</summary>
        public static readonly Color ContentBackground = Color.FromArgb(236, 240, 241);

        // ============================================================
        // STATE COLORS
        // ============================================================

        /// <summary>Success state color - Green</summary>
        public static readonly Color Success = Color.FromArgb(39, 174, 96);

        /// <summary>Warning state color - Orange</summary>
        public static readonly Color Warning = Color.FromArgb(243, 156, 18);

        /// <summary>Danger/Error state color - Red</summary>
        public static readonly Color Danger = Color.FromArgb(231, 76, 60);

        // ============================================================
        // ICON UNICODE MAPPINGS (Segoe MDL2 Assets)
        // ============================================================
        // These Unicode characters map to icons in the Segoe MDL2 Assets font
        // Available on Windows 10/11. Fallback to text needed for Windows 7.

        /// <summary>Home icon for Dashboard - Unicode: E80F</summary>
        public const string IconDashboard = "\uE80F";

        /// <summary>Contact/Person icon for Students - Unicode: E77B</summary>
        public const string IconStudents = "\uE77B";

        /// <summary>Library/Building icon for Faculties - Unicode: E821</summary>
        public const string IconFaculties = "\uE821";

        /// <summary>Education/Graduation cap icon for Majors - Unicode: E8F1</summary>
        public const string IconMajors = "\uE8F1";

        /// <summary>Add Friend icon for Register - Unicode: E8FA</summary>
        public const string IconRegister = "\uE8FA";

        /// <summary>Search icon - Unicode: E721</summary>
        public const string IconSearch = "\uE721";

        /// <summary>Document/Report icon - Unicode: E8A5</summary>
        public const string IconReport = "\uE8A5";

        /// <summary>SignOut icon for Exit - Unicode: E8BB</summary>
        public const string IconExit = "\uE8BB";
    }
}
