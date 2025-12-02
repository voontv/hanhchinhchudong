using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ConsoleApp1
{
    public class DanangApi
    {
        private const string gatewayUrl = "https://apiv2.danang.gov.vn/oauth2/token";
        private const string adapterUrl = "https://apiv2.danang.gov.vn/hccd/1.0";

        private const string ClientKey = "ydmBkfiPpxjONP4QJ4G0K2YQFlga";
        private const string ClientSecret = "KkEbysZDJPaGL0RBLfiNqxxzOIQa";

        public static async Task<string> GetAccessTokenAsync()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var base64 = Convert.ToBase64String(
                        Encoding.ASCII.GetBytes(ClientKey + ":" + ClientSecret)
                    );

                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Basic", base64);

                    var form = new Dictionary<string, string>();
                    form["grant_type"] = "client_credentials";

                    var content = new FormUrlEncodedContent(form);

                    HttpResponseMessage response =
                        await client.PostAsync(gatewayUrl, content);

                    string json = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception(
                            "Lỗi lấy token từ API Đà Nẵng: " +
                            (int)response.StatusCode + " - " + response.ReasonPhrase +
                            "\n" + json
                        );
                    }

                    var token = JsonConvert.DeserializeObject<TokenResponse>(json);

                    return token != null ? token.AccessToken : null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi trong GetAccessTokenAsync: " + ex.Message);
            }
        }

        /// <summary>
        /// Tạo HttpClient với Bearer token sẵn
        /// (gọi ở các hàm GCS để đỡ lặp code)
        /// </summary>
        private static async Task<HttpClient> CreateBearerClientAsync()
        {
            var accessToken = await GetAccessTokenAsync();
            if (string.IsNullOrEmpty(accessToken))
                throw new Exception("Không lấy được access_token");

            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            return client;
        }

        /// <summary>
        /// 2. Dịch vụ tiếp nhận thông tin chứng sinh (tạo mới)
        /// POST: <ADAPTER_URL>/gcs
        /// </summary>
        public static async Task<string> SendGcsAsync(GiayChungSinhRequest payload)
        {
            using (var client = await CreateBearerClientAsync())
            {
                string url = adapterUrl.TrimEnd('/') + "/gcs";
                Console.WriteLine("Gửi đến URL: " + url);

                string json = JsonConvert.SerializeObject(payload);

                Console.WriteLine("REQUEST:");
                Console.WriteLine(json);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(url, content);
                string result = await response.Content.ReadAsStringAsync();

                Console.WriteLine("RESPONSE:");
                Console.WriteLine(result);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "Lỗi gửi GCS: " + (int)response.StatusCode + " - " + response.ReasonPhrase
                        + "\n" + result
                    );
                }

                return result;
            }
        }

        /// <summary>
        /// 3. Cập nhật hồ sơ chứng sinh
        /// PATCH: <ADAPTER_URL>/gcs/{maGiayChungSinh}
        /// Không truyền maGiayChungSinh trong body
        /// </summary>
        public static async Task<string> UpdateGcsAsync(string maGiayChungSinh, GiayChungSinhRequest payload)
        {
            // Không được phép gửi maGiayChungSinh → set null + bỏ khỏi JSON
            payload.MaGiayChungSinh = null;

            string url = adapterUrl.TrimEnd('/') + "/gcs/" + maGiayChungSinh;

            using (var client = await CreateBearerClientAsync())
            {
                // ⚠️ Dùng Ignore để KHÔNG serialize các field null (đặc biệt là maGiayChungSinh)
                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                };

                string json = JsonConvert.SerializeObject(payload, settings);
                Console.WriteLine("REQUEST PATCH:");
                Console.WriteLine(json);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(new HttpMethod("PATCH"), url)
                {
                    Content = content
                };

                var response = await client.SendAsync(request);
                string result = await response.Content.ReadAsStringAsync();

                Console.WriteLine("RESPONSE PATCH:");
                Console.WriteLine(result);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "Lỗi cập nhật chứng sinh (PATCH): " +
                        (int)response.StatusCode + " - " + response.ReasonPhrase +
                        "\n" + result
                    );
                }

                return result;
            }
        }


        /// <summary>
        /// 4. Huỷ bỏ thông tin chứng sinh
        /// DELETE: <ADAPTER_URL>/gcs/{maGiayChungSinh}
        /// </summary>
        public static async Task<string> DeleteGcsAsync(string maGiayChungSinh)
        {
            string url = adapterUrl.TrimEnd('/') + "/gcs/" + maGiayChungSinh;

            using (var client = await CreateBearerClientAsync())
            {
                var response = await client.DeleteAsync(url);
                string result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "Lỗi hủy chứng sinh (DELETE): " +
                        (int)response.StatusCode + " - " + response.ReasonPhrase +
                        "\n" + result
                    );
                }

                return result;
            }
        }

        /// <summary>
        /// 5. Tiếp nhận giấy chứng sinh ký số
        /// POST: <ADAPTER_URL>/gcs/{maGiayChungSinh}
        /// body: { maGiayChungSinh, name, data: "data:application/pdf;base64,..." }
        /// </summary>
        public static async Task<string> SendGcsKySoAsync(string maGiayChungSinh, GcsKySoRequest payload)
        {
            string url = adapterUrl.TrimEnd('/') + "/gcs/" + maGiayChungSinh;

            using (var client = await CreateBearerClientAsync())
            {
                string json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(url, content);
                string result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "Lỗi gửi GCS ký số (POST): " +
                        (int)response.StatusCode + " - " + response.ReasonPhrase +
                        "\n" + result
                    );
                }

                return result;
            }
        }
        /// <summary>
        /// 6. API tiếp nhận giấy báo tử (POST)
        //6.2.	Mô tả yêu cầu dịch vụ
        // 	URL
        // <ADAPTER_URL>/giay-bao-tu
        // 	Method
        // POST
        /// </summary>
        public static async Task<bool> SendGiayBaoTuAsync(GiayBaoTuRequest payload)
        {
            using (var client = await CreateBearerClientAsync())
            {
                string url = adapterUrl.TrimEnd('/') + "/giay-bao-tu";

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                };

                string json = JsonConvert.SerializeObject(payload, settings);

                Console.WriteLine("=== REQUEST GiayBaoTu (POST) ===");
                Console.WriteLine("URL: " + url);
                Console.WriteLine(json);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                string body = await response.Content.ReadAsStringAsync();

                Console.WriteLine("=== RESPONSE GiayBaoTu (POST) ===");
                Console.WriteLine("Status: " + (int)response.StatusCode + " - " + response.ReasonPhrase);
                Console.WriteLine("Body: " + (string.IsNullOrWhiteSpace(body) ? "<empty>" : body));

                // 👉 Quy ước: 200 là OK, không quan tâm body
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return true;
                }

                // Các status khác coi là lỗi, ném exception để biết chi tiết
                throw new Exception(
                    "Lỗi gửi giấy báo tử (POST): " +
                    (int)response.StatusCode + " - " + response.ReasonPhrase +
                    "\n" + body
                );
            }
        }


        /// <summary>
        /// 6. API tiếp nhận giấy báo tử (PATCH)

        //	URL
        //<ADAPTER_URL>/giay-bao-tu/<giayBaoTuId >
        //	Method
        //PATCH
        //	Headers
        //- Content-Type: application/json
        //- Authorization: Bearer<access_token>
        //	Params
        //- giayBaoTuId: mã giấy báo tử

        /// </summary>
        public static async Task<string> UpdateGiayBaoTuAsync(
    string giayBaoTuId,
    GiayBaoTuRequest payload)
        {
            // ✨ GỬI LUÔN giayBaoTuId trong body, đúng kiểu string
            payload.GiayBaoTuId = giayBaoTuId;

            using (var client = await CreateBearerClientAsync())
            {
                string url = adapterUrl.TrimEnd('/') + "/giay-bao-tu/" + giayBaoTuId;

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                };

                string json = JsonConvert.SerializeObject(payload, settings);

                Console.WriteLine("=== REQUEST Update GiayBaoTu (PATCH) ===");
                Console.WriteLine("URL: " + url);
                Console.WriteLine(json);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(new HttpMethod("PATCH"), url)
                {
                    Content = content
                };

                var response = await client.SendAsync(request);
                string result = await response.Content.ReadAsStringAsync();

                Console.WriteLine("=== RESPONSE Update GiayBaoTu (PATCH) ===");
                Console.WriteLine("Status: " + (int)response.StatusCode + " - " + response.ReasonPhrase);
                Console.WriteLine("Body: " + (string.IsNullOrWhiteSpace(result) ? "<empty>" : result));

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "Lỗi cập nhật hồ sơ báo tử (PATCH): " +
                        (int)response.StatusCode + " - " + response.ReasonPhrase +
                        "\n" + result
                    );
                }

                return result;
            }
        }

        /// <summary>
        /// 6. Hủy giấy báo tử (Deleted)
        /// </summary>
        public static async Task<string> DeleteGiayBaoTuAsync(string giayBaoTuId)
        {
            using (var client = await CreateBearerClientAsync())
            {
                string url = adapterUrl.TrimEnd('/') + "/giay-bao-tu/" + giayBaoTuId;

                var response = await client.DeleteAsync(url);
                string result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "Lỗi hủy thông tin báo tử (DELETE): " +
                        (int)response.StatusCode + " - " + response.ReasonPhrase +
                        "\n" + result
                    );
                }

                return result;
            }
        }

        //POST<ADAPTER_URL>/giay-bao-tu/<giayBaoTuId>
        //body = GiayBaoTuKySoRequest

        public static async Task<string> SendGiayBaoTuKySoAsync(string giayBaoTuId, GiayBaoTuKySoRequest payload)
        {
            using (var client = await CreateBearerClientAsync())
            {
                string url = adapterUrl.TrimEnd('/') + "/giay-bao-tu/" + giayBaoTuId;

                string json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                string result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "Lỗi gửi giấy báo tử ký số (POST): " +
                        (int)response.StatusCode + " - " + response.ReasonPhrase +
                        "\n" + result
                    );
                }

                return result;
            }
        }

    }
}
