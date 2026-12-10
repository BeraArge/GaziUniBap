using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class score_decimal_yapildi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "ToplamPuan",
                table: "Users",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Puan",
                table: "SoruUsers",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2567), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2568) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2570), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2570) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2572), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2572) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2574), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2574) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2575), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2576) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2578), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2579) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2580), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2580) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2655), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2656) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2657), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2658) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2659), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2660) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2661), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2662) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2663), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2664) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2665), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2666) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2667), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2667) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2669), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2669) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2670), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2671) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2672), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2673) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2675), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2676) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2677), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2678) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2680), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2681) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2682), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2682) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2684), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2684) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2685), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2686) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2687), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2688) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2689), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2690) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2691), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2692) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2693), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2693) });

            migrationBuilder.UpdateData(
                table: "ModuleRoles",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2695), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2695) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2462), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2466) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2469), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2469) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2471), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2472) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2474), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2474) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2476), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2477) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2478), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2479) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2482), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2482) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2484), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2485) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2487), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2487) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2489), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2490) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2492), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2492) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2494), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2495) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2496), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2497) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2499), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2501) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2503), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2504) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2505), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2506) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2508), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2508) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2510), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2510) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2512), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2513) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2514), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2515) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2517), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2517) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2519), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2520) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2521), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2522) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2525), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2525) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2527), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2528) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2529), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2530) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2532), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2532) });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2534), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(2535) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(1185), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(1200) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(1202), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(1203) });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(1204), new DateTime(2026, 12, 10, 11, 12, 43, 38, DateTimeKind.Local).AddTicks(1205) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PasswordHash", "PasswordSalt", "ToplamPuan" },
                values: new object[] { new byte[] { 45, 107, 170, 235, 56, 231, 148, 53, 232, 39, 84, 18, 86, 74, 217, 101, 72, 22, 130, 111, 80, 171, 131, 164, 202, 236, 116, 30, 60, 106, 126, 182, 188, 4, 227, 147, 200, 123, 218, 118, 145, 222, 180, 53, 16, 65, 209, 147, 99, 73, 178, 152, 51, 84, 195, 104, 150, 94, 49, 227, 179, 77, 230, 67 }, new byte[] { 195, 166, 75, 81, 104, 239, 235, 205, 39, 170, 187, 159, 179, 52, 178, 228, 248, 4, 23, 137, 170, 44, 38, 23, 92, 166, 204, 97, 124, 152, 191, 196, 233, 77, 116, 159, 70, 50, 109, 138, 53, 106, 160, 98, 35, 179, 30, 118, 203, 252, 183, 230, 254, 12, 71, 240, 248, 132, 196, 19, 249, 46, 30, 162, 254, 104, 109, 159, 40, 177, 56, 219, 75, 149, 123, 192, 189, 192, 144, 149, 232, 65, 205, 125, 80, 182, 119, 117, 51, 204, 5, 80, 228, 174, 8, 46, 66, 168, 248, 106, 224, 92, 11, 251, 111, 106, 89, 52, 234, 147, 52, 42, 112, 27, 199, 142, 3, 187, 100, 94, 152, 121, 93, 36, 248, 35, 170, 74 }, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ToplamPuan",
                table: "Users",
                type: "integer",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Puan",
                table: "SoruUsers",
                type: "integer",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true);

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
                columns: new[] { "PasswordHash", "PasswordSalt", "ToplamPuan" },
                values: new object[] { new byte[] { 49, 232, 56, 214, 142, 115, 222, 54, 195, 203, 192, 106, 90, 68, 125, 152, 249, 70, 67, 19, 109, 172, 181, 58, 58, 38, 159, 179, 176, 185, 127, 90, 75, 20, 80, 75, 216, 150, 85, 63, 109, 1, 140, 170, 243, 115, 87, 235, 249, 87, 89, 210, 192, 188, 97, 16, 189, 22, 169, 98, 101, 174, 155, 233 }, new byte[] { 53, 151, 7, 77, 94, 117, 120, 168, 238, 87, 2, 37, 202, 162, 97, 185, 96, 97, 221, 57, 20, 205, 70, 69, 234, 151, 223, 254, 18, 49, 244, 65, 166, 105, 148, 63, 67, 224, 15, 44, 87, 229, 30, 111, 78, 182, 240, 120, 248, 158, 22, 23, 62, 56, 130, 230, 96, 97, 249, 77, 42, 184, 34, 174, 96, 109, 88, 24, 165, 155, 83, 152, 74, 128, 193, 253, 107, 186, 178, 19, 16, 146, 196, 233, 117, 244, 138, 167, 194, 193, 156, 103, 196, 171, 198, 236, 115, 13, 212, 45, 219, 183, 148, 73, 42, 242, 70, 22, 125, 110, 196, 255, 100, 229, 143, 76, 140, 226, 75, 178, 10, 210, 101, 219, 249, 213, 106, 153 }, null });
        }
    }
}
