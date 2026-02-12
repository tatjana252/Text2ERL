using ERL;
using ErlDiagram;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Text.Json;
using Text2ERL.Logic;
using Text2ERL.Logic.diagram_conversion;
using Text2ERL.Logic.erl_generator;
using Text2ERL.Model;
using VerDescriptionApi.ViewModel;

namespace VerDescriptionApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ErlController : ControllerBase
    {
        private readonly IGptERLModelGenerator generator;
        private readonly ERLGenService erlGen;
        private static readonly JsonSerializerOptions CachedJsonSerializerOptions = new JsonSerializerOptions
        {
            AllowTrailingCommas = true,
            WriteIndented = true
        };

        static ErlController()
        {
            CachedJsonSerializerOptions.Converters.Add(new CardinalityBoundConverter());
            CachedJsonSerializerOptions.Converters.Add(new PredefinedTypeConverter());
        }

        public ErlController(IGptERLModelGenerator generator, ERLGenService erlGen)
        {
            this.generator = generator;
            this.erlGen = erlGen;
        }

        [Produces("application/json")]
        [HttpPost("show")]
        public async Task<ERLModel> Show(VerbalDescription description)
        {
            string heuristicsModel = await generator.GenerateModelAsync(description.Content);
            return JsonSerializer.Deserialize<ERLModel>(heuristicsModel, CachedJsonSerializerOptions);
        }
        [Produces("application/json")]
        [HttpPost("diagram")]
        public async Task<DiagramModel> Diagram(ERLModel model)
        {
            return model.GetDiagramModel();
        }

        [Produces("application/json")]
        [HttpPost("code")]
        public async Task<ERLCode> GetErlCode(ERLModel model)
        {
            var result = erlGen.GetERLCode(model);
            return new ERLCode { Text =  result};
        }


        [Produces("application/json")]
        [HttpPost("sql")]
        public async Task<SQLCode> GenerateSQL(ERLCode code)
        {
            var model = ERLModelBuilder.BuildModel(code.Text);
            return new SQLCode { Text = new SQLGenerator().CreateTables(model) };
        }



    }
}
