using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Text2ERL.Logic.ModelValidator.Relationships;
using Text2ERL.Model;

namespace Text2ERL.Logic.ModelValidator.Model
{
    public class RelationshipsValidator
    {
        private readonly ERLModel model;
        private IEnumerable<IRelationshipValidationRule> _rules;

        public RelationshipsValidator(ERLModel model)
        {
            this.model = model;
            _rules = [
                new BothMappingsOfEachRelationshipMustBeDefinedRule(model)
            ];
        }

        public ValidationResult[] ValidateAll(ERLModel value)
        {
            List<ValidationResult> result = [];
            foreach (var rule in _rules)
            {
                foreach(var relation in value.Relationships)
                {
                result.AddRange(rule.Validate(relation));
                }
            }
            return result.ToArray();
        }
    }
}
