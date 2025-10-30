using System;
using System.Data;

namespace DAL
{
    public class LinhKien_DAL
    {
        KetNoiDatabase KetNoi = new KetNoiDatabase();

        
        public DataTable GetData(string Condition)
        {
            string query = @"
                SELECT 
                    LK.MaLK, 
                    LLK.TenLLK, 
                    NCC.TenNCC, 
                 
                    LK.TenLK, 
                    LK.BaoHanh, 
                    LK.XuatXu, 
                    LK.TinhTrang, 
                    LK.DonViTinh, 
                    LK.DonGia, 
                    LK.SoLuongTon, 
                    LK.KhuyenMai, 
                    LK.HinhAnh
                FROM LinhKien LK
                INNER JOIN LoaiLinhKien LLK ON LLK.MaLLK = LK.MaLLK
                INNER JOIN NhaCungCap NCC ON NCC.MaNCC = LK.MaNCC
                
                WHERE LK.TrangThai = N'1'";

            if (!string.IsNullOrEmpty(Condition))
            {
                query += " AND (" + Condition + ") ";
            }

            query += " ORDER BY LK.TenLK ASC";

            return KetNoi.GetDataTable(query);
        }

      
        public DataTable PhatSinMa(string condition)
        {
            string query = "SELECT * FROM LinhKien";
            if (!string.IsNullOrEmpty(condition))
            {
                query += " " + condition;
            }
            return KetNoi.GetDataTable(query);
        }

        
        public DataTable GetSearch(string Condition)
        {
            string query = @"
                SELECT 
                    LK.MaLK, 
                    LLK.TenLLK, 
                    NCC.TenNCC, 
                    NSX.TenNSX, 
                    LK.TenLK, 
                    LK.BaoHanh, 
                    LK.XuatXu, 
                    LK.TinhTrang, 
                    LK.DonViTinh, 
                    LK.DonGia, 
                    LK.SoLuongTon, 
                    LK.KhuyenMai, 
                    LK.HinhAnh
                FROM LinhKien LK
                INNER JOIN LoaiLinhKien LLK ON LLK.MaLLK = LK.MaLLK
                INNER JOIN NhaCungCap NCC ON NCC.MaNCC = LK.MaNCC
                INNER JOIN NhaSanXuat NSX ON NSX.MaNSX = LK.MaNSX
                WHERE LK.TrangThai = N'1' AND (LK.TenLK LIKE N'%" + Condition + "%' OR LK.MaLK LIKE N'%" + Condition + "%')";

            return KetNoi.GetDataTable(query);
        }

        
        public void AddData(DTO.LinhKien ex)
        {
                    string query = $@"
            INSERT INTO LinhKien 
            (
                MaLK, MaLLK, MaNCC, TenLK, BaoHanh, XuatXu, TinhTrang,
                DonViTinh, DonGia, SoLuongTon, KhuyenMai, HinhAnh, TrangThai
            )
            VALUES 
            (
                N'{ex.MaLK}', N'{ex.MaLLK}', N'{ex.MaNCC}', N'{ex.TenLK}', N'{ex.BaoHanh}', N'{ex.XuatXu}', N'{ex.TinhTrang}',
                N'{ex.DonViTinh}', {ex.DonGia}, {ex.SoLuongTon}, {ex.KhuyenMai}, N'{ex.HinhAnh}', N'{ex.TrangThai}'
            )";

            KetNoi.ExecuteReader(query);

        }


        public void EditData(DTO.LinhKien ex)
        {
            string query = $@"
                UPDATE LinhKien SET 
                    MaLLK = N'{ex.MaLLK}', 
                    MaNCC = N'{ex.MaNCC}', 
                    MaNSX = N'{ex.MaNSX}', 
                    TenLK = N'{ex.TenLK}', 
                    BaoHanh = N'{ex.BaoHanh}', 
                    XuatXu = N'{ex.XuatXu}', 
                    TinhTrang = N'{ex.TinhTrang}', 
                    DonViTinh = N'{ex.DonViTinh}', 
                    DonGia = {ex.DonGia}, 
                    SoLuongTon = {ex.SoLuongTon}, 
                    KhuyenMai = {ex.KhuyenMai}, 
                    HinhAnh = N'{ex.HinhAnh}', 
                    TrangThai = N'{ex.TrangThai}'
                WHERE MaLK = N'{ex.MaLK}'";

            KetNoi.ExecuteReader(query);
        }

        
        public void DeleteData(DTO.LinhKien ex)
        {
            string query = $"UPDATE LinhKien SET TrangThai = N'0' WHERE MaLK = N'{ex.MaLK}'";
            KetNoi.ExecuteReader(query);
        }

        public DataRow GetThongTinLK(string maLK)
        {
            string query = $@"
        SELECT DonGia, KhuyenMai 
        FROM LinhKien 
        WHERE MaLK = N'{maLK}'";

            DataTable dt = KetNoi.GetDataTable(query);
            if (dt.Rows.Count > 0)
                return dt.Rows[0];
            return null;
        }
    }
}
