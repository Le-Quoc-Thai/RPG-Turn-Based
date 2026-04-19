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
    public partial class Form1 : Form
    {
        private HeThongTranDanh game;
        private NhanVat NguoiDuocChon;
        private NhanVat Doithu;
        private VatPham binhmau;
        public Form1(NhanVat player, NhanVat boss)
        {

            InitializeComponent();
            this.NguoiDuocChon = player;
            Doithu = boss;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackgroundImage = Image.FromFile("images/parallax-forest.png");
            this.BackgroundImageLayout = ImageLayout.Stretch;

            lblGameOver.Visible = false;
            lblYouWin.Visible = false;
            btnReturn.Visible = false;

            binhmau = new BinhMau("Bình Máu", 100);
            game = new HeThongTranDanh(NguoiDuocChon, Doithu);

            picPlayer.Image = NguoiDuocChon.HinhAnh;
            picEnemy.Image = Doithu.HinhAnh;

            CapNhatGiaoDien();

            rtbLog.AppendText($"Trận chiến sinh tử giữa {NguoiDuocChon.name} và {Doithu.name} bắt đầu!\n");
        }

        private void CapNhatGiaoDien()
        {

            float percentPlayer = (float)game.NguoiChoi.Hp / game.NguoiChoi.maxHp;
            pnlMauPlayer.Width = (int)(pnlMauPlayer_Back.Width * percentPlayer);


            float percentEnemy = (float)game.KeDich.Hp / game.KeDich.maxHp;
            pnlMauBoss.Width = (int)(pnlMauBoss_Back.Width * percentEnemy);

            pnlManaPlayer_Back.Visible = false;
            pnlManaPlayer.Visible = false;

            if (game.NguoiChoi is PhapSu)
            {
                pnlManaPlayer.Visible = true;
                pnlManaPlayer_Back.Visible = true;
                PhapSu ps = (PhapSu)game.NguoiChoi;

                float percentMana = (float)ps.mana / ps.MaxMana;
                pnlManaPlayer.Width = (int)(pnlManaPlayer_Back.Width * percentMana);
            }

            BinhMau bm = (BinhMau)binhmau;
            btnHoiMau.Text = $"Hồi Máu ({bm.SoLuong})";

            lblPlayerHP.Text = $"{game.NguoiChoi.name} - HP: {game.NguoiChoi.Hp}/{game.NguoiChoi.maxHp}";
            lblEnemyHP.Text = $"{game.KeDich.name} - HP: {game.KeDich.Hp}/{game.KeDich.maxHp}";

            if (game.KiemTraKetThuc())
            {
                btnAttack.Enabled = false;
            }
        }

        private async Task HieuUngLaoLen(PictureBox pic, int distance)
        {
            if (pic == null) return;

            int originalX = pic.Location.X;
            int originalY = pic.Location.Y;

            for (int i = 0; i < 5; i++)
            {
                pic.Location = new Point(pic.Location.X + (distance / 5), originalY);
                await Task.Delay(20);
            }

            await Task.Delay(100);

            for (int i = 0; i < 5; i++)
            {
                pic.Location = new Point(pic.Location.X - (distance / 5), originalY);
                await Task.Delay(20);
            }

            pic.Location = new Point(originalX, originalY);
        }

        private async void btnAttack_Click(object sender, EventArgs e)
        {
            btnAttack.Enabled = false;

            await HieuUngLaoLen(picPlayer, 50);

            List<string> nhatKy = game.ThucHienLuotDanh();

            lblHiep.Text = $"Hiệp: {game.HiepDau - 1}/20";

            foreach (string dong in nhatKy)
            {
                rtbLog.AppendText(dong + "\n");
            }
            rtbLog.AppendText("\n");
            rtbLog.ScrollToCaret();

            if (!game.KeDich.DaChet)
            {

                await HieuUngLaoLen(picEnemy, -50);
            }

            CapNhatGiaoDien();

            if (game.NguoiChoi.DaChet)
            {
                picPlayer.Visible = false;
                lblGameOver.Visible = true;
                btnReturn.Visible = true;
            }

            if (game.KeDich.DaChet)
            {
                picEnemy.Visible = false;
                lblYouWin.Visible = true;
                btnReturn.Visible = true;
            }

            if (!game.KiemTraKetThuc())
            {
                btnAttack.Enabled = true;
            }
        }
        private void btnHoiMau_Click(object sender, EventArgs e)
        {
            if (binhmau != null)
            {
                string result = binhmau.SuDung(game.NguoiChoi);
                rtbLog.AppendText(result + "\n");
                CapNhatGiaoDien();
            }
        }
        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        
    }
}
