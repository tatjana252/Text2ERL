using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using VerbalDescriptionValidation;
using VerDescriptionApi.ViewModel;

namespace VerDescriptionApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DescriptionQualityController : ControllerBase
    {
        private readonly VerbalDescriptionAssessmentAgent agent;

        public DescriptionQualityController(VerbalDescriptionAssessmentAgent agent)
        {
            this.agent = agent;
        }

        [HttpPost]
        public async Task<VerbalModelExtractionResult> Quality(VerbalDescription description)
        {
            var result = await agent.SendMessageAsync(description.Content);
            return result;
        }
    }
}
