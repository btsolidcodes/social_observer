using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace SC.SocialObserver.Dashboard.Data.Internal.Migrations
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
                name: "InstagramProcessedData",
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
                    Timestamp = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstagramProcessedData", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_InstagramProcessedData_Id",
                table: "InstagramProcessedData",
                column: "Id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstagramProcessedData");
        }
    }
}
