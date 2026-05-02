using res_user;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp212
{
    internal class Report : Manager
    {
     
        public Report(string username, string password) : base(username, password)
        {
        }
        public override string GetRole()
        {
            return "Report";
        }
        public override void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Report Menu ---");
                Console.WriteLine("1. View all reports");
                Console.WriteLine("2. Logout");
                Console.WriteLine("Enter your choice: ");
                string ask = Console.ReadLine();

                switch (ask)
                {
                    case "1":
                        View_all_reports();
                        print_report();
                        break;
                    case "2":
                        Console.WriteLine("Logging out...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        break;

                }
            }
        }
        public static void View_all_reports()
        {
            string file_path = "Bills.txt";
            foreach ( string read  in File.ReadLines (file_path))
            {
                     
              if (file_path != null)
              {

                string[] text = read.Split (' ');
                RestaurantData.Bills.Add (new Bill(text[3], int.Parse(text[6]), decimal.Parse(text[9]), text[12]));

              }
              else
              {
                  return;
              }
                         
            }
        }
        public static void print_report()
        {
            for (int j = 0; j < RestaurantData.Bills.Count; j++)
            {
                if (RestaurantData.Bills[j] != null)
                {
                    Console.WriteLine($" name :  {RestaurantData.Bills[j].MealName} x{RestaurantData.Bills[j].Quantity} " +
                    $"Total: ${RestaurantData.Bills[j].Total} (Ordered by: {RestaurantData.Bills[j].OrderedBy})");
                }
            }
        }
    }
}
