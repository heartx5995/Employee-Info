//CREATE AVAILABLE (GENERATE NEW ENTRY)
//INC PROMOTION AND HIRING SYS (TO CREATE)

using System;
using System.Collections.Generic;

namespace employeeInfo
{
    internal class Program
    {
        static List<string> empName = new List<string>();
        static List<string> empGender = new List<string>();
        static List<long> empCNum = new List<long>();
        static List<string> empIDNum = new List<string>();
        static List<double> empSalary = new List<double>();

        static void Main(string[] args)
        {
            Console.WriteLine("EMPLOYEE INFORMATION");
            Console.WriteLine("\n===============\n");
            PopulateData();

            Console.WriteLine("EMPLOYEE RECORDS");
            for (int i = 0; i < empName.Count; i++)
            {
                Console.Write("\n");
                Console.WriteLine($"Name     : {empName[i]}");
                Console.WriteLine($"Gender   : {empGender[i]}");
                Console.WriteLine($"Contact  : {empCNum[i]}");
                Console.WriteLine($"ID Num   : {empIDNum[i]}");
                Console.WriteLine($"Salary   : PHP {empSalary[i]}");
            }

            //CREATE NEW ENTRY (WILL ADD FULL OPERATIONAL SUITE IN THE FUTURE)
            Console.Write("\nWould you like to add a new entry? (y/n): ");
            string choice = Console.ReadLine();

            if (choice.ToLower() == "y")
            {
                AddNewEntry();
                
                Console.Write("\nEntry successfully added!");

            }
            else if (choice.ToLower() == "n")
            {
                Console.WriteLine("\nNo new entry added. Program finished.");
            }
            else
            {
                Console.WriteLine("Input not recognized.");
            }
        }

        static void AddNewEntry()
        {
            Console.WriteLine("\nADD NEW ENTRY");

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Gender (M/F): ");
            string gender = Console.ReadLine().ToUpper();

            Console.Write("Enter Contact Number (digits only): ");
            long cnum = long.Parse(Console.ReadLine());

            Console.Write("Enter Employee ID Number: ");
            string idnum = Console.ReadLine();

            Console.Write("Enter Salary: ");
            double salary = double.Parse(Console.ReadLine());

            empName.Add(name);
            empGender.Add(gender);
            empCNum.Add(cnum);
            empIDNum.Add(idnum);
            empSalary.Add(salary);
        }

        static void PopulateData()
        {
            empName.Add("Albert MINTZLAF");
            empName.Add("Dorothy COOPER");

            empGender.Add("M");
            empGender.Add("F");

            empCNum.Add(63999954391);
            empCNum.Add(63989834224);

            empIDNum.Add("JGW1-3418-MC");
            empIDNum.Add("XGW5-3110-DC");

            empSalary.Add(120050.99);
            empSalary.Add(182967.00);
        }
    }
}
