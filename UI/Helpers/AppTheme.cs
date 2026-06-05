using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pharmacy_Management_System_Complete.UI.Helpers
{
    public enum ThemeType
    {
        ProfessionalBlue,
        EmeraldLight,
        EmeraldDark,
        ModernDark,
        ModernLight
    }

    public static class AppTheme
    {
        public static ThemeType ActiveTheme = ThemeType.ProfessionalBlue;

        // Professional Blue Colors
        private static readonly Color PB_Primary = Color.FromArgb(51, 102, 153);
        private static readonly Color PB_Secondary = Color.FromArgb(230, 240, 250);
        private static readonly Color PB_Accent = Color.FromArgb(0, 102, 204);
        private static readonly Color PB_Text = Color.FromArgb(51, 51, 51);
        private static readonly Color PB_Border = Color.FromArgb(200, 200, 200);
        private static readonly Color PB_Background = Color.FromArgb(245, 248, 252);

        public static void ApplyForm(Form form)
        {
            form.BackColor = PB_Background;
            form.ForeColor = PB_Text;
            form.Font = new Font("Segoe UI", 9f);
        }

        public static void StyleButton(Button btn, bool danger = false)
        {
            btn.BackColor = danger ? Color.FromArgb(220, 53, 69) : PB_Primary;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = danger ? Color.FromArgb(200, 35, 51) : Color.FromArgb(41, 82, 133);
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = PB_Border;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PB_Primary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 32;
            dgv.RowTemplate.Height = 28;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = PB_Secondary;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = PB_Accent;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeColumns = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToOrderColumns = false;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        }

        public static void ReapplyTheme()
        {
            // Theme reapplication logic
        }
    }
}
