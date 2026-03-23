using OpenAI.Chat;
using System.Text.Json;
using Text2ERL.Logic.gpt_api;
using Text2ERL.Logic.GptApi;
using UtilClasses;
using UtilClasses.preprocessing;

namespace Text2ERL.Logic
{
    public class HeuristicGroup
    {
        public string Type { get; set; } = "";
        public List<string> Items { get; set; } = new();
    }

    public class EntityListWrapper
    {
        public List<UtilClasses.Entity> Entities { get; set; } = new();
    }

    public class EntityHeuristicsResponse
    {
        [System.Text.Json.Serialization.JsonPropertyName("entityCandidates")]
        public List<EntityCandidateLite> EntityCandidates { get; set; } = new();

        [System.Text.Json.Serialization.JsonPropertyName("propertyCandidates")]
        public List<PropertyCandidateLite> PropertyCandidates { get; set; } = new();
    }

    public class EntityCandidateLite
    {
        [System.Text.Json.Serialization.JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }

    public class PropertyCandidateLite
    {
        [System.Text.Json.Serialization.JsonPropertyName("owner")]
        public string Owner { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("properties")]
        public List<string> Properties { get; set; } = new();
    }

    public class HeuristicsERLModelGenerator : IGptERLModelGenerator
    {
        private readonly string textualDescription;
        private List<HeuristicGroup>? heuristicGroups;

        private static readonly JsonSerializerOptions CachedJsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        public HeuristicsERLModelGenerator(string textualDescription)
        {
            this.textualDescription = textualDescription ?? throw new ArgumentNullException(nameof(textualDescription));
            LoadHeuristics(@"C:\Users\tanja\source\repos\Text2ERL\Text2ERL.Logic\heuristics.json");
        }

        private void LoadHeuristics(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Heuristics file not found: {path}");

            string heuristicsText = File.ReadAllText(path);
            heuristicGroups = JsonSerializer.Deserialize<List<HeuristicGroup>>(
                heuristicsText,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? new List<HeuristicGroup>();
        }

        public async Task<string> GenerateModelAsync()
        {
            if (heuristicGroups == null || heuristicGroups.Count == 0)
                throw new InvalidOperationException("Heuristics not loaded.");

            var preprocessGroup = heuristicGroups.FirstOrDefault(h => h.Type?.Equals("preprocessing", StringComparison.OrdinalIgnoreCase) == true)
                                 ?? heuristicGroups[0];

            ErlModel result = new();

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("PREPROCESSING");
            Console.WriteLine(new string('=', 60));
            PreprocessingResult preprocessingResult = await Preprocess(preprocessGroup);
            Console.WriteLine("Result:");
            Console.WriteLine(JsonSerializer.Serialize(preprocessingResult, new JsonSerializerOptions { WriteIndented = true }));

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("RESOLVING ENTITIES");
            Console.WriteLine(new string('=', 60));
            result.Entities = ResolveEntitites(preprocessingResult);
            heuristicGroups[1].Items.AddRange(heuristicGroups[2].Items);
            result = await ApplyEntitiesHeuristicsAsync(result, heuristicGroups[1]);
            Console.WriteLine($"Resolved Entities ({result.Entities.Count}):");
            Console.WriteLine(JsonSerializer.Serialize(result.Entities, new JsonSerializerOptions { WriteIndented = true }));

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("LEMMATIZATION OF RELATION CANDIDATES");
            Console.WriteLine(new string('=', 60));
            List<RelationCandidate> relations = await LemmatizeRelations(preprocessingResult.RelationCandidates);
            foreach (var r in relations)
                r.VerbLemma = NormalizeLemma(r.VerbLemma, r.Verb);
            Console.WriteLine($"Lemmatized Relation Candidates ({relations.Count}):");
            Console.WriteLine(JsonSerializer.Serialize(relations, new JsonSerializerOptions { WriteIndented = true }));

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("RESOLVING RELATIONS");
            Console.WriteLine(new string('=', 60));
            List<string> errors = ResolveRelations(relations, out List<Relationship> rel);
            result.Relationships = rel;
            if (errors.Count > 0)
            {
                Console.WriteLine($"\nWarnings/Errors found ({errors.Count}):");
                foreach (var error in errors)
                    Console.WriteLine($"  - {error}");
            }
            else
            {
                Console.WriteLine("No errors found.");
            }

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("RESOLVING ERRORS & FINALIZING MODEL");
            Console.WriteLine(new string('=', 60));
            ErlModel afterResolvingErrors = await ResolveErrors(result, preprocessingResult, errors);
            Console.WriteLine("\nFinal Model:");
            Console.WriteLine(JsonSerializer.Serialize(afterResolvingErrors, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine("\n" + new string('=', 60) + "\n");
            
            return JsonSerializer.Serialize(afterResolvingErrors);
        }

        private async Task<ErlModel> ApplyEntitiesHeuristicsAsync(ErlModel model, HeuristicGroup heuristicGroup)
        {
            OpenAIChat chat = new(
                 "You are an EER modeler. Review entity and attributes selection. Drop entities which can be attributes.",
                 @"C:\Users\tanja\source\repos\Text2ERL\UtilClasses\entities\entities.json"
             );

            
            string relResult = await chat.SendMessageAsync(JsonSerializer.Serialize(model));
            Console.WriteLine(relResult);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var response = JsonSerializer.Deserialize<PreprocessingResult>(relResult, options);

            if (response == null)
                return model;

            model.Entities = response.EntityCandidates.Select(ec => new Entity
            {
                Name = ec.Name,
                Attributes = response.PropertyCandidates
                    .Where(p => p.Owner.Equals(ec.Name, StringComparison.OrdinalIgnoreCase))
                    .SelectMany(p => p.Properties)
                    .Select(p => new EntityAttribute { Name = p })
                    .ToList()
            }).ToList();

            return model;
        }

        private async Task<ErlModel?> ResolveErrors(ErlModel result, PreprocessingResult preprocessingResult, List<string> errors)
        {
            var schemaPath = @"C:\Users\tanja\source\repos\Text2ERL\UtilClasses\model.json";
            if (!File.Exists(schemaPath))
            {
                Console.WriteLine($"Schema missing: {schemaPath} (skipping LLM error resolution)");
                return null;
            }

            OpenAIChat chat = new(
                "You are an EER expert. You were asked to resolve problems found during EER construction. You are given current model, requirements after preprocessing and found errors. Resolve errors and finalize the model.",
                schemaPath
            );

            string json = await chat.SendMessageAsync(
                $"Result: {JsonSerializer.Serialize(result)}; " +
                $"Preprocessed requirements: {JsonSerializer.Serialize(preprocessingResult)}; " +
                $"Errors: {string.Join("; ", errors)}"
            );
            ErlModel? model = JsonSerializer.Deserialize<ErlModel>(json);
            return model;
        }

        private List<string> ResolveRelations(List<RelationCandidate> relations, out List<Relationship> resolvedRelations)
        {
            var errors = new List<string>();
            resolvedRelations = new List<Relationship>();

            static string PairKey(string a, string b)
                => string.Compare(a, b, StringComparison.OrdinalIgnoreCase) <= 0 ? $"{a}|{b}" : $"{b}|{a}";

            static string LemmaKey(RelationCandidate r)
                => (r.VerbLemma ?? "").Trim().ToLowerInvariant();

            var groups = relations.GroupBy(r => (Pair: PairKey(r.Source, r.Target), Lemma: LemmaKey(r)));

            foreach (var g in groups)
            {
                var list = g.ToList();
                if (list.Count == 0) continue;

                var parts = g.Key.Pair.Split('|');
                var left = parts[0];
                var right = parts[1];

                var leftToRight = list.Where(r =>
                    r.Source.Equals(left, StringComparison.OrdinalIgnoreCase) &&
                    r.Target.Equals(right, StringComparison.OrdinalIgnoreCase)).ToList();

                var rightToLeft = list.Where(r =>
                    r.Source.Equals(right, StringComparison.OrdinalIgnoreCase) &&
                    r.Target.Equals(left, StringComparison.OrdinalIgnoreCase)).ToList();

                RelationCandidate? bestLR = PickBest(leftToRight);
                RelationCandidate? bestRL = PickBest(rightToLeft);

                if (bestLR is null && bestRL is null) continue;

                if (bestLR is null || bestRL is null)
                    errors.Add($"Direction missing for ({left}<->{right}) lemma='{g.Key.Lemma}', reused available evidence.");

                bestLR ??= bestRL!;
                bestRL ??= bestLR;

                var rel = new Relationship
                {
                    SourceEntity = left,
                    DestinationEntity = right,
                    Cardinality = ResolveCardinality(bestLR),
                    InverseCardinality = ResolveCardinality(bestRL)
                };

                if (!HasBoundsEvidence(bestLR))
                    errors.Add($"Unknown bounds: {JsonSerializer.Serialize(bestLR)} {bestLR.SentenceId}");

                if (!HasBoundsEvidence(bestRL))
                    errors.Add($"Unknown bounds: {JsonSerializer.Serialize(bestRL)} {bestRL.SentenceId}");

                resolvedRelations.Add(rel);
            }

            return errors;
        }

        private static bool HasBoundsEvidence(RelationCandidate r)
        {
            var mod = (r.Cues?.Modality ?? "").Trim().ToLowerInvariant();
            var q = (r.Cues?.QuantifierText ?? "").Trim();
            return !string.IsNullOrEmpty(q) || (mod != "" && mod != "unknown");
        }

        private static RelationCandidate? PickBest(List<RelationCandidate> candidates)
        {
            if (candidates == null || candidates.Count == 0) return null;

            return candidates
                .OrderByDescending(c => !string.IsNullOrWhiteSpace(c.Cues?.QuantifierText))
                .ThenByDescending(c => c.Cues?.Modality != null && !c.Cues.Modality.Equals("unknown", StringComparison.OrdinalIgnoreCase))
                .First();
        }

        private static string NormalizeLemma(string? lemma, string? verbFallback)
        {
            var l = (lemma ?? "").Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(l))
                l = (verbFallback ?? "").Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(l))
                return "";

            var first = l.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
            return first;
        }

        private Cardinality ResolveCardinality(RelationCandidate relation)
        {
            string modality = relation.Cues?.Modality?.ToLowerInvariant() ?? "unknown";
            string quantifier = relation.Cues?.QuantifierText?.ToLowerInvariant() ?? "";

            int lowerBound = ResolveLowerBound(modality, quantifier);
            int upperBound = ResolveUpperBound(quantifier);

            return new Cardinality { LowerBound = lowerBound, UpperBound = upperBound };
        }

        private static int ResolveLowerBound(string modality, string quantifier)
        {
            if (quantifier.Contains("zero or one") || quantifier.Contains("0..1") ||
                quantifier.Contains("at most one") || quantifier.Contains("zero or more") ||
                quantifier.Contains("0..*"))
                return 0;

            if (quantifier.Contains("exactly one") || quantifier.Contains("1..1") ||
                quantifier.Contains("one and only one") || quantifier.Contains("one or more") ||
                quantifier.Contains("1..*") || quantifier.Contains("at least one"))
                return 1;

            return modality switch
            {
                "must" => 1,
                "may" or "can" => 0,
                _ => 0
            };
        }

        private static int ResolveUpperBound(string quantifier)
        {
            if (quantifier.Contains("many") || quantifier.Contains("multiple") ||
                quantifier.Contains("several") || quantifier.Contains("zero or more") ||
                quantifier.Contains("one or more") || quantifier.Contains("0..*") ||
                quantifier.Contains("1..*") || quantifier.Contains("unlimited") ||
                quantifier.Contains("any number"))
                return -1;

            if (quantifier.Contains("exactly one") || quantifier.Contains("one and only one") ||
                quantifier.Contains("1..1") || quantifier.Contains("zero or one") ||
                quantifier.Contains("0..1") || quantifier.Contains("at most one") ||
                quantifier.Contains("single"))
                return 1;

            if (quantifier.Contains("one"))
                return 1;

            return 1;
        }

        private async Task<List<RelationCandidate>> LemmatizeRelations(List<RelationCandidate> relationCandidates)
        {
            OpenAIChat chat = new(
                "You are an NLP expert. You will receive an array of mappings which include verb, source and target. For each verb define lemma for it's name.",
                @"C:\Users\tanja\source\repos\Text2ERL\UtilClasses\Relations.json"
            );

            string rels = string.Join("\n", relationCandidates.Select(r => $"{r.Verb}({r.Source}, {r.Target})"));
            string relPrompt = $"For these relations: {rels}, define a lemma for each verb.";
            string relResult = await chat.SendMessageAsync(relPrompt);

            using var doc = JsonDocument.Parse(relResult);
            var arr = doc.RootElement.GetProperty("relationCandidates").GetRawText();
            var lemmas = JsonSerializer.Deserialize<List<RelationCandidate>>(
                arr,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? new List<RelationCandidate>();

            foreach (var candidate in relationCandidates)
                candidate.VerbLemma = lemmas.FirstOrDefault(l => l.Verb == candidate.Verb)?.VerbLemma;

            return relationCandidates;
        }

        private List<Entity> ResolveEntitites(PreprocessingResult preprocessingResult)
        {
            var entityNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var entities = new List<Entity>();

            foreach (var entityCandidate in preprocessingResult.EntityCandidates)
            {
                bool appearsInRelations = preprocessingResult.RelationCandidates.Any(rel =>
                    rel.Source.Equals(entityCandidate.Name, StringComparison.OrdinalIgnoreCase) ||
                    rel.Target.Equals(entityCandidate.Name, StringComparison.OrdinalIgnoreCase));

                if (appearsInRelations && entityNames.Add(entityCandidate.Name))
                    entities.Add(new Entity { Name = entityCandidate.Name });
            }







            return entities;
        }

        private async Task<PreprocessingResult>  Preprocess(HeuristicGroup group)
        {
            var schemaPath = @"C:\Users\tanja\source\repos\Text2ERL\UtilClasses\preprocessing\text.json";
            if (!File.Exists(schemaPath))
                throw new FileNotFoundException($"Preprocessing schema not found: {schemaPath}");

            var preprocessModeler = new GptHeuristicModeler(textualDescription, schema: schemaPath);
            string preprocessHeuristics = string.Join("\n", group.Items);

            string resultJson = await preprocessModeler.SendMessageAsync(preprocessHeuristics);
            return JsonSerializer.Deserialize<PreprocessingResult>(
                resultJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? throw new InvalidOperationException("Failed to deserialize PreprocessingResult.");
        }
    }
}
