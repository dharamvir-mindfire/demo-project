using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class Pendingupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7de6b658-4034-4dd8-9480-bb985e5c578e",
                column: "ConcurrencyStamp",
                value: "5ed80294-c6e7-42ec-8039-1cdb82729e6b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7e51f693-ff34-49fe-a998-d53192b40e51",
                column: "ConcurrencyStamp",
                value: "2eade426-7951-466b-a5b8-84b83ac39164");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7de6b658-4034-4dd8-9480-bb985e5j778e",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "75357761-e952-4bed-adbb-9abd1de486f4", "857780c8-ffa9-471c-9ff8-41bde88f5e40" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7de6b658-4034-4dd8-9480-bb985e5c578e",
                column: "ConcurrencyStamp",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7e51f693-ff34-49fe-a998-d53192b40e51",
                column: "ConcurrencyStamp",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7de6b658-4034-4dd8-9480-bb985e5j778e",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "509460e0-da25-4ca1-ad58-ec72fc49f2eb", "77796379-fe19-4de0-99e6-5b3a93ac7753" });
        }
    }
}
