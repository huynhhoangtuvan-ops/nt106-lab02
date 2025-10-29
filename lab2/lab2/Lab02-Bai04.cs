using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace lab2
{
    public partial class Lab02_Bai04 : Form
    {
        [Serializable]
        public class Student
        {
            public string Name { get; set; }
            public int ID { get; set; }
            public string Phone { get; set; }
            public int Score1 { get; set; }
            public int Score2 { get; set; }
            public int Score3 { get; set; }
            public double AvgScore { get; set; }

            public Student(string name, string id, string phone, string score1, string score2, string score3)
            {
                Name = name;

                // === ID ===
                while (true)
                {
                    if (id.Length == 8 && int.TryParse(id, out int idValue))
                    {
                        ID = idValue;
                        break;
                    }
                    else
                    {
                        MessageBox.Show($"[{name}] ID phải có đúng 8 chữ số.", "ID không hợp lệ");
                        id = Microsoft.VisualBasic.Interaction.InputBox($"Nhập lại ID (8 chữ số) cho sinh viên: {name}");
                    }
                }

                // === PHONE ===
                while (true)
                {
                    if (phone.Length == 10 && phone.StartsWith("0") && long.TryParse(phone, out _))
                    {
                        Phone = phone;
                        break;
                    }
                    else
                    {
                        MessageBox.Show($"[{name}] Số điện thoại phải có 10 số và bắt đầu bằng 0.", "SĐT không hợp lệ");
                        phone = Microsoft.VisualBasic.Interaction.InputBox($"Nhập lại số điện thoại cho sinh viên: {name}");
                    }
                }

                // === SCORE1 ===
                while (true)
                {
                    if (int.TryParse(score1, out int s1) && s1 >= 0 && s1 <= 10)
                    {
                        Score1 = s1;
                        break;
                    }
                    else
                    {
                        MessageBox.Show($"[{name}] Score1 phải là số nguyên từ 0 đến 10.", "Điểm không hợp lệ");
                        score1 = Microsoft.VisualBasic.Interaction.InputBox($"Nhập lại Score1 (0..10) cho: {name}");
                    }
                }

                // === SCORE2 ===
                while (true)
                {
                    if (int.TryParse(score2, out int s2) && s2 >= 0 && s2 <= 10)
                    {
                        Score2 = s2;
                        break;
                    }
                    else
                    {
                        MessageBox.Show($"[{name}] Score2 phải là số nguyên từ 0 đến 10.", "Điểm không hợp lệ");
                        score2 = Microsoft.VisualBasic.Interaction.InputBox($"Nhập lại Score2 (0..10) cho: {name}");
                    }
                }

                // === SCORE3 ===
                while (true)
                {
                    if (int.TryParse(score3, out int s3) && s3 >= 0 && s3 <= 10)
                    {
                        Score3 = s3;
                        break;
                    }
                    else
                    {
                        MessageBox.Show($"[{name}] Score3 phải là số nguyên từ 0 đến 10.", "Điểm không hợp lệ");
                        score3 = Microsoft.VisualBasic.Interaction.InputBox($"Nhập lại Score3 (0..10) cho: {name}");
                    }
                }

                AvgScore = (Score1 + Score2 + Score3) / 3.0;
            }
        }

        public Lab02_Bai04()
        {
            InitializeComponent();
        }

        public Lab02_Bai04(Point location)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;
        }

        private int currentStudent = 0;
        private List<Student> students = new List<Student>();

        // ===== READ =====
        private void Button_Read(object sender, EventArgs e)
        {
            // tránh lặp
            students.Clear();
            currentStudent = 0;

            string input = richTextBox1_NoiDung.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Vui lòng nhập dữ liệu vào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] datas = input.Split(new string[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string data in datas)
            {
                try
                {
                    string[] stif = data.Trim().Split('\n');
                    if (stif.Length < 6)
                    {
                        MessageBox.Show("Vui lòng nhập đầy đủ 6 dòng thông tin cho mỗi sinh viên!", "Thiếu dữ liệu");
                        return;
                    }

                    string name = stif[0].Trim();
                    string id = stif[1].Trim();
                    string phone = stif[2].Trim();
                    string score1 = stif[3].Trim();
                    string score2 = stif[4].Trim();
                    string score3 = stif[5].Trim();

                    Student student = new Student(name, id, phone, score1, score2, score3);
                    students.Add(student);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xử lý dữ liệu: " + ex.Message, "Lỗi");
                    return;
                }
            }

#pragma warning disable SYSLIB0011
            try
            {
                var binPath = @"D:\lab2\input4.txt";
                Directory.CreateDirectory(Path.GetDirectoryName(binPath));

                // Ghi danh sách nhị phân
                using (var fsWrite = new FileStream(binPath, FileMode.Create, FileAccess.Write))
                {
                    var formatter = new BinaryFormatter();
                    formatter.Serialize(fsWrite, students);
                }

                // Đọc lại để kiểm tra
                using (var fsRead = new FileStream(binPath, FileMode.Open, FileAccess.Read))
                {
                    var formatter = new BinaryFormatter();
                    if (formatter.Deserialize(fsRead) is List<Student> list)
                    {
                        students = list;
                        if (students.Count > 0)
                        {
                            currentStudent = 0;
                            ShowStudentInfo1(currentStudent);
                            label1_SoTrang.Text = (currentStudent + 1).ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc/ghi BinaryFormatter: " + ex.Message);
                return;
            }
#pragma warning restore SYSLIB0011

            richTextBox1_NoiDung.ReadOnly = true;
            MessageBox.Show("Đã đọc dữ liệu thành công.\nRichTextBox đã khóa nhập thêm dữ liệu.", "Hoàn tất đọc");
        }

        // ===== Hiển thị vùng đọc =====
        private void ShowStudentInfo1(int index)
        {
            textBox_Name_read.Text = students[index].Name;
            textBox_ID_read.Text = students[index].ID.ToString();
            textBox_Phone_read.Text = students[index].Phone;
            textBox_course1_read.Text = students[index].Score1.ToString();
            textBox_course2_read.Text = students[index].Score2.ToString();
            textBox_course3_read.Text = students[index].Score3.ToString();
            textBox_average_read.Text = students[index].AvgScore.ToString("0.00");
        }

        // ===== NEXT =====
        private void Button_Next_Click(object sender, EventArgs e)
        {
            if (currentStudent < students.Count - 1)
            {
                currentStudent++;
                ShowStudentInfo1(currentStudent);
                label1_SoTrang.Text = (currentStudent + 1).ToString();
            }
        }

        // ===== BACK =====
        private void Button_Back_Click(object sender, EventArgs e)
        {
            if (currentStudent > 0)
            {
                currentStudent--;
                ShowStudentInfo1(currentStudent);
                label1_SoTrang.Text = (currentStudent + 1).ToString();
            }
        }

        // ===== Add sang vùng write =====
        private void Button_Add_Click(object sender, EventArgs e)
        {
            ShowStudentInfo2(currentStudent);
        }

        private void ShowStudentInfo2(int index)
        {
            textBox_Name_Write.Text = students[index].Name;
            textbox_ID_Write.Text = students[index].ID.ToString();
            textbox_phone_Write.Text = students[index].Phone;
            textBox_course1_write.Text = students[index].Score1.ToString();
            textBox_course2_write.Text = students[index].Score2.ToString();
            textBox_course3_write.Text = students[index].Score3.ToString();
            textBox_average_write.Text = students[index].AvgScore.ToString("0.00");
        }

        // ===== WRITE =====
        private void Button_Write_Click(object sender, EventArgs e)
        {
            string path = @"D:\lab2\output4.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            if (string.IsNullOrWhiteSpace(textBox_Name_Write.Text))
            {
                MessageBox.Show("Dữ liệu trống, vui lòng bấm Add trước khi ghi!", "Cảnh báo");
                return;
            }

            using (var fs = new FileStream(path, FileMode.Append, FileAccess.Write))
            using (var sw = new StreamWriter(fs))
            {
                sw.WriteLine(
                    $"Name: {textBox_Name_Write.Text}\n" +
                    $"ID: {textbox_ID_Write.Text}\n" +
                    $"Phone: {textbox_phone_Write.Text}\n" +
                    $"Score 1: {textBox_course1_write.Text}\n" +
                    $"Score 2: {textBox_course2_write.Text}\n" +
                    $"Score 3: {textBox_course3_write.Text}\n" +
                    $"Average: {textBox_average_write.Text}\n"
                );
                sw.WriteLine();
            }

            MessageBox.Show("File đã được ghi lại!", "Thành công");
        }

        // ===== HOME =====
        private void Button_Home_Click(object sender, EventArgs e)
        {
            Home home = new Home(this.Location);
            home.Show();
            this.Hide();
        }
    }
}
