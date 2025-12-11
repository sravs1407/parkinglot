namespace App
{

    public static class Constants
    {
        // App Title
        public const string AppTitle = "=== Employee Management System ===";

        // Menu Options
        public const string ChooseOperation = "\nChoose an operation:";
        public const string OptionCreate = "1. Create Employee";
        public const string OptionRead = "2. Read Employee Details";
        public const string OptionUpdate = "3. Update Employee";
        public const string OptionDelete = "4. Delete Employee";
        public const string OptionListAll = "5. List All Employees";
        public const string OptionExit = "0. Exit";

        // Prompts
        public const string EnterChoice = "Enter choice: ";
        public const string EnterEmployeeId = "Enter Employee ID: ";
        public const string EnterEmployeeName = "Enter Employee Name: ";
        public const string EnterEmployeeSalary = "Enter Employee Salary: ";
        public const string EnterNewEmployeeName = "Enter new Name: ";
        public const string EnterNewEmployeeSalary = "Enter new Salary: ";
        public const string EnterEmployeeIdToView = "Enter Employee ID to view details: ";
        public const string EnterEmployeeIdToUpdate = "Enter Employee ID to update: ";
        public const string EnterEmployeeIdToDelete = "Enter Employee ID to delete: ";

        // Messages
        public const string InvalidChoice = "Invalid choice! Try again.";
        public const string EmployeeAdded = "Employee added successfully!";
        public const string EmployeeNotFound = "Employee not found!";
        public const string EmployeeUpdated = "Employee updated successfully!";
        public const string EmployeeDeleted = "Employee deleted successfully!";
        public const string NoEmployeesFound = "No employees found.";
        public const string EmployeeListHeader = "\n--- Employee List ---";
    }
}
