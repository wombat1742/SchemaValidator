using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SchemaValidator.Rules;

namespace SchemaValidator.Types
{
	struct RulePair<T, K>
	{
		public IRule<T> Left;
		public IRule<K> Right;
	}
}
