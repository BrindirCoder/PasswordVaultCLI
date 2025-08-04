using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace PasswordVault
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "PasswordVault";
            bool isRuning = true;

            while (isRuning)
            {
            Console.WriteLine("==== Password Vault ====");
            Console.WriteLine("");

            Console.WriteLine($"1. Add New Entry\n2. View Entries\n3. Delete Entry\n4. Exit\n");
            Console.WriteLine("Enter your choice:");
            int choice = Convert.ToInt32(Console.ReadLine());

                    if (choice == 1)
                    {
                    Console.WriteLine("Website Name ");
                    string websiteName = Console.ReadLine();
                    Console.WriteLine("User Name ");
                    string userName = Console.ReadLine();
                    Console.WriteLine("Password");
                    string  password = Console.ReadLine();


                    byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

                    string encodedPassword = Convert.ToBase64String(passwordBytes);

                    string entry = $"{websiteName} | {userName} | {encodedPassword}";

                    File.AppendAllText("vault.txt", entry + Environment.NewLine);

                    Console.WriteLine("\n Entry saved successfully!\n");
                }
                else if (choice == 2)
                    {
                         if (!File.Exists("vault.txt"))
                    {
                        Console.WriteLine("No entries found");
                    }else
                    {
                        string[] entries = File.ReadAllLines("vault.txt");

                        foreach (string line in entries)
                        {
                            string[] parts = line.Split('|');
                            string encodedPassword = parts[2].Trim();
                            byte[] decodedBytes = Convert.FromBase64String(encodedPassword);
                            string decodedPassword = Encoding.UTF8.GetString(decodedBytes);

                            Console.WriteLine($"Website : {parts[0].Trim()}");
                            Console.WriteLine($"Username: {parts[1].Trim()}");
                            Console.WriteLine($"Password: {decodedPassword}");
                            Console.WriteLine("-----------------------------");

                        }

                    }

                }
                    else if (choice == 3)
                    {
                    
                        if (!File.Exists("vault.txt"))
                    {
                       
                        Console.WriteLine("No entries to delete");

                    }else
                    {
                        List<string> entries = File.ReadAllLines("vault.txt").ToList();
                        for (int i = 0; i < entries.Count; i++)
                        {
                            Console.WriteLine($"[{i + 1}] {entries[i]}");
                        }

                        Console.WriteLine("Enter the number of the entry to delete:");
                        int deleteIndex = Convert.ToInt32(Console.ReadLine()) - 1;

                        if (deleteIndex >= 0 && deleteIndex < entries.Count)
                        {
                            Console.WriteLine($"Are you sure you want to delete entry [{deleteIndex + 1}]? (y/n)");
                            string confirm = Console.ReadLine().ToLower();
                            if (confirm == "y")
                            {
                                entries.RemoveAt(deleteIndex);
                                File.WriteAllLines("vault.txt", entries);
                                Console.WriteLine("Entry deleted successfully.");

                            }else 
                            {

                                Console.WriteLine("Deletion canceled. No entry deleted.");
                            }

                        }
                    }

                }
                    else if (choice == 4)
                    {
                        isRuning = false;

                    }else {

                    Console.WriteLine("Invalid choice, please enter a number between 1 and 4.");
                }

                }

                Console.ReadLine();
            

        }
    }
}

