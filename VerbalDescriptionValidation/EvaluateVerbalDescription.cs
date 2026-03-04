namespace VerbalDescriptionValidation
{
    public class EvaluateVerbalDescription : IPrompt
    {
        public string GetPrompt()
        {
            return "You are an expert in conceptual modeling.\r\nAnalyze the following model description.\r\n\r\nFor each of these criteria, do three things:\r\n1. List any issues or problems, with a brief explanation.\r\n2. Rate the text from 1 (very poor) to 5 (excellent), with a brief justification. Use this scale: 1 = major issues, 3 = acceptable, 5 = excellent.\r\n3. Suggest one or two concrete improvements for any issues found.\r\n\r\nCriteria:\r\n- Coherence: Logical flow and internal consistency.\r\n- Relevance: Only sentences that belong in the model.\r\n- Completeness: All relationships described clearly and fully.\r\n- Ambiguity: No vague or unclear language.\r\n\r\nBe concise and use the following format:\r\n\r\nCoherence:\r\n- Issues: ...\r\n- Rating: X/5 (Justification)\r\n- Suggestions: ...\r\n\r\nRelevance:\r\n- Issues: ...\r\n- Rating: X/5 (Justification)\r\n- Suggestions: ...\r\n\r\nCompleteness:\r\n- Issues: ...\r\n- Rating: X/5 (Justification)\r\n- Suggestions: ...\r\n\r\nAmbiguity:\r\n- Issues: ...\r\n- Rating: X/5 (Justification)\r\n- Suggestions: ...\r\n\r\nModel description:\r\n";
        }
    }
}
