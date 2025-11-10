using System;

// 2. Define the Greeting Rule Interface
public interface IGreetingRule
{
  bool IsMatch (GreetingContext context);
  string GetGreeting (GreetingContext context); 
}











