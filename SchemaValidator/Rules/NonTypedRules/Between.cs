using SchemaValidator.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Types = SchemaValidator.Types;
namespace SchemaValidator.Rules
{

	class Between: IRule<decimal>
	{
		public Types.Range Range { get; set; }

		public Between(decimal Min, decimal Max)
		{
			Range = new Types.Range
			{
				Start = Min,
				End = Max
			};
		}
		public bool Check(decimal Value)
		{
			return Range.Start <= Value && Range.End >= Value;
		}
	}
}
