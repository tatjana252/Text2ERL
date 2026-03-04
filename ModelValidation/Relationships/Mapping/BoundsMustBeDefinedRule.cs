using Text2ERL.Model;

namespace Text2ERL.Logic.ModelValidator.Relationships.Mapping
{
    public class BoundsMustBeDefinedRule : IMappingsValidationRule
    {
        public ValidationResult[] Validate(Relation.Mapping mapping)
        {
            if (mapping.LowerBound == null || mapping.UpperBound == null)
                return [ValidationResult.Fail("Both lower and upper bounds must be defined.")];

            return ValidationResult.Success();
        }
    }

}
