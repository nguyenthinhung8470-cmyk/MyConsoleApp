using System;
using System.Text.RegularExpressions;

namespace MyConsoleApp.QuanLySinhVien
{
    public static class StudentValidator
    {
        public static bool KiemTraHoTen(string hoTen)
        {
            return !string.IsNullOrWhiteSpace(hoTen); // Không được rỗng
        }

        public static bool KiemTraDiemTB(float diem)
        {
            return diem >= 0 && diem <= 10; // Điểm từ 0 đến 10
        }

        public static bool KiemTraEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            // Định dạng email chuẩn có chứa @
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}