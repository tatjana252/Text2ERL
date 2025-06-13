using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Text2ERL.Model;

namespace CompareERMs.ViewModel
{
    public record EntityViewModel(string Name);
    public record Request
    {
        public int Id { get; set; }
        public string Text { get; set; }
    }
    internal class ERMPairs
    {
        public ERLModel NoHeuristicsERM { get; set; }
        public ERLModel HeuristicsERM { get; set; }
    }
}
