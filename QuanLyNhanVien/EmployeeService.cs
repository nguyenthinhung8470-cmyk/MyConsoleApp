using System;
using System.Collections.Generic;
using System.Linq;

namespace MyConsoleApp.QuanLyNhanVien
{
    public class EmployeeService
    {
        private List<Employee> _employees = new List<Employee>();

        // 1. Thêm nhân viên
        public void AddEmployee(Employee emp)
        {
            _employees.Add(emp);
            Console.WriteLine("=> Thêm nhân viên thành công!\n");
        }

        // 2. Hiển thị danh sách nhân viên
        public void HienThiDanhSach()
        {
            if (!_employees.Any()) { Console.WriteLine("Danh sách trống!"); return; }
            Console.WriteLine("=> DANH SÁCH NHÂN VIÊN:");
            foreach (var emp in _employees)
            {
                emp.DisplayInfo();
            }
            Console.WriteLine();
        }

        // 3. Tính lương từng nhân viên  
        public void TinhLuongTungNhanVien()
        {
            if (!_employees.Any()) { Console.WriteLine("Danh sách trống!"); return; }
            Console.WriteLine("=> LƯƠNG CỦA TỪNG NHÂN VIÊN:");
            foreach (var emp in _employees)
            {
                Console.WriteLine($"- {emp.HoTen} (Mã: {emp.MaNV}): Lương thực nhận = {emp.CalculateSalary():N0} VND");
            }
            Console.WriteLine();
        }

        // 4. Tính tổng quỹ lương
        public void TinhTongQuyLuong()
        {
            double total = _employees.Sum(e => e.CalculateSalary());
            Console.WriteLine($"=> Tổng quỹ lương phải trả: {total:N0} VND\n");
        }

        // 5. Tìm nhân viên có lương cao nhất
        public void TimNhanVienLuongCaoNhat()
        {
            if (!_employees.Any()) return;
            double maxSalary = _employees.Max(e => e.CalculateSalary());
            var topEarners = _employees.Where(e => e.CalculateSalary() == maxSalary);

            Console.WriteLine("=> Nhân viên có lương cao nhất:");
            foreach (var emp in topEarners)
                Console.WriteLine($"- {emp.HoTen} (Mã: {emp.MaNV}): {maxSalary:N0} VND");
            Console.WriteLine();
        }

        // 6. Sắp xếp nhân viên theo lương
        public void SapXepTheoLuong()
        {
            var sortedList = _employees.OrderByDescending(e => e.CalculateSalary()).ToList();
            Console.WriteLine("=> Danh sách sau khi sắp xếp theo lương giảm dần:");
            foreach (var emp in sortedList)
                Console.WriteLine($"- {emp.HoTen} | Lương: {emp.CalculateSalary():N0} VND");
            Console.WriteLine();
        }

        // 7. Thống kê lương theo phòng ban
        public void ThongKeLuongTheoPhongBan()
        {
            var stats = _employees.GroupBy(e => e.PhongBan)
                                  .Select(g => new { PhongBan = g.Key, TongLuong = g.Sum(e => e.CalculateSalary()) });

            Console.WriteLine("=> Thống kê quỹ lương theo phòng ban:");
            foreach (var item in stats)
                Console.WriteLine($"- Phòng {item.PhongBan}: {item.TongLuong:N0} VND");
            Console.WriteLine();
        }

        // 8. Lọc nhân viên có thời gian làm việc trên 3 năm
        public void LocNhanVienTren3Nam()
        {
            var seniors = _employees.Where(e => (DateTime.Now - e.NgayVaoLam).TotalDays >= 3 * 365).ToList();
            Console.WriteLine("=> Danh sách nhân viên làm việc trên 3 năm:");
            if (!seniors.Any()) Console.WriteLine("Không có nhân viên nào thỏa mãn.");
            foreach (var emp in seniors) emp.DisplayInfo();
            Console.WriteLine();
        }

        // 9. Xuất bảng lương theo tháng
        public void XuatBangLuongThang()
        {
            Console.WriteLine($"\n================= BẢNG LƯƠNG THÁNG {DateTime.Now.Month}/{DateTime.Now.Year} =================");
            Console.WriteLine($"{"Mã NV",-10} | {"Họ và tên",-20} | {"Phòng ban",-15} | {"Lương thực nhận",-15}");
            Console.WriteLine(new string('-', 68));
            foreach (var emp in _employees)
            {
                Console.WriteLine($"{emp.MaNV,-10} | {emp.HoTen,-20} | {emp.PhongBan,-15} | {emp.CalculateSalary():N0}");
            }
            Console.WriteLine("==================================================================\n");
        }
    }
}