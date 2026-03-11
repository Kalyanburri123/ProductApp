using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductApp
{
    class ProductApp
    {
        int Id;
        string Name;
        float Price;
        int Discount;

        public ProductApp(int Id, string Name, float Price, int Discount)
        {
            this.Id = Id;
            this.Name = Name;   
            this.Price = Price;
            this.Discount = Discount;
        }

        public int PriceAfterDiscount()   //Method to calculate Price after discount
        {
            if(Discount==0)
            {
                return (int)Price;
            }
            return (int)(Price-Price*Discount/100); //typecasting to int from float beacause basically prices are in whole numbers 
        }

        public void Display()           //Method to display product details
        {
                Console.WriteLine("Id: "+Id);
                Console.WriteLine("Name: "+Name);
                Console.WriteLine("Actual Price: "+Price);
                Console.WriteLine("Discount: "+Discount+"%");
                Console.WriteLine("Price after discount: "+PriceAfterDiscount());
                Console.WriteLine();
        }
    }
}
