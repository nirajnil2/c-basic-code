using System;

class Program
{
    static void Main()
    {
        Employee emp = new Employee("Alice", 50000);
        emp.DisplayInfo();
        Console.WriteLine($"Bonus: {emp.CalculateBonus():C}\n");

        Manager mgr = new Manager("Bob", 70000, "HR");
        mgr.DisplayInfo();
        Console.WriteLine($"Bonus: {mgr.CalculateBonus():C}\n");

        Executive exe = new Executive("Charlie", 100000, 1000);
        exe.DisplayInfo();
        Console.WriteLine($"Bonus: {exe.CalculateBonus():C}\n");
    }
}





