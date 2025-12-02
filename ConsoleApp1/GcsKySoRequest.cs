using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class GcsKySoRequest
    {
        [JsonProperty("maGiayChungSinh")]
        public string MaGiayChungSinh { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// "data:application/pdf;base64,xxxxx"
        /// </summary>
        [JsonProperty("data")]
        public string Data { get; set; }
    }
}
