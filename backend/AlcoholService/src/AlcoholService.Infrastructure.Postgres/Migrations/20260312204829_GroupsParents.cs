using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlcoholService.Infrastructure.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class GroupsParents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_alcohols_alcohols_parent_id",
                table: "alcohols");

            migrationBuilder.DropIndex(
                name: "IX_alcohols_parent_id",
                table: "alcohols");

            migrationBuilder.DropColumn(
                name: "parent_id",
                table: "alcohols");

            migrationBuilder.AddColumn<Guid>(
                name: "parent_id",
                table: "groups",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_groups_parent_id",
                table: "groups",
                column: "parent_id");

            migrationBuilder.AddForeignKey(
                name: "FK_groups_groups_parent_id",
                table: "groups",
                column: "parent_id",
                principalTable: "groups",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_groups_groups_parent_id",
                table: "groups");

            migrationBuilder.DropIndex(
                name: "IX_groups_parent_id",
                table: "groups");

            migrationBuilder.DropColumn(
                name: "parent_id",
                table: "groups");

            migrationBuilder.AddColumn<Guid>(
                name: "parent_id",
                table: "alcohols",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_alcohols_parent_id",
                table: "alcohols",
                column: "parent_id");

            migrationBuilder.AddForeignKey(
                name: "FK_alcohols_alcohols_parent_id",
                table: "alcohols",
                column: "parent_id",
                principalTable: "alcohols",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
