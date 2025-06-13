using ErlDiagram;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Text2ERL.Model;

namespace Text2ERL.Logic.diagram_conversion
{
    public static class ConvertToDiagram
    {
        public static DiagramModel GetDiagramModel(this ERLModel model)
        {
            DiagramModel result = new DiagramModel();


            foreach (var entity in model.Entities) {
                result.Nodes.Add(
                    new Node
                    {
                        Category = NodeCategory.Entity,
                        Key = entity.Name,
                        Text = entity.Name,
                    }
                    );
                foreach (var attribute in entity.Attributes) {
                    result.Nodes.Add(
                        new Node
                        {
                            Category = NodeCategory.Attribute,
                            Key = entity.Name+"_"+attribute.Name,
                            Text = attribute.Name,
                        });
                    result.Links.Add(new Link
                    {
                        From = entity.Name,
                        To = entity.Name + "_" + attribute.Name,
                        Category = LinkCategory.Normal
                    });
                
                }
            }

            foreach (var rel in model.Relationships)
            {
                result.Nodes.Add(new Node
                {
                    Category = NodeCategory.Relationship,
                    Key = $"{rel.Name}_{rel.Mapping1.DomainEntity.Name}_{rel.Mapping2.DomainEntity.Name}",
                    Text = rel.Name
                    
                });
                result.Links.Add(
                    new Link
                    {
                        From = rel.Mapping1.DomainEntity.Name,
                        To = $"{rel.Name}_{rel.Mapping1.DomainEntity.Name}_{rel.Mapping2.DomainEntity.Name}",
                        Category = LinkCategory.Normal,
                        ToCard = $"({rel.Mapping1.LowerBound.Value},{rel.Mapping1.UpperBound.Value})"

                    });
                result.Links.Add(
                 new Link
                 {
                     From = $"{rel.Name}_{rel.Mapping1.DomainEntity.Name}_{rel.Mapping2.DomainEntity.Name}",
                     To = rel.Mapping2.DomainEntity.Name,
                     Category= LinkCategory.Normal,
                     ToCard = $"({rel.Mapping2.LowerBound.Value},{rel.Mapping2.UpperBound.Value})"
                 });

            }


            return result;
        }
    }
}
