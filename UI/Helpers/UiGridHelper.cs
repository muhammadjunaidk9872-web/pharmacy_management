using System;
using System.Windows.Forms;

namespace Pharmacy_Management_System_Complete.UI.Helpers
{
    public static class UiGridHelper
    {
        public static void AddActionButtons(DataGridView dgv, bool edit = true, bool delete = true)
        {
            if (edit && !dgv.Columns.Contains("colEdit"))
            {
                var editCol = new DataGridViewButtonColumn
                {
                    Name = "colEdit",
                    HeaderText = "Edit",
                    Text = "✏",
                    UseColumnTextForButtonValue = true,
                    Width = 50,
                    Resizable = DataGridViewTriState.False
                };
                dgv.Columns.Add(editCol);
            }

            if (delete && !dgv.Columns.Contains("colDelete"))
            {
                var deleteCol = new DataGridViewButtonColumn
                {
                    Name = "colDelete",
                    HeaderText = "Delete",
                    Text = "🗑",
                    UseColumnTextForButtonValue = true,
                    Width = 50,
                    Resizable = DataGridViewTriState.False
                };
                dgv.Columns.Add(deleteCol);
            }
        }

        public static int GetId(DataGridView dgv, int rowIndex, string columnName)
        {
            try
            {
                return Convert.ToInt32(dgv.Rows[rowIndex].Cells[columnName].Value);
            }
            catch
            {
                return 0;
            }
        }

        public static void FinalizeGrid(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.Resizable = DataGridViewTriState.False;
            }
        }
    }
}
