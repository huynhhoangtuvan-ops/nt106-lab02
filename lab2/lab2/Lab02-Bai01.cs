using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace lab2
{
    public partial class Lab02_Bai01 : Form
    {
        public Lab02_Bai01()
        {
            InitializeComponent();
        }

        public Lab02_Bai01(Point location)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;
        }

        // ====== NHẤN ĐỌC FILE ======
        private void Button_DocFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text files|*.txt;*.csv;*.log;*.json;*.xml;*.cs|All files|*.*";
            ofd.Title = "Chọn tệp cần đọc";

            if (ofd.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show("Bạn chưa chọn tệp cần đọc.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                FileStream fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read);
                StreamReader streamReader = new StreamReader(fs);
                string s = streamReader.ReadToEnd();
                richtextbox_NoiDung.Text = s;
                fs.Close();

                MessageBox.Show("Đọc tệp thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể đọc tệp:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====== NHẤN GHI FILE ======
        private void Button_GhiFile_Click(object sender, EventArgs e)
        {
            // Dùng SaveFileDialog thay vì OpenFileDialog là đúng hơn
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text file|*.txt|All files|*.*";
            sfd.Title = "Chọn nơi lưu tệp";

            if (sfd.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show("Bạn chưa chọn nơi lưu tệp.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                FileStream fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write);
                StreamWriter streamWriter = new StreamWriter(fs);
                streamWriter.WriteLine(richtextbox_NoiDung.Text.ToUpper());
                streamWriter.Flush();
                fs.Close();

                MessageBox.Show("Đã ghi tệp thành công!\nVị trí: " + sfd.FileName, "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể ghi tệp:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====== NHẤN HOME ======
        private void Button_Home_Click(object sender, EventArgs e)
        {
            Home home = new Home(this.Location);
            home.Show();
            this.Hide();
        }

       
    }
}
