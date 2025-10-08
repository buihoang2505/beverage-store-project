using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAnNhom5.Class
{
    class QuanLyLH
    {
        private string maLH;
        private string tenLH;
      

        public QuanLyLH()
        {
        }

        public QuanLyLH(string maLH, string tenLH)
        {
            this.maLH = maLH;
            this.tenLH = tenLH;
           
        }

        public string MaLH { get => maLH; set => maLH = value; }
        public string TenLH { get => tenLH; set => tenLH = value; }
       
    }
}
