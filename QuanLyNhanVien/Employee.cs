using System;

namespace MyConsoleApp.QuanLyNhanVien
{
    // 1. Interface
    public interface ISalary
    {
        double CalculateSalary();
    }

    // 2. Abstract Class thực thi Interface
    public abstract class Employee : ISalary
    {
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string PhongBan { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public double LuongCoBan { get; set; }

        // Base Constructor
        protected Employee(string maNV, string hoTen, string phongBan, DateTime ngayVaoLam, double luongCoBan)
        {
            MaNV = maNV;
            HoTen = hoTen;
            PhongBan = phongBan;
            NgayVaoLam = ngayVaoLam;
            LuongCoBan = luongCoBan;
        }

        // Phương thức abstract
        public abstract double CalculateSalary();

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Mã: {MaNV,-5} | Tên: {HoTen,-15} | Phòng: {PhongBan,-10} | Ngày vào: {NgayVaoLam:dd/MM/yyyy} | Lương CB: {LuongCoBan:N0}");
        }
    }

    // 3. Các lớp nhân viên kế thừa
    public class NhanVienChinhThuc : Employee
    {
        public double PhuCap { get; set; }

        public NhanVienChinhThuc(string ma, string ten, string phong, DateTime ngay, double luongCB, double phuCap)
            : base(ma, ten, phong, ngay, luongCB)
        {
            PhuCap = phuCap;
        }

        public override double CalculateSalary() => LuongCoBan + PhuCap;
    }

    public class NhanVienThuViec : Employee
    {
        public NhanVienThuViec(string ma, string ten, string phong, DateTime ngay, double luongCB)
            : base(ma, ten, phong, ngay, luongCB) { }

        public override double CalculateSalary() => LuongCoBan * 0.85;
    }

    public class NhanVienThoiVu : Employee
    {
        public double SoGioLam { get; set; }
        public double DonGiaGio { get; set; }

        public NhanVienThoiVu(string ma, string ten, string phong, DateTime ngay, double soGio, double donGia)
            : base(ma, ten, phong, ngay, 0) // Lương CB của NV Thời vụ là 0
        {
            SoGioLam = soGio;
            DonGiaGio = donGia;
        }

        public override double CalculateSalary() => SoGioLam * DonGiaGio;
    }

    public class NhanVienKinhDoanh : Employee
    {
        public double DoanhSo { get; set; }
        public double TyLeHoaHong { get; set; }

        public NhanVienKinhDoanh(string ma, string ten, string phong, DateTime ngay, double luongCB, double doanhSo, double tyLe)
            : base(ma, ten, phong, ngay, luongCB)
        {
            DoanhSo = doanhSo;
            TyLeHoaHong = tyLe;
        }

        public override double CalculateSalary() => LuongCoBan + (DoanhSo * TyLeHoaHong);
    }
}