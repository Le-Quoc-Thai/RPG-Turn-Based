using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turn_based_RPG.Models
{
    public class Boss : NhanVat
    {
        public Boss(string ten, int maxHp, int satThuong) : base(ten, maxHp, satThuong)
        {
        }

        public override string TanCong(NhanVat mucTieu)
        {
            mucTieu.NhanSatThuong(this.dame);
            return $"BOSS {this.name} tung đòn hủy diệt vào {mucTieu.name} gây {this.dame} sát thương!";
        }

        
        public override void NhanSatThuong(int damage)
        {
            int damageGiamThieu = (int)(damage * 0.8);
            base.NhanSatThuong(damageGiamThieu);
        }
    }
}
