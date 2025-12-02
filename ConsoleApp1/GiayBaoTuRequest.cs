using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class GiayBaoTuRequest
    {
        [JsonProperty("giayBaoTuId")]
        public string GiayBaoTuId { get; set; }

        [JsonProperty("ngayCapGBT")]
        public string NgayCapGBT { get; set; }

        [JsonProperty("nktHoTen")]
        public string NktHoTen { get; set; }

        [JsonProperty("nktGioiTinh")]
        public string NktGioiTinh { get; set; } // 1 = Nam, 2 = Nữ

        [JsonProperty("nktNgaySinh")]
        public string NktNgaySinh { get; set; }

        [JsonProperty("nktSoGiayToTuyThan")]
        public string NktSoGiayToTuyThan { get; set; }

        [JsonProperty("nktThoiDiemTuVong")]
        public string NktThoiDiemTuVong { get; set; }

        [JsonProperty("nktNguyenNhanTuVong")]
        public string NktNguyenNhanTuVong { get; set; }

        [JsonProperty("nktNoiTuVong")]
        public string NktNoiTuVong { get; set; }

        [JsonProperty("coSoYTeId")]
        public string CoSoYTeId { get; set; }

        [JsonProperty("tenCoSoYTe")]
        public string TenCoSoYTe { get; set; }

        [JsonProperty("soVaoVien")]
        public string SoVaoVien { get; set; }

        [JsonProperty("soBenhAn")]
        public string SoBenhAn { get; set; }

        [JsonProperty("fileGiayBaoTu")]
        public string FileGiayBaoTu { get; set; } // URL or base64

        [JsonProperty("loaiFile")]
        public string LoaiFile { get; set; } // "URL" or "File"

        [JsonProperty("tenFile")]
        public string TenFile { get; set; }

        [JsonProperty("kySo")]
        public bool KySo { get; set; }

        [JsonProperty("trangThaiXacThuc")]
        public string TrangThaiXacThuc { get; set; }

        [JsonProperty("nguoiKy")]
        public string NguoiKy { get; set; }

        [JsonProperty("donViKySo")]
        public string DonViKySo { get; set; }

        // Người yêu cầu khai tử:
        [JsonProperty("nycHoTen")]
        public string NycHoTen { get; set; }

        [JsonProperty("nycSoGiayToTuyThan")]
        public string NycSoGiayToTuyThan { get; set; }

        [JsonProperty("nycEmail")]
        public string NycEmail { get; set; }

        [JsonProperty("nycSDT")]
        public string NycSDT { get; set; }
    }

}
