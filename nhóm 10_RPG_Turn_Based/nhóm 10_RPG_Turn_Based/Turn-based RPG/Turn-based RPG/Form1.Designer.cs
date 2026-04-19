namespace Turn_based_RPG
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblPlayerHP = new Label();
            lblEnemyHP = new Label();
            btnAttack = new Button();
            rtbLog = new RichTextBox();
            picPlayer = new PictureBox();
            picEnemy = new PictureBox();
            lblHiep = new Label();
            lblGameOver = new Label();
            lblYouWin = new Label();
            pnlMauPlayer_Back = new Panel();
            pnlMauPlayer = new Panel();
            pnlManaPlayer_Back = new Panel();
            pnlManaPlayer = new Panel();
            pnlMauBoss = new Panel();
            pnlMauBoss_Back = new Panel();
            btnReturn = new Button();
            btnHoiMau = new Button();
            ((System.ComponentModel.ISupportInitialize)picPlayer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEnemy).BeginInit();
            pnlMauPlayer_Back.SuspendLayout();
            pnlManaPlayer_Back.SuspendLayout();
            pnlMauBoss_Back.SuspendLayout();
            SuspendLayout();
            // 
            // lblPlayerHP
            // 
            lblPlayerHP.AutoSize = true;
            lblPlayerHP.Location = new Point(12, 13);
            lblPlayerHP.Name = "lblPlayerHP";
            lblPlayerHP.Size = new Size(62, 25);
            lblPlayerHP.TabIndex = 0;
            lblPlayerHP.Text = "HP:?/?";
            // 
            // lblEnemyHP
            // 
            lblEnemyHP.AutoSize = true;
            lblEnemyHP.Location = new Point(575, 13);
            lblEnemyHP.Name = "lblEnemyHP";
            lblEnemyHP.Size = new Size(62, 25);
            lblEnemyHP.TabIndex = 2;
            lblEnemyHP.Text = "HP:?/?";
            // 
            // btnAttack
            // 
            btnAttack.Location = new Point(31, 338);
            btnAttack.Name = "btnAttack";
            btnAttack.Size = new Size(127, 55);
            btnAttack.TabIndex = 4;
            btnAttack.Text = "Tấn công";
            btnAttack.UseVisualStyleBackColor = true;
            btnAttack.Click += btnAttack_Click;
            // 
            // rtbLog
            // 
            rtbLog.Location = new Point(191, 321);
            rtbLog.Name = "rtbLog";
            rtbLog.Size = new Size(597, 144);
            rtbLog.TabIndex = 5;
            rtbLog.Text = "";
            // 
            // picPlayer
            // 
            picPlayer.Location = new Point(67, 163);
            picPlayer.Name = "picPlayer";
            picPlayer.Size = new Size(119, 119);
            picPlayer.SizeMode = PictureBoxSizeMode.Zoom;
            picPlayer.TabIndex = 7;
            picPlayer.TabStop = false;
            // 
            // picEnemy
            // 
            picEnemy.Image = (Image)resources.GetObject("picEnemy.Image");
            picEnemy.Location = new Point(608, 110);
            picEnemy.Name = "picEnemy";
            picEnemy.Size = new Size(150, 172);
            picEnemy.SizeMode = PictureBoxSizeMode.Zoom;
            picEnemy.TabIndex = 8;
            picEnemy.TabStop = false;
            // 
            // lblHiep
            // 
            lblHiep.AutoSize = true;
            lblHiep.Location = new Point(363, 13);
            lblHiep.Name = "lblHiep";
            lblHiep.Size = new Size(68, 25);
            lblHiep.TabIndex = 9;
            lblHiep.Text = "Hiệp: 0";
            // 
            // lblGameOver
            // 
            lblGameOver.AutoSize = true;
            lblGameOver.Font = new Font("Segoe UI", 23F);
            lblGameOver.Location = new Point(264, 163);
            lblGameOver.Name = "lblGameOver";
            lblGameOver.Size = new Size(282, 62);
            lblGameOver.TabIndex = 10;
            lblGameOver.Text = "Game Over !";
            // 
            // lblYouWin
            // 
            lblYouWin.AutoSize = true;
            lblYouWin.Font = new Font("Segoe UI", 23F);
            lblYouWin.Location = new Point(290, 163);
            lblYouWin.Name = "lblYouWin";
            lblYouWin.Size = new Size(220, 62);
            lblYouWin.TabIndex = 11;
            lblYouWin.Text = "You Win !";
            // 
            // pnlMauPlayer_Back
            // 
            pnlMauPlayer_Back.Controls.Add(pnlMauPlayer);
            pnlMauPlayer_Back.Location = new Point(12, 41);
            pnlMauPlayer_Back.Name = "pnlMauPlayer_Back";
            pnlMauPlayer_Back.Size = new Size(259, 40);
            pnlMauPlayer_Back.TabIndex = 12;
            // 
            // pnlMauPlayer
            // 
            pnlMauPlayer.BackColor = Color.Red;
            pnlMauPlayer.ForeColor = Color.Red;
            pnlMauPlayer.Location = new Point(3, 4);
            pnlMauPlayer.Name = "pnlMauPlayer";
            pnlMauPlayer.Size = new Size(253, 33);
            pnlMauPlayer.TabIndex = 0;
            // 
            // pnlManaPlayer_Back
            // 
            pnlManaPlayer_Back.Controls.Add(pnlManaPlayer);
            pnlManaPlayer_Back.Location = new Point(12, 84);
            pnlManaPlayer_Back.Name = "pnlManaPlayer_Back";
            pnlManaPlayer_Back.Size = new Size(242, 27);
            pnlManaPlayer_Back.TabIndex = 13;
            // 
            // pnlManaPlayer
            // 
            pnlManaPlayer.BackColor = Color.DodgerBlue;
            pnlManaPlayer.Location = new Point(3, 3);
            pnlManaPlayer.Name = "pnlManaPlayer";
            pnlManaPlayer.Size = new Size(236, 21);
            pnlManaPlayer.TabIndex = 0;
            // 
            // pnlMauBoss
            // 
            pnlMauBoss.BackColor = Color.Red;
            pnlMauBoss.ForeColor = Color.Red;
            pnlMauBoss.Location = new Point(3, 4);
            pnlMauBoss.Name = "pnlMauBoss";
            pnlMauBoss.Size = new Size(253, 33);
            pnlMauBoss.TabIndex = 0;
            // 
            // pnlMauBoss_Back
            // 
            pnlMauBoss_Back.Controls.Add(pnlMauBoss);
            pnlMauBoss_Back.Location = new Point(529, 38);
            pnlMauBoss_Back.Name = "pnlMauBoss_Back";
            pnlMauBoss_Back.Size = new Size(259, 40);
            pnlMauBoss_Back.TabIndex = 13;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(330, 248);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(112, 34);
            btnReturn.TabIndex = 14;
            btnReturn.Text = "Chơi lại";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnHoiMau
            // 
            btnHoiMau.Location = new Point(31, 410);
            btnHoiMau.Name = "btnHoiMau";
            btnHoiMau.Size = new Size(127, 34);
            btnHoiMau.TabIndex = 15;
            btnHoiMau.Text = "Hồi Máu (?)";
            btnHoiMau.UseVisualStyleBackColor = true;
            btnHoiMau.Click += btnHoiMau_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 465);
            Controls.Add(btnHoiMau);
            Controls.Add(btnReturn);
            Controls.Add(pnlMauBoss_Back);
            Controls.Add(pnlManaPlayer_Back);
            Controls.Add(pnlMauPlayer_Back);
            Controls.Add(lblYouWin);
            Controls.Add(lblGameOver);
            Controls.Add(lblHiep);
            Controls.Add(picEnemy);
            Controls.Add(picPlayer);
            Controls.Add(rtbLog);
            Controls.Add(btnAttack);
            Controls.Add(lblEnemyHP);
            Controls.Add(lblPlayerHP);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picPlayer).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEnemy).EndInit();
            pnlMauPlayer_Back.ResumeLayout(false);
            pnlManaPlayer_Back.ResumeLayout(false);
            pnlMauBoss_Back.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Label lblPlayerHP;
        private Label lblEnemyHP;
        private Button btnAttack;
        private RichTextBox rtbLog;
        private PictureBox picPlayer;
        private PictureBox picEnemy;
        private Label lblHiep;
        private Label lblGameOver;
        private Label lblYouWin;
        private Panel pnlMauPlayer_Back;
        private Panel pnlMauPlayer;
        private Panel pnlManaPlayer_Back;
        private Panel pnlManaPlayer;
        private Panel pnlMauBoss;
        private Panel pnlMauBoss_Back;
        private Button btnReturn;
        private Button btnHoiMau;
    }
}