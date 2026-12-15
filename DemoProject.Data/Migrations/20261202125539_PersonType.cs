using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class PersonType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DeleteUsers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeleteUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PersonTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonTypes_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7de6b658-4034-4dd8-9480-bb985e5j778e",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "509460e0-da25-4ca1-ad58-ec72fc49f2eb", "77796379-fe19-4de0-99e6-5b3a93ac7753" });

            migrationBuilder.CreateIndex(
                name: "IX_PersonTypes_PersonId",
                table: "PersonTypes",
                column: "PersonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeleteUsers");

            migrationBuilder.DropTable(
                name: "PersonTypes");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7de6b658-4034-4dd8-9480-bb985e5j778e",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "e982d101-c025-466a-a809-ecb8af704037", "b3501338-735b-4a77-9785-7d684ea6f922" });
        }
    }
}
