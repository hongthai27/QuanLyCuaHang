namespace QuanLyCuaHang.Data
{
    public class SanPhamDTO
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public int MaDM { get; set; }
        public string TenDM { get; set; }

        public bool TonKhoThap => SoLuongTon < 5;

        public SanPhamDTO() { }

        public SanPhamDTO(int maSP, string tenSP, decimal giaBan,
                          int soLuongTon, int maDM, string tenDM = "")
        {
            MaSP = maSP;
            TenSP = tenSP;
            GiaBan = giaBan;
            SoLuongTon = soLuongTon;
            MaDM = maDM;
            TenDM = tenDM;
        }

        public override string ToString() => TenSP;
    }
}