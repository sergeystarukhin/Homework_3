using Shop;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Shop
{
    internal class User
    {
        string name;
        decimal balance;
        Product? lastPurchase;

        public User(string name, decimal balance)
        {
            this.name = name;
            this.balance = balance;
        }

        public User(string name) : this(name, 0) { }

        public string GetName() => this.name;

        decimal GetBalance() => this.balance;

        public void TopUp(decimal amount) => this.balance += amount;

        public bool Buy(Product product, int quantity = 1)
        {
            if (balance >= product.GetPrice() * quantity && product.Sell(quantity))
            {
                balance -= product.GetPrice() * quantity;
                lastPurchase = product;
                product.RegisterBuyer(this);
                return true;
            }
            return false;
        }

        public void PrintInfo()
        {
            string text = "немає";
            if (lastPurchase != null)
                text = lastPurchase.GetName();

            Console.WriteLine($"{name} | баланс {balance} грн | остання покупка: {text}");
        }
    }
}
