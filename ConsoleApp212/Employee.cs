using System;
using System.IO;
using res_user;

namespace ConsoleApp212
{
    class Employee : User, IEmployeeActions
    {
       public static string[] employee_name = new string[3];
       public static string[] employee_password = new string[3];
       public static DateTime[] date = new DateTime[3];
       static int X = 0;
        public Employee(string username, string password) : base(username, password)
        {
            DateTime dateTime = DateTime.Now;
            count(X, username, password, dateTime);
            X++;
        }

        public override string GetRole()
        {
            return "Employee";
        }

        public override void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Employee Menu ---");
                Console.WriteLine("1. Add Meal");
                Console.WriteLine("2. View Meals");
                Console.WriteLine("3. Order Meal");
                Console.WriteLine("4. View Bills");
                Console.WriteLine("5. Save Bills");
                Console.WriteLine("6. Logout");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddMeal();
                        break;
                    case "2":
                        ViewMeals();
                        break;
                    case "3":
                        OrderMeal();
                        break;
                    case "4":
                        ViewBills();
                        break;
                    case "5":
                        SaveBills();
                        break;
                    case "6":
                        Console.WriteLine("Logging out...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        break;
                }
            }
        }

        public void AddMeal()
        {
            Console.Write("Enter meal name: ");
            string name = Console.ReadLine();
            Console.Write("Enter meal price: ");
            int price = int.Parse(Console.ReadLine());

            RestaurantData.Meals.Add(new Meal(name,price));

            Console.WriteLine("Meal added successfully.");
        }

        public void ViewMeals()
        {
            if (RestaurantData.Meals.Count == 0)
            {
                Console.WriteLine("No meals available.");
                return;
            }

            Console.WriteLine("\n--- Meal List ---");

            foreach (var meal in RestaurantData.Meals)
            {
                Console.WriteLine($"{meal.Name} - ${meal.Price}");
            }
        }

        public void OrderMeal()
        {
            Console.Write("Enter meal name to order: ");
            string mealName = Console.ReadLine();

            Meal foundMeal = null;

            foreach (var meal in RestaurantData.Meals)
            {
                if (meal.Name.ToLower() == mealName.ToLower())
                {
                    foundMeal = meal;
                    break;
                }
            }

            if (foundMeal == null)
            {
                Console.WriteLine("Meal not found.");
                return;
            }

            Console.Write("Enter quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            decimal total = foundMeal.Price * quantity;


            Bill bill = new Bill(foundMeal.Name, quantity, total, Username);

            RestaurantData.Bills.Add(bill);  ///// or  RestaurantData.Bills.Add(new Bill(foundMeal.Name, quantity, total, Username));


            Console.WriteLine("Order placed: " + quantity + "x " + foundMeal.Name + ", Total: $" + total);
        }

        public void ViewBills()
        {
            if (RestaurantData.Bills.Count == 0)
            {
                Console.WriteLine("No bills available.");
                return;
            }

            Console.WriteLine("\n--- All Bills ---");
            foreach (var bill in RestaurantData.Bills)
            {
                Console.WriteLine($"time : {bill.Date} name :  {bill.MealName} x{bill.Quantity} " +
                                  $"Total: ${bill.Total} (Ordered by: {bill.OrderedBy})");
            }
        }
        public static void SaveBills()
        {
            StreamWriter aa = new StreamWriter("Bills.txt");
            for (int i = 0; i < RestaurantData.Bills.Count ; i++)
            {
                if (RestaurantData.Bills[i] != null)
                {
                  aa.WriteLine(i + 1 + " - meal: " + RestaurantData.Bills[i].MealName + " Quantity: * " + RestaurantData.Bills[i].Quantity
                   + " total: $ " + RestaurantData.Bills[i].Total + " order by: " + RestaurantData.Bills[i].OrderedBy);
                }
            }                    
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("the Bill has been saved successfully");
            Console.ResetColor();
            aa.Close();
        }
        public static void count(int a , string x, string y, DateTime Z)
        {
            employee_name[a] = x;
            employee_password[a] = y;
            date[a] = Z ;
        }
    }
}
