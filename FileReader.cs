using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.IO.Compression;
using System.Windows.Forms;

namespace ClearCutHomeTask
{
    public partial class FileReader : Form
    {
        private const string PROJECT_NAME = "ClearCutHomeTask";
        private const string COL_HEADERS  = "MAX,AVG,SUM,MIN";
        private const string CSV = ".csv";
        private const string ZIP = ".7z";
        private const char COMMA = ',';
        private string FilePath { get; set; }
        List<string> DataList { get; set; }
        public FileReader()
        {
            InitializeComponent();
        }

        private void FileReader_Load(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            var fileContent = string.Empty;

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.CheckFileExists = true;
                openFileDialog.CheckPathExists = true;
                openFileDialog.Title = "Select file";
                openFileDialog.DefaultExt = ".csv";
                openFileDialog.InitialDirectory = "C:\\";
                openFileDialog.Filter = "csv files (*.csv)|*.csv|All files (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    //Get the path of specified file
                    FilePath = openFileDialog.FileName;
                    txtFilePath.Text = FilePath;
                    Invalidate();
                }
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            string fileExtension;
            if (string.IsNullOrEmpty(FilePath))
                MessageBox.Show("Input File is not defined!\nPlease use the 'Browse' button to select the file ",
                    "INPUT ERROR", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            else
            {
                if (CheckFileIsOK(out fileExtension))
                    ReadFile(fileExtension);
            }
        }

        private bool CheckFileIsOK(out string fileExtension)
        {
            FileInfo info = new FileInfo(FilePath);
            fileExtension = info.Extension;
            string directory = info.DirectoryName;
            string filename = info.Name;
            if (fileExtension != CSV && fileExtension != ZIP)
            {
                MessageBox.Show($"File extension '{fileExtension}' is not valid!\nPlease select file with valid extensions only!",
                    PROJECT_NAME, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            if (!Directory.Exists(directory) || !File.Exists(FilePath))
            {
                MessageBox.Show($"File {filename} does not exist in directory {directory}",
                    PROJECT_NAME, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            return true;
        }

        private void ReadFile(string fileExtension)
        {
            if (DataList != null)
            {
                if (DataList.Count > 0)
                    DataList.Clear();
            }
            else
                DataList = new List<string>();

            float x, y;
            int counter = 0;
            try
            {
                if (fileExtension == CSV)
                {
                    foreach (var line in File.ReadLines(FilePath).Skip(1))
                    {
                        var row = line.Split(new[] { COMMA }, StringSplitOptions.RemoveEmptyEntries);
                        if (row[2] != "use" && bool.Parse(row[2]))
                        {
                            x = float.Parse(row[0]);
                            y = float.Parse(row[1]);
                            DataList.Add($"{Math.Max(x, y)},{(x + y) / 2},{x + y},{Math.Min(x, y)}");
                            counter++;
                        }
                        // for test mode only:
                        if (counter >= 10000)
                            break;
                    }
                }
                else
                {
                    /*
                    using (FileStream sourceFile = new FileStream(FilePath, FileMode.Open), destFile = new FileStream(FilePath.Replace(ZIP, CSV), FileMode.OpenOrCreate))
                    {
                        using (GZipStream compStream = new GZipStream(sourceFile, CompressionMode.Decompress))
                        {
                            if (compStream.CanRead)
                            {
                                int theByte = compStream.BaseStream.ReadByte();
                                while (theByte != -1)
                                {
                                    destFile.WriteByte((byte)theByte);
                                    theByte = compStream.BaseStream.ReadByte();
                                }
                            }
                        }
                        sourceFile.Close();
                    }
                    */
                }
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Data read error: {ex.Message}",
                    PROJECT_NAME, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            finally
            {
                if (DataList != null && DataList.Count > 0)
                    OnInitDataGrid();
                else
                    MessageBox.Show("No Data", PROJECT_NAME);
            }
        }

        private void OnInitDataGrid()
        {
            if (DataGridView.Rows.Count != 0 || DataGridView.RowCount != 0)
            {
                DataGridView.DataSource = null;
                DataGridView.Rows.Clear();
                DataGridView.Refresh();
            }
            DataGridView.DataSource = ReadCSV();
            SetColStyle();
            SetRowStyle();
            //
            DataGridView.Show();
            DataGridView.Refresh();
        }

        private DataTable ReadCSV()
        {
            string error = null;
            var dt = new DataTable();

            // Creating the columns
            foreach (var headerItem in COL_HEADERS.Split(new[] { COMMA }, StringSplitOptions.RemoveEmptyEntries))
            {
                dt.Columns.Add(headerItem.Trim());
            }

            // Adding the rows
            try
            {
                foreach (var line in DataList)
                {
                    dt.Rows.Add(line.Split(COMMA, StringSplitOptions.RemoveEmptyEntries));                 
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                    MessageBox.Show($"DataGrid fill error: {error}");
            }

            return dt;
        }

        private void SetColStyle()
        {
            int nCols = DataGridView.Columns.Count;
            DataGridView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            DataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            DataGridView.ColumnHeadersHeight = 30;
            DataGridView.DefaultCellStyle.Font = new Font("Arial", 10);
            DataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            DataGridView.EnableHeadersVisualStyles = false;
            DataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;

            if (nCols > 0)
            {
                for (int index = 0; index < nCols; index++)
                {
                    DataGridView.Columns[index].Width = 150;
                    DataGridView.Columns[index].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                DataGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void SetRowStyle()
        {
            int nRows = DataGridView.Rows.Count;
            DataGridView.RowsDefaultCellStyle.BackColor = Color.White;

            if (nRows > 0)
            {
                for (int index = 0; index < nRows; index++)
                {
                    DataGridView.Rows[index].DefaultCellStyle.BackColor = (index % 2 != 0) ? Color.Turquoise : Color.White;
                    //foreach (DataGridViewRow row in dataGridView1.Rows)
                    //  row.HeaderCell.Value = (row.Index + 1).ToString();
                    DataGridView.Rows[index].HeaderCell.Value = (index + 1).ToString();
                }
            }
        }
    }
}
