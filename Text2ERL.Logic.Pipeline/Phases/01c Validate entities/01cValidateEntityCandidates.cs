using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TEXTER.Logic.Pipeline;
using TEXTER.Preprocessing.Domain;

namespace TEXTER.Logic.Phases._01c_Validate_entities
{
    public class _01cValidateEntityCandidates : IPipelinePhase
    {
        public async Task ExecuteAsync(PipelineContext context)
        {
            var candidates = context.PreprocessingResult.EntityCandidates;

            if (candidates is null || candidates.Count == 0)
            {
                context.Errors.Add("No entity candidates found to validate.");
                return;
            }

            var validatedEntities = new List<EntityCandidate>();
            var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var candidate in candidates)
            {
                var errors = new List<string>();

                // Check for empty or whitespace-only names
                if (string.IsNullOrWhiteSpace(candidate.Name))
                {
                    errors.Add("Entity name is null or empty.");
                }
                else
                {
                    var trimmedName = candidate.Name.Trim();

                    // Check minimum length
                    if (trimmedName.Length < 2)
                    {
                        errors.Add($"Entity name '{trimmedName}' is too short (minimum 2 characters).");
                    }

                    // Check for duplicates
                    if (!seenNames.Add(trimmedName))
                    {
                        errors.Add($"Duplicate entity name '{trimmedName}' detected.");
                    }

                    // Check for invalid characters (allow only letters, digits, underscores, spaces)
                    if (trimmedName.Any(c => !char.IsLetterOrDigit(c) && c != '_' && c != ' '))
                    {
                        errors.Add($"Entity name '{trimmedName}' contains invalid characters.");
                    }

                    candidate.Name = trimmedName;
                }

                if (errors.Count > 0)
                {
                    context.Errors.AddRange(errors);
                }
                else
                {
                    validatedEntities.Add(candidate);
                }
            }

            context.PreprocessingResult.EntityCandidates = validatedEntities;
            context.Errors.Add($"Validation complete: {validatedEntities.Count}/{candidates.Count} entity candidates are valid.");

            await Task.CompletedTask;
        }
    }
}