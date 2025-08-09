using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_3_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> usernames = new List<string>();
           
            Console.WriteLine("Enter 5 usernames:");
           
            for (int i = 0; i < 5; i++) 
                usernames.Add(Console.ReadLine());

            Console.Write("Enter character to search: ");
            char ch = Console.ReadLine().ToLower()[0];

            Console.WriteLine("\nMatched Usernames:");
           
            foreach (string user in usernames)
            {
                if (user.ToLower().Contains(ch)) Console.WriteLine(user);
            }
        }
    }
}
