namespace lab2
{
    partial class Lab02_Bai01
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
            richtextbox_NoiDung = new RichTextBox();
            Button_Home = new Button();
            SuspendLayout();
            // 
            // Button_DocFile
            // 
            Button_DocFile.Location = new Point(102, 151);
            Button_DocFile.Name = "Button_DocFile";
            Button_DocFile.Size = new Size(150, 46);
            Button_DocFile.TabIndex = 0;
            Button_DocFile.Text = "Đọc File";
            Button_DocFile.UseVisualStyleBackColor = true;
            Button_DocFile.Click += Button_DocFile_Click;
            // 
            // Button_GhiFile
            // 
            Button_GhiFile.Location = new Point(102, 275);
            Button_GhiFile.Name = "Button_GhiFile";
            Button_GhiFile.Size = new Size(150, 46);
            Button_GhiFile.TabIndex = 1;
            Button_GhiFile.Text = "Ghi File";
            Button_GhiFile.UseVisualStyleBackColor = true;
            Button_GhiFile.Click += Button_GhiFile_Click;
            // 
            // richtextbox_NoiDung
            // 
            richtextbox_NoiDung.Location = new Point(334, 41);
            richtextbox_NoiDung.Name = "richtextbox_NoiDung";
            richtextbox_NoiDung.Size = new Size(593, 497);
            richtextbox_NoiDung.TabIndex = 2;
            richtextbox_NoiDung.Text = "";
            // 
            // Button_Home
            // 
            Button_Home.Location = new Point(102, 400);
            Button_Home.Name = "Button_Home";
            Button_Home.Size = new Size(150, 46);
            Button_Home.TabIndex = 4;
            Button_Home.Text = "Home";
            Button_Home.UseVisualStyleBackColor = true;
            Button_Home.Click += Button_Home_Click;
            // 
            // Lab02_Bai01
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(957, 583);
            Controls.Add(Button_Home);
            Controls.Add(richtextbox_NoiDung);
            Controls.Add(Button_GhiFile);
            Controls.Add(Button_DocFile);
            Name = "Lab02_Bai01";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 1";
            ResumeLayout(false);
        }

        #endregion

        private Button Button_DocFile;
        private Button Button_GhiFile;
        private RichTextBox richtextbox_NoiDung;
        private Button Button_Home;
    }
}