using System.Collections.Generic;
using System.Linq;
public class GreetingRuleEngine
{
  
    private readonly List<IGreetingRule> _rules;

// 3. Initialize the Engine with Rules
  public GreetingRuleEngine(IEnumerable<IGreetingRule> rules)
  {
    _rules = rules.ToList();
  }
// 4. Execute the Engine to Get the Appropriate Greeting
    public string GetGreeting(GreetingContext context)
    {
        foreach (var rule in _rules)
        {
            if (rule.IsMatch(context))
            {
                return rule.GetGreeting(context);
            }
        }
        return $"Hello, there {context.UserName}. Hope you are well!"; 
    }
}