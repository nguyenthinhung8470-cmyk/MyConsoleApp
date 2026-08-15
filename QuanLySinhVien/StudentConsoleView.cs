using System;
using System.Collections.Generic;

namespace MyConsoleApp.QuanLySinhVien
{
    public class StudentConsoleView
    {
        public void HienThiMenu()
        {
            Console.WriteLine("\n==== MENU QUẢN LÝ SINH VIÊN ====");
            Console.WriteLine("1. Nhập thông tin sinh viên");
            Console.WriteLine("2. Hiển thị thông tin sinh viên");
            Console.WriteLine("3. Tìm sinh viên theo mã");
            Console.WriteLine("4. Tìm gần đúng theo tên");
            Console.WriteLine("5. Cập nhật thông tin sinh viên");
            Console.WriteLine("6. Xóa thông tin sinh viên");
            Console.WriteLine("7. Sắp xếp theo họ tên");
            Console.WriteLine("8. Sắp xếp theo điểm trung bình");
            Console.WriteLine("9. Hiển thị sinh viên có điểm từ 8 trở lên");
            Console.WriteLine("10. Hiển thị sinh viên có điểm cao nhất");
            Console.WriteLine("11. Tính điểm trung bình của tất cả sinh viên");
            Console.WriteLine("12. Thống kê sinh viên theo ngành");
            Console.WriteLine("13. Thống kê sinh viên theo trạng thái");
            Console.WriteLine("14. Thoát chương trình");
            Console.WriteLine("================================");
            Console.Write("Nhập lựa chọn của bạn: ");
        }

        public void InDanhSach(List<Student> students)
        {
            Console.WriteLine("\n==== DANH SÁCH SINH VIÊN ====");
            if (students.Count == 0)
            {
                Console.WriteLine("Danh sách trống!");
            }
            else
            {
                foreach (var student in students)
                {
                    InMotSinhVien(student);
                }
            }
            Console.WriteLine("=============================\n");
        }

        public void InMotSinhVien(Student student)
        {
            Console.WriteLine($"Mã SV: {student.MaSV} | Họ tên: {student.HoTen} | Ngày sinh: {student.NgaySinh:dd/MM/yyyy} | Giới tính: {(student.GioiTinh ? "Nam" : "Nữ")} | Email: {student.Email} | SĐT: {student.SoDienThoai} | Ngành: {student.NganhHoc} | Điểm TB: {student.DiemTrungBinh} | Trạng thái: {(student.TrangThai ? "Đang học" : "Nghỉ học")}");
        }
    }
}