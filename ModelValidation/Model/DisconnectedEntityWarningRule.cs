using Text2ERL.Model;

namespace Text2ERL.Logic.ModelValidator.Model
{
    public class DisconnectedEntityWarningRule : IModelValidationRule
    {
        public ValidationResult[] Validate(ERLModel value)
        {
            List<ValidationResult> result = [];

            var mappings = value.Relationships
                .SelectMany(r => new[] { r.Mapping1, r.Mapping2 })
                .Where(m => m != null)
                .ToArray();

            foreach (var entity in value.Entities.Select(e => e.Name))
                if (!mappings.Any(m => m.DomainEntity.Name != entity && m.CoDomainEntity.Name != entity))
                    result.Add(ValidationResult.Warning($"Entity {entity} is disconnected!"));
            return [.. result];
        }
    }
}
