using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SchemaValidator.Rules;

namespace SchemaValidator.Parser
{
	class BetweenFactory: IRuleFactory
	{
		public BetweenFactory() { }
		public IRule CreateRule(string matchedString) // regexp: between (\d\.\d+\.\.\d\.\d+)
		{
			matchedString = matchedString.Split(" ")[1].Trim();
			var parts = matchedString.Split("..").Select(p => Convert.ToDecimal(p)).ToList();
			return new Between(parts[0], parts[1]);
		}
	}
	
}
