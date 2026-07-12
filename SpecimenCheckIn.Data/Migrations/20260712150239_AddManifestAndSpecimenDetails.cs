using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpecimenCheckIn.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddManifestAndSpecimenDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "Specimens",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReceivedAt",
                table: "Specimens",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceivedBy",
                table: "Specimens",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Site",
                table: "Specimens",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Bay",
                table: "Manifests",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Clinic",
                table: "Manifests",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sender",
                table: "Manifests",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Provider",
                table: "Specimens");

            migrationBuilder.DropColumn(
                name: "ReceivedAt",
                table: "Specimens");

            migrationBuilder.DropColumn(
                name: "ReceivedBy",
                table: "Specimens");

            migrationBuilder.DropColumn(
                name: "Site",
                table: "Specimens");

            migrationBuilder.DropColumn(
                name: "Bay",
                table: "Manifests");

            migrationBuilder.DropColumn(
                name: "Clinic",
                table: "Manifests");

            migrationBuilder.DropColumn(
                name: "Sender",
                table: "Manifests");
        }
    }
}
