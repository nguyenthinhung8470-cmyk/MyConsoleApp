using System;
using MyConsoleApp.QuanLySanPham.Manager;

namespace MyConsoleApp.QuanLySanPham
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Hiển thị tiếng Việt có dấu trên Console
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Khởi chạy trình quản lý
            MenuManager manager = new MenuManager();
            manager.Run();
        }
    }
}