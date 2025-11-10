using System;
using System.Collections.Generic;
using System.Linq;


public class Program
{
  public static void Main(string[] args)
  {

// 1. Gather User Context
    Console.Write("Please enter your name: ");
    string? userName = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(userName))
    {
      userName = "Guest";
    }

// Gather User Birthday
    Console.Write("Please enter your birth month (1-12): ");
    if (!int.TryParse(Console.ReadLine(), out int birthMonth) || birthMonth < 1 || birthMonth > 12)
    {

      Console.WriteLine("Invalid month entered. Defaulting to 1 (January).");
      birthMonth = 1;
    }

    Console.Write("Please enter your birth day (1-31): ");
    if (!int.TryParse(Console.ReadLine(), out int birthDay) || birthDay < 1 || birthDay > 31)
    {
      Console.WriteLine("Invalid day entered. Defaulting to 1.");
      birthDay = 1;
    }
    // 2. Gather System Context (Time)
    DateTime now = DateTime.Now;

    var context = new GreetingContext(
        UserName: userName,
        HourOfDay: now.Hour,
        Day: now.DayOfWeek,
        CurrentMonth: now.Month,
        CurrentDay: now.Day,
        BirthMonth: birthMonth,
        BirthDay: birthDay
    ); 

        
        var rules = new List<IGreetingRule>
        {
           new BirthdayRule(), 
            new FridayEveningRule(), 
            new NightRule(),
            new MorningRule(),
            new AfternoonRule(),
            new EveningRule(),
            new DefaultGreetingRule()
        };

        var engine = new GreetingRuleEngine(rules);

        // 4. Run the Engine
        string customizedGreeting = engine.GetGreeting(context);

// Display result
        Console.WriteLine("\n-------------------------");
        Console.WriteLine($"Current Time: {now.ToShortTimeString()} ({now.DayOfWeek}), {now.Day} of {now.ToString("MMMM")}");
        Console.WriteLine($"Greeting: **{customizedGreeting}**");
        Console.WriteLine("-------------------------\n");
    }
}