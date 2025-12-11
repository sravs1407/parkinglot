using System;
using System.Collections.Generic;

namespace App
{
    // Base Operation class
    public abstract class Operation
    {
        public abstract void Perform(List<Employee> employees);
    }

    // CREATE
    public class CreateEmployeeOperation : Operation
    {
        public override void Perform(List<Employee> employees)
        {
            Console.Write(Constants.EnterEmployeeId);
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write(Constants.EnterEmployeeName);
            string? name = Console.ReadLine();

            Console.Write(Constants.EnterEmployeeSalary);
            double salary = Convert.ToDouble(Console.ReadLine());

            employees.Add(new Employee { Id = id, Name = name, Salary = salary });
            Console.WriteLine(Constants.EmployeeAdded);
        }
    }

    // READ
    public class ReadEmployeeOperation : Operation
    {
        public override void Perform(List<Employee> employees)
        {
            Console.Write(Constants.EnterEmployeeIdToView);
            int id = Convert.ToInt32(Console.ReadLine());

            var emp = employees.Find(e => e.Id == id);

            if (emp == null)
            {
                Console.WriteLine(Constants.EmployeeNotFound);
                return;
            }

            Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Salary: {emp.Salary}");
        }
    }

    // UPDATE
    public class UpdateEmployeeOperation : Operation
    {
        public override void Perform(List<Employee> employees)
        {
            Console.Write(Constants.EnterEmployeeIdToUpdate);
            int id = Convert.ToInt32(Console.ReadLine());

            var emp = employees.Find(e => e.Id == id);
            if (emp == null)
            {
                Console.WriteLine(Constants.EmployeeNotFound);
                return;
            }

            Console.Write(Constants.EnterNewEmployeeName);
            emp.Name = Console.ReadLine();

            Console.Write(Constants.EnterNewEmployeeSalary);
            emp.Salary = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine(Constants.EmployeeUpdated);
        }
    }

    // DELETE
    public class DeleteEmployeeOperation : Operation
    {
        public override void Perform(List<Employee> employees)
        {
            Console.Write(Constants.EnterEmployeeIdToDelete);
            int id = Convert.ToInt32(Console.ReadLine());

            var emp = employees.Find(e => e.Id == id);
            if (emp == null)
            {
                Console.WriteLine(Constants.EmployeeNotFound);
                return;
            }

            employees.Remove(emp);
            Console.WriteLine(Constants.EmployeeDeleted);
        }
    }

    // LIST ALL
    public class ListAllEmployeesOperation : Operation
    {
        public override void Perform(List<Employee> employees)
        {
            if (employees.Count == 0)
            {
                Console.WriteLine(Constants.NoEmployeesFound);
                return;
            }

            Console.WriteLine(Constants.EmployeeListHeader);
            foreach (var emp in employees)
            {
                Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Salary: {emp.Salary}");
            }
        }
    }

    // FACTORY
    public static class OperationFactory
    {
        public static Operation? GetOperation(int choice)
        {
            return choice switch
            {
                1 => new CreateEmployeeOperation(),
                2 => new ReadEmployeeOperation(),
                3 => new UpdateEmployeeOperation(),
                4 => new DeleteEmployeeOperation(),
                5 => new ListAllEmployeesOperation(),
                _ => null
            };
        }
    }
}
