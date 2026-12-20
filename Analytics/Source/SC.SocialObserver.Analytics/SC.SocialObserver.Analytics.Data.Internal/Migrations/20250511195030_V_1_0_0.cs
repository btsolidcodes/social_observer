using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SC.SocialObserver.Analytics.Data.Internal.Migrations
{
    /// <inheritdoc />
    public partial class V_1_0_0 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CommonScraperProcesses",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(36)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Created = table.Column<string>(type: "varchar(33)", nullable: false, defaultValueSql: "sysdate()")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Modified = table.Column<string>(type: "varchar(33)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Removed = table.Column<string>(type: "varchar(33)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Title = table.Column<string>(type: "varchar(100)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(100)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommonScraperProcesses", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ScraperRunProcesses",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(36)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Created = table.Column<string>(type: "varchar(33)", nullable: false, defaultValueSql: "sysdate()")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Modified = table.Column<string>(type: "varchar(33)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Removed = table.Column<string>(type: "varchar(33)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Imported = table.Column<ulong>(type: "bit", nullable: false),
                    Processed = table.Column<ulong>(type: "bit", nullable: false),
                    Timestamp = table.Column<string>(type: "varchar(33)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ScraperId = table.Column<string>(type: "varchar(36)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScraperRunProcesses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScraperRunProcesses_CommonScraperProcesses_ScraperId",
                        column: x => x.ScraperId,
                        principalTable: "CommonScraperProcesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "InstagramGroupedData",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(36)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FullName = table.Column<string>(type: "varchar(150)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProfileName = table.Column<string>(type: "varchar(150)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InputUrl = table.Column<string>(type: "varchar(300)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Followers = table.Column<int>(type: "int", nullable: false),
                    Likes = table.Column<int>(type: "int", nullable: false),
                    Comments = table.Column<int>(type: "int", nullable: false),
                    Play = table.Column<int>(type: "int", nullable: false),
                    Posts = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Timestamp = table.Column<string>(type: "varchar(33)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Start = table.Column<DateTime>(type: "date", nullable: false),
                    End = table.Column<DateTime>(type: "date", nullable: false),
                    Created = table.Column<string>(type: "varchar(33)", nullable: false, defaultValueSql: "sysdate()")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Modified = table.Column<string>(type: "varchar(33)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Removed = table.Column<string>(type: "varchar(33)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InstagramProfileRunId = table.Column<string>(type: "varchar(36)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InstagramRunId = table.Column<string>(type: "varchar(36)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstagramGroupedData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstagramGroupedData_ScraperRunProcesses_InstagramProfileRun~",
                        column: x => x.InstagramProfileRunId,
                        principalTable: "ScraperRunProcesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InstagramGroupedData_ScraperRunProcesses_InstagramRunId",
                        column: x => x.InstagramRunId,
                        principalTable: "ScraperRunProcesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "InstagramIndexes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(36)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FullName = table.Column<string>(type: "varchar(150)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProfileName = table.Column<string>(type: "varchar(150)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InputUrl = table.Column<string>(type: "varchar(300)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Followers = table.Column<int>(type: "int", nullable: false),
                    Likes = table.Column<int>(type: "int", nullable: false),
                    Comments = table.Column<int>(type: "int", nullable: false),
                    Play = table.Column<int>(type: "int", nullable: false),
                    Posts = table.Column<int>(type: "int", nullable: false),
                    Timestamp = table.Column<string>(type: "varchar(33)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Interval = table.Column<int>(type: "int", nullable: false),
                    Eₐ = table.Column<decimal>(type: "decimal(20,10)", nullable: false),
                    TAₐ = table.Column<decimal>(type: "decimal(20,10)", nullable: false),
                    TF = table.Column<decimal>(type: "decimal(20,10)", nullable: false),
                    TFⁿ = table.Column<decimal>(type: "decimal(20,10)", nullable: false),
                    I = table.Column<decimal>(type: "decimal(20,10)", nullable: false),
                    SCSocialObserverᵖ = table.Column<decimal>(type: "decimal(20,10)", nullable: false),
                    Created = table.Column<string>(type: "varchar(33)", nullable: false, defaultValueSql: "sysdate()")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Modified = table.Column<string>(type: "varchar(33)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Removed = table.Column<string>(type: "varchar(33)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    InstagramGroupedDataId = table.Column<string>(type: "varchar(36)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstagramIndexes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstagramIndexes_InstagramGroupedData_InstagramGroupedDataId",
                        column: x => x.InstagramGroupedDataId,
                        principalTable: "InstagramGroupedData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_CommonScraperProcesses_Id",
                table: "CommonScraperProcesses",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InstagramGroupedData_Id",
                table: "InstagramGroupedData",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InstagramGroupedData_InstagramProfileRunId",
                table: "InstagramGroupedData",
                column: "InstagramProfileRunId");

            migrationBuilder.CreateIndex(
                name: "IX_InstagramGroupedData_InstagramRunId",
                table: "InstagramGroupedData",
                column: "InstagramRunId");

            migrationBuilder.CreateIndex(
                name: "IX_InstagramIndexes_Id",
                table: "InstagramIndexes",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InstagramIndexes_InstagramGroupedDataId",
                table: "InstagramIndexes",
                column: "InstagramGroupedDataId");

            migrationBuilder.CreateIndex(
                name: "IX_ScraperRunProcesses_Id",
                table: "ScraperRunProcesses",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScraperRunProcesses_ScraperId",
                table: "ScraperRunProcesses",
                column: "ScraperId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstagramIndexes");

            migrationBuilder.DropTable(
                name: "InstagramGroupedData");

            migrationBuilder.DropTable(
                name: "ScraperRunProcesses");

            migrationBuilder.DropTable(
                name: "CommonScraperProcesses");
        }
    }
}
