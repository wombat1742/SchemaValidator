using SchemaValidator.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchemaValidator.Rules
{
	class Not<T>: IRule<T>
	{
		IRule<T> Rule;
		public Not() { }

		public Not(IRule<T> rule)
		{
			Rule = rule;
		}
		public bool Check(T value) 
		{
			return !Rule.Check(value);
		}
	}
}
