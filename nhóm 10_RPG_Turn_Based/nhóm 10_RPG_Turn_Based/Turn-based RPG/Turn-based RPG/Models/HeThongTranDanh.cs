using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turn_based_RPG.Models
{
    public class HeThongTranDanh
    {
        public NhanVat NguoiChoi { get; set; }
        public NhanVat KeDich { get; set; }
        public int HiepDau { get; private set; }

        public HeThongTranDanh(NhanVat nguoiChoi, NhanVat keDich)
        {
            this.NguoiChoi = nguoiChoi;
            this.KeDich = keDich;
            this.HiepDau = 1;
        }

        public List<string> ThucHienLuotDanh()
        {
            List<string> nhatKy = new List<string>();
            nhatKy.Add($"--- HIỆP {HiepDau} ---");

            string logNguoiChoi = NguoiChoi.TanCong(KeDich);
            nhatKy.Add(logNguoiChoi);

            if (KeDich.DaChet)
            {
                nhatKy.Add($" [{KeDich.name}] đã bị tiêu diệt! Bạn là người chiến thắng.");
                return nhatKy;
            }

            string logQuaiVat = KeDich.TanCong(NguoiChoi);
            nhatKy.Add(logQuaiVat);

            if (NguoiChoi.DaChet)
            {
                nhatKy.Add($" [{NguoiChoi.name}] đã gục ngã... GAME OVER!");
            }

            HiepDau++;
            return nhatKy;
        }

        public bool KiemTraKetThuc()
        {
            return NguoiChoi.DaChet || KeDich.DaChet;
        }
    }
}
