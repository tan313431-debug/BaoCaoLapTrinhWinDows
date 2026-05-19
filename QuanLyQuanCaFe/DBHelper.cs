using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanCaFe
{
     public class DBHelper
    {

        private static string connStr = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=QuanLyQuanCaPhe;User ID=sa;Password=123456";

        public static DataTable GetDataTable(string sql, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                if (parameters != null)
                    da.SelectCommand.Parameters.AddRange(parameters);
                da.Fill(dt);
            }
            return dt;
        }

        public static DataTable GetHoaDon(int maHD)
        {
            string sql = @"SELECT sp.TenSP, cthd.SoLuong, cthd.DonGia, cthd.ThanhTien
                           FROM ChiTietHoaDon cthd
                           JOIN SanPham sp ON cthd.MaSP = sp.MaSP
                           WHERE cthd.MaHD = @MaHD";
            SqlParameter[] p = { new SqlParameter("@MaHD", maHD) };
            return GetDataTable(sql, p);
        }

        public static DataTable GetDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT CONVERT(date, NgayLap) AS Ngay,
                                  COUNT(*) AS SoHoaDon,
                                  SUM(TongTien) AS DoanhThu
                           FROM HoaDon
                           WHERE NgayLap BETWEEN @TuNgay AND @DenNgay
                           GROUP BY CONVERT(date, NgayLap)
                           ORDER BY Ngay";
            SqlParameter[] p = {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay)
            };
            return GetDataTable(sql, p);
        }

        public static DataTable GetChamCong(int thang, int nam)
        {
            string sql = @"SELECT nv.TenNV, cc.Ngay, cc.GioVao, cc.GioRa
                           FROM ChamCong cc
                           JOIN NhanVien nv ON cc.MaNV = nv.MaNV
                           WHERE MONTH(cc.Ngay) = @Thang AND YEAR(cc.Ngay) = @Nam
                           ORDER BY nv.TenNV, cc.Ngay";
            SqlParameter[] p = {
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam)
            };
            return GetDataTable(sql, p);
        }
    }
}

