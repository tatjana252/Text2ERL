using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using TEXTER.Domain;
using TEXTER.Logic.Pipeline;
using TEXTER.Preprocessing.Domain;

namespace TEXTER.Logic.Phases._04_Resolve_relations
{
    /// <summary>
    /// Unordered endpoints key (A,B) + predicate (Z).
    /// A and B are normalized by ordinal sort so A <= B.
    /// </summary>
    public readonly record struct EndpointsKey(string A, string B, string Z)
    {
        public static EndpointsKey Create(string x, string y, string z)
            => string.CompareOrdinal(x, y) <= 0 ? new(x, y, z) : new(y, x, z);
    }

    public class _04ResolveRelations : IPipelinePhase
    {
        public Task ExecuteAsync(PipelineContext context)
        {
            var resolvedRelations = new List<Relationship>();

            var candidates = context.PreprocessingResult?.RelationCandidates ?? new List<RelationCandidate>();

            var groups = candidates.GroupBy(rc => EndpointsKey.Create(rc.Source, rc.Target, rc.VerbLemma));

            foreach (var g in groups)
            {
                var list = g.ToList();
                if (list.Count == 0) continue;

                // Pick one candidate for each direction: A->B and B->A.
                var (forward, backward) = PickDirections(list, g.Key.A, g.Key.B);

                // If neither direction can be picked, skip.
                if (forward is null && backward is null)
                {
                    context.Errors.Add($"Direction missing for {g.Key}.");
                    continue;
                }

                // Choose the direction to display deterministically.
                var chosen = PreferForward(forward, backward);
                var inverse = chosen == forward ? backward : forward;

                if (inverse is null)
                    context.Errors.Add($"Missing inverse direction for {g.Key} (count={list.Count}).");

                // If bounds are missing, log, but do not block relationship creation.
                if (!HasBoundsEvidence(chosen))
                    context.Errors.Add($"Unknown bounds: {JsonSerializer.Serialize(chosen)} {chosen.SentenceId}");

                if (inverse != null && !HasBoundsEvidence(inverse))
                    context.Errors.Add($"Unknown bounds: {JsonSerializer.Serialize(inverse)} {inverse.SentenceId}");

                var rel = new Relationship
                {
                    ID = g.Key.ToString(),
                    SourceEntity = chosen.Source,
                    DestinationEntity = chosen.Target,
                    Cardinality = ResolveCardinality(chosen),
                    InverseCardinality = inverse != null ? ResolveCardinality(inverse) : DefaultUnknownCardinality()
                };

                resolvedRelations.Add(rel);
            }

            // Assign once, after resolving.
            context.CurrentModel.Relationships = resolvedRelations;

            // Validate endpoints; remove invalid ones.
            RemoveRelationsWithMissingEndpoints(context);

            context.CurrentModel.Print(context);

            Console.WriteLine("ERRORS");
            Console.WriteLine(string.Join("\n", context.Errors));

            return Task.CompletedTask;
        }

        private static (RelationCandidate? forward, RelationCandidate? backward) PickDirections(
            List<RelationCandidate> list,
            string a,
            string b)
        {
            // forward: a -> b
            var forward = PickBest(list.Where(x => x.Source == a && x.Target == b).ToList());
            // backward: b -> a
            var backward = PickBest(list.Where(x => x.Source == b && x.Target == a).ToList());

            // If the sources/targets don't exactly match a/b (possible naming drift),
            // fallback: pick best overall as "forward" so we still keep a relationship.
            if (forward is null && backward is null)
                forward = PickBest(list);

            return (forward, backward);
        }

        private static RelationCandidate PreferForward(RelationCandidate? forward, RelationCandidate? backward)
        {
            if (forward is null) return backward!;
            if (backward is null) return forward;

            // Prefer the candidate with stronger evidence.
            // Evidence priority:
            // 1) Has quantifier text
            // 2) Has non-unknown modality
            // 3) Otherwise keep forward (stable tie-break)
            var forwardScore = EvidenceScore(forward);
            var backwardScore = EvidenceScore(backward);
            return forwardScore >= backwardScore ? forward : backward;
        }

        private static int EvidenceScore(RelationCandidate c)
        {
            var score = 0;
            if (!string.IsNullOrWhiteSpace(c.Cues?.QuantifierText)) score += 2;

            var mod = (c.Cues?.Modality ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(mod) && !mod.Equals("unknown", StringComparison.OrdinalIgnoreCase)) score += 1;

            return score;
        }

        private void RemoveRelationsWithMissingEndpoints(PipelineContext context)
        {
            var entities = context.CurrentModel.Entities.Select(e => e.Name).ToHashSet(StringComparer.Ordinal);

            var delete = new List<Relationship>();
            foreach (var rel in context.CurrentModel.Relationships)
            {
                if (!entities.Contains(rel.SourceEntity))
                {
                    context.Errors.Add($"Source entity {rel.SourceEntity} isn't model's entity!");
                    delete.Add(rel);
                    continue;
                }

                if (!entities.Contains(rel.DestinationEntity))
                {
                    context.Errors.Add($"Destination entity {rel.DestinationEntity} isn't model's entity!");
                    delete.Add(rel);
                }
            }

            foreach (var rel in delete)
                context.CurrentModel.Relationships.Remove(rel);
        }

        private static bool HasBoundsEvidence(RelationCandidate r)
        {
            var mod = (r.Cues?.Modality ?? "").Trim().ToLowerInvariant();
            var q = (r.Cues?.QuantifierText ?? "").Trim().ToLowerInvariant();
            // "unknown" is not real evidence
            return (q != "" && q != "unknown") || (mod != "" && mod != "unknown");
        }

        private static RelationCandidate? PickBest(List<RelationCandidate> candidates)
        {
            if (candidates == null || candidates.Count == 0) return null;

            return candidates
                .OrderByDescending(c => !string.IsNullOrWhiteSpace(c.Cues?.QuantifierText))
                .ThenByDescending(c => c.Cues?.Modality != null &&
                                      !c.Cues.Modality.Equals("unknown", StringComparison.OrdinalIgnoreCase))
                .First();
        }

        // default kardinalnost je (0,M)
        private static TEXTER.Domain.Cardinality DefaultUnknownCardinality()
            => new TEXTER.Domain.Cardinality { LowerBound = 0, UpperBound = -1 };

        private TEXTER.Domain.Cardinality ResolveCardinality(RelationCandidate relation)
        {
            string modality = relation.Cues?.Modality?.ToLowerInvariant() ?? "unknown";
            string quantifier = relation.Cues?.QuantifierText?.ToLowerInvariant() ?? "";

            int lowerBound = ResolveLowerBound(modality, quantifier);
            int upperBound = ResolveUpperBound(quantifier);

            return new TEXTER.Domain.Cardinality { LowerBound = lowerBound, UpperBound = upperBound };
        }

        private static int ResolveLowerBound(string modality, string quantifier)
        {
            // Quantifier-driven
            return quantifier switch
            {
                "optional" => 0,
                "one" => modality == "must" ? 1 : 0, // "one" alone is ambiguous; lean on modality
                "many" or "multiple" or "several" => modality == "must" ? 1 : 0,
                _ => modality switch // "unknown" or empty
                {
                    "must" => 1,
                    "may" or "can" => 0,
                    _ => 0
                }
            };
        }

        private static int ResolveUpperBound(string quantifier)
        {
            return quantifier switch
            {
                "one" or "optional" => 1,
                "many" or "multiple" or "several" => -1, // -1 = M
                _ => -1 // "unknown" or empty → default to many
            };
        }
    }
}
