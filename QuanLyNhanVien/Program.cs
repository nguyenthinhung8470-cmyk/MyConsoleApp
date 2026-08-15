using System;

namespace MyConsoleApp.QuanLyNhanVien
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            EmployeeService service = new EmployeeService();

 
            service.AddEmployee(new NhanVienChinhThuc("NV01", "Nguyễn Nhung", "IT", new DateTime(2020, 1, 1), 12000000, 2000000));
            service.AddEmployee(new NhanVienThuViec("NV02", "Trần Bình", "Nhân sự", new DateTime(2023, 10, 15), 10000000));
            service.AddEmployee(new NhanVienThoiVu("NV03", "Lê Văn C", "Kho", new DateTime(2024, 1, 1), 120, 30000));
            service.AddEmployee(new NhanVienKinhDoanh("NV04", "Phạm D", "Sale", new DateTime(2018, 5, 5), 8000000, 50000000, 0.05));

            Console.Clear();

            while (true)
            {
              
                ChucNang();

                Console.Write("Nhập lựa chọn của bạn: ");
                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Chọn loại NV (1: Chính thức | 2: Thử việc | 3: Thời vụ | 4: Kinh doanh): ");
                        string loai = Console.ReadLine();

                        Console.Write("Mã NV: "); string ma = Console.ReadLine();
                        Console.Write("Họ tên: "); string ten = Console.ReadLine();
                        Console.Write("Phòng ban: "); string phong = Console.ReadLine();
                        Console.Write("Lương cơ bản (Nhập 0 nếu là NV Thời vụ): ");
                        double luongCB = double.Parse(Console.ReadLine());

                        Employee newEmp = loai switch
                        {
                            "1" => (Employee)ChinhThuc(ma, ten, phong, luongCB),
                            "2" => new NhanVienThuViec(ma, ten, phong, DateTime.Now, luongCB),
                            "3" => ThoiVu(ma, ten, phong),
                            "4" => KinhDoanh(ma, ten, phong, luongCB),
                            _ => null
                        };

                        if (newEmp != null) service.AddEmployee(newEmp);
                        else Console.WriteLine("Loại nhân viên không hợp lệ!\n");
                        break;
                    case "2": service.HienThiDanhSach(); break;
                    case "3": service.TinhLuongTungNhanVien(); break;
                    case "4": service.TinhTongQuyLuong(); break;
                    case "5": service.TimNhanVienLuongCaoNhat(); break;
                    case "6": service.SapXepTheoLuong(); break;
                    case "7": service.ThongKeLuongTheoPhongBan(); break;
                    case "8": service.LocNhanVienTren3Nam(); break;
                    case "9": service.XuatBangLuongThang(); break;
                    case "0": return;
                    default: Console.WriteLine("Lựa chọn không hợp lệ!\n"); break;
                }
            }
        }

           static void ChucNang()
        {
            Console.WriteLine("============= MENU QUẢN LÝ NHÂN VIÊN =============");
            Console.WriteLine("1. Thêm nhân viên theo từng loại");
            Console.WriteLine("2. Hiển thị danh sách nhân viên");
            Console.WriteLine("3. Tính lương từng nhân viên");
            Console.WriteLine("4. Tính tổng quỹ lương");
            Console.WriteLine("5. Tìm nhân viên có lương cao nhất");
            Console.WriteLine("6. Sắp xếp nhân viên theo lương");
            Console.WriteLine("7. Thống kê lương theo phòng ban");
            Console.WriteLine("8. Lọc nhân viên có thời gian làm việc trên ba năm");
            Console.WriteLine("9. Xuất bảng lương theo tháng");
            Console.WriteLine("0. Thoát chương trình");
            Console.WriteLine("==================================================");
        }

        // Các hàm hỗ trợ nhập liệu
        static NhanVienChinhThuc ChinhThuc(string ma, string ten, string phong, double luongCB)
        {
            Console.Write("Nhập phụ cấp: "); double phuCap = double.Parse(Console.ReadLine());
            return new NhanVienChinhThuc(ma, ten, phong, DateTime.Now, luongCB, phuCap);
        }

        static NhanVienThoiVu ThoiVu(string ma, string ten, string phong)
        {
            Console.Write("Nhập số giờ làm: "); double gio = double.Parse(Console.ReadLine());
            Console.Write("Nhập đơn giá giờ: "); double donGia = double.Parse(Console.ReadLine());
            return new NhanVienThoiVu(ma, ten, phong, DateTime.Now, gio, donGia);
        }

        static NhanVienKinhDoanh KinhDoanh(string ma, string ten, string phong, double luongCB)
        {
            Console.Write("Nhập doanh số: "); double doanhSo = double.Parse(Console.ReadLine());
            Console.Write("Nhập tỷ lệ hoa hồng (vd 0.1 cho 10%): "); double tyLe = double.Parse(Console.ReadLine());
            return new NhanVienKinhDoanh(ma, ten, phong, DateTime.Now, luongCB, doanhSo, tyLe);
        }
    }
}