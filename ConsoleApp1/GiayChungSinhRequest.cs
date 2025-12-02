using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class GiayChungSinhRequest
    {
        [JsonProperty("maGiayChungSinh")]
        public string MaGiayChungSinh { get; set; }

        [JsonProperty("quyenSo")]
        public string QuyenSo { get; set; }

        [JsonProperty("gioiTinh")]
        public string GioiTinh { get; set; }

        [JsonProperty("canNang")]
        public string CanNang { get; set; }

        [JsonProperty("tenDuKien")]
        public string TenDuKien { get; set; }

        [JsonProperty("thoiGianSinh")]
        public string ThoiGianSinh { get; set; }

        [JsonProperty("noiSinh")]
        public string NoiSinh { get; set; }

        [JsonProperty("me")]
        public ParentInfo Me { get; set; }

        [JsonProperty("cha")]
        public ParentInfo Cha { get; set; }

        [JsonProperty("lienHe")]
        public LienHe LienHe { get; set; }

        [JsonProperty("tapTin")]
        public List<TapTin> TapTin { get; set; } = new List<TapTin>();
    }

    public class ParentInfo
    {
        [JsonProperty("ngaySinh")]
        public string NgaySinh { get; set; }

        [JsonProperty("loaiGiayTo")]
        public LoaiGiayTo LoaiGiayTo { get; set; }

        [JsonProperty("ngayCap")]
        public string NgayCap { get; set; }

        [JsonProperty("noiCap")]
        public string NoiCap { get; set; }

        [JsonProperty("soGiayTo")]
        public string SoGiayTo { get; set; }

        [JsonProperty("hoTen")]
        public string HoTen { get; set; }

        [JsonProperty("soBHYT")]
        public string SoBHYT { get; set; }

        [JsonProperty("thuongTru")]
        public string ThuongTru { get; set; }

        [JsonProperty("quocTich")]
        public QuocTich QuocTich { get; set; }

        [JsonProperty("thuongTruTinh")]
        public ThuongTruTinh ThuongTruTinh { get; set; }

        [JsonProperty("thuongTruHuyen")]
        public ThuongTruHuyen ThuongTruHuyen { get; set; }

        [JsonProperty("thuongTruXa")]
        public ThuongTruXa ThuongTruXa { get; set; }

        [JsonProperty("danToc")]
        public DanToc DanToc { get; set; }
    }

    public class LoaiGiayTo
    {
        [JsonProperty("ma")]
        public string Ma { get; set; }
        [JsonProperty("ten")]
        public string Ten { get; set; }
    }

    public class QuocTich
    {
        [JsonProperty("value")]
        public string Value { get; set; }
        [JsonProperty("label")]
        public string Label { get; set; }
    }

    public class ThuongTruTinh
    {
        [JsonProperty("MaSoCapTinh")]
        public string MaSoCapTinh { get; set; }

        [JsonProperty("TenDonViHanhChinh")]
        public string TenDonViHanhChinh { get; set; }
    }

    public class ThuongTruHuyen
    {
        [JsonProperty("MaSoCapQuanHuyenThiXa")]
        public string MaSoCapQuanHuyenThiXa { get; set; }

        [JsonProperty("Masocaptinh")]
        public string Masocaptinh { get; set; }

        [JsonProperty("TenDonViHanhChinh")]
        public string TenDonViHanhChinh { get; set; }
    }

    public class ThuongTruXa
    {
        [JsonProperty("MaSoCapPhuongXa")]
        public string MaSoCapPhuongXa { get; set; }

        [JsonProperty("MaSoCapQuanHuyenThiXa")]
        public string MaSoCapQuanHuyenThiXa { get; set; }

        [JsonProperty("TenDonViHanhChinh")]
        public string TenDonViHanhChinh { get; set; }
    }

    public class DanToc
    {
        [JsonProperty("MaDanToc")]
        public string MaDanToc { get; set; }

        [JsonProperty("TenDanToc")]
        public string TenDanToc { get; set; }
    }

    public class LienHe
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("dienThoai")]
        public string DienThoai { get; set; }
    }

    public class TapTin
    {
        [JsonProperty("ten")]
        public string Ten { get; set; }

        [JsonProperty("data")]
        public string Data { get; set; }
    }
}
