using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turn_based_RPG.Models
{
    public abstract class NhanVat
    {
        private string Name;
        private int HP;
        private int MaxHP;
        private int Dame;
        public Image HinhAnh { get; set; }
        public string name { get { return Name; } set { Name = value; } }
        public int maxHp { get { return MaxHP; } set { MaxHP = value; } }
        public int dame { get { return Dame; } set { Dame = value; } }

        public int Hp
        {
            get { return HP; }
            set
            {
                HP = value;
                if (HP < 0) HP = 0;
                if (HP > MaxHP) HP = MaxHP;
            }
        }

        public bool DaChet => Hp <= 0;

        public NhanVat(string ten, int maxHp, int satThuong)
        {
            this.Name = ten;
            this.maxHp = maxHp;
            this.Hp = maxHp;
            this.dame = satThuong;
        }

        public abstract string TanCong(NhanVat mucTieu);
 
        public virtual void NhanSatThuong(int damage)
        {
            this.Hp -= damage;
        }
    }
}
