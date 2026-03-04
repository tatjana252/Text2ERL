using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VerbalDescriptionValidation
{
    public class ExtractErrorsPromt : IPrompt
    {
        public string GetPrompt()
        {
            return "You are an expert in conceptual (ER/EER) modeling. Check the quality of the following verbal description used for ER modeling. Report only issues that are important for correct and unambiguous entity–relationship modeling. Do not comment on stylistic or minor wording differences.\n\n" +
        "In particular, verify that relationships are clearly defined on both sides. A missing relationship mapping should be reported only if one side of a relationship is completely absent in the entire description.\n\n" +
        "Example:\n" +
        "Description: \"A customer places many orders. Each order is placed by exactly one customer.\"\n" +
        "Result: No missing relationship mapping (both sides are present).\n\n" +
        "Description: \"Each order contains multiple products.\"\n" +
        "Result: Missing relationship mapping from Product to Order.\n Before sending result if result is no missing mappings then remove it. Don't show when there are no missing mappings.";

        }
    }
}
