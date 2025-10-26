using SchemaValidator.Rules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchemaValidator
{

	class Validator
	{
		List<IRule> rules;

		public bool Validate(Dictionary<string, object> keyValuePairs)
		{
			return false;
		}
	}
	class ValidatorFactory
	{
		Validator validator;
		public ValidatorFactory()
		{
			validator = new Validator();
		}
		ValidatorFactory AddRule()
		{
			return this;
		}
		public Validator Build()
		{
			return validator;
		}
	}

}
