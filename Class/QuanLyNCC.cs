using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAnNhom5.Class
{
    class QuanLyNCC
    {
        private string maNCC;
        private string tenNCC;        
        private string diaChi;
        private string soDT;
        private string soTK;

        public QuanLyNCC()
        {
        }

        public QuanLyNCC(string maNCC, string tenNCC, string diaChi, string soDT, string soTK)
        { 
            this.maNCC = maNCC;
            this.tenNCC = tenNCC;
            this.diaChi = diaChi;
            this.soDT = soDT;
            this.soTK = soTK;
        }
        public string MaNCC { get => maNCC; set => maNCC = value; }
        public string TenNCC { get => tenNCC; set => tenNCC = value; }
        public string DiaChi { get => diaChi; set => diaChi = value; }
        public string SoDT { get => soDT; set => soDT = value; }
        public string SoTK { get => soTK; set => soTK = value; }
    }
}
