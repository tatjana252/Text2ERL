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

        public ERLModelGenerator(string text)
        {
            this.text = text;
        }
        private GptModeler gptModeler;
        private readonly string text;

        public async Task<string> GenerateModelAsync()
        {
            gptModeler = new GptModeler(text);
            string res = await gptModeler.SendMessageAsync(text);
            return res;
        }
    }
}
