using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ETL.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PULocation_Tip",
                table: "Trips",
                column: "PULocationID")
                .Annotation("SqlServer:Include", new[] { "tip_amount" });

            migrationBuilder.CreateIndex(
                name: "IX_TripDistance",
                table: "Trips",
                column: "trip_distance");

            migrationBuilder.CreateIndex(
                name: "IX_TripDuration",
                table: "Trips",
                columns: new[] { "tpep_pickup_datetime", "tpep_dropoff_datetime" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PULocation_Tip",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_TripDistance",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_TripDuration",
                table: "Trips");
        }
    }
}
