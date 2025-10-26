using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SchemaValidator.Types;

namespace SchemaValidator.Rules
{
	class GreaterThan: IRule<decimal>
	{
		decimal Min;
		bool Strict;
		public decimal Value { get; set; }
		public GreaterThan(decimal min, bool strict) 
		{
			Min = min;
			Strict = strict;
		}

		public bool Check(decimal Value)
		{

			return Value > Min |
				   (Value == Min & !Strict);
		}
	}
}
