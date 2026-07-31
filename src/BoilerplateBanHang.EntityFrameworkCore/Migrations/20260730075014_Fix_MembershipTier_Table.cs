using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoilerplateBanHang.Migrations
{
    /// <inheritdoc />
    public partial class Fix_MembershipTier_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "MembershipTiers");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "MembershipTiers");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "MembershipTiers");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "MembershipTiers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "MembershipTiers");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "MembershipTiers");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "MembershipTiers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "MembershipTiers",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "MembershipTiers",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "MembershipTiers",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "MembershipTiers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "MembershipTiers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "MembershipTiers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "MembershipTiers",
                type: "bigint",
                nullable: true);
        }
    }
}
