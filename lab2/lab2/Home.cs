using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab2
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        public Home(Point location)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;

        }

        private void Button_B1_Click(object sender, EventArgs e)
        {
            Lab02_Bai01 BT = new Lab02_Bai01(this.Location);
            BT.Show();
            this.Hide();
        }

        private void Button_B2_Click(object sender, EventArgs e)
        {
            Lab02_Bai02 BT = new Lab02_Bai02(this.Location);
            BT.Show();
            this.Hide();
        }

        private void Button_B3_Click(object sender, EventArgs e)
        {
            Lab02_Bai03 BT = new Lab02_Bai03(this.Location);
            BT.Show();
            this.Hide();
        }

        private void Button_B4_Click(object sender, EventArgs e)
        {
            Lab02_Bai04 BT = new Lab02_Bai04(this.Location);
            BT.Show();
            this.Hide();
        }

        private void Button_B5_Click(object sender, EventArgs e)
        {
            Lab02_Bai05 BT = new Lab02_Bai05(this.Location);
            BT.Show();
            this.Hide();
        }

        private void Button_B6_Click(object sender, EventArgs e)
        {
            Lab02_Bai06 BT = new Lab02_Bai06(this.Location);
            BT.Show();
            this.Hide();
        }

        private void Button_B7_Click(object sender, EventArgs e)
        {
            Lab02_Bai07 BT = new Lab02_Bai07(this.Location);
            BT.Show();
            this.Hide();
        }

        
    }
}
