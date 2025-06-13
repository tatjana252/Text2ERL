using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Text2ERL.Logic.GptApi;
using Text2ERL.Model;

namespace Text2ERL.Logic
{
    public class ERLModelGenerator : IGptERLModelGenerator
    {
        private GptModeler gptModeler;
        public async Task<string> GenerateModelAsync(string text)
        {
            //string log = @"C:\Users\tanja\OneDrive - Fakultet organizacionih nauka\Radovi\EBT 2025\no-heuristics-final-2.txt";
            gptModeler = new GptModeler(text);
            string res = await gptModeler.SendMessageAsync(text);
            //File.AppendAllText(log, res + Environment.NewLine);

            string final = await gptModeler.SendMessageAsync("Revise additionally model and return the final result");

            return final;
        }
    }
}
