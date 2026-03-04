using System.ComponentModel.Design.Serialization;
using System.IO;
using System.Linq;
using System.Text.Json;
using Text2ERL.Logic.GptApi;
using Text2ERL.Model;
using static Text2ERL.Model.Relation;

var reference_model_path = "C:\\Users\\tanja\\OneDrive - Fakultet organizacionih nauka\\Radovi\\EBT 2025\\resenja-kristina.json";
var no_heuristics_model_path = "C:\\Users\\tanja\\OneDrive - Fakultet organizacionih nauka\\Radovi\\EBT 2025\\final_entities_no_heuristics.txt";
var heuristics_model_path = "C:\\Users\\tanja\\OneDrive - Fakultet organizacionih nauka\\Radovi\\EBT 2025\\final_entities_with_heuristics.txt";
string reference_models_text = File.ReadAllText(reference_model_path);
string no_heuristics_models_text = File.ReadAllText(no_heuristics_model_path);
string heuristics_models_text = File.ReadAllText(heuristics_model_path);
var options = new JsonSerializerOptions { AllowTrailingCommas = true };
options.Converters.Add(new CardinalityBoundConverter());
options.Converters.Add(new PredefinedTypeConverter());
List<ERLModel> referenceModels = JsonSerializer.Deserialize<List<ERLModel>>(reference_models_text, options);
List<ERLModel> noHeuristicsModels = JsonSerializer.Deserialize<List<ERLModel>>(no_heuristics_models_text, options);
List<ERLModel> heuristicsModels = JsonSerializer.Deserialize<List<ERLModel>>(heuristics_models_text, options);

// === METRICS ===
var entityScoresNoH = EvaluateSets(referenceModels, noHeuristicsModels, Normalize);
var entityScoresH = EvaluateSets(referenceModels, heuristicsModels, Normalize);

var relScoresNoH = EvaluateRelationships(referenceModels, noHeuristicsModels);
var relScoresH = EvaluateRelationships(referenceModels, heuristicsModels);

var attrScoresNoH = EvaluateAttributes(referenceModels, noHeuristicsModels);
var attrScoresH = EvaluateAttributes(referenceModels, heuristicsModels);

Console.WriteLine("\n=== OVERALL METRICS ===");
Console.WriteLine($"Entities (No Heuristics): Precision={entityScoresNoH.Precision:F2}, Recall={entityScoresNoH.Recall:F2}, F1={entityScoresNoH.F1:F2}");
Console.WriteLine($"Entities (Heuristics): Precision={entityScoresH.Precision:F2}, Recall={entityScoresH.Recall:F2}, F1={entityScoresH.F1:F2}");
Console.WriteLine($"Relationships (No Heuristics): Precision={relScoresNoH.Precision:F2}, Recall={relScoresNoH.Recall:F2}, F1={relScoresNoH.F1:F2}");
Console.WriteLine($"Relationships (Heuristics): Precision={relScoresH.Precision:F2}, Recall={relScoresH.Recall:F2}, F1={relScoresH.F1:F2}");
Console.WriteLine($"Attributes (No Heuristics): Precision={attrScoresNoH.Precision:F2}, Recall={attrScoresNoH.Recall:F2}, F1={attrScoresNoH.F1:F2}");
Console.WriteLine($"Attributes (Heuristics): Precision={attrScoresH.Precision:F2}, Recall={attrScoresH.Recall:F2}, F1={attrScoresH.F1:F2}");

// === PER-MODEL DIFFERENCES ===
for (int i = 0; i < referenceModels.Count; i++)
{
    Console.WriteLine($"\n==== MODEL {i + 1} (No Heuristics) ====");
    PrintModelDifferences(referenceModels[i], noHeuristicsModels[i]);

    Console.WriteLine($"\n==== MODEL {i + 1} (Heuristics) ====");
    PrintModelDifferences(referenceModels[i], heuristicsModels[i]);
}

Console.ReadLine();

// === HELPERS ===

static string Normalize(string name)
{
    return name == null ? "" : name.Replace(" ", "").ToUpperInvariant();
}

static string NormalizeAttribute(string name)
{
    if (string.IsNullOrEmpty(name))
        return "";
    var norm = Normalize(name);
    if (norm.EndsWith("ID") && norm.Length > 2)
        return "ID";
    return norm;
}

static string NormalizeLowerBound(string lower)
{
    // Treat "0" and "1" as equivalent
    if (lower == "0" || lower == "1")
        return "01";
    return lower ?? "";
}

static (string, string, string, string) NormalizeRelationship(
    string e1, string e2, string lower, string upper)
{
    return (Normalize(e1), Normalize(e2), NormalizeLowerBound(lower), upper ?? "");
}

static (double Precision, double Recall, double F1) EvaluateSets(
    List<ERLModel> refs, List<ERLModel> tests, Func<string, string> normalize)
{
    int totalTP = 0, totalFP = 0, totalFN = 0;
    int n = refs.Count;

    for (int i = 0; i < n; i++)
    {
        var refSet = refs[i].Entities.Select(e => normalize(e.Name)).ToHashSet();
        var testSet = tests[i].Entities.Select(e => normalize(e.Name)).ToHashSet();
        totalTP += testSet.Intersect(refSet).Count();
        totalFP += testSet.Except(refSet).Count();
        totalFN += refSet.Except(testSet).Count();
    }

    return CalculatePRF1(totalTP, totalFP, totalFN);
}

static (double Precision, double Recall, double F1) EvaluateRelationships(
    List<ERLModel> refs, List<ERLModel> tests)
{
    int totalTP = 0, totalFP = 0, totalFN = 0;
    int n = refs.Count;
    var cmp = new RelationshipComparer();

    for (int i = 0; i < n; i++)
    {
        var refSet = refs[i].Relationships
            .SelectMany(r => new[] {
                NormalizeRelationship(r.Mapping1.DomainEntity.Name, r.Mapping1.CoDomainEntity.Name, r.Mapping1.LowerBound.Value, r.Mapping1.UpperBound.Value),
                NormalizeRelationship(r.Mapping2.DomainEntity.Name, r.Mapping2.CoDomainEntity.Name, r.Mapping2.LowerBound.Value, r.Mapping2.UpperBound.Value)
            })
            .ToHashSet(cmp);

        var testSet = tests[i].Relationships
            .SelectMany(r => new[] {
                NormalizeRelationship(
                    r.Mapping1.DomainEntity.Name,
                    r.Mapping1.CoDomainEntity.Name,
                    r.Mapping1.LowerBound?.Value ?? "",
                    r.Mapping1.UpperBound?.Value ?? ""),
                r.Mapping2 != null ? NormalizeRelationship(
                    r.Mapping2.DomainEntity.Name,
                    r.Mapping2.CoDomainEntity.Name,
                    r.Mapping2.LowerBound?.Value ?? "",
                    r.Mapping2.UpperBound?.Value ?? "") : default
            }.Where(rel => rel != default))
            .ToHashSet(cmp);

        totalTP += testSet.Intersect(refSet, cmp).Count();
        totalFP += testSet.Except(refSet, cmp).Count();
        totalFN += refSet.Except(testSet, cmp).Count();
    }

    return CalculatePRF1(totalTP, totalFP, totalFN);
}

static (double Precision, double Recall, double F1) EvaluateAttributes(
    List<ERLModel> refs, List<ERLModel> tests)
{
    int totalTP = 0, totalFP = 0, totalFN = 0;
    int n = refs.Count;

    for (int i = 0; i < n; i++)
    {
        var refEntities = refs[i].Entities;
        var testEntities = tests[i].Entities;

        foreach (var refEntity in refEntities)
        {
            var testEntity = testEntities.FirstOrDefault(e => Normalize(e.Name) == Normalize(refEntity.Name));
            if (testEntity == null)
            {
                totalFN += refEntity.Attributes.Count;
                continue;
            }
            var refAttr = refEntity.Attributes.Select(a => NormalizeAttribute(a.Name)).ToHashSet();
            var testAttr = testEntity.Attributes.Select(a => NormalizeAttribute(a.Name)).ToHashSet();

            totalTP += testAttr.Intersect(refAttr).Count();
            totalFP += testAttr.Except(refAttr).Count();
            totalFN += refAttr.Except(testAttr).Count();
        }
    }

    return CalculatePRF1(totalTP, totalFP, totalFN);
}


static (double precision, double recall, double f1) CalculatePRF1(int TP, int FP, int FN)
{
    double precision = (TP + FP) == 0 ? 0 : (double)TP / (TP + FP);
    double recall = (TP + FN) == 0 ? 0 : (double)TP / (TP + FN);
    double f1 = (precision + recall) == 0 ? 0 : 2 * precision * recall / (precision + recall);
    return (precision, recall, f1);
}

static void PrintModelDifferences(ERLModel refModel, ERLModel testModel)
{
    // Entities
    var refEntities = refModel.Entities.Select(e => Normalize(e.Name)).ToHashSet();
    var testEntities = testModel.Entities.Select(e => Normalize(e.Name)).ToHashSet();

    var missingEntities = refEntities.Except(testEntities).ToList();
    var extraEntities = testEntities.Except(refEntities).ToList();

    Console.WriteLine("Entities:");
    if (missingEntities.Count > 0)
        Console.WriteLine("  Missing: " + string.Join(", ", missingEntities));
    if (extraEntities.Count > 0)
        Console.WriteLine("  Extra: " + string.Join(", ", extraEntities));
    if (missingEntities.Count == 0 && extraEntities.Count == 0)
        Console.WriteLine("  No differences.");

    // Relationships
    var refRels = refModel.Relationships
        .SelectMany(r => new[] {
            NormalizeRelationship(r.Mapping1.DomainEntity.Name, r.Mapping1.CoDomainEntity.Name, r.Mapping1.LowerBound.Value, r.Mapping1.UpperBound.Value),
            NormalizeRelationship(r.Mapping2.DomainEntity.Name, r.Mapping2.CoDomainEntity.Name, r.Mapping2.LowerBound.Value, r.Mapping2.UpperBound.Value)
        }).ToHashSet(new RelationshipComparer());

    var testRels = testModel.Relationships
       .SelectMany(r => new[] {
           NormalizeRelationship(
               r.Mapping1.DomainEntity.Name,
               r.Mapping1.CoDomainEntity.Name,
               r.Mapping1.LowerBound?.Value ?? "",
               r.Mapping1.UpperBound?.Value ?? ""),
           r.Mapping2 != null ? NormalizeRelationship(
               r.Mapping2.DomainEntity.Name,
               r.Mapping2.CoDomainEntity.Name,
               r.Mapping2.LowerBound?.Value ?? "",
               r.Mapping2.UpperBound?.Value ?? "") : default
       }.Where(rel => rel != default))
       .ToHashSet(new RelationshipComparer());

    var missingRels = refRels.Except(testRels, new RelationshipComparer()).ToList();
    var extraRels = testRels.Except(refRels, new RelationshipComparer()).ToList();

    Console.WriteLine("Relationships:");
    if (missingRels.Count > 0)
    {
        Console.WriteLine("  Missing:");
        foreach (var r in missingRels)
            Console.WriteLine($"    ({r.Item1}, {r.Item2}, {r.Item3}, {r.Item4})");
    }
    if (extraRels.Count > 0)
    {
        Console.WriteLine("  Extra:");
        foreach (var r in extraRels)
            Console.WriteLine($"    ({r.Item1}, {r.Item2}, {r.Item3}, {r.Item4})");
    }
    if (missingRels.Count == 0 && extraRels.Count == 0)
        Console.WriteLine("  No differences.");

    // Generalizations
    var refGens = refModel.GeneralizationSpecializations
        .Select(g => (Normalize(g.SuperEntity.Name), g.SubEntities.Select(m => Normalize(m.Name)).ToHashSet()))
        .ToHashSet(new GeneralizationComparer());
    var testGens = testModel.GeneralizationSpecializations
        .Select(g => (Normalize(g.SuperEntity.Name), g.SubEntities.Select(m => Normalize(m.Name)).ToHashSet()))
        .ToHashSet(new GeneralizationComparer());

    var missingGens = refGens.Except(testGens, new GeneralizationComparer()).ToList();
    var extraGens = testGens.Except(refGens, new GeneralizationComparer()).ToList();

    Console.WriteLine("Generalizations:");
    if (missingGens.Count > 0)
    {
        Console.WriteLine("  Missing:");
        foreach (var g in missingGens)
            Console.WriteLine($"    {g.Item1} -> [{string.Join(", ", g.Item2)}]");
    }
    if (extraGens.Count > 0)
    {
        Console.WriteLine("  Extra:");
        foreach (var g in extraGens)
            Console.WriteLine($"    {g.Item1} -> [{string.Join(", ", g.Item2)}]");
    }
    if (missingGens.Count == 0 && extraGens.Count == 0)
        Console.WriteLine("  No differences.");

    // Attributes
    Console.WriteLine("Attributes:");
    bool attrDiffFound = false;
    foreach (var refEntity in refModel.Entities)
    {
        var testEntity = testModel.Entities.FirstOrDefault(e => Normalize(e.Name) == Normalize(refEntity.Name));
        if (testEntity == null)
            continue;

        var refAttr = refEntity.Attributes.Select(a => NormalizeAttribute(a.Name)).ToHashSet();
        var testAttr = testEntity.Attributes.Select(a => NormalizeAttribute(a.Name)).ToHashSet();

        var missingAttr = refAttr.Except(testAttr).ToList();
        var extraAttr = testAttr.Except(refAttr).ToList();

        if (missingAttr.Count > 0 || extraAttr.Count > 0)
        {
            attrDiffFound = true;
            Console.WriteLine($"  Entity: {Normalize(refEntity.Name)}");
            if (missingAttr.Count > 0)
                Console.WriteLine("    Missing: " + string.Join(", ", missingAttr));
            if (extraAttr.Count > 0)
                Console.WriteLine("    Extra: " + string.Join(", ", extraAttr));
        }
    }
    if (!attrDiffFound)
        Console.WriteLine("  No differences.");
}

class RelationshipComparer : IEqualityComparer<(string, string, string, string)>
{
    public bool Equals((string, string, string, string) x, (string, string, string, string) y)
    {
        // Compare entity names and upper bound, and treat lower bound "0" and "1" as equivalent ("01")
        return x.Item1 == y.Item1 && x.Item2 == y.Item2 && x.Item3 == y.Item3 && x.Item4 == y.Item4;
    }

    public int GetHashCode((string, string, string, string) obj)
    {
        return HashCode.Combine(obj.Item1, obj.Item2, obj.Item3, obj.Item4);
    }
}

class GeneralizationComparer : IEqualityComparer<(string, HashSet<string>)>
{
    public bool Equals((string, HashSet<string>) x, (string, HashSet<string>) y)
    {
        return x.Item1 == y.Item1 &&
            x.Item2.SetEquals(y.Item2);
    }

    public int GetHashCode((string, HashSet<string>) obj)
    {
        int hash = obj.Item1.GetHashCode();
        foreach (var s in obj.Item2.OrderBy(e => e))
            hash ^= s.GetHashCode();
        return hash;
    }
}
