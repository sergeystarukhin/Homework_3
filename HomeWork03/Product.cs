using Shop;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Shop
{
    internal class Product
    {
        string name;
        decimal price;
        int stock;
        int soldCount;

        User? lastBuyer;

        public Product(string name, decimal price, int stock)
        {
            this.name = name;
            this.price = price;
            this.stock = stock;
        }

        public Product(string name, decimal price) : this(name, price, 10) { }

        public string GetName() => this.name;

        public decimal GetPrice() => this.price;

        public int GetStock() => this.stock;

        public int GetSoldCount() => this.soldCount;

        public bool Sell(int quantity)
        {
            if (stock >= quantity)
            {
                stock -= quantity;
                soldCount += quantity;
                return true;
            }

            return false;
        }

        public void Restock(int quantity) => this.stock += quantity;

        public void RegisterBuyer(User user) => this.lastBuyer = user;

        public void PrintInfo()
        {
            string text = "ще не купували";
            if (lastBuyer != null)
                text = lastBuyer.GetName();
            Console.WriteLine($"{name} | {price} грн | на складі: {stock} | продано: {soldCount} | останній покупець: {text}");
        }

        public void ApplyDiscount(int percent)
        {
            price -= price * (percent / 100);
        }

        public void ApplyDiscount(string promoCode)
        {
            int percent = promoCode switch
            {
                "WINTER10" => 10,
                "BLACKFRIDAY" => 30,
                _ => 0,
            };

            ApplyDiscount(percent);
        }
    }
}
