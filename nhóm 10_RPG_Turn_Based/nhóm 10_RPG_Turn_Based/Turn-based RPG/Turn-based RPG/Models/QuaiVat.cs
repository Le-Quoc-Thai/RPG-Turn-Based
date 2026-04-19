using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turn_based_RPG.Models
{
    public class QuaiVat : NhanVat
    {
        public QuaiVat(string ten, int maxHp, int satThuong) : base(ten, maxHp, satThuong)
        {
        }

        public override string TanCong(NhanVat mucTieu)
        {
            mucTieu.NhanSatThuong(this.dame);
            return $"Quái vật {this.name} cào trúng {mucTieu.name} gây {this.dame} sát thương!";
        }
    }
}
