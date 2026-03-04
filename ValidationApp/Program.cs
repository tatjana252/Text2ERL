using System.ComponentModel.Design.Serialization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Text2ERL.Logic.GptApi;
using Text2ERL.Logic.ModelValidator;
using Text2ERL.Logic.ModelValidator.Model;
using Text2ERL.Model;
using VerbalDescriptionValidation;
using static Text2ERL.Model.Relation;

Console.OutputEncoding = Encoding.UTF8;

/*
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

Console.WriteLine("Reference models");
foreach (var model in referenceModels)
{
    ModelValidator validator = new(model);
    var errors = validator.ValidateAll(model);
    foreach (var error in errors.Where(e => !e.IsValid))
    {
        Console.WriteLine(error.Message + error.Severity);
    }
}

Console.WriteLine("No heuristics models");
foreach (var model in noHeuristicsModels)
{
    ModelValidator validator = new(model);
    var errors = validator.ValidateAll(model);
    foreach (var error in errors.Where(e => !e.IsValid))
    {
        Console.WriteLine(error.Message + error.Severity);
    }
}

Console.WriteLine("Heuristics models");
foreach (var model in heuristicsModels)
{
    ModelValidator validator = new(model);
    var errors = validator.ValidateAll(model);
    foreach (var error in errors.Where(e => !e.IsValid))
    {
        Console.WriteLine(error.Message + error.Severity);
    }
}
*/

string path = "C:\\Users\\tanja\\OneDrive - Fakultet organizacionih nauka\\!Докторске студије\\Pristupni rad\\Txt-Format-ychafiqui";

string[] filepaths = Directory.GetFiles(path, "*.txt");

var descriptions = filepaths
    .Select(f => new { Name = f, Content = File.ReadAllText(f) })
    .ToArray();

foreach(var description in descriptions)
{
    VerbalDescriptionAssessmentAgent agent = new(new ExtractErrorsPromt());
    File.AppendAllText(Path.Combine(path, $"C:\\Users\\tanja\\OneDrive - Fakultet organizacionih nauka\\!Докторске студије\\Pristupni rad\\response-json-{DateTime.Now.ToShortDateString()}.txt"), description.Name);
    Console.WriteLine(description.Name);
    var response = await agent.SendMessageAsync(description.Content);
    File.AppendAllText(Path.Combine(path, $"C:\\Users\\tanja\\OneDrive - Fakultet organizacionih nauka\\!Докторске студије\\Pristupni rad\\response-json-{DateTime.Now.ToShortDateString()}.txt"), JsonSerializer.Serialize(response));
    PrintResult(response);
}

Console.ReadLine();



static void PrintResult(VerbalModelExtractionResult result)
{
    Console.WriteLine("=== Potential Synonyms ===");
    if (result.PotentialSynonyms.Count == 0)
        Console.WriteLine("None");
    else
        foreach (var group in result.PotentialSynonyms)
        {
            Console.WriteLine($"  - Entities: {string.Join(", ", group.Entities)}");
            Console.WriteLine($"    Comment: {group.Comment}");
        }

    Console.WriteLine("\n=== Confusing Sentences ===");
    if (result.ConfusingSentences.Count == 0)
        Console.WriteLine("None");
    else
        foreach (var conf in result.ConfusingSentences)
        {
            Console.WriteLine($"  - \"{conf.Sentence}\"");
            Console.WriteLine($"    Comment: {conf.Comment}");
        }

    Console.WriteLine("\n=== Missing Relationship Mappings ===");
    if (result.MissingRelationshipMappings.Count == 0)
        Console.WriteLine("None");
    else
        foreach (var miss in result.MissingRelationshipMappings)
        {
            Console.WriteLine($"  - Present Mapping: {miss.PresentMapping}");
            Console.WriteLine($"    Missing Mapping: {miss.MissingMapping}");
            //Console.WriteLine($"    Comment: {miss.Comment}");
        }


    Console.WriteLine("\n=== Irrelevant Fragments ===");
    if (result.IrrelevantFragments.Count == 0)
        Console.WriteLine("None");
    else
        foreach (var irr in result.IrrelevantFragments)
        {
            Console.WriteLine($"  - {irr.Sentence}");
        }
}
    