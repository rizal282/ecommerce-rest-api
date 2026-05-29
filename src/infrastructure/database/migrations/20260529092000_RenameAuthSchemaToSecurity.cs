using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModularCommerceApi.src.infrastructure.database.migrations
{
    /// <inheritdoc />
    [Migration("20260529092000_RenameAuthSchemaToSecurity")]
    public partial class RenameAuthSchemaToSecurity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER SCHEMA auth RENAME TO security;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER SCHEMA security RENAME TO auth;");
        }
    }
}
