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
            return "You are an expert in conceptual modeling and entity-relationship extraction from natural language text.\nGiven the following verbal (textual) model, analyze it and extract information according to these instructions:\nPotential Synonyms: Identify groups of entity names that may be synonyms (i.e., different words/phrases that might refer to the same concept in the domain). For each group, briefly explain why you consider them synonyms.\nConfusing Sentences: Identify sentences or fragments that are confusing, ambiguous, or difficult to interpret in the context of entity-relationship modeling. For each, provide the original sentence or fragment and a brief comment about what makes it confusing.\nIdentify relationships between entities described in the text. For each relationship, determine whether both directional mappings are explicitly defined somewhere in the text (even if in different sentences). Only include a missing mapping if it is completely absent across the entire description. Also check whether key details such as cardinality or direction are missing or unclear. For each issue found, quote the relevant sentence that defines the relationship, and clearly explain what part is missing and why it matters. Important: Do not report a mapping as missing if the reverse direction is stated elsewhere in the text, even if in a different sentence.\nIrrelevant Fragments: Find sentences or sentence fragments that are irrelevant for entity-relationship modeling (for example, general statements, metadata, unrelated information, etc.). Return the original fragment only.";
        }
    }
}
