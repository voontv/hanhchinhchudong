using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class GiayBaoTuKySoRequest
    {
        [JsonProperty("giayBaoTuId")]
        public string GiayBaoTuId { get; set; }

        [JsonProperty("fileGiayBaoTu")]
        public string FileGiayBaoTu { get; set; } // URL hoặc base64

        [JsonProperty("loaiFile")]
        public string LoaiFile { get; set; } // "URL" hoặc "File"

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
    }

}
