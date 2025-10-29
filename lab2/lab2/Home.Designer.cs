namespace lab2
{
    partial class Home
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
            Button_B1 = new Button();
            Button_B5 = new Button();
            Button_B7 = new Button();
            Button_B6 = new Button();
            Button_B4 = new Button();
            Button_B3 = new Button();
            Button_B2 = new Button();
            SuspendLayout();
            // 
            // Button_B1
            // 
            Button_B1.Location = new Point(55, 58);
            Button_B1.Name = "Button_B1";
            Button_B1.Size = new Size(150, 46);
            Button_B1.TabIndex = 0;
            Button_B1.Text = "Bài 1";
            Button_B1.UseVisualStyleBackColor = true;
            Button_B1.Click += Button_B1_Click;
            // 
            // Button_B5
            // 
            Button_B5.Location = new Point(341, 175);
            Button_B5.Name = "Button_B5";
            Button_B5.Size = new Size(150, 46);
            Button_B5.TabIndex = 1;
            Button_B5.Text = "Bài 5";
            Button_B5.UseVisualStyleBackColor = true;
            Button_B5.Click += Button_B5_Click;
            // 
            // Button_B7
            // 
            Button_B7.Location = new Point(341, 292);
            Button_B7.Name = "Button_B7";
            Button_B7.Size = new Size(150, 46);
            Button_B7.TabIndex = 2;
            Button_B7.Text = "Bài 7";
            Button_B7.UseVisualStyleBackColor = true;
            Button_B7.Click += Button_B7_Click;
            // 
            // Button_B6
            // 
            Button_B6.Location = new Point(606, 165);
            Button_B6.Name = "Button_B6";
            Button_B6.Size = new Size(150, 46);
            Button_B6.TabIndex = 3;
            Button_B6.Text = "Bài 6";
            Button_B6.UseVisualStyleBackColor = true;
            Button_B6.Click += Button_B6_Click;
            // 
            // Button_B4
            // 
            Button_B4.Location = new Point(55, 175);
            Button_B4.Name = "Button_B4";
            Button_B4.Size = new Size(150, 46);
            Button_B4.TabIndex = 4;
            Button_B4.Text = "Bài 4";
            Button_B4.UseVisualStyleBackColor = true;
            Button_B4.Click += Button_B4_Click;
            // 
            // Button_B3
            // 
            Button_B3.Location = new Point(606, 58);
            Button_B3.Name = "Button_B3";
            Button_B3.Size = new Size(150, 46);
            Button_B3.TabIndex = 5;
            Button_B3.Text = "Bài 3";
            Button_B3.UseVisualStyleBackColor = true;
            Button_B3.Click += Button_B3_Click;
            // 
            // Button_B2
            // 
            Button_B2.Location = new Point(341, 58);
            Button_B2.Name = "Button_B2";
            Button_B2.Size = new Size(150, 46);
            Button_B2.TabIndex = 6;
            Button_B2.Text = "Bài 2";
            Button_B2.UseVisualStyleBackColor = true;
            Button_B2.Click += Button_B2_Click;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 423);
            Controls.Add(Button_B2);
            Controls.Add(Button_B3);
            Controls.Add(Button_B4);
            Controls.Add(Button_B6);
            Controls.Add(Button_B7);
            Controls.Add(Button_B5);
            Controls.Add(Button_B1);
            Name = "Home";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Home";
            ResumeLayout(false);
        }

        #endregion

        private Button Button_B1;
        private Button Button_B5;
        private Button Button_B7;
        private Button Button_B6;
        private Button Button_B4;
        private Button Button_B3;
        private Button Button_B2;
    }
}