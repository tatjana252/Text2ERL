using System.Text.Json;
using TEXTER.Domain;
using TEXTER.Logic.Phases._05_Resolve_errors.Chat;
using TEXTER.Logic.Pipeline;

namespace TEXTER.Logic.Phases._05_Resolve_errors
{
    public class _05ResolveErrors : IPipelinePhase
    {
        public async Task ExecuteAsync(PipelineContext context)
        {
            ResolveErrorsChatClient chat = new ResolveErrorsChatClient();

            string preprocessedJson = JsonSerializer.Serialize(context.PreprocessingResult);

                string json = await chat.SendMessageAsync(
                $"Result: {JsonSerializer.Serialize(context.CurrentModel)}; " +
                $"Preprocessed requirements: {preprocessedJson}; " +
                $"Errors: {string.Join("; ", context.Errors)}"
            );

//             Console.WriteLine("pre final");
      //      context.CurrentModel.Print(context);

            var resolvedModel = JsonSerializer.Deserialize<ErlModel>(json)!;
            context.CurrentModel = ApplySensibleAdjustments(context.CurrentModel, resolvedModel, preprocessedJson);

            //Console.WriteLine("Final");
          //  context.CurrentModel.Print(context);
        }

        private static ErlModel ApplySensibleAdjustments(ErlModel current, ErlModel resolved, string preprocessedRequirements)
        {
            var result = JsonSerializer.Deserialize<ErlModel>(JsonSerializer.Serialize(current))!;
            string preprocessedLower = preprocessedRequirements.ToLowerInvariant();

            var resolvedEntityNames = resolved.Entities
                .Select(e => e.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            result.Entities.RemoveAll(e =>
                !resolvedEntityNames.Contains(e.Name) &&
                (e.Attributes is null || e.Attributes.Count == 0));

            // !!! Merge attributes for matching entities; add new entities with validated attributes
            var resultEntityMap = result.Entities
                .ToDictionary(e => e.Name, StringComparer.OrdinalIgnoreCase);

            // pazi da li ce ovde dodavati atribute kao name i sl
            foreach (var resolvedEntity in resolved.Entities)
            {
                if (resultEntityMap.TryGetValue(resolvedEntity.Name, out var existingEntity))
                {
                    var existingAttrNames = existingEntity.Attributes?
                        .Select(a => a.Name)
                        .ToHashSet(StringComparer.OrdinalIgnoreCase) ?? [];

                    if (resolvedEntity.Attributes is not null)
                    {
                        foreach (var attr in resolvedEntity.Attributes)
                        {
                            if (!existingAttrNames.Contains(attr.Name) &&
                                preprocessedLower.Contains(attr.Name.ToLowerInvariant()))
                            {
                                existingEntity.Attributes ??= [];
                                existingEntity.Attributes.Add(attr);
                            }
                        }
                    }
                }
                else
                {
                    // New entity: include only if all its attributes appear in preprocessing ??
                    if (resolvedEntity.Attributes is null || resolvedEntity.Attributes.Count == 0 ||
                        resolvedEntity.Attributes.All(a => preprocessedLower.Contains(a.Name.ToLowerInvariant())))
                    {
                        result.Entities.Add(resolvedEntity);
                    }
                }
            }

            // 3. Merge relationships: accept cardinality updates and merges, validate entity references
            var finalEntityNames = result.Entities
                .Select(e => e.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var mergedRelationships = new List<Relationship>();

            var resolvedRelsByPair = resolved.Relationships
                .Where(r => finalEntityNames.Contains(r.SourceEntity) &&
                             finalEntityNames.Contains(r.DestinationEntity))
                .GroupBy(r => (Src: r.SourceEntity.ToLowerInvariant(), Dst: r.DestinationEntity.ToLowerInvariant()))
                .ToDictionary(g => g.Key, g => g.ToList());

            var currentRelsByPair = current.Relationships
                .Where(r => finalEntityNames.Contains(r.SourceEntity) &&
                             finalEntityNames.Contains(r.DestinationEntity))
                .GroupBy(r => (Src: r.SourceEntity.ToLowerInvariant(), Dst: r.DestinationEntity.ToLowerInvariant()));

            foreach (var group in currentRelsByPair)
            {
                if (resolvedRelsByPair.TryGetValue(group.Key, out var resolvedGroup))
                {
                    // Use resolved version: accepts merges and cardinality updates
                    mergedRelationships.AddRange(resolvedGroup);
                    resolvedRelsByPair.Remove(group.Key);
                }
                else
                {
                    // Relationship pair removed by resolver — keep originals if entities still valid
                    mergedRelationships.AddRange(group);
                }
            }

            // Add any brand-new relationship pairs introduced by the resolver
            foreach (var remaining in resolvedRelsByPair.Values)
            {
                mergedRelationships.AddRange(remaining);
            }

            result.Relationships = mergedRelationships;

            return result;
        }

    }
}
