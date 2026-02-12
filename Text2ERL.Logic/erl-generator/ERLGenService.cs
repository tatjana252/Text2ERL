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

            // add generating relationships from define_entity.scriban
            
            var templaterelationshipPath = @"C:\Users\tanja\source\repos\Text2ERL\Text2ERL.Logic\erl-generator\templates\define_relationship.scriban-cs";
            var templateRelationshipContent = File.ReadAllText(templaterelationshipPath);
            var templateRelationship = Template.Parse(templateRelationshipContent);
            foreach (var relationship in model.Relationships)
            {
                var relationshipData = new
                {
                    relationship_name = relationship.Name,
                    entity1_name = relationship.Mapping1?.DomainEntity?.Name,
                    entity1_min_cardinality = relationship.Mapping1?.LowerBound?.ToString(),
                    entity1_max_cardinality = relationship.Mapping1?.UpperBound?.ToString(),
                    entity2_name = relationship.Mapping2?.DomainEntity?.Name,
                    entity2_min_cardinality = relationship.Mapping2?.LowerBound?.ToString(),
                    entity2_max_cardinality = relationship.Mapping2?.UpperBound?.ToString(),
                    constraints = new List<object>() // Add constraints if available in your model
                };
                var relationshipCode = templateRelationship.Render(relationshipData);
                result.Append(relationshipCode);
            }




            return result.ToString();
        }


    }
}
