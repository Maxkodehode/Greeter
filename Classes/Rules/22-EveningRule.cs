using System;

public class EveningRule : IGreetingRule
{
  public bool IsMatch(GreetingContext context)
    => context.HourOfDay >= 18 && context.HourOfDay <= 23;

  public string GetGreeting(GreetingContext context)
    => $"Good evening, {context.UserName}!";
}