using System;

public class AfternoonRule : IGreetingRule
{
  public bool IsMatch(GreetingContext context)
    => context.HourOfDay >= 12 && context.HourOfDay < 18;

  public string GetGreeting(GreetingContext context)
    => $"Good afternoon, {context.UserName}!";
}