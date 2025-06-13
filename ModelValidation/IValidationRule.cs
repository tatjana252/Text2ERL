using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text2ERL.Logic.ModelValidator
{
    public interface IValidationRule<T>
    {
        ValidationResult[] Validate(T value);
    }
}
