using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ThorsWeather.Migrations
{
    /// <inheritdoc />
    public partial class AddGeometry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Value",
                table: "ObservationProperties",
                newName: "Properties_Value");

            migrationBuilder.RenameColumn(
                name: "StationId",
                table: "ObservationProperties",
                newName: "Properties_StationId");

            migrationBuilder.RenameColumn(
                name: "ParameterId",
                table: "ObservationProperties",
                newName: "Properties_ParameterId");

            migrationBuilder.RenameColumn(
                name: "Observed",
                table: "ObservationProperties",
                newName: "Properties_Observed");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "ObservationProperties",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<string>(
                name: "Geometry_Coordinates",
                table: "ObservationProperties",
                type: "TEXT",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "Geometry_Type",
                table: "ObservationProperties",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "ObservationProperties",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Geometry_Coordinates",
                table: "ObservationProperties");

            migrationBuilder.DropColumn(
                name: "Geometry_Type",
                table: "ObservationProperties");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "ObservationProperties");

            migrationBuilder.RenameColumn(
                name: "Properties_Value",
                table: "ObservationProperties",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "Properties_StationId",
                table: "ObservationProperties",
                newName: "StationId");

            migrationBuilder.RenameColumn(
                name: "Properties_ParameterId",
                table: "ObservationProperties",
                newName: "ParameterId");

            migrationBuilder.RenameColumn(
                name: "Properties_Observed",
                table: "ObservationProperties",
                newName: "Observed");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "ObservationProperties",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT")
                .Annotation("Sqlite:Autoincrement", true);
        }
    }
}
