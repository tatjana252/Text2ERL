using BenchmarkDotNet.Attributes;
using OpenAI;
using OpenAI.Chat;
using System.Text;
using System.Text.Json;
using Text2ERL.Logic.GptApi;
using Text2ERL.Model;

namespace Text2ERL.Logic
{
    public class HeuristicGroup
    {
        public string Type { get; set; }
        public List<string> Items { get; set; }
    }
    public class HeuristicsERLModelGenerator : IGptERLModelGenerator
    {

        private GptHeuristicModeler gptHeuristicModeler;

        public HeuristicsERLModelGenerator()
        {
        }
        public async Task<string> GenerateModelAsync(string text)
        {
            //string log = @"C:\Users\tanja\OneDrive - Fakultet organizacionih nauka\Radovi\EBT 2025\heuristics-final-2.txt";

            gptHeuristicModeler = new GptHeuristicModeler(text);
            string path = "C:\\Users\\tanja\\source\\repos\\Text2ERL\\Text2ERL.Logic\\heuristics.json";

            string heuristicsText = File.ReadAllText(path);
            List<HeuristicGroup>? list = JsonSerializer.Deserialize<List<HeuristicGroup>>(heuristicsText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true});
            

            foreach (var i in list)
            {
                //foreach (var item in i.Items)
                //{
                string groupHeuristics = string.Join("\n", i.Items);
                string res = await gptHeuristicModeler.SendMessageAsync(groupHeuristics);
                   // File.AppendAllText(log, res+Environment.NewLine);
                //}
            }
            string final = await gptHeuristicModeler.SendMessageAsync("Revise additionally model and return the final result");

            return final ;
        }


    }
}
