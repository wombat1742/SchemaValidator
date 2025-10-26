using SchemaValidator.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchemaValidator.Rules
{
	class LessThan: IRule, IRule<decimal>
	{
		decimal Max;
		bool Strict;

		public LessThan(decimal max, bool strict)
		{
			Max = max;
			Strict = strict;
		}

		public bool Check(decimal value)
		{
			return value  < Max | (value == Max & !Strict);
		}
	}
}
