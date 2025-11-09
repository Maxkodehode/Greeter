using System;

public class MorningRule : IGreetingRule
{
  public bool IsMatch(GreetingContext context)
    => context.HourOfDay >= 5 && context.HourOfDay < 12;

  public string GetGreeting(GreetingContext context)
    => $"Good morning, {context.UserName}!";
}