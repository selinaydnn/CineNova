using CineNova.EntityLayer.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CinaNova.BusinessLayer.ValidationRules
{
    public class CategoryValidator : AbstractValidator<Category>
    {
        public CategoryValidator()
                {
                    RuleFor(x => x.CategoryName).NotEmpty().WithMessage("Kategori Adı Boş Geçilemez");
                    RuleFor(x => x.Icon).NotEmpty().WithMessage("İkon Boş Geçilemez");
                    RuleFor(x => x.CategoryName).MinimumLength(3).WithMessage("Lütfen en az 3 karakter veri girişi yapınız").MaximumLength(20).WithMessage("Lütfen en fazla 20 karakter veri girişi yapınız");

        }
    }
}
