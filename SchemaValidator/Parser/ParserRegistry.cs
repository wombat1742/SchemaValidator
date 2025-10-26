using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SchemaValidator.Rules;
namespace SchemaValidator.Parser
{
	class ParserRegistry
	{
		/**
		 * i use only US number pattern without separators because i hate any other.
		 * may be i'll add separators later, or number format factory later.
		 */
		private static string NumberPattern = @"-?\d+(\.\d+)?"; 

		//TODO: make accessors instead public usage
		public Dictionary<string, IRuleFactory> _ruleFactories = new Dictionary<string, IRuleFactory>();
		public Dictionary<string, ITypedRuleFactory> _typedRuleFactories = new Dictionary<string, ITypedRuleFactory>();
		public Dictionary<string, Type> _types = new Dictionary<string, Type>();

		public ParserRegistry() {
			//maybe i should make it automatically
			RegisterRule(@$">=?\w*?{NumberPattern}", new GreaterThanFactory());
			RegisterRule(@$"<=?\w*?{NumberPattern}", new LessThanFactory());
			RegisterRule(@$"between\w+{NumberPattern}\.\.{NumberPattern}", new BetweenFactory());
			RegisterRule(@"matches\w+\\\.*\\", new MatchesFactory());
		}
		public ParserRegistry RegisterRule(string signature, IRuleFactory ruleFactory)
		{
			if (_ruleFactories.ContainsKey(signature))
			{
				throw new InvalidOperationException($"Rule with signature '{signature}' is already registered.");
			}
			_ruleFactories[signature] = ruleFactory;
			return this;
		}
		public ParserRegistry RegisterRule<T>(string signature, ITypedRuleFactory ruleFactory)
		{
			if (_typedRuleFactories.ContainsKey(signature))
			{
				throw new InvalidOperationException($"Typed rule with signature '{signature}' is already registered.");
			}
			_typedRuleFactories[signature] = ruleFactory;
			return this;
		}
		public ParserRegistry RegisterType(string name, Type type)
		{
			if (_types.ContainsKey(name))
			{
				throw new InvalidOperationException($"Type with name '{name}' is already registered.");
			}
			_types[name] = type;
			return this;
		}
		
	}
	interface IRuleFactory
	{
		IRule CreateRule(string signature);
	}
	interface ITypedRuleFactory
	{
		IRule<T> CreateRule<T>(string signature);
	}

}
