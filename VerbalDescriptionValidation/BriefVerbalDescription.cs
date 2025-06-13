namespace VerbalDescriptionValidation
{
    public class BriefVerbalDescription : IPrompt
    {
        public string GetPrompt()
        {
            return @"You are an expert in conceptual modeling.  
Analyze the following textual model description.

For your analysis, please do the following:
1. **Ambiguous Entity Candidates:**  
   List all names or terms that are used ambiguously (e.g., they appear to refer to more than one thing or are inconsistently used), and which could be interpreted as potential entities.
2. **Undefined Relationships:**  
   List any relationships that are mentioned but not clearly defined (for example, relationships lacking clear participating entities or without a description of what connects them).
3. **Incomplete Cardinalities or Mappings:**  
   Identify any relationships where cardinality or mapping details are missing or incomplete (for example, missing information about how many entities participate, or directionality).
4. **Problematic Sentences:**  
   Point out any sentences that are confusing, contradictory, unrelated to the domain model, or otherwise problematic. For each, briefly explain the issue.

Please use clear, numbered lists under each section.  
If a section has no issues, simply state ""No issues found.""


";
        }
    }
}
