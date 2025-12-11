using System;
using System.Collections.Generic;

namespace App
{
    class Program
    {
        static List<Employee> employees = new List<Employee>();

        static void Main(string[] args)
        {
            Console.WriteLine(Constants.AppTitle);

            while (true)
            {
                Console.WriteLine(Constants.ChooseOperation);
                Console.WriteLine(Constants.OptionCreate);
                Console.WriteLine(Constants.OptionRead);
                Console.WriteLine(Constants.OptionUpdate);
                Console.WriteLine(Constants.OptionDelete);
                Console.WriteLine(Constants.OptionListAll);
                Console.WriteLine(Constants.OptionExit);

                Console.Write(Constants.EnterChoice);
                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 0) break;

                Operation? op = OperationFactory.GetOperation(choice);

                if (op == null)
                {
                    Console.WriteLine(Constants.InvalidChoice);
                }
                else
                {
                    op.Perform(employees);
                }
            }
        }
    }



}