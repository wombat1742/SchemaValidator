using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SchemaValidator.Types;
namespace SchemaValidator.Rules
{
	class Every<T>: IRule<IEnumerable<T>>
	{
		public IEnumerable<T> Value { get; set; }
		public IRule<T> Rule;
		public Every(IRule<T> rule)
		{
			Rule = rule;
		}
		public bool Check(IEnumerable<T> values)
		{
			return Value.All(item => Rule.Check(item));
		}
	}
}
