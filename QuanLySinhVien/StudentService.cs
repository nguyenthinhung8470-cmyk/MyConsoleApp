using System;
using System.Collections.Generic;
using System.Linq;

namespace MyConsoleApp.QuanLySinhVien
{
    public class StudentService
    {
        private List<Student> students = new List<Student>();

        public StudentService()
        {
            students.Add(new Student { MaSV = "SV001", HoTen = "Nguyen Van A", NgaySinh = new DateTime(2000, 1, 1), GioiTinh = true, Email = "a@gmail.com", SoDienThoai = "0123", NganhHoc = "CNTT", DiemTrungBinh = 8.5f, TrangThai = true });
            students.Add(new Student { MaSV = "SV002", HoTen = "Tran Thi B", NgaySinh = new DateTime(2001, 2, 2), GioiTinh = false, Email = "b@gmail.com", SoDienThoai = "0987", NganhHoc = "Kinh te", DiemTrungBinh = 7.2f, TrangThai = true });
        }

        public List<Student> GetAll() => students;
        public bool KiemTraTrungMa(string ma) => students.Any(s => s.MaSV.Equals(ma, StringComparison.OrdinalIgnoreCase));
        public Student FindById(string ma) => students.FirstOrDefault(s => s.MaSV.Equals(ma, StringComparison.OrdinalIgnoreCase));
        public void AddStudent(Student st) => students.Add(st);
        public List<Student> FindByName(string ten) => students.Where(s => s.HoTen.ToLower().Contains(ten.ToLower())).ToList();
        public void DeleteStudent(Student st) => students.Remove(st);
        public List<Student> SortByName() => students.OrderBy(s => s.HoTen).ToList();
        public List<Student> SortByDiemTB() => students.OrderByDescending(s => s.DiemTrungBinh).ToList();
        public List<Student> GetHighScores() => students.Where(s => s.DiemTrungBinh >= 8).ToList();
        public List<Student> GetTopStudents()
        {
            if (!students.Any()) return new List<Student>();
            float max = students.Max(s => s.DiemTrungBinh);
            return students.Where(s => s.DiemTrungBinh == max).ToList();
        }
        public float GetAverageAll() => students.Any() ? students.Average(s => s.DiemTrungBinh) : 0;
        public IEnumerable<IGrouping<string, Student>> GroupByMajor() => students.GroupBy(s => s.NganhHoc);
        public IEnumerable<IGrouping<bool, Student>> GroupByStatus() => students.GroupBy(s => s.TrangThai);
    }
}