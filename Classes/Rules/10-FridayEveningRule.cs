using System;

public class FridayEveningRule : IGreetingRule
{
  public bool IsMatch(GreetingContext context) => context.Day == DayOfWeek.Friday && context.HourOfDay >= 16;
  public string GetGreeting(GreetingContext context) => $"Have a nice weekend, {context.UserName}! Are you ready to disconnect?";
}