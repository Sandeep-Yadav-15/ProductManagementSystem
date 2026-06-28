using FluentValidation;
using ProductManagementSystem.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductManagementSystem.Application.Validators
{
    public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductValidator() 
        {
            RuleFor(x => x.ProductName).NotEmpty().WithMessage("Product Name is required.").MaximumLength(255);

            RuleFor(x => x.ModifiedBy) .NotEmpty() .WithMessage("Modified By is required.").MaximumLength(100);
        }
    }
}
