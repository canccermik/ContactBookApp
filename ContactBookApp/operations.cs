using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactBookApp
{
    internal class operations

    {
        // We defined the limit. And we can use it to check if the list is full.
        internal static String[] names = new string[50];
        internal static String[] Pnumbers = new String[50];

        // This method adds a name after validating it.
        internal static String nameadder()
        {
            Console.Clear();
            Boolean a = true;
            String fullName = ""; // Declare fullName outside the loop
            while (a)
            {
                Console.WriteLine("Please enter your full name.");
                fullName = Console.ReadLine();

                if (fullName.Length > 50)
                {
                    Console.WriteLine("Name must be 50 characters or less.");
                    WaitAndClear();
                }
                else if (fullName.Any(char.IsDigit)) // Rakam kontrolü
                {
                    Console.WriteLine("Name must not contain numbers.");
                    WaitAndClear();
                }
                else if (string.IsNullOrWhiteSpace(fullName))
                {
                    Console.WriteLine("Name cannot be empty.");
                    WaitAndClear();
                }
                else
                {
                    Console.WriteLine("Name added successfully.");
                    Console.WriteLine("Your name is: " + fullName);
                    Console.WriteLine("***********************************************");
                    Console.WriteLine("You can continue with your phone number now...");
                    Thread.Sleep(4000);
                    Console.Clear();
                    a = false; // Exit the loop if the name is valid
                }

            }
            return fullName;
        }


        // This method adds a phone number after validating it.
        internal static String phoneAdder()
        {
            Console.Clear();    
            // Phone number validation
            // Declare phoneNumber outside the loop to avoid scope issues
            String phoneNumber = "";
            bool a = true;
            while (a)
            {
                Console.WriteLine("Please enter your phone number.");
                phoneNumber = Console.ReadLine();
                if (string.IsNullOrEmpty(phoneNumber))
                {
                    Console.WriteLine("Phone number cannot be empty.");
                    WaitAndClear();
                    continue;
                }
                if (phoneNumber.Length != 10)
                {
                    Console.WriteLine("Phone number must be exactly 10 digits long.");
                    WaitAndClear();
                }
                else if (!phoneNumber.All(char.IsDigit))
                {
                    Console.WriteLine("Phone number must contain only digits.");
                    WaitAndClear();
                }
                else
                {
                    Console.WriteLine("Phone number added successfully.");
                    Thread.Sleep(5000);
                    Console.Clear();
                    a = false; // Exit the loop if the phone number is valid
                }
            }
            return phoneNumber;
        }


        // This method waits for 5 seconds and then clears the console.
        internal static void WaitAndClear()
        {
            Thread.Sleep(5000);
            Console.Clear();
        }


        // This method displays the list of contacts.
        internal static void viewList()
        {
            Console.Clear();
            for (int i = 0; i < names.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(names[i]))
                {
                    Console.WriteLine($"{i + 1}. Place is Empty");
                }
                else
                {
                    Console.WriteLine($"{i + 1}. Name: {names[i]}, Phone: {Pnumbers[i]}");
                }
                Thread.Sleep(6000);
            }
        }



        // This method searches for a contact by name, ignoring spaces and case.
        internal static void searchContact()
        {
            Console.Clear();
            Console.WriteLine("Please enter the name you want to search for:");
            string searchName = Console.ReadLine();

            // normalize the search term once
            string target = Normalize(searchName);

            bool found = false;

            // if you track 'count', prefer: for (int i = 0; i < count; i++)
            for (int i = 0; i < names.Length; i++)
            {
                if (names[i] == null) continue;

                // compare normalized forms (ignores spaces + case)
                if (Normalize(names[i]) == target)
                {
                    Console.WriteLine($"Found: {names[i]}, Phone: {Pnumbers[i]}");
                    found = true;
                    // remove 'break' if you want to list all matches
                    break;
                }
            }

            if (!found)
                Console.WriteLine("Contact not found.");
        }


        // This removes all whitespace and lowercases for case-insensitive compare
        // Helper method to normalize strings for searchContact
        private static string Normalize(string s)
        {
            if (s == null) return string.Empty;
            // remove ALL whitespace characters, not just spaces
            var chars = s.Where(c => !char.IsWhiteSpace(c));
            return new string(chars.ToArray()).ToLowerInvariant();
        }


        // This method exits the application with a goodbye message.
        internal static void exit()
        {
            Console.Clear();    
            Console.WriteLine("Exiting the application. Goodbye!");
            Thread.Sleep(2000);
            Environment.Exit(0);
        }



    }
}
