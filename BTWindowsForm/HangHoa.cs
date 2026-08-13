using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312747_NTNThanh_BTTH
{
    internal class HangHoa
    {
        public string MaHang {get; set;} 
        public string TenHang { get; set; }
        public string DVT { get; set; }
        public int SoLuong { get; set; }
        public int DonGia { get; set; }
        //ham khoi tao khong co tham so
        public HangHoa()
        {

        }
        //Phuong thuc: Hien thi 
        public string HienThi()
        {
            return string.Format("{0},{1},{2},{3},{4}", MaHang, TenHang, DVT, SoLuong, DonGia);
        }

    }
}
