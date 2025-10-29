using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace lab2
{
    public partial class Lab02_Bai03 : Form
    {
        private string _ketQuaDaTinh = "";

        public Lab02_Bai03()
        {
            InitializeComponent();
        }

        public Lab02_Bai03(Point location)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;

        }

        //nhấn đọc file
        private void Button_DocFile(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",

            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            using (var sr = new StreamReader(ofd.FileName, Encoding.UTF8, true))
            {
                richTextBox1_NoiDung.Text = sr.ReadToEnd();
            }

            _ketQuaDaTinh = "";
            MessageBox.Show("Đã đọc file.", "Thông báo");
        }

        //nhấn tính
        private void Button_Tinh(object sender, EventArgs e)
        {
            var lines = richTextBox1_NoiDung.Lines;
            var sb = new StringBuilder();

            foreach (var raw in lines)
            {
                var line = (raw ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    string result = Cal(line); // dùng parser có ngoặc/ưu tiên
                    sb.AppendLine($"{line} = {result}");
                }
                catch (Exception ex)
                {
                    sb.AppendLine($"{line} = ERROR ({ex.Message})");
                }
            }

            _ketQuaDaTinh = sb.ToString();
            richTextBox1_NoiDung.Text = _ketQuaDaTinh;
            MessageBox.Show("Đã tính xong!", "Thông báo");
        }

        //nhấn ghi file
        private void Button_GhiFile(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_ketQuaDaTinh))
            {
                MessageBox.Show("Chưa có kết quả để ghi. Vui lòng bấm 'Tính' trước!", "Cảnh báo");
                return;
            }

            var sfd = new SaveFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                FileName = "output3.txt"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            using (var sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
            {
                sw.Write(_ketQuaDaTinh);
            }

            MessageBox.Show("Đã ghi kết quả ra file.", "Thành công");
        }

        static string Cal(string expr)
        {
            double val = Evaluate(expr);
            return val.ToString(CultureInfo.InvariantCulture);
        }

        static double Evaluate(string expr)
        {

            string s = (expr ?? string.Empty)
                        .Replace(" ", "")
                        .Replace("–", "-")
                        .Replace("×", "*")
                        .Replace("÷", "/");

            int i = 0;

            double ParseExpression() // + -
            {
                double x = ParseTerm();
                while (i < s.Length && (s[i] == '+' || s[i] == '-'))
                {
                    char op = s[i++];
                    double y = ParseTerm();
                    x = op == '+' ? x + y : x - y;
                }
                return x;
            }

            double ParseTerm() // * /
            {
                double x = ParseFactor();
                while (i < s.Length && (s[i] == '*' || s[i] == '/'))
                {
                    char op = s[i++];
                    double y = ParseFactor();
                    if (op == '*') x *= y;
                    else
                    {
                        if (Math.Abs(y) < 1e-15) throw new DivideByZeroException("Division by zero");
                        x /= y;
                    }
                }
                return x;
            }

            double ParseFactor()
            {
                // xử lý dấu đơn ngôi
                if (i < s.Length && (s[i] == '+' || s[i] == '-'))
                {
                    char sign = s[i++];
                    double v = ParseFactor();
                    return sign == '-' ? -v : v;
                }

                if (i < s.Length && s[i] == '(')
                {
                    i++; // bỏ '('
                    double v = ParseExpression();
                    if (i >= s.Length || s[i] != ')') throw new Exception("Thiếu dấu ')'");
                    i++; // bỏ ')'
                    return v;
                }


                int start = i;
                bool hasDot = false;
                while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.'))
                {
                    if (s[i] == '.')
                    {
                        if (hasDot) throw new Exception("Số sai định dạng");
                        hasDot = true;
                    }
                    i++;
                }
                if (start == i) throw new Exception("Thiếu toán hạng");

                string token = s.Substring(start, i - start);
                return double.Parse(token, CultureInfo.InvariantCulture);
            }

            double result = ParseExpression();
            if (i != s.Length) throw new Exception("Ký tự dư thừa trong biểu thức");
            return result;
        }

        private void Button_Home_Click(object sender, EventArgs e)
        {
            Home home = new Home(this.Location);
            home.Show();
            this.Hide();
        }
    }
}
