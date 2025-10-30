using BLL_DE3;
using DTO_DE3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI_DE3
{
    public class HoaDonGUI
    {
        HoaDonBLL hoadonbll = new HoaDonBLL();
        public List<HoaDonDTO> getListHD(List<KhachHangDTO> lkh, List<SanPhamDTO> lsp)
        {
            return hoadonbll.getlistHoaDon(lkh, lsp);
        }
        public void SanPhamKHDaMua()
        {
            Console.WriteLine("Nhap ten khach hang: ");
            string tenkh = Console.ReadLine();
            List<SanPhamDTO> spkh = hoadonbll.SanPhamDaMua(tenkh);
            if (spkh == null)
            {
                Console.WriteLine("Ten khong co trong danh sach khach hang");
            }
            else
            {
                Console.WriteLine("DANH SACH SAN PHAM KHACH HANG DA MUA:");
                Console.WriteLine($"{"Ma SP",-10}{"Ten SP",-25}{"Trong luong",-13}{"Gia ban",-10}{"Xuat xu",-20}{"Ngay SX",-13}{"ThanhTienSP",-13}{"Khuyen mai",-10}");
                Console.WriteLine("======================================================================================================================");
                foreach (SanPhamDTO a in spkh)
                    a.Xuat();
            }
        }
        public void MuaNhieuHon3SP()
        {
           
            List<KhachHangDTO> khv = hoadonbll.MuaNhieuHon3SP();
            if (khv.Count == 0)
            {
                Console.WriteLine("Khong co khach hang nao mua nhieu hon 3 san pham");
            }
            else
            {
                Console.WriteLine("DANH SACH KHACH HANG MUA NHIEU HON 3 SP: ");
                foreach (KhachHangDTO a in khv)
                {
                    a.Xuat();
                }
            }
        }
        public void MuaNhieuNhat()
        {
            Console.WriteLine("KHACH HANG MUA NHIEU TIEN NHAT: ");
            KhachHangDTO khv1 = hoadonbll.MuaNhieuNhat();
            khv1.Xuat();
            Console.WriteLine($"Tong tien san pham da mua: {hoadonbll.Tien()}");
        }
    }
}
