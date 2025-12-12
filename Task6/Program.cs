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
            if (DateTime.Now.DayOfYear < DateOfBirth.DayOfYear)
                age--;
            return age >= 18;
        }
    }

    public bool IsBirthDay
    {
        get
        {
            return DateTime.Now.Day == DateOfBirth.Day &&
                   DateTime.Now.Month == DateOfBirth.Month;
        }
    }

    public string SunSign
    {
        get
        {
            int day = DateOfBirth.Day;
            int month = DateOfBirth.Month;

            return month switch
            {
                1 => (day <= 19) ? "Capricorn" : "Aquarius",
                2 => (day <= 18) ? "Aquarius" : "Pisces",
                3 => (day <= 20) ? "Pisces" : "Aries",
                4 => (day <= 19) ? "Aries" : "Taurus",
                5 => (day <= 20) ? "Taurus" : "Gemini",
                6 => (day <= 20) ? "Gemini" : "Cancer",
                7 => (day <= 22) ? "Cancer" : "Leo",
                8 => (day <= 22) ? "Leo" : "Virgo",
                9 => (day <= 22) ? "Virgo" : "Libra",
                10 => (day <= 22) ? "Libra" : "Scorpio",
                11 => (day <= 21) ? "Scorpio" : "Sagittarius",
                12 => (day <= 21) ? "Sagittarius" : "Capricorn",
                _ => "Unknown"
            };
        }
    }

    public string ScreenName
    {
        get
        {
            // Format: first2 + last2 + MMDDYY
            string fn = FirstName.Length >= 2 ? FirstName.Substring(0, 2).ToLower() : FirstName.ToLower();
            string ln = LastName.Length >= 2 ? LastName.Substring(0, 2).ToLower() : LastName.ToLower();
            string date = DateOfBirth.ToString("MMddyy");

            return fn + ln + date;
        }
    }
}

class Employee : Person
{
    public double Salary { get; set; }

    public Employee(string fn, string ln, string email, DateTime dob, double salary)
        : base(fn, ln, email, dob)
    {
        Salary = salary;
    }
}

class HourlyEmployee : Person
{
    public double HoursWorked { get; set; }
    public double PayPerHour { get; set; }

    public double TotalPay => HoursWorked * PayPerHour;

    public HourlyEmployee(string fn, string ln, string email, DateTime dob,
                          double hoursWorked, double payPerHour)
        : base(fn, ln, email, dob)
    {
        HoursWorked = hoursWorked;
        PayPerHour = payPerHour;
    }
}

class PermanentEmployee : Person
{
    public double HRA { get; set; }
    public double DA { get; set; }
    public double Tax { get; set; }
    public double NetPay => (HRA + DA) - Tax;
    public double TotalPay => (HRA + DA);

    public PermanentEmployee(string fn, string ln, string email, DateTime dob,
                             double hra, double da, double tax)
        : base(fn, ln, email, dob)
    {
        HRA = hra;
        DA = da;
        Tax = tax;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Employee (Derived from Person) ===");
        Employee emp = new Employee("Hari", "Doe", "hari@example.com",
                                    new DateTime(1980, 5, 25), 50000);

        Console.WriteLine($"Is Adult: {emp.IsAdult}");
        Console.WriteLine($"Sun Sign: {emp.SunSign}");
        Console.WriteLine($"Is Birthday: {emp.IsBirthDay}");
        Console.WriteLine($"Screen Name: {emp.ScreenName}");
        Console.WriteLine($"Salary: {emp.Salary}");

        Console.WriteLine("\n=== Hourly Employee ===");
        HourlyEmployee hEmp = new HourlyEmployee("John", "Smith", "john@example.com",
                                                 new DateTime(1990, 10, 12),
                                                 40, 500);

        Console.WriteLine($"Hours Worked: {hEmp.HoursWorked}");
        Console.WriteLine($"Pay Per Hour: {hEmp.PayPerHour}");
        Console.WriteLine($"Total Pay: {hEmp.TotalPay}");

        Console.WriteLine("\n=== Permanent Employee ===");
        PermanentEmployee pEmp = new PermanentEmployee("Meera", "Sharma", "meera@example.com",
                                                       new DateTime(1992, 3, 5),
                                                       15000, 10000, 3000);

        Console.WriteLine($"HRA: {pEmp.HRA}");
        Console.WriteLine($"DA: {pEmp.DA}");
        Console.WriteLine($"Tax: {pEmp.Tax}");
        Console.WriteLine($"Total Pay: {pEmp.TotalPay}");
        Console.WriteLine($"Net Pay: {pEmp.NetPay}");
    }
}
