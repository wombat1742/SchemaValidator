using SchemaValidator.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchemaValidator.Rules
{
	class Or<T>: IRule<T>
	{
		IRule<T> Left;
		IRule<T> Right;

		public Or() { }
		public bool Check(T item)
		{
			return Left.Check(item) || Right.Check(item);
		}
	}
}
