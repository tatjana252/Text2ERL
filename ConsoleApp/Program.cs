// See https://aka.ms/new-console-template for more information
using System.Diagnostics;
using System.Text.Json;
using Text2ERL.Logic;
using Text2ERL.Model;

Console.WriteLine("Hello, World!");

string path_heuristics = @"C:\Users\tanja\OneDrive - Fakultet organizacionih nauka\Radovi\EBT 2025\heuristics-final-3.txt";
string backup_path_heuristics = @"C:\Users\tanja\OneDrive - Fakultet organizacionih nauka\Radovi\EBT 2025\backup_heuristics-final-3.txt";
string path_no_heuristics = @"C:\Users\tanja\OneDrive - Fakultet organizacionih nauka\Radovi\EBT 2025\no-heuristics-final-3.txt";
string backup_path_no_heuristics = @"C:\Users\tanja\OneDrive - Fakultet organizacionih nauka\Radovi\EBT 2025\backup_no-heuristics-final-3.txt";


string folderPath = @"C:\Users\tanja\OneDrive - Fakultet organizacionih nauka\!Докторске студије\Pristupni rad\Txt-Format-ychafiqui\test";
var descriptions = Directory
    .GetFiles(folderPath, "*.txt")
    .OrderBy(f => f) // po želji, npr. po imenu
    .Select(File.ReadAllText)
    .ToList();

var options = new JsonSerializerOptions { AllowTrailingCommas = true, WriteIndented = true };
options.Converters.Add(new CardinalityBoundConverter());
options.Converters.Add(new PredefinedTypeConverter());
int i = 1;
List<ERLModel> heuristicsModels = new List<ERLModel>();
List<ERLModel> noHeuristicsModels = new List<ERLModel>();


foreach (var description in descriptions)
{
    Console.WriteLine("Broj "+i++);
    var stopwatch = new Stopwatch();

    IGptERLModelGenerator generator = new HeuristicsERLModelGenerator();

    stopwatch.Start();
    string heuristics = await generator.GenerateModelAsync(description);
    stopwatch.Stop();

    File.AppendAllText(backup_path_heuristics, heuristics);

    heuristicsModels.Add(JsonSerializer.Deserialize<ERLModel>(heuristics, options));


    Console.WriteLine($"Heuristics generator duration: {stopwatch.ElapsedMilliseconds} ms");
    File.AppendAllLines("time.txt", new[] { $"Broj {i - 1} - HEURISTICS Duration: {stopwatch.ElapsedMilliseconds} ms" });
    // Reset and measure next
    stopwatch.Reset();

    IGptERLModelGenerator generatorNoHeuristics = new ERLModelGenerator();
    stopwatch.Start();
    string no_heuristics = await generatorNoHeuristics.GenerateModelAsync(description);
    stopwatch.Stop();
    File.AppendAllText(backup_path_no_heuristics, no_heuristics);
    noHeuristicsModels.Add(JsonSerializer.Deserialize<ERLModel>(no_heuristics, options));
    Console.WriteLine($"No heuristics generator duration: {stopwatch.ElapsedMilliseconds} ms");
    File.AppendAllLines("time.txt", new[] { $"Broj {i - 1} - NO HEURISTICS Duration: {stopwatch.ElapsedMilliseconds} ms" });

}


Console.WriteLine(JsonSerializer.Serialize(heuristicsModels, options));
Console.WriteLine(JsonSerializer.Serialize(noHeuristicsModels, options));
File.WriteAllText(path_heuristics, JsonSerializer.Serialize(heuristicsModels, options));
File.WriteAllText(path_no_heuristics, JsonSerializer.Serialize(noHeuristicsModels, options));


Console.WriteLine("The ende");