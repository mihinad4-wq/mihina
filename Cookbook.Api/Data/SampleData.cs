using Cookbook.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Api.Data;

internal static class SampleData
{
    internal static void Configure(ModelBuilder model)
    {
        model.Entity<Author>().HasData(
            new Author { Id = 1, Name = "Анна Орлова" },
            new Author { Id = 2, Name = "Олег Волков" },
            new Author { Id = 3, Name = "Софья Миронова" },
            new Author { Id = 4, Name = "Марк Титов" },
            new Author { Id = 5, Name = "Инна Белова" });

        model.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Завтраки" },
            new Category { Id = 2, Name = "Салаты" },
            new Category { Id = 3, Name = "Супы" },
            new Category { Id = 4, Name = "Основные блюда" },
            new Category { Id = 5, Name = "Десерты" });

        model.Entity<Recipe>().HasData(
            new Recipe
            {
                Id = 1, AuthorId = 3, CategoryId = 1,
                Title = "Овсянка с бананом", CookingMinutes = 10, Servings = 2,
                Ingredients = ["80 г овсяных хлопьев", "400 мл молока", "1 банан"],
                Steps = ["Доведите молоко до кипения.", "Всыпьте хлопья и варите 5 минут, помешивая.",
                         "Нарежьте банан кружочками и добавьте в кашу."]
            },
            new Recipe
            {
                Id = 2, AuthorId = 1, CategoryId = 2,
                Title = "Салат из огурцов с укропом", CookingMinutes = 5, Servings = 2,
                Ingredients = ["2 огурца", "3 веточки укропа", "2 ст. л. сметаны", "Щепотка соли"],
                Steps = ["Нарежьте огурцы и мелко порубите укроп.", "Посолите и заправьте сметаной."]
            },
            new Recipe
            {
                Id = 3, AuthorId = 5, CategoryId = 3,
                Title = "Тыквенный суп-пюре", CookingMinutes = 30, Servings = 3,
                Ingredients = ["500 г очищенной тыквы", "400 мл овощного бульона", "100 мл сливок"],
                Steps = ["Нарежьте тыкву кубиками.", "Варите в бульоне до мягкости около 20 минут.",
                         "Измельчите погружным блендером, влейте сливки и прогрейте."]
            },
            new Recipe
            {
                Id = 4, AuthorId = 2, CategoryId = 4,
                Title = "Спагетти с чесноком", CookingMinutes = 20, Servings = 2,
                Ingredients = ["180 г спагетти", "2 зубчика чеснока", "2 ст. л. оливкового масла", "Соль по вкусу"],
                Steps = ["Отварите спагетти в подсоленной воде и слейте воду.",
                         "Прогрейте ломтики чеснока в масле одну минуту.", "Перемешайте спагетти с маслом и чесноком."]
            },
            new Recipe
            {
                Id = 5, AuthorId = 4, CategoryId = 5,
                Title = "Печёные яблоки с корицей", CookingMinutes = 35, Servings = 2,
                Ingredients = ["2 яблока", "2 ч. л. сахара", "Половина чайной ложки корицы"],
                Steps = ["Разогрейте духовку до 180 °C.", "Удалите сердцевины яблок и заполните смесью сахара с корицей.",
                         "Запекайте 25 минут до мягкости."]
            });
    }
}
