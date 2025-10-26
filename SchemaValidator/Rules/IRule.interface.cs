using SchemaValidator.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchemaValidator.Rules
{
	interface IRule 
	{

	}
	interface IRule<T>: IRule
	{

		Type GetRuleType()
		{
			return typeof(T);
		}
		bool Check(T  value);
	}

}
