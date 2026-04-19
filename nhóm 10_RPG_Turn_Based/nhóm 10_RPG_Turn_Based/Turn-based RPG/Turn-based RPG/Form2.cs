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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.BackgroundImage = Image.FromFile("images/parallax-forest.png");
        }

        private void btnRong_Click(object sender, EventArgs e)
        {
            ChienBinh cb = new ChienBinh("Rồng", 200, 25);

            cb.HinhAnh =  Properties.Resources.rong;
            Form3 frm = new Form3(cb);

           this.Hide();              
            frm.ShowDialog();         
            this.Show();
        }
        private void btnTeGiac_Click(object sender, EventArgs e)
        {
            DoDon dd = new DoDon("Tê Giác", 250, 15);
            dd.HinhAnh = Properties.Resources.Rua;
            Form3 frm = new Form3(dd);

            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void btnQuyChim_Click(object sender, EventArgs e)
        {
            PhapSu ps = new PhapSu("Quỷ Chim", 180, 20, 100);

            ps.HinhAnh = Properties.Resources.doi;
            Form3 frm = new Form3(ps);

            this.Hide();              
            frm.ShowDialog();         
            this.Show();
        }

        private void Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
