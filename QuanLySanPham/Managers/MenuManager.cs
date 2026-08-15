using System;
using MyConsoleApp.QuanLySanPham.Services;
using MyConsoleApp.QuanLySanPham.Views;
using MyConsoleApp.QuanLySanPham.Models;

namespace MyConsoleApp.QuanLySanPham.Manager
{
    public class MenuManager
    {
        private readonly ProductRepository _repository = new ProductRepository();
        private readonly ProductConsoleView _view = new ProductConsoleView();

        public MenuManager()
        {
             _repository.Add(new Product { Id = "SP01", Name = "Trà sữa khoai môn", Category = "Đồ uống", Price = 35000, Stock = 50, Supplier = "TocoToco", Tags = new System.Collections.Generic.List<string> { "lanh", "ngot" } });
            _repository.Add(new Product { Id = "SP02", Name = "Bánh mì chả nướng", Category = "Đồ ăn", Price = 25000, Stock = 20, Supplier = "Bánh Mì Sài Gòn 79 Xuân Thủy", Tags = new System.Collections.Generic.List<string> { "nong", "gion" } });
            _repository.Add(new Product { Id = "SP03", Name = "Trà hoa quả nhiệt đới", Category = "Đồ uống", Price = 45000, Stock = 4, Supplier = "Mixue", Tags = new System.Collections.Generic.List<string> { "lanh", "thanh_mat" } });
            _repository.Add(new Product { Id = "SP04", Name = "Trà sữa trân châu trắng", Category = "Đồ uống", Price = 40000, Stock = 15, Supplier = "Quán Cô Hương", Tags = new System.Collections.Generic.List<string> { "lanh", "gion" } });
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("============= QUẢN LÝ SẢN PHẨM =============");
                Console.WriteLine("1. Thêm sản phẩm");
                Console.WriteLine("2. Cập nhật sản phẩm");
                Console.WriteLine("3. Xóa sản phẩm");
                Console.WriteLine("4. Hiển thị toàn bộ danh sách");
                Console.WriteLine("5. Tìm sản phẩm theo Mã");
                Console.WriteLine("6. Tìm gần đúng theo Tên");
                Console.WriteLine("7. Lọc theo Danh mục");
                Console.WriteLine("8. Lọc sản phẩm sắp hết hàng");
                Console.WriteLine("9. Sắp xếp theo giá tăng dần");
                Console.WriteLine("10. Tính tổng giá trị tồn kho");
                Console.WriteLine("11. Thống kê số lượng theo Danh mục");
                Console.WriteLine("12. Quản lý tag sản phẩm");
                Console.WriteLine("0. Thoát");
              
                Console.Write("Nhập lựa chọn của bạn: ");
                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Product newProduct = _view.NhapThongTinSanPham();
                        _repository.Add(newProduct);
                        _view.HienThiThongBao("Thêm sản phẩm thành công!");
                        break;

                    case "2":
                        string updateId = _view.NhapMaSanPham();
                        var existingProduct = _repository.GetById(updateId);
                        if (existingProduct == null)
                        {
                            _view.HienThiThongBao("Không tìm thấy sản phẩm với mã này!");
                        }
                        else
                        {
                            Product updatedProduct = _view.NhapThongTinSanPham(true);
                            updatedProduct.Id = updateId; // Phải giữ nguyên ID cũ thì mới ghi đè đúng được
                            if (_repository.Update(updatedProduct))
                                _view.HienThiThongBao("Cập nhật thành công!");
                            else
                                _view.HienThiThongBao("Cập nhật thất bại!");
                        }
                        break;

                    case "3":
                        string deleteId = _view.NhapMaSanPham();
                        if (_repository.Delete(deleteId))
                            _view.HienThiThongBao("Xóa sản phẩm thành công!");
                        else
                            _view.HienThiThongBao("Không tìm thấy sản phẩm để xóa!");
                        break;

                    case "4":
                        _view.HienThiDanhSach(_repository.GetAll());
                        break;

                    case "5":
                        string searchId = _view.NhapMaSanPham();
                        var pId = _repository.GetById(searchId);
                        if (pId != null)
                            _view.HienThiDanhSach(new System.Collections.Generic.List<Product> { pId });
                        else
                            _view.HienThiThongBao("Không tìm thấy!");
                        break;

                    case "6":
                        string keyword = _view.NhapTuKhoa();
                        _view.HienThiDanhSach(_repository.SearchByName(keyword));
                        break;

                    case "7":
                        string category = _view.NhapDanhMuc();
                        _view.HienThiDanhSach(_repository.FilterByCategory(category));
                        break;

                    case "8":
                        _view.HienThiDanhSach(_repository.GetLowStockProducts());
                        break;

                    case "9":
                        _view.HienThiDanhSach(_repository.SortByPriceAscending());
                        break;

                    case "10":
                        decimal total = _repository.CalculateTotalInventoryValue();
                        _view.HienThiThongBao($"Tổng giá trị tồn kho: {total:N0} VNĐ");
                        break;

                    case "11":
                        var stats = _repository.GetCategoryStatistics();
                        Console.WriteLine("\n--- THỐNG KÊ DANH MỤC ---");
                        foreach (var stat in stats)
                        {
                            Console.WriteLine($"- Danh mục '{stat.Key}': {stat.Value} sản phẩm");
                        }
                        Console.WriteLine();
                        break;
                        case "12":
                        var allTags = _repository.GetAllUniqueTags();
                        Console.WriteLine("\n--- DANH SÁCH TAGS HIỆN CÓ TRONG HỆ THỐNG ---");
                        if (allTags.Count == 0) 
                        {
                            Console.WriteLine("Chưa có tag nào.");
                        }
                        else 
                        {
                            Console.WriteLine(string.Join(" | ", allTags));
                        }

                        Console.Write("\nBạn có muốn lọc sản phẩm theo tag không? (Nhập tag cần tìm hoặc bỏ trống để thoát): ");
                        string searchTag = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(searchTag))
                        {
                            var productsByTag = _repository.FilterByTag(searchTag);
                            _view.HienThiDanhSach(productsByTag);
                        }
                        break;

                    case "0":
                        return;

                    default:
                        _view.HienThiThongBao("Lựa chọn không hợp lệ!");
                        break;
                }

                Console.WriteLine("Nhấn phím Enter để tiếp tục...");
                Console.ReadLine();
            }
        }
    }
}