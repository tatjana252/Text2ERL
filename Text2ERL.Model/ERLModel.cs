using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Text2ERL.Model.Constraints;
using Text2ERL.Model.Entities;
using Text2ERL.Model.Relations;
using Text2ERL.Model.Types;

namespace Text2ERL.Model
{
    public class ERLModel
    {
        public List<Entity> Entities { get; set; } = [];
        public List<Relation> Relationships { get; set; } = [];
        public List<Constraint> Constraints { get; set; } = [];
        public List<GeneralizationSpecialization> GeneralizationSpecializations { get; set; } = [];
        public List<SemanticType> Types { get; set; } = [];

        public bool IsValid()
        {
            return true;
        }

        public override string? ToString()
        {
            return Entities != null ? string.Join(", ", Entities.Select(e => e.Name)) : string.Empty;
        }
    }
}
