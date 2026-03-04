using Text2ERL.Logic.ModelValidator.Relationships.Mapping;
using Text2ERL.Model;

namespace Text2ERL.Logic.ModelValidator.Relationships
{
    public class BothMappingsOfEachRelationshipMustBeDefinedRule : IRelationshipValidationRule
    {
        private readonly ERLModel context;
        private MappingValidator mappingValidationRule;

        public BothMappingsOfEachRelationshipMustBeDefinedRule(ERLModel context)
        {
            this.context = context;
            mappingValidationRule = new MappingValidator(context);
        }
        public ValidationResult[] Validate(Relation relation)
        {
         return
         [
             .. mappingValidationRule.ValidateAll(relation.Mapping1),
             .. mappingValidationRule.ValidateAll(relation.Mapping2),
         ];
        
        }
    }
}
