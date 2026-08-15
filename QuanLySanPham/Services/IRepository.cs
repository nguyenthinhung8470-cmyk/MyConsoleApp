using System.Collections.Generic;

namespace MyConsoleApp.QuanLySanPham.Services
{
    public interface IRepository<T>
    {
        void Add(T entity);
        bool Update(T entity);
        bool Delete(string id);
        T GetById(string id);
        IReadOnlyList<T> GetAll();
    }
}