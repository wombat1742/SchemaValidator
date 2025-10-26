using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.RegularExpressions;
using SchemaValidator.Rules;
namespace SchemaValidator.Parser
{
	class MatchesFactory : IRuleFactory
	{
		public MatchesFactory() { }
		public IRule CreateRule(string matchedString) // regexp: matches \.*\
		{
			string pattern = Regex.Match(matchedString, @"\\.*\\").Value;
			pattern = pattern.Substring(1, pattern.Length - 1);
			return new Matches(pattern);
		}
	}
}
