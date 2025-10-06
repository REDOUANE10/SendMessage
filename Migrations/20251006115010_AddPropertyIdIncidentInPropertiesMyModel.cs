using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonApiCore.Migrations
{
    /// <inheritdoc />
    public partial class AddPropertyIdIncidentInPropertiesMyModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Messages_IncidentId",
                table: "Messages",
                column: "IncidentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Incidents_IncidentId",
                table: "Messages",
                column: "IncidentId",
                principalTable: "Incidents",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Incidents_IncidentId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_IncidentId",
                table: "Messages");
        }
    }
}
