using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab2
{
    public partial class Lab02_Bai05 : Form
    {
        public class Dulieu
        {
            public string Ten;
            public int GiaVe;
            public int Phong;
            public string ChoNgoi;

            public Dulieu() { }
        }

        // ==== LỚP TỔNG KẾT ====
        public class TongKet
        {
            public string Ten;
            public int GiaVe;
            public int Phong;
            public string ChoNgoi;
            public int TongVe = 15;      // tổng số ghế mặc định
            public int DaBan;
            public int Ton;
            public float TyLe;
            public long DoanhThu;
            public int XepHang;




            public TongKet() { }

            public string Show()
            {
                string content = "";
                content += $"Tên phim: {Ten}" + Environment.NewLine;
                content += $"Giá vé: {GiaVe}" + Environment.NewLine;
                content += $"Phòng chiếu: {Phong}" + Environment.NewLine;
                content += $"Chỗ ngồi: {ChoNgoi}" + Environment.NewLine;
                content += $"Tổng vé: {TongVe}" + Environment.NewLine;
                content += $"Đã bán: {DaBan}" + Environment.NewLine;
                content += $"Còn lại: {Ton}" + Environment.NewLine;
                content += $"Tỷ lệ bán: {TyLe:P2}" + Environment.NewLine;
                content += $"Doanh thu: {DoanhThu:N0}" + Environment.NewLine;
                content += $"Xếp hạng: {XepHang}" + Environment.NewLine;
                content += new string('-', 50) + Environment.NewLine;
                return content;
            }
        }

        // ==== DANH SÁCH ====
        List<Dulieu> DulieuList = new List<Dulieu>();
        List<TongKet> TongKetList = new List<TongKet>();
        public Lab02_Bai05()
        {
            InitializeComponent();
        }

        public Lab02_Bai05(Point location)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;

        }

        //nhấn đọc file
        private void Button_DocFile_Click(object sender, EventArgs e)
        {
            string content = "";
            try
            {
                string inputFilePath = "D:\\lab2\\input5.txt";
                content = File.ReadAllText(inputFilePath);
                richtextbox_DocFile.Text = content;
                MessageBox.Show("Đọc file thành công!");
            }
            catch
            {
                MessageBox.Show("Vui lòng chọn file để đọc!");
                return;
            }

            // Tách dữ liệu từng dòng
            List<string> list = new List<string>();
            foreach (var dulieu in content.Split('\n'))
            {
                string line = dulieu.Trim();
                if (line.Length > 0)
                    list.Add(line);
            }

            // Chuyển thành danh sách đối tượng Dulieu
            int i = 0;
            while (i < list.Count)
            {
                if (i + 3 >= list.Count) break;

                Dulieu dulieu = new Dulieu();
                dulieu.Ten = list[i];
                dulieu.GiaVe = int.Parse(list[i + 1]);
                dulieu.Phong = int.Parse(list[i + 2]);
                dulieu.ChoNgoi = list[i + 3];

                DulieuList.Add(dulieu);
                i += 4;
            }
        }

        //nhấn ghi file
        private void Button_GhiFile_Click(object sender, EventArgs e)
        {
            TongKetList.Clear();

            foreach (var dulieu in DulieuList)
            {
                TongKet tongket = new TongKet();
                tongket.Ten = dulieu.Ten;
                tongket.GiaVe = dulieu.GiaVe;
                tongket.Phong = dulieu.Phong;
                tongket.ChoNgoi = dulieu.ChoNgoi;

                // Xử lý danh sách ghế (phân tách bởi khoảng trắng)
                List<string> chongois = dulieu.ChoNgoi.Split(' ').ToList();
                tongket.DaBan = chongois.Count;
                tongket.Ton = tongket.TongVe - tongket.DaBan;
                tongket.TyLe = (float)tongket.DaBan / tongket.TongVe;

                long sum = 0;
                foreach (var cho in chongois)
                {
                    // Ghế góc (A1, A5, C1, C5) -> giá = 1/4
                    if (cho == "A1" || cho == "A5" || cho == "C1" || cho == "C5")
                    {
                        sum += tongket.GiaVe / 4;
                    }
                    // Ghế giữa (B2, B3, B4) -> giá x2
                    else if (cho == "B2" || cho == "B3" || cho == "B4")
                    {
                        sum += tongket.GiaVe * 2;
                    }
                    else
                    {
                        sum += tongket.GiaVe;
                    }
                }

                tongket.DoanhThu = sum;
                TongKetList.Add(tongket);
            }

            // Sắp xếp theo doanh thu giảm dần
            TongKetList.Sort((a, b) => b.DoanhThu.CompareTo(a.DoanhThu));

            // Xếp hạng
            int rank = 1;
            foreach (var tk in TongKetList)
            {
                tk.XepHang = rank++;
            }

            // Xuất ra TextBox và ghi file
            richtextbox_XuatFile.Text = "";
            foreach (var tk in TongKetList)
            {
                richtextbox_XuatFile.Text += tk.Show();
            }

            try
            {
                string outputFilePath = "D:\\lab2\\output5.txt";
                using (StreamWriter writer = new StreamWriter(outputFilePath))
                {
                    writer.Write(richtextbox_XuatFile.Text);
                }
                MessageBox.Show("Ghi file thành công!");
            }
            catch
            {
                MessageBox.Show("Không thể ghi file output5.txt!");
            }
        }

        private void Button_Home_Click(object sender, EventArgs e)
        {
            Home home = new Home(this.Location);
            home.Show();
            this.Hide();
        }
    }
}
    
