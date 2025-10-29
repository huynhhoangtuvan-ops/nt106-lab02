using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace lab2
{
    public partial class Lab02_Bai06 : Form
    {
        private readonly string _connStr =
            @"Data Source=baudethuong\SQLEXPRESS;Initial Catalog=Lab02_Bai06;Integrated Security=True";

        private SqlConnection _conn;
        public Lab02_Bai06()
        {
            InitializeComponent();
        }

        public Lab02_Bai06(Point location)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;

        }



        private void Button_DSMonAn_Click(object sender, EventArgs e)
        {
            ShowDanhSachMonAn();
        }

        private void Button_DSNCC_Click(object sender, EventArgs e)
        {
            ShowDanhSachNCC();
        }

        private void ShowDanhSachMonAn()
        {
            EnsureOpen();

            using (var cmd = new SqlCommand())
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT IDMA, TenMonAn, HinhAnh, IDNCC FROM MonAn";
                cmd.Connection = _conn;

                using (var reader = cmd.ExecuteReader())
                {
                    LV_DSMonAn.Items.Clear();

                    while (reader.Read())
                    {
                        // Giả định các cột đều kiểu NVARCHAR/VARCHAR
                        string idma = reader.GetString(0);
                        string ten = reader.GetString(1);
                        string hinhAnh = reader.GetString(2);
                        string idncc = reader.GetString(3);

                        var item = new ListViewItem(idma);
                        item.SubItems.Add(ten);
                        item.SubItems.Add(hinhAnh);
                        item.SubItems.Add(idncc);
                        LV_DSMonAn.Items.Add(item);
                    }
                }
            }
        }

        private void ShowDanhSachNCC()
        {
            EnsureOpen();

            using (var cmd = new SqlCommand())
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT IDNCC, HoVaTen, QuyenHan FROM NguoiDung";
                cmd.Connection = _conn;

                using (var reader = cmd.ExecuteReader())
                {
                    LV_DSNCC.Items.Clear();

                    while (reader.Read())
                    {
                        string idncc = reader.GetString(0);
                        string hoTen = reader.GetString(1);
                        string quyenHan = reader.GetString(2);

                        var item = new ListViewItem(idncc);
                        item.SubItems.Add(hoTen);
                        item.SubItems.Add(quyenHan);
                        LV_DSNCC.Items.Add(item);
                    }
                }
            }
        }

        private void Button_TimMonAn_Click(object sender, EventArgs e)
        {
            if (LV_DSMonAn.Items.Count == 0)
            {
                MessageBox.Show("Danh sách món ăn đang trống. Hãy tải dữ liệu trước!");
                return;
            }

            var rand = new Random();
            int index = rand.Next(0, LV_DSMonAn.Items.Count);

            // Lấy thông tin từ ListView
            string idma = LV_DSMonAn.Items[index].SubItems[0].Text;
            string ten = LV_DSMonAn.Items[index].SubItems[1].Text;
            string idncc = LV_DSMonAn.Items[index].SubItems[3].Text;

            textbox_TenMonAn.Text = ten;
            textbox_TenNCC.Text = idncc;

            // Lấy đường dẫn hình ảnh từ DB (đảm bảo chính xác)
            string path = GetImagePathOfSelectedMonAn(idma);
            try
            {
                if (!string.IsNullOrWhiteSpace(path) && System.IO.File.Exists(path))
                {
                    // Giải phóng ảnh cũ để tránh lock file
                    if (pictureBox1_TimMonAn.Image != null)
                    {
                        pictureBox1_TimMonAn.Image.Dispose();
                        pictureBox1_TimMonAn.Image = null;
                    }
                    pictureBox1_TimMonAn.Image = Image.FromFile(path);
                    pictureBox1_TimMonAn.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy file ảnh: " + path);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải ảnh: " + ex.Message);
            }
        }

        private string GetImagePathOfSelectedMonAn(string idma)
        {
            EnsureOpen();

            using (var cmd = new SqlCommand())
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT HinhAnh FROM MonAn WHERE IDMA = @IDMA";
                cmd.Parameters.AddWithValue("@IDMA", idma);
                cmd.Connection = _conn;

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return reader.GetString(0);
                    }
                }
            }
            return string.Empty;
        }

        private void Button_Thoat_Click(object sender, EventArgs e)
        {
            Home home = new Home(this.Location);
            home.Show();
            this.Hide();
        }

        private void EnsureOpen()
        {
            if (_conn == null) _conn = new SqlConnection(_connStr);
            if (_conn.State == ConnectionState.Closed) _conn.Open();
        }
    }
}
