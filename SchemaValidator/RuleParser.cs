using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchemaValidator
{
	class RuleParserException : Exception 
	{

		public RuleParserException(string message) : base("parse error: " + message)
		{ }

	}

	internal static class RuleParser
	{
		public static Validator parse()
		{
			var factory = new ValidatorFactory();
			return factory.Build();
		}


	}
}
