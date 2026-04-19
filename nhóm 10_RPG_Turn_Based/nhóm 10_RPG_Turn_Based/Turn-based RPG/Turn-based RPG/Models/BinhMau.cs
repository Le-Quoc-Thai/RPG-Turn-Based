using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turn_based_RPG.Models
{
    public class BinhMau : VatPham
    {
        private int hoiMau;
        private int soluong;
        public int HoiMau { set { hoiMau = value; } get { return hoiMau; } }
        public int SoLuong { set { soluong = value; } get { return soluong; } }

        public BinhMau(string ten, int luongmauhoi)
        {
            this.TenVatPham = ten;
            this.HoiMau = luongmauhoi;
            this.SoLuong = 1;
        }
        public override string SuDung(NhanVat nguoiSuDung)
        {
            if(soluong <= 0)
            {
                return $"{TenVatPham} đã hết, không thể sử dụng!";
            }
            SoLuong--;
            nguoiSuDung.Hp += HoiMau;
            if (nguoiSuDung.Hp > nguoiSuDung.maxHp)
                nguoiSuDung.Hp = nguoiSuDung.maxHp;
            
            return $"{nguoiSuDung.name} đã sử dụng {TenVatPham} và hồi phục {HoiMau} HP!";
            
        }
    }
}
