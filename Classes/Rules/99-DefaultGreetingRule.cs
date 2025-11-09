using System;

public class DefaultGreetingRule : IGreetingRule
{
  public bool IsMatch(GreetingContext context)
    => true;

  public string GetGreeting(GreetingContext context)
    => $"Hello, {context.UserName}!";
}