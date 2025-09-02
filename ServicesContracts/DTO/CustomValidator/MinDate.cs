using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesContracts.DTO.CustomValidator
{
    public class MinDate : ValidationAttribute
    {
        public DateTime minDate { get; set; }

        public MinDate(string MinDate)
        {
            this.minDate = DateTime.Parse(MinDate);
            ErrorMessage = $"Date must be earliar than {minDate}";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime dt)
            {
                if (dt < minDate)
                {
                    return new ValidationResult(ErrorMessage);
                }

            }
                return ValidationResult.Success;
        }
    }
}
