using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Cookbook.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    CookingMinutes = table.Column<int>(type: "INTEGER", nullable: false),
                    Servings = table.Column<int>(type: "INTEGER", nullable: false),
                    Ingredients = table.Column<string>(type: "TEXT", nullable: false),
                    Steps = table.Column<string>(type: "TEXT", nullable: false),
                    AuthorId = table.Column<int>(type: "INTEGER", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.Id);
                    table.CheckConstraint("CK_Recipes_CookingMinutes", "CookingMinutes > 0");
                    table.CheckConstraint("CK_Recipes_Servings", "Servings > 0");
                    table.ForeignKey(
                        name: "FK_Recipes_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Recipes_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Анна Орлова" },
                    { 2, "Олег Волков" },
                    { 3, "Софья Миронова" },
                    { 4, "Марк Титов" },
                    { 5, "Инна Белова" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Завтраки" },
                    { 2, "Салаты" },
                    { 3, "Супы" },
                    { 4, "Основные блюда" },
                    { 5, "Десерты" }
                });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "Id", "AuthorId", "CategoryId", "CookingMinutes", "Ingredients", "Servings", "Steps", "Title" },
                values: new object[,]
                {
                    { 1, 3, 1, 10, "[\"80 \\u0433 \\u043E\\u0432\\u0441\\u044F\\u043D\\u044B\\u0445 \\u0445\\u043B\\u043E\\u043F\\u044C\\u0435\\u0432\",\"400 \\u043C\\u043B \\u043C\\u043E\\u043B\\u043E\\u043A\\u0430\",\"1 \\u0431\\u0430\\u043D\\u0430\\u043D\"]", 2, "[\"\\u0414\\u043E\\u0432\\u0435\\u0434\\u0438\\u0442\\u0435 \\u043C\\u043E\\u043B\\u043E\\u043A\\u043E \\u0434\\u043E \\u043A\\u0438\\u043F\\u0435\\u043D\\u0438\\u044F.\",\"\\u0412\\u0441\\u044B\\u043F\\u044C\\u0442\\u0435 \\u0445\\u043B\\u043E\\u043F\\u044C\\u044F \\u0438 \\u0432\\u0430\\u0440\\u0438\\u0442\\u0435 5 \\u043C\\u0438\\u043D\\u0443\\u0442, \\u043F\\u043E\\u043C\\u0435\\u0448\\u0438\\u0432\\u0430\\u044F.\",\"\\u041D\\u0430\\u0440\\u0435\\u0436\\u044C\\u0442\\u0435 \\u0431\\u0430\\u043D\\u0430\\u043D \\u043A\\u0440\\u0443\\u0436\\u043E\\u0447\\u043A\\u0430\\u043C\\u0438 \\u0438 \\u0434\\u043E\\u0431\\u0430\\u0432\\u044C\\u0442\\u0435 \\u0432 \\u043A\\u0430\\u0448\\u0443.\"]", "Овсянка с бананом" },
                    { 2, 1, 2, 5, "[\"2 \\u043E\\u0433\\u0443\\u0440\\u0446\\u0430\",\"3 \\u0432\\u0435\\u0442\\u043E\\u0447\\u043A\\u0438 \\u0443\\u043A\\u0440\\u043E\\u043F\\u0430\",\"2 \\u0441\\u0442. \\u043B. \\u0441\\u043C\\u0435\\u0442\\u0430\\u043D\\u044B\",\"\\u0429\\u0435\\u043F\\u043E\\u0442\\u043A\\u0430 \\u0441\\u043E\\u043B\\u0438\"]", 2, "[\"\\u041D\\u0430\\u0440\\u0435\\u0436\\u044C\\u0442\\u0435 \\u043E\\u0433\\u0443\\u0440\\u0446\\u044B \\u0438 \\u043C\\u0435\\u043B\\u043A\\u043E \\u043F\\u043E\\u0440\\u0443\\u0431\\u0438\\u0442\\u0435 \\u0443\\u043A\\u0440\\u043E\\u043F.\",\"\\u041F\\u043E\\u0441\\u043E\\u043B\\u0438\\u0442\\u0435 \\u0438 \\u0437\\u0430\\u043F\\u0440\\u0430\\u0432\\u044C\\u0442\\u0435 \\u0441\\u043C\\u0435\\u0442\\u0430\\u043D\\u043E\\u0439.\"]", "Салат из огурцов с укропом" },
                    { 3, 5, 3, 30, "[\"500 \\u0433 \\u043E\\u0447\\u0438\\u0449\\u0435\\u043D\\u043D\\u043E\\u0439 \\u0442\\u044B\\u043A\\u0432\\u044B\",\"400 \\u043C\\u043B \\u043E\\u0432\\u043E\\u0449\\u043D\\u043E\\u0433\\u043E \\u0431\\u0443\\u043B\\u044C\\u043E\\u043D\\u0430\",\"100 \\u043C\\u043B \\u0441\\u043B\\u0438\\u0432\\u043E\\u043A\"]", 3, "[\"\\u041D\\u0430\\u0440\\u0435\\u0436\\u044C\\u0442\\u0435 \\u0442\\u044B\\u043A\\u0432\\u0443 \\u043A\\u0443\\u0431\\u0438\\u043A\\u0430\\u043C\\u0438.\",\"\\u0412\\u0430\\u0440\\u0438\\u0442\\u0435 \\u0432 \\u0431\\u0443\\u043B\\u044C\\u043E\\u043D\\u0435 \\u0434\\u043E \\u043C\\u044F\\u0433\\u043A\\u043E\\u0441\\u0442\\u0438 \\u043E\\u043A\\u043E\\u043B\\u043E 20 \\u043C\\u0438\\u043D\\u0443\\u0442.\",\"\\u0418\\u0437\\u043C\\u0435\\u043B\\u044C\\u0447\\u0438\\u0442\\u0435 \\u043F\\u043E\\u0433\\u0440\\u0443\\u0436\\u043D\\u044B\\u043C \\u0431\\u043B\\u0435\\u043D\\u0434\\u0435\\u0440\\u043E\\u043C, \\u0432\\u043B\\u0435\\u0439\\u0442\\u0435 \\u0441\\u043B\\u0438\\u0432\\u043A\\u0438 \\u0438 \\u043F\\u0440\\u043E\\u0433\\u0440\\u0435\\u0439\\u0442\\u0435.\"]", "Тыквенный суп-пюре" },
                    { 4, 2, 4, 20, "[\"180 \\u0433 \\u0441\\u043F\\u0430\\u0433\\u0435\\u0442\\u0442\\u0438\",\"2 \\u0437\\u0443\\u0431\\u0447\\u0438\\u043A\\u0430 \\u0447\\u0435\\u0441\\u043D\\u043E\\u043A\\u0430\",\"2 \\u0441\\u0442. \\u043B. \\u043E\\u043B\\u0438\\u0432\\u043A\\u043E\\u0432\\u043E\\u0433\\u043E \\u043C\\u0430\\u0441\\u043B\\u0430\",\"\\u0421\\u043E\\u043B\\u044C \\u043F\\u043E \\u0432\\u043A\\u0443\\u0441\\u0443\"]", 2, "[\"\\u041E\\u0442\\u0432\\u0430\\u0440\\u0438\\u0442\\u0435 \\u0441\\u043F\\u0430\\u0433\\u0435\\u0442\\u0442\\u0438 \\u0432 \\u043F\\u043E\\u0434\\u0441\\u043E\\u043B\\u0435\\u043D\\u043D\\u043E\\u0439 \\u0432\\u043E\\u0434\\u0435 \\u0438 \\u0441\\u043B\\u0435\\u0439\\u0442\\u0435 \\u0432\\u043E\\u0434\\u0443.\",\"\\u041F\\u0440\\u043E\\u0433\\u0440\\u0435\\u0439\\u0442\\u0435 \\u043B\\u043E\\u043C\\u0442\\u0438\\u043A\\u0438 \\u0447\\u0435\\u0441\\u043D\\u043E\\u043A\\u0430 \\u0432 \\u043C\\u0430\\u0441\\u043B\\u0435 \\u043E\\u0434\\u043D\\u0443 \\u043C\\u0438\\u043D\\u0443\\u0442\\u0443.\",\"\\u041F\\u0435\\u0440\\u0435\\u043C\\u0435\\u0448\\u0430\\u0439\\u0442\\u0435 \\u0441\\u043F\\u0430\\u0433\\u0435\\u0442\\u0442\\u0438 \\u0441 \\u043C\\u0430\\u0441\\u043B\\u043E\\u043C \\u0438 \\u0447\\u0435\\u0441\\u043D\\u043E\\u043A\\u043E\\u043C.\"]", "Спагетти с чесноком" },
                    { 5, 4, 5, 35, "[\"2 \\u044F\\u0431\\u043B\\u043E\\u043A\\u0430\",\"2 \\u0447. \\u043B. \\u0441\\u0430\\u0445\\u0430\\u0440\\u0430\",\"\\u041F\\u043E\\u043B\\u043E\\u0432\\u0438\\u043D\\u0430 \\u0447\\u0430\\u0439\\u043D\\u043E\\u0439 \\u043B\\u043E\\u0436\\u043A\\u0438 \\u043A\\u043E\\u0440\\u0438\\u0446\\u044B\"]", 2, "[\"\\u0420\\u0430\\u0437\\u043E\\u0433\\u0440\\u0435\\u0439\\u0442\\u0435 \\u0434\\u0443\\u0445\\u043E\\u0432\\u043A\\u0443 \\u0434\\u043E 180 \\u00B0C.\",\"\\u0423\\u0434\\u0430\\u043B\\u0438\\u0442\\u0435 \\u0441\\u0435\\u0440\\u0434\\u0446\\u0435\\u0432\\u0438\\u043D\\u044B \\u044F\\u0431\\u043B\\u043E\\u043A \\u0438 \\u0437\\u0430\\u043F\\u043E\\u043B\\u043D\\u0438\\u0442\\u0435 \\u0441\\u043C\\u0435\\u0441\\u044C\\u044E \\u0441\\u0430\\u0445\\u0430\\u0440\\u0430 \\u0441 \\u043A\\u043E\\u0440\\u0438\\u0446\\u0435\\u0439.\",\"\\u0417\\u0430\\u043F\\u0435\\u043A\\u0430\\u0439\\u0442\\u0435 25 \\u043C\\u0438\\u043D\\u0443\\u0442 \\u0434\\u043E \\u043C\\u044F\\u0433\\u043A\\u043E\\u0441\\u0442\\u0438.\"]", "Печёные яблоки с корицей" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_AuthorId",
                table: "Recipes",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_CategoryId",
                table: "Recipes",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Recipes");

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
