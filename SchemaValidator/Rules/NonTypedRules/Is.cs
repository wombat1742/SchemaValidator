using SchemaValidator.Types;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SchemaValidator.Rules
{

	class Is:  IRule<Dictionary<string, object>> 
	{
		public Dictionary<string, IRule> Rules { get; set; }
		public Is() { }
		public Is(Dictionary<string, IRule> rules)
		{
			Rules = rules;
		}

		public bool Check(Dictionary<string, object> obj)
		{
			return Rules.All(pair =>
			{
				var (field, rule) = pair;

				if (!obj.ContainsKey(field))
				{
					return false;
				}

				object value = obj[field];

				// Get the actual type of the rule interface (IRule<T>)
				Type ruleInterfaceType = rule
											.GetType()
											.GetInterfaces()
											.FirstOrDefault(i => i.IsGenericType &&
												i.GetGenericTypeDefinition() == typeof(IRule<>));

				if (ruleInterfaceType == null)
				{
					throw new InvalidOperationException($"Rule for field '{field}' doesn't implement IRule<T>");
				}
				Type valueType = ruleInterfaceType.GetGenericArguments()[0];

				if (!valueType.IsInstanceOfType(value))
				{
					return false;
				}
				MethodInfo validateMethod = ruleInterfaceType.GetMethod("Check");
				return (bool)validateMethod.Invoke(rule, new[] { value });
			});
		}
	}
}
