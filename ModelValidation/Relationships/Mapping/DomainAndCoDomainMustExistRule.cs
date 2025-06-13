using Text2ERL.Model;

namespace Text2ERL.Logic.ModelValidator.Relationships.Mapping
{
    public class DomainAndCoDomainMustExistRule : IMappingsValidationRule
    {
        private readonly ERLModel _model;

        public DomainAndCoDomainMustExistRule(ERLModel model) => _model = model;

        public ValidationResult[] Validate(Relation.Mapping mapping)
        {
            var results = new List<ValidationResult>();

            if (!_model.Entities.Any(e => e.Name == mapping.DomainEntity?.Name))
                results.Add(ValidationResult.Fail($"Domain entity in mapping  {{CoDomain : '{mapping.CoDomainEntity?.Name}'}} is not defined."));

            if (!_model.Entities.Any(e => e.Name == mapping.CoDomainEntity?.Name))
                results.Add(ValidationResult.Fail($"Co-domain entity in mapping {{Domain : '{mapping.DomainEntity?.Name}'}} is not defined."));

            return results.ToArray();
        }
    }

}
