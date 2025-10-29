namespace lab2
{
    partial class Lab02_Bai02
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
            button_DocFile = new Button();
            button_Home = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBox1_TenFile = new TextBox();
            textBox2_Size = new TextBox();
            textBox3_URL = new TextBox();
            textBox4_SoDong = new TextBox();
            textBox5_SoTu = new TextBox();
            textBox6_SoKyTu = new TextBox();
            richTextBox1_NoiDung = new RichTextBox();
            SuspendLayout();
            // 
            // button_DocFile
            // 
            button_DocFile.BackColor = SystemColors.ScrollBar;
            button_DocFile.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button_DocFile.Location = new Point(29, 12);
            button_DocFile.Name = "button_DocFile";
            button_DocFile.Size = new Size(465, 50);
            button_DocFile.TabIndex = 0;
            button_DocFile.Text = "Read from File";
            button_DocFile.UseVisualStyleBackColor = false;
            button_DocFile.Click += Button_DocFile;
            // 
            // button_Home
            // 
            button_Home.BackColor = SystemColors.ScrollBar;
            button_Home.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button_Home.Location = new Point(12, 470);
            button_Home.Name = "button_Home";
            button_Home.Size = new Size(150, 54);
            button_Home.TabIndex = 1;
            button_Home.Text = "Home";
            button_Home.UseVisualStyleBackColor = false;
            button_Home.Click += Button_Home;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 78);
            label1.Name = "label1";
            label1.Size = new Size(137, 40);
            label1.TabIndex = 3;
            label1.Text = "FileName";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 142);
            label2.Name = "label2";
            label2.Size = new Size(67, 40);
            label2.TabIndex = 4;
            label2.Text = "Size";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 205);
            label3.Name = "label3";
            label3.Size = new Size(68, 40);
            label3.TabIndex = 5;
            label3.Text = "URL";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 275);
            label4.Name = "label4";
            label4.Size = new Size(149, 40);
            label4.TabIndex = 6;
            label4.Text = "Line count";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 340);
            label5.Name = "label5";
            label5.Size = new Size(179, 40);
            label5.TabIndex = 7;
            label5.Text = "Words count";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 402);
            label6.Name = "label6";
            label6.Size = new Size(219, 40);
            label6.TabIndex = 8;
            label6.Text = "Character count";
            // 
            // textBox1_TenFile
            // 
            textBox1_TenFile.Location = new Point(236, 78);
            textBox1_TenFile.Name = "textBox1_TenFile";
            textBox1_TenFile.Size = new Size(258, 39);
            textBox1_TenFile.TabIndex = 9;
            // 
            // textBox2_Size
            // 
            textBox2_Size.Location = new Point(236, 142);
            textBox2_Size.Name = "textBox2_Size";
            textBox2_Size.Size = new Size(258, 39);
            textBox2_Size.TabIndex = 10;
            // 
            // textBox3_URL
            // 
            textBox3_URL.Location = new Point(236, 205);
            textBox3_URL.Name = "textBox3_URL";
            textBox3_URL.Size = new Size(258, 39);
            textBox3_URL.TabIndex = 11;
            // 
            // textBox4_SoDong
            // 
            textBox4_SoDong.Location = new Point(236, 275);
            textBox4_SoDong.Name = "textBox4_SoDong";
            textBox4_SoDong.Size = new Size(258, 39);
            textBox4_SoDong.TabIndex = 12;
            // 
            // textBox5_SoTu
            // 
            textBox5_SoTu.Location = new Point(236, 341);
            textBox5_SoTu.Name = "textBox5_SoTu";
            textBox5_SoTu.Size = new Size(258, 39);
            textBox5_SoTu.TabIndex = 13;
            // 
            // textBox6_SoKyTu
            // 
            textBox6_SoKyTu.Location = new Point(236, 402);
            textBox6_SoKyTu.Name = "textBox6_SoKyTu";
            textBox6_SoKyTu.Size = new Size(258, 39);
            textBox6_SoKyTu.TabIndex = 14;
            // 
            // richTextBox1_NoiDung
            // 
            richTextBox1_NoiDung.Location = new Point(520, 40);
            richTextBox1_NoiDung.Name = "richTextBox1_NoiDung";
            richTextBox1_NoiDung.Size = new Size(494, 401);
            richTextBox1_NoiDung.TabIndex = 15;
            richTextBox1_NoiDung.Text = "";
            // 
            // Lab02_Bai02
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1050, 536);
            Controls.Add(richTextBox1_NoiDung);
            Controls.Add(textBox6_SoKyTu);
            Controls.Add(textBox5_SoTu);
            Controls.Add(textBox4_SoDong);
            Controls.Add(textBox3_URL);
            Controls.Add(textBox2_Size);
            Controls.Add(textBox1_TenFile);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button_Home);
            Controls.Add(button_DocFile);
            Name = "Lab02_Bai02";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button_DocFile;
        private Button button_Home;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textBox1_TenFile;
        private TextBox textBox2_Size;
        private TextBox textBox3_URL;
        private TextBox textBox4_SoDong;
        private TextBox textBox5_SoTu;
        private TextBox textBox6_SoKyTu;
        private RichTextBox richTextBox1_NoiDung;
    }
}