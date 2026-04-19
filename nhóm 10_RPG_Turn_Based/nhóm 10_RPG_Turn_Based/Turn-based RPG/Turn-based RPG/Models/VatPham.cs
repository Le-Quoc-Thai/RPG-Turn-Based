using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turn_based_RPG.Models
{
    public abstract class VatPham
    {
        private string tenVatPham;
        public string TenVatPham
            {
                get { return tenVatPham; }
                set { tenVatPham = value; }
        }

        public abstract string SuDung(NhanVat nguoiSuDung);
    }
}
