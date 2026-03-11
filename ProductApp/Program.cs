using System;
namespace ProductApp
{
    class Program
    {
        static void Main(String[] args)
        {
            ProductApp product1 = new ProductApp(1, "Mobile", 15000.0f, 10);
            ProductApp product2 = new ProductApp(2, "Laptop", 50000.0f, 20);
            product1.Display();
            product2.Display();
        }
    }
}