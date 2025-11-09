using System;

public class BirthdayRule : IGreetingRule
{
  public bool IsMatch(GreetingContext context)
{

    bool monthMatch = context.CurrentMonth == context.BirthMonth;

    bool dayMatch = context.CurrentDay == context.BirthDay;

    return monthMatch && dayMatch;
}
  public string GetGreeting(GreetingContext context)
    => $"Happy Birthday, {context.UserName}! Wishing you a fantastic day!";
}