using Text2ERL.Model;

namespace Text2ERL.Logic.ModelValidator.Relationships.Mapping
{
    public class MappingMustNotBeNullRule : IMappingsValidationRule
    {
        public ValidationResult[] Validate(Relation.Mapping mapping)
        {
            if (mapping == null)
                return [ValidationResult.Fail("Mapping is null!")];

            return ValidationResult.Success();
        }
    }

}
