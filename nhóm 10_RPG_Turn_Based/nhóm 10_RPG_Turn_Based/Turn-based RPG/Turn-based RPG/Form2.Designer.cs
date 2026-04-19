namespace Turn_based_RPG
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            btnRong = new Button();
            btnQuyChim = new Button();
            btnTeGiac = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.Location = new Point(165, 9);
            label1.Name = "label1";
            label1.Size = new Size(513, 54);
            label1.TabIndex = 0;
            label1.Text = "Chọn Nhân Vật Chiến Đấu";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(81, 106);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(112, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(345, 115);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(123, 126);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(610, 115);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(144, 124);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
            // 
            // btnRong
            // 
            btnRong.Location = new Point(81, 339);
            btnRong.Name = "btnRong";
            btnRong.Size = new Size(112, 34);
            btnRong.TabIndex = 4;
            btnRong.Text = "Rồng";
            btnRong.UseVisualStyleBackColor = true;
            btnRong.Click += btnRong_Click;
            // 
            // btnQuyChim
            // 
            btnQuyChim.Location = new Point(345, 339);
            btnQuyChim.Name = "btnQuyChim";
            btnQuyChim.Size = new Size(112, 34);
            btnQuyChim.TabIndex = 5;
            btnQuyChim.Text = "Chim Quỷ";
            btnQuyChim.UseVisualStyleBackColor = true;
            btnQuyChim.Click += btnQuyChim_Click;
            // 
            // btnTeGiac
            // 
            btnTeGiac.Location = new Point(623, 339);
            btnTeGiac.Name = "btnTeGiac";
            btnTeGiac.Size = new Size(112, 34);
            btnTeGiac.TabIndex = 6;
            btnTeGiac.Text = "Tê giác";
            btnTeGiac.UseVisualStyleBackColor = true;
            btnTeGiac.Click += btnTeGiac_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(59, 271);
            label2.Name = "label2";
            label2.Size = new Size(176, 25);
            label2.TabIndex = 7;
            label2.Text = "Sát thương, Bạo kích";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(314, 271);
            label3.Name = "label3";
            label3.Size = new Size(200, 25);
            label3.TabIndex = 8;
            label3.Text = "Sát thương phép, mana";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(611, 271);
            label4.Name = "label4";
            label4.Size = new Size(143, 25);
            label4.TabIndex = 9;
            label4.Text = "Máu, sát thương";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnTeGiac);
            Controls.Add(btnQuyChim);
            Controls.Add(btnRong);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Chọn Nhân Vật Chiến Đấu";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Button btnRong;
        private Button btnQuyChim;
        private Button btnTeGiac;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}