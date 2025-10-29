namespace lab2
{
    partial class Lab02_Bai06
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Button_TimMonAn = new Button();
            label3 = new Label();
            label4 = new Label();
            textbox_TenMonAn = new TextBox();
            textbox_TenNCC = new TextBox();
            Button_Home = new Button();
            LV_DSMonAn = new ListView();
            IDMA = new ColumnHeader();
            TenMonAn = new ColumnHeader();
            HinhAnh = new ColumnHeader();
            IDNCC = new ColumnHeader();
            LV_DSNCC = new ListView();
            IDNhaCC = new ColumnHeader();
            HoVaTen = new ColumnHeader();
            QuyenHan = new ColumnHeader();
            Button_DSMonAn = new Button();
            button2 = new Button();
            pictureBox1_TimMonAn = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1_TimMonAn).BeginInit();
            SuspendLayout();
            // 
            // Button_TimMonAn
            // 
            Button_TimMonAn.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Button_TimMonAn.Location = new Point(282, 304);
            Button_TimMonAn.Name = "Button_TimMonAn";
            Button_TimMonAn.Size = new Size(270, 58);
            Button_TimMonAn.TabIndex = 5;
            Button_TimMonAn.Text = "Tìm món ăn";
            Button_TimMonAn.UseVisualStyleBackColor = true;
            Button_TimMonAn.Click += Button_TimMonAn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(26, 579);
            label3.Name = "label3";
            label3.Size = new Size(165, 40);
            label3.TabIndex = 6;
            label3.Text = "Tên món ăn";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(646, 576);
            label4.Name = "label4";
            label4.Size = new Size(265, 40);
            label4.TabIndex = 7;
            label4.Text = "Tên người cung cấp";
            // 
            // textbox_TenMonAn
            // 
            textbox_TenMonAn.Location = new Point(217, 579);
            textbox_TenMonAn.Name = "textbox_TenMonAn";
            textbox_TenMonAn.Size = new Size(317, 39);
            textbox_TenMonAn.TabIndex = 8;
            // 
            // textbox_TenNCC
            // 
            textbox_TenNCC.Location = new Point(917, 579);
            textbox_TenNCC.Name = "textbox_TenNCC";
            textbox_TenNCC.Size = new Size(340, 39);
            textbox_TenNCC.TabIndex = 9;
            // 
            // Button_Home
            // 
            Button_Home.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Button_Home.Location = new Point(509, 647);
            Button_Home.Name = "Button_Home";
            Button_Home.Size = new Size(240, 62);
            Button_Home.TabIndex = 10;
            Button_Home.Text = "Home";
            Button_Home.UseVisualStyleBackColor = true;
            Button_Home.Click += Button_Thoat_Click;
            // 
            // LV_DSMonAn
            // 
            LV_DSMonAn.Columns.AddRange(new ColumnHeader[] { IDMA, TenMonAn, HinhAnh, IDNCC });
            LV_DSMonAn.FullRowSelect = true;
            LV_DSMonAn.GridLines = true;
            LV_DSMonAn.Location = new Point(26, 60);
            LV_DSMonAn.Name = "LV_DSMonAn";
            LV_DSMonAn.Size = new Size(593, 194);
            LV_DSMonAn.TabIndex = 11;
            LV_DSMonAn.UseCompatibleStateImageBehavior = false;
            LV_DSMonAn.View = View.Details;
            // 
            // IDMA
            // 
            IDMA.Text = "IDMA";
            IDMA.Width = 80;
            // 
            // TenMonAn
            // 
            TenMonAn.Text = "Tên món ăn";
            TenMonAn.TextAlign = HorizontalAlignment.Center;
            TenMonAn.Width = 150;
            // 
            // HinhAnh
            // 
            HinhAnh.Text = "Hình ảnh";
            HinhAnh.TextAlign = HorizontalAlignment.Center;
            HinhAnh.Width = 250;
            // 
            // IDNCC
            // 
            IDNCC.Text = "IDNCC";
            IDNCC.TextAlign = HorizontalAlignment.Center;
            IDNCC.Width = 100;
            // 
            // LV_DSNCC
            // 
            LV_DSNCC.Columns.AddRange(new ColumnHeader[] { IDNhaCC, HoVaTen, QuyenHan });
            LV_DSNCC.Location = new Point(704, 60);
            LV_DSNCC.Name = "LV_DSNCC";
            LV_DSNCC.Size = new Size(413, 194);
            LV_DSNCC.TabIndex = 12;
            LV_DSNCC.UseCompatibleStateImageBehavior = false;
            LV_DSNCC.View = View.Details;
            // 
            // IDNhaCC
            // 
            IDNhaCC.Text = "IDNCC";
            IDNhaCC.Width = 90;
            // 
            // HoVaTen
            // 
            HoVaTen.Text = "Họ và tên";
            HoVaTen.TextAlign = HorizontalAlignment.Center;
            HoVaTen.Width = 120;
            // 
            // QuyenHan
            // 
            QuyenHan.Text = "Quyền hạn";
            QuyenHan.TextAlign = HorizontalAlignment.Center;
            QuyenHan.Width = 150;
            // 
            // Button_DSMonAn
            // 
            Button_DSMonAn.Location = new Point(26, 8);
            Button_DSMonAn.Name = "Button_DSMonAn";
            Button_DSMonAn.Size = new Size(285, 46);
            Button_DSMonAn.TabIndex = 13;
            Button_DSMonAn.Text = "Danh sách món ăn";
            Button_DSMonAn.UseVisualStyleBackColor = true;
            Button_DSMonAn.Click += Button_DSMonAn_Click;
            // 
            // button2
            // 
            button2.Location = new Point(704, 8);
            button2.Name = "button2";
            button2.Size = new Size(285, 46);
            button2.TabIndex = 14;
            button2.Text = "Danh sách nhà cung cấp";
            button2.UseVisualStyleBackColor = true;
            button2.Click += Button_DSNCC_Click;
            // 
            // pictureBox1_TimMonAn
            // 
            pictureBox1_TimMonAn.Location = new Point(631, 280);
            pictureBox1_TimMonAn.Name = "pictureBox1_TimMonAn";
            pictureBox1_TimMonAn.Size = new Size(604, 243);
            pictureBox1_TimMonAn.TabIndex = 15;
            pictureBox1_TimMonAn.TabStop = false;
            // 
            // Lab02_Bai06
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1288, 733);
            Controls.Add(pictureBox1_TimMonAn);
            Controls.Add(button2);
            Controls.Add(Button_DSMonAn);
            Controls.Add(LV_DSNCC);
            Controls.Add(LV_DSMonAn);
            Controls.Add(Button_Home);
            Controls.Add(textbox_TenNCC);
            Controls.Add(textbox_TenMonAn);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(Button_TimMonAn);
            Name = "Lab02_Bai06";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 6";
            ((System.ComponentModel.ISupportInitialize)pictureBox1_TimMonAn).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button Button_TimMonAn;
        private Label label3;
        private Label label4;
        private TextBox textbox_TenMonAn;
        private TextBox textbox_TenNCC;
        private Button Button_Home;
        private ListView LV_DSMonAn;
        private ListView LV_DSNCC;
        private ColumnHeader IDMA;
        private ColumnHeader TenMonAn;
        private ColumnHeader HinhAnh;
        private ColumnHeader IDNCC;
        private Button Button_DSMonAn;
        private Button button2;
        private PictureBox pictureBox1_TimMonAn;
        private ColumnHeader IDNhaCC;
        private ColumnHeader HoVaTen;
        private ColumnHeader QuyenHan;
    }
}