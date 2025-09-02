using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Helper
{
    public static class ValidatorHelper
    {

        public static void Validate(object value)
        {
            ValidationContext validationContext = new ValidationContext(value);
            
            List<ValidationResult> validationResults = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(value,validationContext,validationResults,true);

            if (!isValid)
            {
                foreach (var erro in validationResults)
                {
                    throw new ArgumentException($"{erro.MemberNames}:{erro.ErrorMessage}");
                }
            }
        }
    }
}
