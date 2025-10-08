using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAnNhom5.Class
{
    class QuanLyMH
    {
        private string maMH;
        private string tenMH;

        public QuanLyMH()
        {
        }

        public QuanLyMH(string maMH, string tenMH)
        {
            this.maMH = maMH;
            this.tenMH = tenMH;
        }

        public string MaMH { get => maMH; set => maMH = value; }
        public string TenMH { get => tenMH; set => tenMH = value; }
    }
}
