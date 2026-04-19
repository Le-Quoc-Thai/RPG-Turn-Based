using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turn_based_RPG.Models
{
    public class ChienBinh : NhanVat
    {
        public ChienBinh(string ten, int maxHp, int satThuong) : base(ten, maxHp, satThuong)
        {
        }
        public override string TanCong(NhanVat mucTieu)
        {
            Random random = new Random();
            int dameCuoi = this.dame;
            string ThongBao = "";
            if (random.Next(1, 101) < 20)
            {
                dameCuoi = this.dame * 2;
                ThongBao = $"{this.name} đã tấn công chí mạng vào {mucTieu.name} gây {dameCuoi} sát thương !";
            }
            else
            {
                ThongBao = $"{this.name} đã tấn công vào {mucTieu.name} gây {dameCuoi} sát thương";
            }
            mucTieu.NhanSatThuong(dameCuoi);
            return ThongBao;
        }
    }
}
