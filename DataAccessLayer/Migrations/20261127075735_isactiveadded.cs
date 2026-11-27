using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class isactiveadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "SoruUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "CozumlemeSoruUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5110), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5111) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5112), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5113) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5114), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5114) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5116), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5116) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5117), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5118) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5119), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5120) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5121), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5121) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5122), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5123) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5124), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5125) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5126), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5126) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5127), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5128) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5130), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5130) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5131), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5132) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5133), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5134) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5135), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5135) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5136), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5137) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5138), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5138) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5139), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5140) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5141), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5142) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5143), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5143) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5144), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5145) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5146), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5146) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5147), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5148) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5221), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5222) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5223), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5224) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5225), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5225) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5227), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5227) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5228), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5229) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5017), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5020) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5022), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5023) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5024), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5025) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5026), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5027) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5028), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5029) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5030), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5031) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5032), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5033) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5034), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5035) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5036), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5037) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5038), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5039) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5040), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5041) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5043), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5044) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5045), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5046) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5047), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5047) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5049), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5050) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5051), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5052) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5053), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5054) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5055), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5057) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5059), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5059) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5061), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5062) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5063), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5064) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5065), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5066) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5067), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5068) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5069), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5070) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5071), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5072) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5073), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5074) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5075), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5076) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5077), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(5078) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(3751), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(3766) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(3768), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(3769) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(3771), new DateTime(2026, 11, 27, 10, 57, 35, 427, DateTimeKind.Local).AddTicks(3771) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IsActive", "PasswordHash", "PasswordSalt" },
                values: new object[] { true, new byte[] { 49, 232, 56, 214, 142, 115, 222, 54, 195, 203, 192, 106, 90, 68, 125, 152, 249, 70, 67, 19, 109, 172, 181, 58, 58, 38, 159, 179, 176, 185, 127, 90, 75, 20, 80, 75, 216, 150, 85, 63, 109, 1, 140, 170, 243, 115, 87, 235, 249, 87, 89, 210, 192, 188, 97, 16, 189, 22, 169, 98, 101, 174, 155, 233 }, new byte[] { 53, 151, 7, 77, 94, 117, 120, 168, 238, 87, 2, 37, 202, 162, 97, 185, 96, 97, 221, 57, 20, 205, 70, 69, 234, 151, 223, 254, 18, 49, 244, 65, 166, 105, 148, 63, 67, 224, 15, 44, 87, 229, 30, 111, 78, 182, 240, 120, 248, 158, 22, 23, 62, 56, 130, 230, 96, 97, 249, 77, 42, 184, 34, 174, 96, 109, 88, 24, 165, 155, 83, 152, 74, 128, 193, 253, 107, 186, 178, 19, 16, 146, 196, 233, 117, 244, 138, 167, 194, 193, 156, 103, 196, 171, 198, 236, 115, 13, 212, 45, 219, 183, 148, 73, 42, 242, 70, 22, 125, 110, 196, 255, 100, 229, 143, 76, 140, 226, 75, 178, 10, 210, 101, 219, 249, 213, 106, 153 } });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "SoruUsers");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "CozumlemeSoruUsers");

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3788), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3789) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3790), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3791) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3792), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3792) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3794), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3794) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3795), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3796) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3797), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3797) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3798), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3798) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3799), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3800) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3801), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3801) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3802), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3803) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3803), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3804) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3805), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3805) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3806), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3807) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3808), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3808) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3809), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3810) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3810), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3811) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3813), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3813) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3814), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3815) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3815), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3816) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3817), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3817) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3818), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3819) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3819), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3820) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3821), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3821) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3822), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3823) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3824), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3824) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3825), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3826) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3826), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3827) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3828), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3828) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3609), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3612) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3616), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3616) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3618), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3618) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3619), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3620) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3622), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3623) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3625), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3625) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3626), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3627) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3629), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3629) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3630), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3631) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3634), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3634) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3636), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3636) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3638), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3638) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3640), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3640) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3641), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3642) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3644), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3644) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3646), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3648) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3650), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3650) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3651), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3652) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3653), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3654) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3740), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3741) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3742), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3743) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3744), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3745) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3747), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3747) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3749), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3751) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3752), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3752) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3753), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3754) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3755), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3756) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3757), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(3758) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(2495), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(2507) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(2509), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(2509) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(2511), new DateTime(2026, 10, 15, 12, 25, 10, 478, DateTimeKind.Local).AddTicks(2511) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PasswordHash", "PasswordSalt" },
                values: new object[] { new byte[] { 77, 201, 60, 10, 174, 150, 200, 77, 17, 46, 222, 150, 85, 4, 85, 115, 183, 66, 97, 9, 100, 195, 16, 100, 35, 67, 234, 210, 122, 197, 170, 149, 124, 82, 83, 102, 166, 240, 179, 99, 124, 20, 147, 212, 157, 33, 68, 246, 88, 108, 154, 225, 239, 142, 51, 74, 140, 229, 244, 181, 103, 30, 24, 199 }, new byte[] { 75, 53, 157, 110, 175, 252, 104, 95, 228, 211, 67, 214, 137, 77, 188, 158, 88, 206, 204, 146, 29, 223, 57, 108, 227, 200, 88, 0, 63, 241, 253, 185, 166, 71, 78, 176, 69, 15, 97, 192, 87, 191, 252, 66, 35, 42, 151, 109, 145, 34, 211, 94, 179, 199, 7, 118, 66, 121, 35, 159, 134, 188, 130, 226, 110, 38, 172, 79, 29, 12, 208, 44, 78, 144, 121, 113, 76, 224, 191, 53, 193, 93, 196, 22, 163, 84, 158, 220, 215, 213, 150, 42, 31, 145, 227, 79, 133, 153, 240, 220, 229, 14, 250, 69, 135, 117, 53, 55, 183, 213, 210, 157, 134, 185, 172, 168, 118, 46, 217, 8, 90, 216, 18, 151, 221, 64, 242, 37 } });
        }
    }
}
