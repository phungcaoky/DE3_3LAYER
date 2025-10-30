using DTO_DE3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DAL_DE3
{
    public class HoaDonDAL
    {
        List<HoaDonDTO> hoaDons=new List<HoaDonDTO>();
        
       
        public List<HoaDonDTO> KhoiTao(List<KhachHangDTO> lkh, List<SanPhamDTO> lsp)
        {
            hoaDons.Clear();
            hoaDons.Add(new HoaDonDTO(lkh[0], new List<SanPhamDTO> { lsp[0], lsp[1], lsp[6], lsp[7] }));
            hoaDons.Add(new HoaDonDTO(lkh[1], new List<SanPhamDTO> { lsp[2], lsp[3] }));
            hoaDons.Add(new HoaDonDTO(lkh[2], new List<SanPhamDTO> { lsp[4] }));
            hoaDons.Add(new HoaDonDTO(lkh[3], new List<SanPhamDTO> { lsp[11] }));
            hoaDons.Add(new HoaDonDTO(lkh[4], new List<SanPhamDTO> { lsp[5], lsp[8], lsp[9], lsp[10] }));
            return hoaDons;
        }
        public List<SanPhamDTO> SanPhamDaMua(string tenkh)
        {
            HoaDonDTO hd= hoaDons.FirstOrDefault(t=>t.Kh.TenKH==tenkh);
            if (hd == null) return null;
            else return hd.Sp;
        }
        public List<KhachHangDTO> KhachHangMuaHon3SP()
        {
            List<HoaDonDTO> khv= hoaDons.Where(t=>t.Sp.Count >3).ToList();
            List<KhachHangDTO> lkhv=new List<KhachHangDTO>();
            foreach (HoaDonDTO hd in khv)
            {
               lkhv.Add(hd.Kh);
            }
            return lkhv;
        }
        public KhachHangDTO KhachHangMuaNhieuNhat()
        {
            return hoaDons.OrderByDescending(t=>t.TongTienSP()).First().Kh;
        }
        public double Tien()
        {
            return hoaDons.Max(t=>t.TongTienSP());
        }
    }
}
