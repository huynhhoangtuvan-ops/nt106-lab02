namespace lab2
{
    partial class Lab02_Bai05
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
            Button_DocFile = new Button();
            Button_GhiFile = new Button();
            Button_Home = new Button();
            richtextbox_DocFile = new RichTextBox();
            richtextbox_XuatFile = new RichTextBox();
            SuspendLayout();
            // 
            // Button_DocFile
            // 
            Button_DocFile.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Button_DocFile.Location = new Point(205, 25);
            Button_DocFile.Name = "Button_DocFile";
            Button_DocFile.Size = new Size(150, 46);
            Button_DocFile.TabIndex = 0;
            Button_DocFile.Text = "Đọc File";
            Button_DocFile.UseVisualStyleBackColor = true;
            Button_DocFile.Click += Button_DocFile_Click;
            // 
            // Button_GhiFile
            // 
            Button_GhiFile.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Button_GhiFile.Location = new Point(884, 25);
            Button_GhiFile.Name = "Button_GhiFile";
            Button_GhiFile.Size = new Size(150, 46);
            Button_GhiFile.TabIndex = 1;
            Button_GhiFile.Text = "Ghi File";
            Button_GhiFile.UseVisualStyleBackColor = true;
            Button_GhiFile.Click += Button_GhiFile_Click;
            // 
            // Button_Home
            // 
            Button_Home.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Button_Home.Location = new Point(492, 637);
            Button_Home.Name = "Button_Home";
            Button_Home.Size = new Size(150, 46);
            Button_Home.TabIndex = 2;
            Button_Home.Text = "Home";
            Button_Home.UseVisualStyleBackColor = true;
            Button_Home.Click += Button_Home_Click;
            // 
            // richtextbox_DocFile
            // 
            richtextbox_DocFile.Location = new Point(24, 94);
            richtextbox_DocFile.Name = "richtextbox_DocFile";
            richtextbox_DocFile.Size = new Size(547, 499);
            richtextbox_DocFile.TabIndex = 3;
            richtextbox_DocFile.Text = "";
            // 
            // richtextbox_XuatFile
            // 
            richtextbox_XuatFile.Location = new Point(660, 94);
            richtextbox_XuatFile.Name = "richtextbox_XuatFile";
            richtextbox_XuatFile.Size = new Size(541, 499);
            richtextbox_XuatFile.TabIndex = 4;
            richtextbox_XuatFile.Text = "";
            // 
            // Lab02_Bai05
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1213, 704);
            Controls.Add(richtextbox_XuatFile);
            Controls.Add(richtextbox_DocFile);
            Controls.Add(Button_Home);
            Controls.Add(Button_GhiFile);
            Controls.Add(Button_DocFile);
            Name = "Lab02_Bai05";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 5";
            ResumeLayout(false);
        }

        #endregion

        private Button Button_DocFile;
        private Button Button_GhiFile;
        private Button Button_Home;
        private RichTextBox richtextbox_DocFile;
        private RichTextBox richtextbox_XuatFile;
    }
}