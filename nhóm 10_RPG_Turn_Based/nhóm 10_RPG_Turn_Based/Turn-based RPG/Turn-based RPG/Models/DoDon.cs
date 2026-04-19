using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turn_based_RPG.Models
{
    public class DoDon : NhanVat
    {
        public DoDon(string ten, int maxHp, int satThuong) : base(ten, maxHp, satThuong)
        {}

        public override string TanCong(NhanVat mucTieu)
        {
            Random random = new Random();
            int damecongthem = random.Next(1, 11);
            int satThuong = this.dame + damecongthem;
            mucTieu.NhanSatThuong(satThuong);
            return $"{this.name} đã tấn công {mucTieu.name} gây {satThuong} sát thương!";
        }
    }
}
