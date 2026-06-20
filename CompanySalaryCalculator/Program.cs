using System;
using System.Collections.Generic;
using System.Linq;

namespace CompanySalaryCalculator;

// კომპანიის კლასი
public class Company
{
    // პარამეტრი: true = ადგილობრივი, false = უცხოური
    public bool IsLocal { get; set; }

    public Company(bool isLocal)
    {
        IsLocal = isLocal;
    }

    // მეთოდი, რომელიც ითვლის ბიუჯეტში გადასახდელ თანხას
    public double CalculateTax(double totalSalary)
    {
        if (IsLocal)
        {
            return totalSalary * 0.18; // ადგილობრივი - 18%
        }
        else
        {
            return totalSalary * 0.05; // უცხოური - 5%
        }
    }
}

// თანამშრომლის კლასი
public class Employee
{
    // პარამეტრები
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public string Position { get; set; }
    public int[] WeeklyHours { get; set; } // კვირის განმავლობაში ნამუშევარი საათები

    public Employee(string firstName, string lastName, int age, string position, int[] weeklyHours)
    {
        FirstName = firstName;
        LastName = lastName;
        Age = age;
        Position = position;
        WeeklyHours = weeklyHours;
    }

    // მეთოდი, რომელიც დათვლის კვირის განმავლობაში თანამშრომლის ხელფასს
    public double CalculateWeeklySalary()
    {
           
           
        double baseRate = Position.ToLower() switch
        {
            "მენეჯერი" => 40,
            "დეველოპერი" => 30,
            "ტესტერი" => 20,
            _ => 10 // სხვა ნებისმიერი
        };
        if (WeeklyHours.Length == 0)
            return 0;

        double weeklySalary = 0;

        // Treat indices 0.. as days; indices 5 and 6 (if present) are weekend and get 1.2 multiplier
        for (int i = 0; i < WeeklyHours.Length; i++)
        {
            int hours = WeeklyHours[i];
            double dayMultiplier = (i == 5 || i == 6) ? 1.2 : 1.0;

            if (hours <= 8)
            {
                weeklySalary += baseRate * hours * dayMultiplier;
            }
            else
            {
                // first 8 hours at base rate, overtime hours at (baseRate + 5) per hour
                int overtime = hours - 8;
                weeklySalary += baseRate * 8 * dayMultiplier;
                weeklySalary += (baseRate + 5) * overtime * dayMultiplier;
            }
        }

        int totalHours = WeeklyHours.Sum();
        // If total weekly hours exceed 50, add a 20% bonus to the weekly salary
        if (totalHours > 50)
        {
            weeklySalary += weeklySalary * 0.20;
        }

        return weeklySalary;
    }
}

class Program
{
    static void Main()
    {
        var employees = new List<Employee>
        {
            new Employee("გიორგი", "მღვდლიშვილი", 24, "მენეჯერი", new[] { 8, 9, 3, 2, 21, 5, 2, 3 }),
            new Employee("maradona", "pele", 23, "მენეჯერი", new[] { 9, 9, 8, 8, 8, 8, 0 })
        };

        // Print each employee's weekly salary
        foreach (var e in employees)
        {
            Console.WriteLine($"{e.FirstName} {e.LastName} ({e.Position}) - Weekly Salary: {e.CalculateWeeklySalary():0.00}");
        }
        double totalSalary = employees.Sum(e => e.CalculateWeeklySalary());
        Company localCompany=new Company(true);
        Company foreignCompany=new Company(false);
        
        double priceForLocalCompany=localCompany.CalculateTax(totalSalary);
        double priceForForeignCompany=foreignCompany.CalculateTax(totalSalary);
        Console.WriteLine($"salary for local Company {priceForLocalCompany}");
        Console.WriteLine($"salary for foreign Company {priceForForeignCompany}");
        
        
        
        
        
    }

}