namespace lab2
{
    partial class Lab02_Bai07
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
            treeView1_File = new TreeView();
            richtextbox_HienThi = new RichTextBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            Button_Home = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // treeView1_File
            // 
            treeView1_File.Location = new Point(29, 38);
            treeView1_File.Name = "treeView1_File";
            treeView1_File.Size = new Size(507, 515);
            treeView1_File.TabIndex = 0;
            treeView1_File.BeforeExpand += treeView1_File_BeforeExpand;
            treeView1_File.AfterSelect += treeView1_File_AfterSelect;
            // 
            // richtextbox_HienThi
            // 
            richtextbox_HienThi.Location = new Point(612, 38);
            richtextbox_HienThi.Name = "richtextbox_HienThi";
            richtextbox_HienThi.Size = new Size(604, 515);
            richtextbox_HienThi.TabIndex = 1;
            richtextbox_HienThi.Text = "";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(649, 59);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(551, 494);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(632, 9);
            label1.Name = "label1";
            label1.Size = new Size(165, 40);
            label1.TabIndex = 3;
            label1.Text = "File content";
            // 
            // Button_Home
            // 
            Button_Home.Location = new Point(29, 592);
            Button_Home.Name = "Button_Home";
            Button_Home.Size = new Size(175, 60);
            Button_Home.TabIndex = 4;
            Button_Home.Text = "Home";
            Button_Home.UseVisualStyleBackColor = true;
            Button_Home.Click += Button_Home_Click;
            // 
            // Lab02_Bai07
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1259, 664);
            Controls.Add(Button_Home);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(richtextbox_HienThi);
            Controls.Add(treeView1_File);
            Name = "Lab02_Bai07";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 7";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TreeView treeView1_File;
        private RichTextBox richtextbox_HienThi;
        private PictureBox pictureBox1;
        private Label label1;
        private Button Button_Home;
    }
}