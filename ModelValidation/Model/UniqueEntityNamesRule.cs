using Text2ERL.Model;

namespace Text2ERL.Logic.ModelValidator.Model
{
    public class UniqueEntityNamesRule : IModelValidationRule
    {
        ValidationResult[] IValidationRule<ERLModel>.Validate(ERLModel value)
        {
            List<ValidationResult> result = new List<ValidationResult>();
            var entities = value.Entities.Select(e => e.Name);
            if (entities.Distinct().Count() != entities.Count())
            {
                result.Add(new ValidationResult("All entity names must be unique!"));
            }
            return result.ToArray();
        }
    }
}
