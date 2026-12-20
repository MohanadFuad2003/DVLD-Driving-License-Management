using DVLD_Domain.Responses;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    // The logged in user and the small helpers used by all the screens.
    public static class clsGlobal
    {
        public static int CurrentUserID { get; set; }
        public static string CurrentUserName { get; set; }

        public const string DateFormat = "dd/MM/yyyy";

        // The people images are kept with the project on the desktop. The database saves the file name only.
        public static readonly string PeopleImagesFolder =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "DVLD", "PeopleImages");

        // Shows the message of a failed response. Returns true when the response succeeded.
        public static bool IsSuccess<T>(GenericResponse<T> response)
        {
            if (response.IsSuccess)
                return true;

            MessageBox.Show(response.OutputMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        public static void ShowMessage(string message)
        {
            MessageBox.Show(message, "DVLD", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void OpenDialog(Form form)
        {
            using (form)
                form.ShowDialog();
        }

        // Fills a list screen: the rows, the hidden columns, the date and money formats and the number of records.
        public static async Task ShowListAsync<T>(DataGridView grid, Label lblRecords,
            Task<GenericResponse<List<T>>> request, params string[] hiddenColumns)
        {
            grid.Tag = request;
            var response = await request;

            // The screen was closed or a newer search was started while waiting.
            if (grid.IsDisposed || grid.Tag != request)
                return;

            if (!IsSuccess(response))
                return;

            grid.DataSource = response.Data;

            foreach (string columnName in hiddenColumns)
                grid.Columns[columnName].Visible = false;

            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.ValueType == typeof(DateTime) || column.ValueType == typeof(DateTime?))
                    column.DefaultCellStyle.Format = DateFormat;
                else if (column.ValueType == typeof(decimal))
                    column.DefaultCellStyle.Format = "0.00";
            }

            if (lblRecords != null)
                lblRecords.Text = "# Records: " + response.Data.Count;
        }

        public static T GetSelected<T>(DataGridView grid) where T : class
        {
            return grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as T;
        }

        // The context menu works on the row under the mouse.
        public static void SelectRowOnRightClick(DataGridView grid)
        {
            grid.CellMouseDown += Grid_CellMouseDown;
        }

        private static void Grid_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridView grid = (DataGridView)sender;
            grid.CurrentCell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];
        }

        public static string GetImagePath(string imageName)
        {
            return string.IsNullOrEmpty(imageName) ? null : Path.Combine(PeopleImagesFolder, imageName);
        }

        // The saved image, or the default image of the gender.
        public static void ShowPersonImage(PictureBox picture, string imageName, byte gender)
        {
            string imagePath = GetImagePath(imageName);
            if (imagePath != null && File.Exists(imagePath))
            {
                picture.ImageLocation = imagePath;
                return;
            }

            picture.ImageLocation = null;
            picture.Image = gender == 0 ? Properties.Resources.MaleDefault : Properties.Resources.FemaleDefault;
        }

        public static void DeleteImage(string imageName)
        {
            string imagePath = GetImagePath(imageName);
            try
            {
                if (imagePath != null && File.Exists(imagePath))
                    File.Delete(imagePath);
            }
            catch (IOException)
            {
                // The image is still in use, it can be removed later.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        public static string NullIfEmpty(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }
    }
}
