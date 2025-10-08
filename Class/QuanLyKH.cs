using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAnNhom5.Class
{
    class QuanLyKH
    {
        private string maKH;
        private string tenKH;
        private string diaChi;
        private string soDT;
        private string soLanMua;

        public QuanLyKH()
        {
        }

        public QuanLyKH(string maKH, string tenKH, string diaChi, string soDT, string soLanMua)
        {
            this.maKH = maKH;
            this.tenKH = tenKH;
            this.diaChi = diaChi;
            this.soDT = soDT;
            this.soLanMua = soLanMua;
        }

        public string MaKH { get => maKH; set => maKH = value; }
        public string TenKH { get => tenKH; set => tenKH = value; }
        public string DiaChi { get => diaChi; set => diaChi = value; }
        public string SoDT { get => soDT; set => soDT = value; }
        public string SoLanMua { get => soLanMua; set => soLanMua = value; }
    }
}
