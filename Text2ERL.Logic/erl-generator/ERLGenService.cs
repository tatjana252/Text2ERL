using Scriban;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Text2ERL.Model;
using Text2ERL.Model.Entities;

namespace Text2ERL.Logic.erl_generator
{
    public class ERLGenService
    {

        public string GetERLCode(ERLModel model)
        {
            StringBuilder result = new StringBuilder();
            //var templatePath = Path.Combine(AppContext.BaseDirectory, "templates", "define_entity.scriban-cs");
            var templatePath = @"C:\Users\tanja\source\repos\Text2ERL\Text2ERL.Logic\erl-generator\templates\define_entity.scriban-cs";
            var templateContent = File.ReadAllText(templatePath);
            var template = Template.Parse(templateContent);

            foreach (var entity in model.Entities)
            {
                var entityCode = template.Render(entity, m => m.Name);
                result.Append(entityCode);
            }
            return result.ToString();
        }


    }
}
