using Text2ERL.Logic.ModelValidator.Relationships;
using Text2ERL.Model;

namespace Text2ERL.Logic.ModelValidator.Model
{
    public class ModelValidator
    {
        private readonly ERLModel context;
        private IEnumerable<IModelValidationRule> _modelRules;

        private RelationshipsValidator _relationshipsValidator;

        public ModelValidator(ERLModel context)
        {
            _modelRules = [
                new DisconnectedEntityWarningRule(),
                new UniqueEntityNamesRule(),
            ];
            _relationshipsValidator = new RelationshipsValidator(context);
            this.context = context;
        }


        public ValidationResult[] ValidateAll(ERLModel value)
        {
            List<ValidationResult> result = [];
            result.AddRange(_relationshipsValidator.ValidateAll(value));
            if (!result.Any(r => !r.IsValid))
            {
                foreach (var rule in _modelRules)
                {
                    result.AddRange(rule.Validate(value));
                }
            }
            return result.ToArray();
        }
    }
}
