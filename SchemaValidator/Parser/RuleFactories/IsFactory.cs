using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using SchemaValidator.Rules;
namespace SchemaValidator.Parser
{
	class IsFactory: IRuleFactory
	{
		public IRule CreateRule(string matchedString)
		{
			return new Is();
		}
	}
}
