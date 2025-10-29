using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab2
{
    public partial class Lab02_Bai07 : Form
    {
        public Lab02_Bai07(Point location)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;
            LoadDrives();
        }
        public Lab02_Bai07()
        {
            InitializeComponent();
            LoadDrives();
        }

      

        // Khi form load, hiển thị danh sách ổ đĩa
        private void LoadDrives()
        {
            treeView1_File.Nodes.Clear();
            foreach (var drive in DriveInfo.GetDrives().Where(d => d.IsReady))
            {
                TreeNode node = new TreeNode(drive.Name);
                node.Tag = drive.RootDirectory.FullName;
                node.Nodes.Add("loading...");
                treeView1_File.Nodes.Add(node);
            }
        }



       
        // Khi mở rộng một thư mục -> load thư mục con + file con
        private void treeView1_File_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            if (e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Text == "loading...")
            {
                e.Node.Nodes.Clear();
                string path = e.Node.Tag.ToString();

                try
                {
                    // thêm thư mục con
                    foreach (string dir in Directory.GetDirectories(path))
                    {
                        TreeNode sub = new TreeNode(Path.GetFileName(dir));
                        sub.Tag = dir;
                        sub.Nodes.Add("loading...");
                        e.Node.Nodes.Add(sub);
                    }

                    // thêm file con
                    foreach (string file in Directory.GetFiles(path))
                    {
                        TreeNode sub = new TreeNode(Path.GetFileName(file));
                        sub.Tag = file;
                        e.Node.Nodes.Add(sub);
                    }
                }
                catch { }
            }
        }

        // Khi chọn 1 node (file hoặc folder)
        private void treeView1_File_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string path = e.Node.Tag.ToString();

            // nếu là file thì hiển thị nội dung
            if (File.Exists(path))
            {
                ShowFileContent(path);
            }
            else
            {
                pictureBox1.Image = null;
                richtextbox_HienThi.Clear();
            }
        }

        // Hiển thị nội dung file
        private void ShowFileContent(string path)
        {
            string ext = Path.GetExtension(path).ToLower();

            try
            {
                // Nếu là ảnh
                if (ext == ".jpg" || ext == ".png" || ext == ".bmp" || ext == ".jpeg" || ext == ".gif")
                {
                    pictureBox1.Visible = true;
                    richtextbox_HienThi.Visible = false;

                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        pictureBox1.Image = Image.FromStream(fs);
                    }
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
                // Nếu là file text
                else if (ext == ".txt" || ext == ".csv" || ext == ".json" || ext == ".xml" || ext == ".cs")
                {
                    pictureBox1.Visible = false;
                    richtextbox_HienThi.Visible = true;

                    string text = File.ReadAllText(path);
                    richtextbox_HienThi.Text = text;
                }
                // Nếu không hỗ trợ
                else
                {
                    pictureBox1.Visible = false;
                    richtextbox_HienThi.Visible = true;
                    richtextbox_HienThi.Text = "Không hỗ trợ xem trước loại tệp này.";
                }
            }
            catch (Exception ex)
            {
                richtextbox_HienThi.Visible = true;
                pictureBox1.Visible = false;
                richtextbox_HienThi.Text = "Không thể đọc file: " + ex.Message;
            }
        }

        //nhấn home
        private void Button_Home_Click(object sender, EventArgs e)
        {
            Home home = new Home(this.Location);
            home.Show();
            this.Hide();
        }
    }
}
