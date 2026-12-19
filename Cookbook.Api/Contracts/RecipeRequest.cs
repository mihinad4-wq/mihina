using System.ComponentModel.DataAnnotations;

namespace Cookbook.Api.Contracts;

public class RecipeRequest : IValidatableObject
{
    [Required, MaxLength(150)]
    public required string Title { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Время должно быть больше нуля.")]
    public int CookingMinutes { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Укажите хотя бы одну порцию.")]
    public int Servings { get; set; }

    [Required, MinLength(1)]
    public required string[] Ingredients { get; set; }

    [Required, MinLength(1)]
    public required string[] Steps { get; set; }

    public int AuthorId { get; set; }
    public int CategoryId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Ingredients.Any(string.IsNullOrWhiteSpace))
            yield return new ValidationResult("Укажите каждый ингредиент.", [nameof(Ingredients)]);
        if (Steps.Any(string.IsNullOrWhiteSpace))
            yield return new ValidationResult("Заполните все шаги.", [nameof(Steps)]);
    }
}
