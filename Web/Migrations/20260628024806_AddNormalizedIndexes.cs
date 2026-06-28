using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FestivalTickets.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddNormalizedIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Packages_FestivalId_Name",
                table: "Packages",
                columns: new[] { "FestivalId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Items_Type_Name",
                table: "Items",
                columns: new[] { "Type", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Festivals_Name_StartDate",
                table: "Festivals",
                columns: new[] { "Name", "StartDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CustomerId_BookingDate",
                table: "Bookings",
                columns: new[] { "CustomerId", "BookingDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Packages_FestivalId_Name",
                table: "Packages");

            migrationBuilder.DropIndex(
                name: "IX_Items_Type_Name",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Festivals_Name_StartDate",
                table: "Festivals");

            migrationBuilder.DropIndex(
                name: "IX_Customers_Email",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_CustomerId_BookingDate",
                table: "Bookings");

        }
    }
}
