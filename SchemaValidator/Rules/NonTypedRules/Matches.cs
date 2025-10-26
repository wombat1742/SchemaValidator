using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using SchemaValidator.Types;
namespace SchemaValidator.Rules
{
	class Matches: IRule, IRule<string>
	{

		public string Pattern;
		
		public Matches() { }
		public Matches(string pattern)
		{
			Pattern = pattern;
		}

		public bool Check(string value)
		{
			return Regex.IsMatch(value.ToString(), Pattern);
		}
	}
}
