using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HelpDesk.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddApprovedEmails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApprovedEmails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovedEmails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApprovedEmails_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovedEmails_CompanyId",
                table: "ApprovedEmails",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovedEmails_Email",
                table: "ApprovedEmails",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApprovedEmails");
        }
    }
}
