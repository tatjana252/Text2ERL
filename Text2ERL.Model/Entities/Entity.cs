using Text2ERL.Model.Constraints;
using Attribute = Text2ERL.Model.Attributes.Attribute;


namespace Text2ERL.Model.Entities
{
    public class Entity 
    {
        public string Name { get; set; }
        public List<Attribute>? Attributes { get; set; } = new List<Attribute>();
        public List<Constraint>? Constraints { get; set; } = new List<Constraint> { };

        public override bool Equals(object? obj)
        {
            return obj is Entity entity &&
                   Name == entity.Name;
        }
    }
}
