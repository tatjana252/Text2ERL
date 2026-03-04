using System.Text.Json.Serialization;
using TEXTER.Logic.Pipeline;

namespace TEXTER.Domain;

public class ErlModel
{
    [JsonPropertyName("entities")]
    public List<Entity> Entities { get; set; } = new();

    [JsonPropertyName("relationships")]
    public List<Relationship> Relationships { get; set; } = new();
}

public static class ErlModelPrint
{
    public static void Print(this ErlModel model, PipelineContext context)
    {
        Console.WriteLine("\n" + new string('═', 80));
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("                       EER MODEL OUTPUT");
        Console.ResetColor();
        Console.WriteLine(new string('═', 80) + "\n");

        var modelType = model.GetType();

        // --- ENTITIES ---
        var entitiesProp = modelType.GetProperties()
            .FirstOrDefault(p => p.Name.Contains("Entit", StringComparison.OrdinalIgnoreCase));
        if (entitiesProp?.GetValue(model) is System.Collections.IEnumerable entities)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("ENTITIES");
            Console.ResetColor();

            int idx = 1;
            foreach (var entity in entities)
            {
                var entityType = entity.GetType();
                var nameProp = entityType.GetProperties()
                    .FirstOrDefault(p => p.Name.Equals("Name", StringComparison.OrdinalIgnoreCase)
                                      || p.Name.Equals("EntityName", StringComparison.OrdinalIgnoreCase));
                string entityName = nameProp?.GetValue(entity)?.ToString() ?? "Unknown";

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"  ┌─── Entity {idx}: {entityName} ───");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                // Attributes
                var attrsProp = entityType.GetProperties()
                    .FirstOrDefault(p => p.Name.Contains("Attrib", StringComparison.OrdinalIgnoreCase)
                                      || p.Name.Contains("Propert", StringComparison.OrdinalIgnoreCase));
                if (attrsProp?.GetValue(entity) is System.Collections.IEnumerable attributes)
                {
                    foreach (var attr in attributes)
                    {
                        var attrType = attr.GetType();
                        var attrNameProp = attrType.GetProperties()
                            .FirstOrDefault(p => p.Name.Equals("Name", StringComparison.OrdinalIgnoreCase)
                                              || p.Name.Equals("AttributeName", StringComparison.OrdinalIgnoreCase));
                        string attrName = attrNameProp?.GetValue(attr)?.ToString() ?? attr.ToString()!;

                        // Check if primary key / key attribute
                        var keyProp = attrType.GetProperties()
                            .FirstOrDefault(p => p.Name.Contains("Key", StringComparison.OrdinalIgnoreCase)
                                              || p.Name.Contains("Primary", StringComparison.OrdinalIgnoreCase)
                                              || p.Name.Contains("IsId", StringComparison.OrdinalIgnoreCase));
                        bool isKey = false;
                        if (keyProp != null)
                        {
                            var keyVal = keyProp.GetValue(attr);
                            isKey = keyVal is true;
                        }

                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        if (isKey)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("🔑 ");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("   ");
                        }

                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(attrName);

                        // Print other attribute properties (type, etc.)
                        var otherProps = attrType.GetProperties()
                            .Where(p => !p.Name.Equals(attrNameProp?.Name, StringComparison.OrdinalIgnoreCase)
                                     && !p.Name.Contains("Key", StringComparison.OrdinalIgnoreCase)
                                     && !p.Name.Contains("Primary", StringComparison.OrdinalIgnoreCase)
                                     && !p.Name.Contains("IsId", StringComparison.OrdinalIgnoreCase));
                        var extras = new List<string>();
                        foreach (var op in otherProps)
                        {
                            var val = op.GetValue(attr);
                            if (val != null && val.ToString() != "")
                                extras.Add($"{op.Name}: {val}");
                        }
                        if (extras.Count > 0)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.Write($"  ({string.Join(", ", extras)})");
                        }
                        Console.WriteLine();
                    }
                }
                else
                {
                    // If attributes is a string or simple type, just print all properties
                    var allProps = entityType.GetProperties()
                        .Where(p => p != nameProp && p != attrsProp);
                    foreach (var p in allProps)
                    {
                        var val = p.GetValue(entity);
                        if (val != null)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.Write("  │   ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{p.Name}: {val}");
                        }
                    }
                }

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  └" + new string('─', 40));
                Console.ResetColor();
                Console.WriteLine();
                idx++;
            }
        }

        // --- RELATIONS ---
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("  RELATIONSHIPS");
        Console.ResetColor();

        int rIdx = 1;
        foreach (var rel in model.Relationships)
        {
            var relType = rel.GetType();
            var props = relType.GetProperties();

            // Try to find source/target/verb/cardinality
            string source = rel.SourceEntity;
            string target = rel.DestinationEntity;
            string verb = rel.Name;
            string cardSource = $"({rel.Cardinality.LowerBound},{rel.Cardinality.UpperBound})";
            string cardTarget = $"({rel.InverseCardinality.LowerBound},{rel.InverseCardinality.UpperBound})";

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"  {rIdx,2}. ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(source);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            if (!string.IsNullOrEmpty(cardSource))
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($" [{cardSource}]");
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($" ──({verb})──▶ ");
            if (!string.IsNullOrEmpty(cardTarget))
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"[{cardTarget}] ");
            }
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(target);

            rIdx++;
        }
        Console.ResetColor();
        Console.WriteLine();

        Console.WriteLine(new string('═', 80) + "\n");
    }
}
