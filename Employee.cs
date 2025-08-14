using System;

class Person
{
    private string FirstName;
    private string LastName;
    private string EmailAddress;
    private DateTime DateOfBirth;

    public Person(string firstName, string lastName, string email, DateTime dob)
    {
        FirstName = firstName;
        LastName = lastName;
        EmailAddress = email;
        DateOfBirth = dob;
    }

    public bool IsAdult
    {
        get
        {
            int age = DateTime.Now.Year - DateOfBirth.Year;
            if (DateOfBirth > DateTime.Now.AddYears(-age)) age--;
            return age >= 18;
        }
    }

    public string SunSign
    {
        get
        {
            int day = DateOfBirth.Day;
            int month = DateOfBirth.Month;

            // Basic zodiac signs
            if ((month == 3 && day >= 21) || (month == 4 && day <= 19)) return "Aries";
            if ((month == 4 && day >= 20) || (month == 5 && day <= 20)) return "Taurus";
            if ((month == 5 && day >= 21) || (month == 6 && day <= 20)) return "Gemini";
            if ((month == 6 && day >= 21) || (month == 7 && day <= 22)) return "Cancer";
            if ((month == 7 && day >= 23) || (month == 8 && day <= 22)) return "Leo";
            if ((month == 8 && day >= 23) || (month == 9 && day <= 22)) return "Virgo";
            if ((month == 9 && day >= 23) || (month == 10 && day <= 22)) return "Libra";
            if ((month == 10 && day >= 23) || (month == 11 && day <= 21)) return "Scorpio";
            if ((month == 11 && day >= 22) || (month == 12 && day <= 21)) return "Sagittarius";
            if ((month == 12 && day >= 22) || (month == 1 && day <= 19)) return "Capricorn";
            if ((month == 1 && day >= 20) || (month == 2 && day <= 18)) return "Aquarius";
            return "Pisces";
        }
    }

    public bool IsBirthDay
    {
        get
        {
            return DateOfBirth.Day == DateTime.Now.Day && DateOfBirth.Month == DateTime.Now.Month;
        }
    }

    public string ScreenName
    {
        get
        {
            return $"{FirstName[0].ToString().ToLower()}{LastName.ToLower()}{DateOfBirth:MMddyyyy}";
        }
    }
}

class Employee : Person
{
    public double Salary { get; set; }

    public Employee(string firstName, string lastName, string email, DateTime dob, double salary)
        : base(firstName, lastName, email, dob)
    {
        Salary = salary;
    }
}

class Program
{
    static void Employee(string[] args)
    {
        Employee emp = new Employee("Hari", "Doe", "hari@example.com", new DateTime(1980, 5, 25), 50000.00);

        Console.WriteLine("Is Adult: " + emp.IsAdult);
        Console.WriteLine("Sun Sign: " + emp.SunSign);
        Console.WriteLine("Is Birthday: " + emp.IsBirthDay);
        Console.WriteLine("Screen Name: " + emp.ScreenName);
        Console.WriteLine("Salary: " + emp.Salary);
    }
}
