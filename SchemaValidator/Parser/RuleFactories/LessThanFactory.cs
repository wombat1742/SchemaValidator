using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


using SchemaValidator.Rules;
namespace SchemaValidator.Parser
{
	internal class LessThanFactory: IRuleFactory
	{
		public LessThanFactory() { }
		public IRule CreateRule(string matchedString) // regexp: >=? \d+\.\d+
		{
			bool Strict = matchedString.StartsWith("<=");
			decimal value = Convert.ToDecimal(Regex.Match(matchedString, @"\d+\.\d+").Value);
			return new GreaterThan(value, Strict);
		}
	}
}
