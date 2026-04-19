namespace Turn_based_RPG
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            btnQuai = new Button();
            btnBoss = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 23F);
            label1.Location = new Point(259, 9);
            label1.Name = "label1";
            label1.Size = new Size(306, 62);
            label1.TabIndex = 0;
            label1.Text = "Chọn Đối Thủ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(167, 120);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(118, 147);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(534, 101);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(157, 189);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(153, 303);
            label2.Name = "label2";
            label2.Size = new Size(149, 32);
            label2.TabIndex = 3;
            label2.Text = "Quái thường";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(579, 303);
            label3.Name = "label3";
            label3.Size = new Size(66, 32);
            label3.TabIndex = 4;
            label3.Text = "Boss";
            // 
            // btnQuai
            // 
            btnQuai.Location = new Point(167, 352);
            btnQuai.Name = "btnQuai";
            btnQuai.Size = new Size(112, 34);
            btnQuai.TabIndex = 5;
            btnQuai.Text = "Chọn";
            btnQuai.UseVisualStyleBackColor = true;
            btnQuai.Click += btnQuai_Click;
            // 
            // btnBoss
            // 
            btnBoss.Location = new Point(560, 352);
            btnBoss.Name = "btnBoss";
            btnBoss.Size = new Size(112, 34);
            btnBoss.TabIndex = 6;
            btnBoss.Text = "Chọn";
            btnBoss.UseVisualStyleBackColor = true;
            btnBoss.Click += btnBoss_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBoss);
            Controls.Add(btnQuai);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Name = "Form3";
            Text = "Form3";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label2;
        private Label label3;
        private Button btnQuai;
        private Button btnBoss;
    }
}