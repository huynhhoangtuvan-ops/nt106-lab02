using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Formats.Tar;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab2
{
    public partial class Lab02_Bai02 : Form
    {
        public Lab02_Bai02()
        {
            InitializeComponent();
        }

        public Lab02_Bai02(Point location)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;
        }

        // ====== NHẤN READ FROM FILE ======
        private void Button_DocFile(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Text files|*.txt;*.csv;*.log;*.json;*.xml;*.cs|All files|*.*";
                ofd.Title = "Chọn tệp cần đọc";

                // nếu người dùng bấm Cancel
                if (ofd.ShowDialog() != DialogResult.OK)
                {
                    MessageBox.Show("Bạn chưa chọn tệp cần đọc.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int charCount;
                int rowCount;
                int wordCount;

                // Đọc file
                FileStream fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read);
                StreamReader streamReader = new StreamReader(fs);
                string content = streamReader.ReadToEnd();
                streamReader.Close();
                fs.Close();

                // Lấy thông tin file
                string name = ofd.SafeFileName;
                string filePath = ofd.FileName;
                FileInfo fileInfo = new FileInfo(ofd.FileName);
                long fileSize = fileInfo.Length;

                // Xử lý nội dung
                content = content.Replace("\r\n", "\n");
                charCount = content.Count(c => !char.IsControl(c));  // bỏ ký tự \r \n
                rowCount = content.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
                string[] source = content.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                wordCount = source.Length;

                // Hiển thị ra giao diện
                richTextBox1_NoiDung.Text = content;
                textBox1_TenFile.Text = name;
                textBox2_Size.Text = fileSize.ToString();
                textBox3_URL.Text = filePath;
                textBox4_SoDong.Text = rowCount.ToString();
                textBox5_SoTu.Text = wordCount.ToString();
                textBox6_SoKyTu.Text = charCount.ToString();

                // Thông báo thành công
                MessageBox.Show("Đọc tệp thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể đọc tệp:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====== NHẤN HOME ======
        private void Button_Home(object sender, EventArgs e)
        {
            Home home = new Home(this.Location);
            home.Show();
            this.Hide();
        }
    }
}
