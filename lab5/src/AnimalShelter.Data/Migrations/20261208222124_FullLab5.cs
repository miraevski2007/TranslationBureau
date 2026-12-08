using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnimalShelter.Data.Migrations
{
    /// <inheritdoc />
    public partial class FullLab5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdoptionRequests_Animals_AnimalId",
                table: "AdoptionRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_AdoptionRequests_Owners_OwnerId",
                table: "AdoptionRequests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Owners",
                table: "Owners");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Animals",
                table: "Animals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AdoptionRequests",
                table: "AdoptionRequests");

            migrationBuilder.RenameTable(
                name: "Owners",
                newName: "owners");

            migrationBuilder.RenameTable(
                name: "Animals",
                newName: "animals");

            migrationBuilder.RenameTable(
                name: "AdoptionRequests",
                newName: "adoption_requests");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "owners",
                newName: "phone");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "owners",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "owners",
                newName: "full_name");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "animals",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Species",
                table: "animals",
                newName: "species");

            migrationBuilder.RenameColumn(
                name: "Nickname",
                table: "animals",
                newName: "nickname");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "animals",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "ArrivalDate",
                table: "animals",
                newName: "arrival_date");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "adoption_requests",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "adoption_requests",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "RequestDate",
                table: "adoption_requests",
                newName: "request_date");

            migrationBuilder.RenameColumn(
                name: "OwnerId",
                table: "adoption_requests",
                newName: "owner_id");

            migrationBuilder.RenameColumn(
                name: "AnimalId",
                table: "adoption_requests",
                newName: "animal_id");

            migrationBuilder.RenameIndex(
                name: "IX_AdoptionRequests_OwnerId",
                table: "adoption_requests",
                newName: "IX_adoption_requests_owner_id");

            migrationBuilder.RenameIndex(
                name: "IX_AdoptionRequests_AnimalId",
                table: "adoption_requests",
                newName: "IX_adoption_requests_animal_id");

            migrationBuilder.AddColumn<string>(
                name: "address",
                table: "owners",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "animals",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "arrival_date",
                table: "animals",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<decimal>(
                name: "age_years",
                table: "animals",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "breed",
                table: "animals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "gender",
                table: "animals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "interview_result",
                table: "adoption_requests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_owners",
                table: "owners",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_animals",
                table: "animals",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_adoption_requests",
                table: "adoption_requests",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_adoption_requests_animals_animal_id",
                table: "adoption_requests",
                column: "animal_id",
                principalTable: "animals",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_adoption_requests_owners_owner_id",
                table: "adoption_requests",
                column: "owner_id",
                principalTable: "owners",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_adoption_requests_animals_animal_id",
                table: "adoption_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_adoption_requests_owners_owner_id",
                table: "adoption_requests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_owners",
                table: "owners");

            migrationBuilder.DropPrimaryKey(
                name: "PK_animals",
                table: "animals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_adoption_requests",
                table: "adoption_requests");

            migrationBuilder.DropColumn(
                name: "address",
                table: "owners");

            migrationBuilder.DropColumn(
                name: "age_years",
                table: "animals");

            migrationBuilder.DropColumn(
                name: "breed",
                table: "animals");

            migrationBuilder.DropColumn(
                name: "gender",
                table: "animals");

            migrationBuilder.DropColumn(
                name: "interview_result",
                table: "adoption_requests");

            migrationBuilder.RenameTable(
                name: "owners",
                newName: "Owners");

            migrationBuilder.RenameTable(
                name: "animals",
                newName: "Animals");

            migrationBuilder.RenameTable(
                name: "adoption_requests",
                newName: "AdoptionRequests");

            migrationBuilder.RenameColumn(
                name: "phone",
                table: "Owners",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Owners",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "full_name",
                table: "Owners",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "Animals",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "species",
                table: "Animals",
                newName: "Species");

            migrationBuilder.RenameColumn(
                name: "nickname",
                table: "Animals",
                newName: "Nickname");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Animals",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "arrival_date",
                table: "Animals",
                newName: "ArrivalDate");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "AdoptionRequests",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AdoptionRequests",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "request_date",
                table: "AdoptionRequests",
                newName: "RequestDate");

            migrationBuilder.RenameColumn(
                name: "owner_id",
                table: "AdoptionRequests",
                newName: "OwnerId");

            migrationBuilder.RenameColumn(
                name: "animal_id",
                table: "AdoptionRequests",
                newName: "AnimalId");

            migrationBuilder.RenameIndex(
                name: "IX_adoption_requests_owner_id",
                table: "AdoptionRequests",
                newName: "IX_AdoptionRequests_OwnerId");

            migrationBuilder.RenameIndex(
                name: "IX_adoption_requests_animal_id",
                table: "AdoptionRequests",
                newName: "IX_AdoptionRequests_AnimalId");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Animals",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ArrivalDate",
                table: "Animals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Owners",
                table: "Owners",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Animals",
                table: "Animals",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AdoptionRequests",
                table: "AdoptionRequests",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AdoptionRequests_Animals_AnimalId",
                table: "AdoptionRequests",
                column: "AnimalId",
                principalTable: "Animals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AdoptionRequests_Owners_OwnerId",
                table: "AdoptionRequests",
                column: "OwnerId",
                principalTable: "Owners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
