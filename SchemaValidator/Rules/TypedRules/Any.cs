using SchemaValidator.Types;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchemaValidator.Rules
{
	class Any<T> : IRule<IEnumerable<T>>
	{
		public IEnumerable<T> values { get; set; }
		public IRule<T> Rule;
		public Any() { }
		public Any(IRule<T> rule)
		{
			Rule = rule;
		}
		
		public bool Check(IEnumerable<T> values)
		{
			return values.Any((T item) => Rule.Check(item));
		}
	}
}
