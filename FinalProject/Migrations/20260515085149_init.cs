using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalProject.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    U_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Roles = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.U_Id);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    E_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizedId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserU_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Statue = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.E_Id);
                    table.ForeignKey(
                        name: "FK_Events_Users_UserU_Id",
                        column: x => x.UserU_Id,
                        principalTable: "Users",
                        principalColumn: "U_Id");
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    N_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.N_Id);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "U_Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Sessions",
                columns: table => new
                {
                    S_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SpeakerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserU_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    RegistedCount = table.Column<int>(type: "int", nullable: false),
                    Room = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessions", x => x.S_Id);
                    table.ForeignKey(
                        name: "FK_Sessions_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "E_Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Sessions_Users_UserU_Id",
                        column: x => x.UserU_Id,
                        principalTable: "Users",
                        principalColumn: "U_Id");
                });

            migrationBuilder.CreateTable(
                name: "Registrations",
                columns: table => new
                {
                    R_Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegistedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsCancelled = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registrations", x => x.R_Id);
                    table.ForeignKey(
                        name: "FK_Registrations_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "S_Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Registrations_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "U_Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "E_Id", "Description", "EndDate", "Location", "OrganizedId", "StartDate", "Statue", "Title", "UserU_Id" },
                values: new object[,]
                {
                    { new Guid("44444444-4444-4444-4444-444444444444"), "Student Activity", new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "New Cairo Academy", new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "IEE", null },
                    { new Guid("55555555-5555-5555-5555-555555555555"), "Student Activity", new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "New Cairo Academy", new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Icpc", null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "U_Id", "CreatedAt", "Email", "FullName", "PasswordHash", "Roles" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 5, 15, 3, 45, 33, 0, DateTimeKind.Unspecified), "admin@gmail.com", "Admin", "123", 0 },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 5, 15, 5, 45, 11, 0, DateTimeKind.Unspecified), "speaker@gmail.com", "Speaker", "123", 1 },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2026, 5, 15, 11, 55, 13, 0, DateTimeKind.Unspecified), "user@gmail.com", "Attendee", "123", 2 }
                });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "N_Id", "IsRead", "Message", "SentAt", "Type", "UserId" },
                values: new object[] { new Guid("88888888-8888-8888-8888-888888888888"), false, "Event IEEE date 2026-05-14 in New Cairo Academy", new DateTime(2026, 5, 15, 5, 44, 21, 0, DateTimeKind.Unspecified), "SessionFull", new Guid("33333333-3333-3333-3333-333333333333") });

            migrationBuilder.InsertData(
                table: "Sessions",
                columns: new[] { "S_Id", "Capacity", "Description", "EndTime", "EventId", "RegistedCount", "Room", "SpeakerId", "StartTime", "Title", "UserU_Id" },
                values: new object[] { new Guid("66666666-6666-6666-6666-666666666666"), 4, "programming", new DateTime(2026, 5, 15, 4, 0, 0, 0, DateTimeKind.Unspecified), new Guid("44444444-4444-4444-4444-444444444444"), 1, 2, new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 5, 15, 2, 30, 0, 0, DateTimeKind.Unspecified), "BackEnd", null });

            migrationBuilder.InsertData(
                table: "Registrations",
                columns: new[] { "R_Id", "IsCancelled", "RegistedAt", "SessionId", "UserId" },
                values: new object[] { new Guid("77777777-7777-7777-7777-777777777777"), false, new DateTime(2026, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("66666666-6666-6666-6666-666666666666"), new Guid("33333333-3333-3333-3333-333333333333") });

            migrationBuilder.CreateIndex(
                name: "IX_Events_UserU_Id",
                table: "Events",
                column: "UserU_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Registrations_SessionId",
                table: "Registrations",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Registrations_UserId",
                table: "Registrations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_EventId",
                table: "Sessions",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_UserU_Id",
                table: "Sessions",
                column: "UserU_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Registrations");

            migrationBuilder.DropTable(
                name: "Sessions");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
