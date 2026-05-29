using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModularCommerceApi.src.infrastructure.database.migrations
{
    /// <inheritdoc />
    public partial class AddModuleSchemas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "auth");

            migrationBuilder.EnsureSchema(
                name: "cart");

            migrationBuilder.EnsureSchema(
                name: "category");

            migrationBuilder.EnsureSchema(
                name: "checkout");

            migrationBuilder.EnsureSchema(
                name: "customer");

            migrationBuilder.EnsureSchema(
                name: "discount");

            migrationBuilder.EnsureSchema(
                name: "inventory");

            migrationBuilder.EnsureSchema(
                name: "notification");

            migrationBuilder.EnsureSchema(
                name: "order");

            migrationBuilder.EnsureSchema(
                name: "payment");

            migrationBuilder.EnsureSchema(
                name: "product");

            migrationBuilder.EnsureSchema(
                name: "review");

            migrationBuilder.EnsureSchema(
                name: "shipping");

            migrationBuilder.RenameTable(
                name: "products",
                newName: "products",
                newSchema: "product");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "products",
                schema: "product",
                newName: "products");

            migrationBuilder.DropSchema(
                name: "auth");

            migrationBuilder.DropSchema(
                name: "cart");

            migrationBuilder.DropSchema(
                name: "category");

            migrationBuilder.DropSchema(
                name: "checkout");

            migrationBuilder.DropSchema(
                name: "customer");

            migrationBuilder.DropSchema(
                name: "discount");

            migrationBuilder.DropSchema(
                name: "inventory");

            migrationBuilder.DropSchema(
                name: "notification");

            migrationBuilder.DropSchema(
                name: "order");

            migrationBuilder.DropSchema(
                name: "payment");

            migrationBuilder.DropSchema(
                name: "product");

            migrationBuilder.DropSchema(
                name: "review");

            migrationBuilder.DropSchema(
                name: "shipping");
        }
    }
}
