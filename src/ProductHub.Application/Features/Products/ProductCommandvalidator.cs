using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Features.Products
{
    public sealed class ProductCommandvalidator : AbstractValidator<ProductCommand>
    {
        public ProductCommandvalidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(250);

            RuleFor(x => x.Colour)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Price)
                .GreaterThan(0);

            RuleFor(x => x.Quantity)
                .GreaterThan(0);
        }
    }
}
