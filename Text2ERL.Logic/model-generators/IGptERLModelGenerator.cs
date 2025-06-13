using Text2ERL.Model;

namespace Text2ERL.Logic
{
    public interface IGptERLModelGenerator
    {
        public Task<string>  GenerateModelAsync(string text);
    }
}
