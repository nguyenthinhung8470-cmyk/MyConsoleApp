using System;
using System.Collections.Generic;

namespace MyConsoleApp.QuanLySinhVien
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("MyConsoleApp");
            string choice;
            List<Student> students = new List<Student>()
            {
                new Student { MaSV = "SV001", HoTen = "Nguyen Van A", NgaySinh = new DateTime(2000, 1, 1), GioiTinh = true, Email = "nguyenvana@example.com", SoDienThoai = "0123456789", NganhHoc = "CNTT", DiemTrungBinh = 8.5f, TrangThai = true } ,
                new Student { MaSV = "SV002", HoTen = "Tran Thi B", NgaySinh = new DateTime(2001, 2, 2), GioiTinh = false, Email = "Chungtrinhj@gmaii.com", SoDienThoai = "0987654321", NganhHoc = "Kinh te", DiemTrungBinh = 7.2f, TrangThai = true }
            };

            do
            {
                // menu
                ChucNang();
                Console.Write("Nhập lựa chọn của bạn: ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ThemSinhVien(students);
                        break;
                    case "2":
                        HienThiSinhVien(students);
                        break;
                    case "14":
                        Console.WriteLine("Thoát chương trình.");
                        break;
                    default:
                        if (choice != "14")
                        {
                            Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chọn lại.");
                        }
                        break;
                }

            } while (choice != "14");
        }

        static void ChucNang()
        {
            Console.WriteLine("\n==== MENU ====");
            Console.WriteLine("1. Nhập thông tin sinh viên");
            Console.WriteLine("2. Hiển thị thông tin sinh viên");
            Console.WriteLine("3. Tìm sinh viên theo mã");
            Console.WriteLine("4. Tìm gần đúng theo tên");
            Console.WriteLine("5. Cập nhật thông tin sinh viên");
            Console.WriteLine("6. Xóa sinh viên theo mã");
            Console.WriteLine("7. Sắp xếp theo họ tên");
            Console.WriteLine("8. Sắp xếp theo điểm trung bình");
            Console.WriteLine("9. Hiển thị sinh viên có điểm từ 8 trở lên.");
            Console.WriteLine("10. Hiển thị sinh viên có điểm cao nhất.");
            Console.WriteLine("11. Tính điểm trung bình của tất cả sinh viên.");
            Console.WriteLine("12. Thống kê sinh viên theo ngành.");
            Console.WriteLine("13. Thống kê sinh viên theo trạng thái.");
            Console.WriteLine("14. Thoát");
        }

        // Thêm sinh viên
        static void ThemSinhVien(List<Student> students)
        {
            Student student = new Student();
            Console.Write("Nhập mã sinh viên: ");
            student.MaSV = Console.ReadLine();
            Console.Write("Nhập họ tên: ");
            student.HoTen = Console.ReadLine();
            Console.Write("Nhập ngày sinh (dd/MM/yyyy): ");
            student.NgaySinh = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);
            Console.Write("Nhập giới tính (true=Nam/false=Nữ): ");
            student.GioiTinh = bool.Parse(Console.ReadLine());
            Console.Write("Nhập email: ");
            student.Email = Console.ReadLine();
            Console.Write("Nhập số điện thoại: ");
            student.SoDienThoai = Console.ReadLine();
            Console.Write("Nhập ngành học: ");
            student.NganhHoc = Console.ReadLine();
            Console.Write("Nhập điểm trung bình: ");
            student.DiemTrungBinh = float.Parse(Console.ReadLine());
            Console.Write("Nhập trạng thái (true=Đang học/false=Nghỉ học): ");
            student.TrangThai = bool.Parse(Console.ReadLine());

            students.Add(student);
            Console.WriteLine("=> Đã thêm sinh viên thành công!");
        }

        // Hiển thị thông tin sinh viên
        static void HienThiSinhVien(List<Student> students)
        {
            Console.WriteLine("\n==== DANH SÁCH SINH VIÊN ====");
            foreach (var student in students)
            {
                Console.WriteLine($"Mã SV: {student.MaSV}, Họ tên: {student.HoTen}, Ngày sinh: {student.NgaySinh.ToString("dd/MM/yyyy")}, Giới tính: {(student.GioiTinh ? "Nam" : "Nữ")}, Email: {student.Email}, SĐT: {student.SoDienThoai}, Ngành học: {student.NganhHoc}, Điểm TB: {student.DiemTrungBinh}, Trạng thái: {(student.TrangThai ? "Đang học" : "Nghỉ học")}");
            }
            Console.WriteLine("=============================\n");
        }
    }
}