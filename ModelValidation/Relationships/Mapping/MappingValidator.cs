using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Text2ERL.Model;

namespace Text2ERL.Logic.ModelValidator.Relationships.Mapping
{
    public class MappingValidator
    {
        private readonly ERLModel context;
        public IMappingsValidationRule[] rules;

        public MappingValidator(ERLModel context)
        {
            this.context = context;
            rules =
            [
                new MappingMustNotBeNullRule(),
                new BoundsMustBeDefinedRule(),
                new DomainAndCoDomainMustExistRule(context)
            ];
        }
        public ValidationResult[] ValidateAll(Relation.Mapping value)
        {
            List<ValidationResult> result = new List<ValidationResult>();
            foreach (var rule in rules)
            {
                result.AddRange(rule.Validate(value));
            }
            return result.ToArray();
        }
    }
}
