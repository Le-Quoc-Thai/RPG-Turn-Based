using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Turn_based_RPG.Models;

namespace Turn_based_RPG
{
    public partial class Form3 : Form
    {
        private NhanVat NguoiDuocChon;
        public Form3(NhanVat nguoiDuocChon)
        {
            InitializeComponent();
            NguoiDuocChon = nguoiDuocChon;
            this.BackgroundImage = Image.FromFile("images/parallax-forest.png");
        }

        private void btnQuai_Click(object sender, EventArgs e)
        {
            QuaiVat qv = new QuaiVat("Quái Vật", 150, 15);
            qv.HinhAnh = Properties.Resources.Cucai;
            Form1 frmBattle = new Form1(NguoiDuocChon, qv);

            this.Hide();
            frmBattle.ShowDialog();
            this.Close();
        }

        private void btnBoss_Click(object sender, EventArgs e)
        {
            Boss boss = new Boss("Boss", 300, 30);
            boss.HinhAnh = Properties.Resources.BossPlant;
            Form1 frmBattle = new Form1(NguoiDuocChon, boss);

            this.Hide();
            frmBattle.ShowDialog();
            this.Close();
        }
        private void Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
