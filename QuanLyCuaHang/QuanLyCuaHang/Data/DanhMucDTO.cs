namespace QuanLyCuaHang.Data
{
    public class DanhMucDTO
    {
        public int MaDM { get; set; }

        public string TenDM { get; set; }

        public DanhMucDTO() { }

        public DanhMucDTO(int maDM, string tenDM)
        {
            MaDM = maDM;
            TenDM = tenDM;
        }

        public override string ToString()
        {
            return TenDM;
        }
    }
}