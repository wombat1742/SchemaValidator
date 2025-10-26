using SchemaValidator.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchemaValidator.Rules
{
	class And<T>: IRule<T>
	{
		public IRule<T> Left;
		public IRule<T> Right;

		public And() { }

		public bool Check(T item) 
		{
			
			return Left.Check(item) && Right.Check(item);

		}
	}
}
	