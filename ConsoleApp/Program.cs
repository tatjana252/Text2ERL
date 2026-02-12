// See https://aka.ms/new-console-template for more information
using System.Diagnostics;
using System.Text.Json;
using Text2ERL.Logic;
using Text2ERL.Model;
using UtilClasses;

const string Separator = "════════════════════════════════════════════════════════════════";
const string SeparatorThin = "────────────────────────────────────────────────────────────────";

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine(Separator);
Console.WriteLine("  ★  Text2ERL — Verbal Description to ERL Model Generator  ★");
Console.WriteLine(Separator);
Console.ResetColor();

string verbalDescription = "A clinical research organization manages observational medical studies conducted across multiple hospitals.\r\n\r\nEach study has a study code, title, start date, and end date. It's conducted at one hospital. Each hospital has a hospital identifier, name, city, and accreditation level.\r\n\r\nHospitals employ medical staff involved in studies. He/she has a staff ID, full name, role, and years of experience. A staff member may participate in one study at a time, but each study can have multiple members participating.\r\n\r\nA study defines several patient cohorts. Each cohort has a cohort ID, description, and inclusion criteria. Each cohort is associated with exactly one study.\r\n\r\nPatients are enrolled into cohorts. Each patient has a patient ID, date of birth, gender, and registration date. A cohort may include many patients, while each patient is enrolled in exactly one cohort.\r\n\r\nDuring a study, patients attend clinical visits. Each visit has a visit ID, visit date, and visit type. A patient may have many visits.\r\n\r\nAt each visit, clinical measurements are recorded. Each measurement has a measurement ID, measurement type, value, and unit. A visit may record many measurements.\r\n\r\nLaboratory tests are ordered for patients. Each laboratory test has a test ID, test name, test category. A patient may have many laboratory tests ordered.\r\n\r\nMedications are prescribed to patients as part of a study. Each medication has a medication ID, name, dosage form, and active substance.\r\nEach patient has a prescription for studied medication. One patient can have multiple prescription during study. For each prescription dosage and adverse events are noted.";

Console.ForegroundColor = ConsoleColor.DarkGray;
Console.WriteLine("\n📝 Input Description:");
Console.WriteLine(SeparatorThin);
Console.ResetColor();
Console.WriteLine(verbalDescription);
Console.ForegroundColor = ConsoleColor.DarkGray;
Console.WriteLine(SeparatorThin);
Console.ResetColor();

var outputDir = "C://results//output";
var outputHeuristicsDir = "C://results//output-heuristics";

if (!Directory.Exists(outputDir))
{
    Directory.CreateDirectory(outputDir);
}

if (!Directory.Exists(outputHeuristicsDir))
{
    Directory.CreateDirectory(outputHeuristicsDir);
}

void PrintModel(ErlModel? model, string label)
{
    if (model is null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  ⚠  Failed to deserialize {label}.");
        Console.ResetColor();
        return;
    }

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"\n📦 {label}");
    Console.WriteLine(SeparatorThin);
    Console.ResetColor();

    // Entities
    if (model.Entities is { Count: > 0 })
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  Entities ({model.Entities.Count}):");
        Console.ResetColor();
        foreach (var entity in model.Entities)
        {
            Console.WriteLine($"    • {entity.Name}");
            if (entity.Attributes is { Count: > 0 })
            {
                foreach (var attr in entity.Attributes)
                {
                    // TODO: Add IsIdentifier property to EntityAttribute class to show key icon
                    Console.WriteLine($"        - {attr.Name} : {attr.Type}");
                }
            }
        }
    }

    // Relationships
    if (model.Relationships is { Count: > 0 })
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"  Relationships ({model.Relationships.Count}):");
        Console.ResetColor();
        foreach (var rel in model.Relationships)
        {
            // Helper function to format cardinality bounds
            string FormatBound(int bound) => bound == -1 ? "M" : bound.ToString();
            
            Console.WriteLine($" {rel.SourceEntity} ({FormatBound(rel.Cardinality.LowerBound)},{FormatBound(rel.Cardinality.UpperBound)})   • {rel.Name}   • {rel.DestinationEntity} ({FormatBound(rel.InverseCardinality.LowerBound)},{FormatBound(rel.InverseCardinality.UpperBound)})");
        }
    }
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine(SeparatorThin);
    Console.ResetColor();
}

try
{
    for (int i = 0; i < 1; i++)
    {
        // --- Simple generator ---
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\n⏳ Running simple ERL model generator...");
        Console.ResetColor();

        IGptERLModelGenerator simplegenerator = new ERLModelGenerator(verbalDescription);
        string stringmodel = await simplegenerator.GenerateModelAsync();
        var model = JsonSerializer.Deserialize<ErlModel>(stringmodel);
        PrintModel(model, "Simple ERL Model");

        // --- Heuristics generator ---
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\n⏳ Running heuristics ERL model generator...");
        Console.ResetColor();

        IGptERLModelGenerator heuristicsGenerator = new HeuristicsERLModelGenerator(verbalDescription);
        string heuristicsstringmodel = await heuristicsGenerator.GenerateModelAsync();
        var heuristicsModel = JsonSerializer.Deserialize<ErlModel>(heuristicsstringmodel);
        PrintModel(heuristicsModel, "Heuristics ERL Model");

        File.AppendAllText(Path.Combine(outputDir, "model04.txt"), stringmodel);
        File.AppendAllText(Path.Combine(outputHeuristicsDir, "model04TEXTER.txt"), heuristicsstringmodel);

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"\n💾 Results saved (iteration {i}).");
        Console.ResetColor();
    }

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\n{Separator}");
    Console.WriteLine("  ✅  Text2ERL completed successfully!");
    Console.WriteLine(Separator);
    Console.ResetColor();
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n{Separator}");
    Console.WriteLine($"  ❌  Error: {ex.Message}");
    Console.WriteLine(Separator);
    Console.ResetColor();
}
