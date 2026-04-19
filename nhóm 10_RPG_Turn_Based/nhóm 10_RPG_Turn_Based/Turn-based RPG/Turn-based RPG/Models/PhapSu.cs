using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turn_based_RPG.Models
{
    public class PhapSu : NhanVat
    {
        private int Mana;
        private int maxMana;
        public int mana
        {
            get { return Mana; }
            set
            {
                Mana = value;
                if (Mana < 0) Mana = 0;
                if (Mana > MaxMana) Mana = MaxMana;
            }
        }
        public int MaxMana { get { return maxMana; } set { maxMana = value; } }
        public PhapSu(string ten, int maxHp, int satThuong, int mana) : base(ten, maxHp, satThuong)
        {
            this.MaxMana = mana;
            this.mana = mana;
        }

        public override string TanCong(NhanVat mucTieu)
        {
            if (this.mana >= 10)
            {
                this.mana -= 10;
                int stPhep = this.dame * 2;
                mucTieu.NhanSatThuong(stPhep);
                return $"{this.name} niệm chú (tốn 10 Mana), cầu lửa trúng {mucTieu.name} gây {stPhep} sát thương!";
            }
            else
            {
                int stYeu = this.dame / 2;
                mucTieu.NhanSatThuong(stYeu);
                return $"{this.name} đã hết Mana! Dùng gậy gõ {mucTieu.name} gây {stYeu} sát thương.";
            }
        }
    }
}
