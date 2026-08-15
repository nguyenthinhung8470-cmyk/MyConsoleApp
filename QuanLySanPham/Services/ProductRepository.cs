using System;
using System.Collections.Generic;
using System.Linq; // BẮT BUỘC PHẢI CÓ DÒNG NÀY ĐỂ DÙNG LINQ
using MyConsoleApp.QuanLySanPham.Models;

namespace MyConsoleApp.QuanLySanPham.Services
{
    public class ProductRepository : IRepository<Product>
    {
        // 1. List: Lưu danh sách tổng
        private readonly List<Product> _products = new List<Product>();

        // 2. Dictionary: Tra cứu nhanh theo Id
        private readonly Dictionary<string, Product> _productDict = new Dictionary<string, Product>();

        // 3. HashSet: Lưu các tag không trùng lặp
        private readonly HashSet<string> _uniqueTags = new HashSet<string>();

        // 4. SortedDictionary: Nhóm sản phẩm theo danh mục (tự động sắp xếp A-Z)
        private readonly SortedDictionary<string, List<Product>> _productsByCategory = new SortedDictionary<string, List<Product>>();

        public void Add(Product entity)
        {
            if (_productDict.ContainsKey(entity.Id))
            {
                Console.WriteLine("Lỗi: Mã sản phẩm đã tồn tại!");
                return;
            }

            // Thêm vào List và Dictionary
            _products.Add(entity);
            _productDict[entity.Id] = entity;

            // Thêm Tags vào HashSet
            foreach (var tag in entity.Tags)
            {
                _uniqueTags.Add(tag);
            }

            // Phân loại vào SortedDictionary
            if (!_productsByCategory.ContainsKey(entity.Category))
            {
                _productsByCategory[entity.Category] = new List<Product>();
            }
            _productsByCategory[entity.Category].Add(entity);
        }

        public Product GetById(string id)
        {
            return _productDict.TryGetValue(id, out var product) ? product : null;
        }

        public IReadOnlyList<Product> GetAll()
        {
            return _products.AsReadOnly();
        }

        // --- XỬ LÝ CẬP NHẬT VÀ XÓA ---

        public bool Delete(string id)
        {
            if (!_productDict.TryGetValue(id, out var productToDelete))
            {
                return false; // Không tìm thấy
            }

            // Xóa khỏi List và Dictionary
            _products.Remove(productToDelete);
            _productDict.Remove(id);

            // Xóa khỏi SortedDictionary
            if (_productsByCategory.ContainsKey(productToDelete.Category))
            {
                _productsByCategory[productToDelete.Category].Remove(productToDelete);
                // Nếu danh mục không còn sản phẩm nào thì xóa luôn tên danh mục đó
                if (_productsByCategory[productToDelete.Category].Count == 0)
                {
                    _productsByCategory.Remove(productToDelete.Category);
                }
            }

            // Làm mới lại HashSet Tags để đảm bảo chính xác
            _uniqueTags.Clear();
            foreach (var p in _products)
            {
                foreach (var tag in p.Tags)
                {
                    _uniqueTags.Add(tag);
                }
            }

            return true;
        }

        public bool Update(Product entity)
        {
            if (!_productDict.ContainsKey(entity.Id))
            {
                return false; // Không tìm thấy để cập nhật
            }

            // Mẹo: Xóa bản ghi cũ và thêm bản ghi mới để đồng bộ hoàn hảo 4 Collection
            Delete(entity.Id);
            Add(entity);
            return true;
        }

        // --- CÁC YÊU CẦU TRUY VẤN BẰNG LINQ (Từ yêu cầu 6 đến 11) ---

        // 6. Tìm gần đúng theo tên
        public List<Product> SearchByName(string keyword)
        {
            return _products.Where(p => p.Name.ToLower().Contains(keyword.ToLower())).ToList();
        }

        // 7. Lọc theo danh mục
        public List<Product> FilterByCategory(string category)
        {
            return _productsByCategory.TryGetValue(category, out var list) ? list : new List<Product>();
        }

        // 8. Lọc sản phẩm sắp hết hàng (tồn kho < 5)
        public List<Product> GetLowStockProducts(int threshold = 5)
        {
            return _products.Where(p => p.Stock < threshold).ToList();
        }

        // 9. Sắp xếp theo giá tăng dần
        public List<Product> SortByPriceAscending()
        {
            return _products.OrderBy(p => p.Price).ToList();
        }

        // 10. Tính tổng giá trị tồn kho
        public decimal CalculateTotalInventoryValue()
        {
            return _products.Sum(p => p.Price * p.Stock);
        }

        // 11. Thống kê số lượng theo danh mục
        public Dictionary<string, int> GetCategoryStatistics()
        {
            return _productsByCategory.ToDictionary(k => k.Key, v => v.Value.Count);
        }
        // 12. Quản lý tag: Lấy tất cả các tag không trùng lặp
        public List<string> GetAllUniqueTags()
        {
            return _uniqueTags.ToList();
        }

        // Bổ sung thêm: Lọc sản phẩm theo một tag cụ thể
        public List<Product> FilterByTag(string tag)
        {
            return _products.Where(p => p.Tags.Contains(tag.Trim(), StringComparer.OrdinalIgnoreCase)).ToList();
        }
    }
}