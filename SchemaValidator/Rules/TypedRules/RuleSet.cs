using SchemaValidator.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchemaValidator.Rules
{
	class RuleSet<T>: IRule<T>
	{
		List<IRule<T>> Rules;
		public T Value { get; set; }
		public RuleSet() { }
		public RuleSet(List<IRule<T>> rules) 
		{
			Rules = rules;
		}
		public bool Check(T value)
		{

			return Rules.Any(rule => rule.Check(value));
		}
	}
}
