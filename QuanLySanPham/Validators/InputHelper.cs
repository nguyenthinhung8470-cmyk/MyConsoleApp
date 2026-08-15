using System;

namespace MyConsoleApp.QuanLySanPham.Validators
{
    public static class InputHelper
    {
        // Yêu cầu nhập chuỗi, không cho phép ấn Enter bỏ trống
        public static string NhapChuoi(string thongBao)
        {
            Console.Write(thongBao);
            string input = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(input))
            {
                Console.Write("Lỗi: Không được để trống. Vui lòng nhập lại: ");
                input = Console.ReadLine();
            }
            return input;
        }

        // Yêu cầu nhập số nguyên dương (Dùng cho Số lượng tồn kho)
        public static int NhapSoNguyenDuong(string thongBao)
        {
            int result;
            Console.Write(thongBao);
            while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
            {
                Console.Write("Lỗi: Vui lòng nhập số nguyên hợp lệ (>= 0)! Nhập lại: ");
            }
            return result;
        }

        // Yêu cầu nhập số thực dương (Dùng cho Giá bán)
        public static decimal NhapSoThucDuong(string thongBao)
        {
            decimal result;
            Console.Write(thongBao);
            while (!decimal.TryParse(Console.ReadLine(), out result) || result < 0)
            {
                Console.Write("Lỗi: Vui lòng nhập giá trị số hợp lệ (>= 0)! Nhập lại: ");
            }
            return result;
        }
    }
}