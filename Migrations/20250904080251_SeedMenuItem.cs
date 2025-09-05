using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MangoFusion_API.Migrations
{
    /// <inheritdoc />
    public partial class SeedMenuItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "Category", "Description", "Image", "Name", "Price", "SpecialTag" },
                values: new object[,]
                {
                    { 1, "Appetizer", "Crispy and savory Indian pastry filled with spiced potatoes and peas.", "", "Samosa", 15.0, "" },
                    { 2, "Appetizer", "Marinated cubes of paneer cheese grilled to perfection, served with mint chutney.", "", "Paneer Tikka", 13.99, "" },
                    { 3, "Entree", "Tender pieces of chicken cooked in a creamy tomato-based sauce, served with basmati rice.", "", "Chicken Tikka Masala", 20.989999999999998, "" },
                    { 4, "Bread", "Soft and fluffy Indian bread topped with garlic and butter, perfect for scooping up curries.", "", "Garlic Naan", 5.9900000000000002, "" },
                    { 5, "Dessert", "Deep-fried dumplings made from milk solids, soaked in a sweet syrup flavored with cardamom and rose water.", "", "Gulab Jamun", 7.9900000000000002, "" },
                    { 6, "Beverage", "A refreshing yogurt-based drink blended with ripe mangoes and a hint of cardamom.", "", "Mango Lassi", 4.9900000000000002, "" },
                    { 7, "Entree", "Succulent chicken pieces cooked in a rich and creamy tomato sauce, served with naan bread.", "", "Butter Chicken", 19.989999999999998, "" },
                    { 8, "Entree", "Spicy chickpea curry served with deep-fried bread, a popular North Indian dish.", "", "Chole Bhature", 18.989999999999998, "" },
                    { 9, "Entree", "Crispy rice and lentil crepe filled with a spiced potato mixture, served with coconut chutney and sambar.", "", "Masala Dosa", 14.99, "" },
                    { 10, "Entree", "Aromatic lamb curry cooked with a blend of spices, yogurt, and tomatoes, served with basmati rice.", "", "Rogan Josh", 21.989999999999998, "" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
