namespace ConsoleApp98
{
    internal class Program
    {
        static Queue<Order> orders = new Queue<Order>();
        static void Main(string[] args)
        {
                while (true)
                {
                    Console.WriteLine("\n1. Add Order");
                    Console.WriteLine("2. Serve Next Order");
                    Console.WriteLine("3. Show All Orders");
                    Console.WriteLine("4. Show Number of Orders");
                    Console.WriteLine("5. Exit");

                    Console.Write("Choose: ");
                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        AddOrder();
                    }
                    else if (choice == "2")
                    {
                        ServeOrder();
                    }
                    else if (choice == "3")
                    {
                        ShowOrders();
                    }
                    else if (choice == "4")
                    {
                        Console.WriteLine("Number of orders: " + orders.Count);
                    }
                    else if (choice == "5")
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice!");
                    }
                }
            

            static void AddOrder()
            {
                Console.Write("Enter customer name: ");
                string name = Console.ReadLine();

                Console.Write("Enter product name: ");
                string product = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(product))
                {
                    Console.WriteLine("Invalid order! Empty fields are not allowed.");
                    return;
                }

                Order newOrder = new Order(name, product);
                orders.Enqueue(newOrder);

                Console.WriteLine("Order added successfully!");
            }

            static void ServeOrder()
            {
                if (orders.Count == 0)
                {
                    Console.WriteLine("No orders waiting!");
                    return;
                }

                Order current = orders.Dequeue();

                Console.WriteLine("Serving customer: " + current.Name);
                Console.WriteLine("Product: " + current.Product);
            }

            static void ShowOrders()
            {
                if (orders.Count == 0)
                {
                    Console.WriteLine("The waiting list is empty.");
                    return;
                }

                Console.WriteLine("\nWaiting Orders:");

                foreach (Order order in orders)
                {
                    Console.WriteLine("Customer: " + order.Name +
                                      " | Product: " + order.Product);
                }

                Console.WriteLine("Total orders: " + orders.Count);
            }
        }

        class Order
        {
            public string Name;
            public string Product;

            public Order(string name, string product)
            {
                Name = name;
                Product = product;
            }
        }
    
    }
}
