using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab05.GUI
{
    public partial class frmMain : Form
    {
        private ucDashboard ucDash;
        private frmQLSV formQLSV;
        private Button currentActiveButton = null;

        public frmMain()
        {
            InitializeComponent();
            SetupUI();
        }

        // Helper to draw rounded rectangle
        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float r = radius;
            path.AddArc(rect.X, rect.Y, r, r, 180, 90);
            path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
            path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
            path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Custom Paint Handler for Gradient Sidebar
        private void PnlSidebar_Paint(object sender, PaintEventArgs e)
        {
            Panel pnl = sender as Panel;
            if (pnl == null) return;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                pnl.ClientRectangle,
                ThemeColors.SidebarGradientStart,
                ThemeColors.SidebarGradientEnd,
                45F))
            {
                e.Graphics.FillRectangle(brush, pnl.ClientRectangle);
            }
        }

        // Custom Paint Handler for Rounded Buttons
        private void Btn_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Determine rendering colors based on state
            Color backColor = Color.Transparent;
            if (btn == currentActiveButton)
            {
                backColor = ThemeColors.SidebarButtonActiveOverlay;
            }
            // Use logical hover check
            else if (btn.ClientRectangle.Contains(btn.PointToClient(Cursor.Position)))
            {
                backColor = ThemeColors.SidebarButtonHoverOverlay;
            }

            // Draw Rounded Background
            using (GraphicsPath path = GetRoundedPath(btn.ClientRectangle, ThemeColors.BorderRadius))
            using (SolidBrush brush = new SolidBrush(backColor))
            {
                e.Graphics.FillPath(brush, path);
            }

            // Draw Text and Icon manually
            TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle, btn.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        /// <summary>
        /// Thiết lập giao diện chuyên nghiệp với theme colors, hover effects, và icons
        /// </summary>
        private void SetupUI()
        {
            // ===== SIDEBAR STYLING =====
            // Enable resize redraw for gradient
            pnlSidebar.Resize += (s, e) => pnlSidebar.Invalidate();
            pnlSidebar.Paint += PnlSidebar_Paint;

            // Apply styling to all navigation buttons
            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Button btn && btn != btnExit)
                {
                    SetupNavigationButton(btn);
                }
            }

            // ===== EXIT BUTTON SPECIAL STYLING =====
            SetupExitButton(btnExit);

            // ===== HEADER STYLING =====
            pnlHeader.BackColor = ThemeColors.HeaderBackground;
            lblTitle.ForeColor = ThemeColors.HeaderText;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            // ===== CONTENT AREA STYLING =====
            pnlContent.BackColor = ThemeColors.ContentBackground;

            // ===== LOGO PANEL STYLING =====
            pnlLogo.BackColor = Color.Transparent; // Transparent to show gradient
            label1.ForeColor = ThemeColors.SidebarText;

            // ===== ADD ICONS TO BUTTONS =====
            AddIconToButton(btnDashboard, ThemeColors.IconDashboard, "Bảng Điều Khiển");
            AddIconToButton(btnStudents, ThemeColors.IconStudents, "Quản Lý Sinh Viên");
            AddIconToButton(btnFaculties, ThemeColors.IconFaculties, "Quản Lý Khoa");
            AddIconToButton(btnMajors, ThemeColors.IconMajors, "Quản Lý Chuyên Ngành");
            AddIconToButton(btnRegisterMajor, ThemeColors.IconRegister, "Đăng Ký Chuyên Ngành");
            AddIconToButton(btnSearch, ThemeColors.IconSearch, "Tìm Kiếm Nâng Cao");
            AddIconToButton(btnReport, ThemeColors.IconReport, "Xuất Báo Cáo");
            AddIconToButton(btnExit, ThemeColors.IconExit, "Thoát Hệ Thống");
        }

        /// <summary>
        /// Thiết lập styling chuẩn cho navigation button
        /// </summary>
        private void SetupNavigationButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            // Transparent background to show gradient behind
            btn.BackColor = Color.Transparent;
            btn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btn.FlatAppearance.MouseOverBackColor = Color.Transparent;

            btn.ForeColor = ThemeColors.SidebarText;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(15, 0, 0, 0);
            btn.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

            // Add Custom Paint for Rounded Shape
            btn.Paint += Btn_Paint;

            // Setup hover effects
            SetupButtonHoverEffects(btn);
        }

        /// <summary>
        /// Thiết lập special styling cho exit button
        /// </summary>
        private void SetupExitButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.Transparent;
            btn.ForeColor = ThemeColors.SidebarText;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(15, 0, 0, 0);
            btn.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

            // Custom paint
            btn.Paint += Btn_Paint;

            // Exit button has red hover effect
            btn.MouseEnter += (s, e) =>
            {
                btn.ForeColor = ThemeColors.Danger; // Change text/icon color
                btn.Cursor = Cursors.Hand;
                btn.Invalidate();
            };

            btn.MouseLeave += (s, e) =>
            {
                btn.ForeColor = ThemeColors.SidebarText;
                btn.Invalidate();
            };
        }

        /// <summary>
        /// Thêm hover effects cho button
        /// </summary>
        private void SetupButtonHoverEffects(Button btn)
        {
            btn.MouseEnter += (s, e) =>
            {
                if (btn != currentActiveButton)
                {
                    // Trigger repaint to show hover overlay
                    btn.Invalidate();
                    btn.Cursor = Cursors.Hand;
                }
            };

            btn.MouseLeave += (s, e) =>
            {
                if (btn != currentActiveButton)
                {
                    btn.Invalidate();
                }
            };
        }

        /// <summary>
        /// Thêm icon (Segoe MDL2 Assets) vào button
        /// </summary>
        private void AddIconToButton(Button btn, string iconCode, string text)
        {
            // Format: [Icon]  [Text] với khoảng trắng phù hợp
            btn.Text = $"  {iconCode}   {text}";
        }

        /// <summary>
        /// Set active state cho button được chọn và reset các button khác
        /// </summary>
        private void SetActiveButton(Button activeBtn)
        {
            // Reset all navigation buttons to default state
            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Button btn && btn != btnExit)
                {
                    // btn.BackColor = ThemeColors.SidebarBackground; // No longer needed
                    btn.ForeColor = ThemeColors.SidebarText;
                    btn.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
                    btn.Invalidate(); // Redraw
                }
            }

            // Set active button state
            if (activeBtn != null)
            {
                // Active styling is handled in Btn_Paint via currentActiveButton overlay
                activeBtn.ForeColor = Color.White; // Keep white for contrast
                activeBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                currentActiveButton = activeBtn;
                activeBtn.Invalidate(); // Trigger repaint to show active overlay
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            btnDashboard_Click(null, null);
        }

        private void ShowUC(Control uc)
        {
            pnlContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnDashboard);
            if (ucDash == null) ucDash = new ucDashboard();
            ucDash.RefreshData();
            ShowUC(ucDash);
            lblTitle.Text = "BẢNG ĐIỀU KHIỂN";
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnStudents);
            if (formQLSV == null) formQLSV = new frmQLSV();
            pnlContent.Controls.Clear();
            formQLSV.TopLevel = false;
            formQLSV.FormBorderStyle = FormBorderStyle.None;
            formQLSV.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(formQLSV);
            formQLSV.Show();
            lblTitle.Text = "QUẢN LÝ SINH VIÊN";
        }

        private void btnFaculties_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnFaculties);
            frmFaculty f = new frmFaculty();
            f.ShowDialog();
            if (ucDash != null) ucDash.RefreshData();
        }

        private void btnMajors_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnMajors);
            frmMajor f = new frmMajor();
            f.ShowDialog();
            if (ucDash != null) ucDash.RefreshData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnSearch);
            frmSearch f = new frmSearch();
            f.ShowDialog();
        }

        private void btnRegisterMajor_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnRegisterMajor);
            frmRegisterMajor f = new frmRegisterMajor();
            f.ShowDialog();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnReport);
            frmReport f = new frmReport();
            f.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
