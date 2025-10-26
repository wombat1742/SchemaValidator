using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SchemaValidator.Rules;
namespace SchemaValidator.Parser
{
	class Parser
	{
		public ParserRegistry Registry;
		public Parser() { }

		IRule GetValidator()
		{
			return new Is();
		}

	}
}
