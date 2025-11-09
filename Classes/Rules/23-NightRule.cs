using System;

public class NightRule : IGreetingRule
{
  public bool IsMatch(GreetingContext context)
    => context.HourOfDay >= 0 && context.HourOfDay < 5;

  public string GetGreeting(GreetingContext context)
    => $"Good night, {context.UserName}!";
}