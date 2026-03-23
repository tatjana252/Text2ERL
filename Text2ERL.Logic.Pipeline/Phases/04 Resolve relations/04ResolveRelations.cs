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
    public readonly record struct EndpointsKey(string A, string B, string Z)
    {
        public static EndpointsKey Create(string x, string y, string z)
            => string.CompareOrdinal(x, y) <= 0 ? new(x, y, z) : new(y, x, z);
    }

    //mislim da nigde ne koristis dobijene relacije iz prethodne faze koja treba da vrati leme
    //imas i dalje problem sa adverse effects, znaci uvedi set onih pravila u resolve relations,
    // jedino sto ne znam sta onda da radim sa tim, znaci ako je attribut izbacim iz liste entititeta
    // takodje imas problem da negde ostaju relacije bez naziva, mozda treba jos jedna validacija modela nakon resolving errors

    public class _04ResolveRelations : IPipelinePhase
    {
        public Task ExecuteAsync(PipelineContext context)
        {
            var resolvedRelations = new List<Relationship>();

            var groups = context.Relations.RelationGroups;

            foreach (var g in groups)
            {
                var list = g.Relations;
                if (list.Count == 0) continue;

                //izdvoj koje imaju 3 ili vise entiteta

                var (forward, backward) = PickDirections(list, g.Relations[0].Source, g.Relations[0].Target);

                if (forward is null && backward is null)
                {
                    context.Errors.Add($"Direction missing for {g.Name}.");
                    continue;
                }

                var chosen = PreferForward(forward, backward);
                var inverse = chosen == forward ? backward : forward;

                if (inverse is null)
                    context.Errors.Add($"Missing inverse direction for {g.Name} (count={list.Count}).");

                if (!HasBoundsEvidence(chosen))
                    context.Errors.Add($"Unknown bounds: {JsonSerializer.Serialize(chosen)} {chosen.SentenceId}");

                if (inverse != null && !HasBoundsEvidence(inverse))
                    context.Errors.Add($"Unknown bounds: {JsonSerializer.Serialize(inverse)} {inverse.SentenceId}");

                var rel = new Relationship
                {
                    ID = g.Name.ToString(),
                    SourceEntity = chosen.Source,
                    DestinationEntity = chosen.Target,
                    Cardinality = ResolveCardinality(chosen),
                    InverseCardinality = inverse != null ? ResolveCardinality(inverse) : DefaultUnknownCardinality()
                };

                resolvedRelations.Add(rel);
            }

            context.CurrentModel.Relationships = resolvedRelations;

            RemoveRelationsWithMissingEndpoints(context);

        //    context.CurrentModel.Print(context);

         //  Console.WriteLine("ERRORS");
           // Console.WriteLine(string.Join("\n", context.Errors));

            return Task.CompletedTask;
        }

        private static (RelationCandidate? forward, RelationCandidate? backward) PickDirections(
            List<RelationCandidate> list,
            string a,
            string b)
        {
            var forward = PickBest(list.Where(x => x.Source == a && x.Target == b).ToList());
            var backward = PickBest(list.Where(x => x.Source == b && x.Target == a).ToList());

            if (forward is null && backward is null)
                forward = PickBest(list);

            return (forward, backward);
        }

        private static RelationCandidate PreferForward(RelationCandidate? forward, RelationCandidate? backward)
        {
            if (forward is null) return backward!;
            if (backward is null) return forward;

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
