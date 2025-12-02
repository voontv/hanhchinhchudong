using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Vì .NET 4.5 chưa có async Main nên phải dùng cách này
                RunTests().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi ngoài cùng: " + ex);
            }

            Console.WriteLine("Hoàn thành. Nhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }

        private static async Task RunTests()
        {
            // 1. Gửi chứng sinh mới
            //await Test_SendGcsAsync();

            // 2. Cập nhật chứng sinh
            //await Test_UpdateGcsAsync();

            // 3. Hủy chứng sinh
            //await Test_DeleteGcsAsync();

            // 4. Gửi chứng sinh ký số
            //await Test_SendGcsKySoAsync();

            // 5. Gửi giấy báo tử mới
            //await Test_SendGiayBaoTuAsync();

            // 6. Cập nhật giấy báo tử
            await Test_UpdateGiayBaoTuAsync();

            // 7. Hủy giấy báo tử
            await Test_DeleteGiayBaoTuAsync();

            // 8. Gửi giấy báo tử ký số
            await Test_SendGiayBaoTuKySoAsync();
        }

        #region GCS (Giấy chứng sinh)

        private static async Task Test_SendGcsAsync()
        {
            Console.WriteLine("=== TEST: SendGcsAsync (tạo mới GCS, không kèm file) ===");

            var req = new GiayChungSinhRequest
            {
                MaGiayChungSinh = "00621.GCS.49001.2525",
                QuyenSo = "2025",
                GioiTinh = "1",
                CanNang = "3100",
                TenDuKien = "CHUA_DAT_TEN",
                ThoiGianSinh = "12/05/2025 05:15:00",
                NoiSinh = "Bệnh viện Đa khoa tỉnh Quảng Nam",

                Me = new ParentInfo
                {
                    NgaySinh = "01/03/1988",
                    LoaiGiayTo = new LoaiGiayTo { Ma = "CC", Ten = "Căn cước" },
                    NgayCap = "11/01/2022",
                    NoiCap = "Cục Cảnh sát quản lý hành chính về trật tự xã hội",
                    SoGiayTo = "049188007151",
                    HoTen = "Nguyễn Thị A",
                    SoBHYT = "DN000000000000",
                    ThuongTru = "Phong Phú",
                    QuocTich = new QuocTich
                    {
                        Value = "VN",
                        Label = "Cộng hòa xã hội chủ nghĩa Việt Nam"
                    },
                    ThuongTruTinh = new ThuongTruTinh
                    {
                        MaSoCapTinh = "49",
                        TenDonViHanhChinh = "Tỉnh Quảng Nam"
                    },
                    ThuongTruXa = new ThuongTruXa
                    {
                        MaSoCapPhuongXa = "20335",
                        MaSoCapQuanHuyenThiXa = "502",
                        TenDonViHanhChinh = "Phường Tân Thạnh"
                    },
                    DanToc = new DanToc
                    {
                        MaDanToc = "63001",
                        TenDanToc = "Kinh"
                    }
                },

                LienHe = new LienHe
                {
                    Email = "abc@gmail.com",
                    DienThoai = "0905000000"
                },

                // 👉 Không có file nhưng vẫn gửi "tapTin": []
                TapTin = new List<TapTin>()
            };

            var res = await DanangApi.SendGcsAsync(req);
            Console.WriteLine("Kết quả SendGcsAsync:");
            Console.WriteLine(res);
        }


        private static async Task Test_UpdateGcsAsync()
        {
            Console.WriteLine("=== TEST: UpdateGcsAsync (cập nhật GCS) ===");

            string maGcs = "00621.GCS.49001.2525";

            var req = new GiayChungSinhRequest
            {
                // Không cần set MaGiayChungSinh vì trong hàm đã xóa
                QuyenSo = "2025",
                GioiTinh = "2",
                CanNang = "3200",
                TenDuKien = "NGUYEN AN",
                ThoiGianSinh = "12/05/2025 05:20:00",
                NoiSinh = "Bệnh viện Đa khoa tỉnh Quảng Nam",
                Me = new ParentInfo
                {
                    NgaySinh = "01/03/1988",
                    LoaiGiayTo = new LoaiGiayTo { Ma = "CC", Ten = "Căn cước" },
                    NgayCap = "11/01/2022",
                    NoiCap = "Cục Cảnh sát quản lý hành chính về trật tự xã hội",
                    SoGiayTo = "049188007151",
                    HoTen = "Nguyễn Thị A",
                    SoBHYT = "DN000000000000",
                    ThuongTru = "Phong Phú",
                    QuocTich = new QuocTich { Value = "VN", Label = "Cộng hòa xã hội chủ nghĩa Việt Nam" },
                    ThuongTruTinh = new ThuongTruTinh { MaSoCapTinh = "49", TenDonViHanhChinh = "Tỉnh Quảng Nam" },
                    ThuongTruXa = new ThuongTruXa
                    {
                        MaSoCapPhuongXa = "20335",
                        MaSoCapQuanHuyenThiXa = "502",
                        TenDonViHanhChinh = "Phường Tân Thạnh"
                    },
                    DanToc = new DanToc { MaDanToc = "63001", TenDanToc = "Kinh" }
                },
                LienHe = new LienHe
                {
                    Email = "abc@gmail.com",
                    DienThoai = "0905000000"
                }
            };

            var res = await DanangApi.UpdateGcsAsync(maGcs, req);
            Console.WriteLine("Kết quả UpdateGcsAsync:");
            Console.WriteLine(res);
        }

        private static async Task Test_DeleteGcsAsync()
        {
            Console.WriteLine("=== TEST: DeleteGcsAsync (hủy GCS) ===");

            string maGcs = "00621.GCS.49001.2525";

            var res = await DanangApi.DeleteGcsAsync(maGcs);
            Console.WriteLine("Kết quả DeleteGcsAsync:");
            Console.WriteLine(res);
        }

        private static async Task Test_SendGcsKySoAsync()
        {
            Console.WriteLine("=== TEST: SendGcsKySoAsync (gửi GCS ký số) ===");

            string maGcs = "00621.GCS.49001.2525";

            // Ví dụ đọc file PDF ký số thật
            // var bytes = File.ReadAllBytes(@"D:\temp\gcs_signed.pdf");
            // string base64 = Convert.ToBase64String(bytes);
            // string data = "data:application/pdf;base64," + base64;

            // Demo tạm base64 rỗng
            string data = "data:application/pdf;base64,AA==";

            var req = new GcsKySoRequest
            {
                MaGiayChungSinh = maGcs,
                Name = "gcs_signed.pdf",
                Data = data
            };

            var res = await DanangApi.SendGcsKySoAsync(maGcs, req);
            Console.WriteLine("Kết quả SendGcsKySoAsync:");
            Console.WriteLine(res);
        }

        #endregion

        #region Giấy báo tử

        private static async Task Test_SendGiayBaoTuAsync()
        {
            Console.WriteLine("=== TEST: SendGiayBaoTuAsync (gửi giấy báo tử mới) ===");

            string fileData = "data:application/pdf;base64,AA=="; // demo

            var req = new GiayBaoTuRequest
            {
                GiayBaoTuId = "GBT.000123",
                NgayCapGBT = "12/05/2025",
                NktHoTen = "NGUYỄN VĂN A",
                NktGioiTinh = "1",
                NktNgaySinh = "01/01/1950",
                NktSoGiayToTuyThan = "049188123456",
                NktThoiDiemTuVong = "11/05/2025 14:22",
                NktNguyenNhanTuVong = "Suy hô hấp cấp",
                NktNoiTuVong = "Bệnh viện Đa khoa Đà Nẵng",
                CoSoYTeId = "BV_DA_NANG",
                TenCoSoYTe = "Bệnh viện Đa khoa Đà Nẵng",
                SoVaoVien = "SVV001",
                SoBenhAn = "BA001",
                FileGiayBaoTu = fileData,
                LoaiFile = "File",
                TenFile = "GBT_000123.pdf",
                KySo = true,
                TrangThaiXacThuc = "Đã xác thực",
                NguoiKy = "BS. Trần Văn B",
                DonViKySo = "Bệnh viện Đa khoa Đà Nẵng",
                NycHoTen = "NGUYỄN THỊ B",
                NycSoGiayToTuyThan = "049188009999",
                NycEmail = "nyc@example.com",
                NycSDT = "0905123456"
            };

            bool ok = await DanangApi.SendGiayBaoTuAsync(req);
            Console.WriteLine("Kết quả SendGiayBaoTuAsync: " + (ok ? "THÀNH CÔNG" : "THẤT BẠI"));
        }


        private static async Task Test_UpdateGiayBaoTuAsync()
        {
            Console.WriteLine("=== TEST: UpdateGiayBaoTuAsync (cập nhật GBT) ===");

            string giayBaoTuId = "GBT.000123"; // trùng cái đã tạo lúc POST

            var req = new GiayBaoTuRequest
            {
                // BẮT BUỘC: id trong body
                GiayBaoTuId = giayBaoTuId,

                // Thông tin giấy báo tử
                NgayCapGBT = "13/05/2025",

                // Người chết
                NktHoTen = "NGUYỄN VĂN A",               // required
                NktGioiTinh = "1",
                NktNgaySinh = "01/01/1950",
                NktSoGiayToTuyThan = "049188123456",
                NktThoiDiemTuVong = "11/05/2025 14:30",
                NktNguyenNhanTuVong = "Tai biến mạch máu não",
                NktNoiTuVong = "Bệnh viện Đa khoa Đà Nẵng",

                // Cơ sở y tế
                CoSoYTeId = "BV_DA_NANG",
                TenCoSoYTe = "Bệnh viện Đa khoa Đà Nẵng",
                SoVaoVien = "SVV001",
                SoBenhAn = "BA001",

                // File (có thể để y như lúc tạo, hoặc update lại)
                FileGiayBaoTu = "data:application/pdf;base64,AA==",
                LoaiFile = "File",
                TenFile = "GBT_000123.pdf",
                KySo = false,
                TrangThaiXacThuc = "Chưa xác thực",

                // Người yêu cầu (đang bị thiếu)
                NycHoTen = "NGUYỄN THỊ B",               // 👈 THẰNG NÀY REQUIRED
                NycSoGiayToTuyThan = "049188009999",
                NycEmail = "nyc@example.com",
                NycSDT = "0905123456"
            };

            var res = await DanangApi.UpdateGiayBaoTuAsync(giayBaoTuId, req);
            Console.WriteLine("Kết quả UpdateGiayBaoTuAsync:");
            Console.WriteLine(res);
        }


        private static async Task Test_DeleteGiayBaoTuAsync()
        {
            Console.WriteLine("=== TEST: DeleteGiayBaoTuAsync (hủy GBT) ===");

            string giayBaoTuId = "GBT.000123";

            var res = await DanangApi.DeleteGiayBaoTuAsync(giayBaoTuId);
            Console.WriteLine("Kết quả DeleteGiayBaoTuAsync:");
            Console.WriteLine(res);
        }

        private static async Task Test_SendGiayBaoTuKySoAsync()
        {
            Console.WriteLine("=== TEST: SendGiayBaoTuKySoAsync (gửi GBT ký số) ===");

            string giayBaoTuId = "GBT.000123";

            // var bytes = File.ReadAllBytes(@"D:\temp\GBT_signed.pdf");
            // string base64 = Convert.ToBase64String(bytes);
            // string fileData = "data:application/pdf;base64," + base64;

            string fileData = "data:application/pdf;base64,AA==";

            var req = new GiayBaoTuKySoRequest
            {
                GiayBaoTuId = giayBaoTuId,
                FileGiayBaoTu = fileData,
                LoaiFile = "File",
                TenFile = "GBT_signed.pdf",
                KySo = true,
                TrangThaiXacThuc = "Đã xác thực",
                NguoiKy = "BS. Trần Văn B",
                DonViKySo = "Bệnh viện Đa khoa Đà Nẵng"
            };

            var res = await DanangApi.SendGiayBaoTuKySoAsync(giayBaoTuId, req);
            Console.WriteLine("Kết quả SendGiayBaoTuKySoAsync:");
            Console.WriteLine(res);
        }

        #endregion
    }
}
