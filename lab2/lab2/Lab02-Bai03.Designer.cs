namespace lab2
{
    partial class Lab02_Bai03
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
            button_Tinh = new Button();
            button_GhiFile = new Button();
            Button_Home = new Button();
            richTextBox1_NoiDung = new RichTextBox();
            SuspendLayout();
            // 
            // button_DocFile
            // 
            button_DocFile.BackColor = SystemColors.ScrollBar;
            button_DocFile.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button_DocFile.Location = new Point(62, 73);
            button_DocFile.Name = "button_DocFile";
            button_DocFile.Size = new Size(150, 57);
            button_DocFile.TabIndex = 0;
            button_DocFile.Text = "Đọc File";
            button_DocFile.UseVisualStyleBackColor = false;
            button_DocFile.Click += Button_DocFile;
            // 
            // button_Tinh
            // 
            button_Tinh.BackColor = SystemColors.ScrollBar;
            button_Tinh.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button_Tinh.Location = new Point(62, 170);
            button_Tinh.Name = "button_Tinh";
            button_Tinh.Size = new Size(150, 50);
            button_Tinh.TabIndex = 1;
            button_Tinh.Text = "Tính ";
            button_Tinh.UseVisualStyleBackColor = false;
            button_Tinh.Click += Button_Tinh;
            // 
            // button_GhiFile
            // 
            button_GhiFile.BackColor = SystemColors.ScrollBar;
            button_GhiFile.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button_GhiFile.Location = new Point(62, 279);
            button_GhiFile.Name = "button_GhiFile";
            button_GhiFile.Size = new Size(150, 54);
            button_GhiFile.TabIndex = 2;
            button_GhiFile.Text = "Ghi File";
            button_GhiFile.UseVisualStyleBackColor = false;
            button_GhiFile.Click += Button_GhiFile;
            // 
            // Button_Home
            // 
            Button_Home.BackColor = Color.SlateGray;
            Button_Home.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Button_Home.Location = new Point(62, 366);
            Button_Home.Name = "Button_Home";
            Button_Home.Size = new Size(150, 56);
            Button_Home.TabIndex = 3;
            Button_Home.Text = "Home";
            Button_Home.UseVisualStyleBackColor = false;
            Button_Home.Click += Button_Home_Click;
            // 
            // richTextBox1_NoiDung
            // 
            richTextBox1_NoiDung.Location = new Point(289, 38);
            richTextBox1_NoiDung.Name = "richTextBox1_NoiDung";
            richTextBox1_NoiDung.Size = new Size(455, 332);
            richTextBox1_NoiDung.TabIndex = 5;
            richTextBox1_NoiDung.Text = "";
            // 
            // Lab02_Bai03
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(richTextBox1_NoiDung);
            Controls.Add(Button_Home);
            Controls.Add(button_GhiFile);
            Controls.Add(button_Tinh);
            Controls.Add(button_DocFile);
            Name = "Lab02_Bai03";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 3";
            ResumeLayout(false);
        }

        #endregion

        private Button button_DocFile;
        private Button button_Tinh;
        private Button button_GhiFile;
        private Button Button_Home;
        private RichTextBox richTextBox1_NoiDung;
    }
}