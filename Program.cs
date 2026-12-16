using System;
using System.Collections.Generic;

class Program
{
    static Queue<string> orders = new Queue<string>();
    static void AddOrder(string customer, string item)
    {
        if (string.IsNullOrWhiteSpace(customer) || string.IsNullOrWhiteSpace(item))
        {
            Console.WriteLine("Invalid order! Customer or item is blank.");
            return;
        }
        string order = customer + " - " + item;
        orders.Enqueue(order);
        Console.WriteLine("Order added successfully.");

    }
    static void ServeOrder()
    {
        if (orders.Count == 0)
        {
            Console.WriteLine("No orders waiting!");
            return;
        }
        string order = orders.Dequeue();
        Console.WriteLine("Serving: " + order);
    }
    static void ShowQueue()
    {
        Console.WriteLine("\nWaiting Orders:");
        if (orders.Count == 0)
        {
            Console.WriteLine("No orders waiting.");
        }
        else
        {
            foreach (string order in orders)
            {
                Console.WriteLine(order);
            }
        }
        Console.WriteLine("Number of orders: " + orders.Count);
    }
    static void Main()
    {   
        AddOrder("Ahmed", "Coffee");
        AddOrder("Mona", "Tea");
        AddOrder("Ali", "Juice");
        ShowQueue();

        ServeOrder();

        AddOrder("Sara", "Cake");
        ShowQueue();

        ServeOrder();
        ServeOrder();
        ServeOrder();

        ServeOrder();

        AddOrder("", "Coffee");
        AddOrder("Omar", "");
    }

}
