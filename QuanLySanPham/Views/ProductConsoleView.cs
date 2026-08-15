using System;
using System.Collections.Generic;
using MyConsoleApp.QuanLySanPham.Models;
using MyConsoleApp.QuanLySanPham.Validators;

namespace MyConsoleApp.QuanLySanPham.Views
{
    public class ProductConsoleView
    {
        // 1. Giao diện nhập thông tin 1 sản phẩm
        public Product NhapThongTinSanPham(bool isUpdate = false)
        {
            Console.WriteLine(isUpdate ? "\n--- CẬP NHẬT SẢN PHẨM ---" : "\n--- THÊM SẢN PHẨM MỚI ---");

            // Tận dụng InputHelper để bắt lỗi
            string id = InputHelper.NhapChuoi("Nhập mã sản phẩm: ");
            string name = InputHelper.NhapChuoi("Nhập tên sản phẩm: ");
            string category = InputHelper.NhapChuoi("Nhập danh mục: ");
            decimal price = InputHelper.NhapSoThucDuong("Nhập giá bán: ");
            int stock = InputHelper.NhapSoNguyenDuong("Nhập số lượng tồn: ");
            string supplier = InputHelper.NhapChuoi("Nhập nhà cung cấp: ");

            // Xử lý riêng cho phần nhập Tags
            Console.Write("Nhập danh sách tags (cách nhau bởi dấu phẩy, vd: hot,sale): ");
            string tagsInput = Console.ReadLine();
            List<string> tags = new List<string>();

            if (!string.IsNullOrWhiteSpace(tagsInput))
            {
                string[] tagArray = tagsInput.Split(',');
                foreach (var t in tagArray)
                {
                    tags.Add(t.Trim()); // Trim() để xóa khoảng trắng thừa ở đầu/cuối
                }
            }

            return new Product
            {
                Id = id,
                Name = name,
                Category = category,
                Price = price,
                Stock = stock,
                Supplier = supplier,
                Tags = tags
            };
        }

        // 2. Giao diện in danh sách dạng bảng
        public void HienThiDanhSach(IReadOnlyList<Product> products)
        {
            if (products == null || products.Count == 0)
            {
                Console.WriteLine("\n[!] Không có sản phẩm nào để hiển thị.");
                return;
            }

            Console.WriteLine("\n{0,-10} | {1,-20} | {2,-15} | {3,-12} | {4,-10} | {5,-15}",
                "Mã SP", "Tên SP", "Danh mục", "Giá bán", "Tồn kho", "Nhà cung cấp");
            Console.WriteLine(new string('-', 95));

            foreach (var p in products)
            {
                Console.WriteLine("{0,-10} | {1,-20} | {2,-15} | {3,-12:N0} | {4,-10} | {5,-15}",
                    p.Id, p.Name, p.Category, p.Price, p.Stock, p.Supplier);
            }
            Console.WriteLine(new string('-', 95));
        }

        // 3. Hàm in thông báo chung
        public void HienThiThongBao(string message)
        {
            Console.WriteLine($"\n>> {message}\n");
        }

        // 4. Các hàm hỗ trợ hỏi thông tin nhanh
        public string NhapMaSanPham() => InputHelper.NhapChuoi("\nNhập mã sản phẩm: ");
        public string NhapTuKhoa() => InputHelper.NhapChuoi("\nNhập từ khóa tên sản phẩm: ");
        public string NhapDanhMuc() => InputHelper.NhapChuoi("\nNhập tên danh mục: ");
    }
}