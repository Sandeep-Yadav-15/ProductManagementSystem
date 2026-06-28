using FluentValidation;
using ProductManagementSystem.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductManagementSystem.Application.Validators
{
    public class CreateProductValidator : AbstractValidator<CreateProductDto>
    {
        public CreateProductValidator() 
        {
            RuleFor(x => x.ProductName).NotEmpty().WithMessage("Product Name is required.").MaximumLength(255);
            RuleFor(x => x.CreatedBy).NotEmpty().WithMessage("Created By is required.").MaximumLength(100);
        }
    }
}
