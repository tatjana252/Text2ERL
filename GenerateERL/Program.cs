// Parse a scriban template
using Scriban;
using Text2ERL.Model;
using Text2ERL.Model.Constraints;
using Text2ERL.Model.Entities;
using Text2ERL.Model.Relations;
using Text2ERL.Model.Types;

ERLModel model = new ERLModel
{
    Entities = new List<Entity>
    {
        new Entity { Name = "ProductType", Attributes = new List<Text2ERL.Model.Attributes.Attribute>{
            new Text2ERL.Model.Attributes.Attribute
            {
                Name = "Name",
                Type = "String"
            }
        } },
        new Entity { Name = "Catalog" },
        new Entity { Name = "Cashier" },
        new Entity { Name = "CashRegister" },
        new Entity { Name = "Receipt" },
        new Entity { Name = "Sale" }
    },
    Relationships = new List<Relation>(),
    Constraints = new List<Constraint>(),
    GeneralizationSpecializations = new List<GeneralizationSpecialization>(),
    Types = new List<SemanticType>()
};



var entities = model.Entities.Select(e =>
        new
        {
            EntityName = e.Name,
            Attributes = e.Attributes.Select(a => new
            {
                Name = a.Name,
                Type = a.Type,
            }).ToList()
        }).ToList();

var templatePath = Path.Combine(AppContext.BaseDirectory, "templates", "define_entity.scriban-cs");
var templateContent = File.ReadAllText(templatePath);
var template = Template.Parse(templateContent);



foreach (var entity in entities)
{
    var result = template.Render(entity, m => m.Name); // => "Hello World!" 
    Console.WriteLine(result);
}