using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FilmMaker.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "FilmMaker");

            migrationBuilder.CreateTable(
                name: "Conversations",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobTitles",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobTitles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocationTypes",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProjectTypes",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServiceTypes",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cities_Countries",
                        column: x => x.CountryId,
                        principalSchema: "FilmMaker",
                        principalTable: "Countries",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AdminProfiles",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminProfiles", x => x.Id);
                    table.UniqueConstraint("AK_AdminProfiles_UserId", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_AdminProfiles_Users",
                        column: x => x.UserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ConversationParticipants",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConversationId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LeftAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationParticipants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConversationParticipants_Conversations",
                        column: x => x.ConversationId,
                        principalSchema: "FilmMaker",
                        principalTable: "Conversations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConversationParticipants_Users",
                        column: x => x.UserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LocationManagerProfiles",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IBAN = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    YearsOfExperience = table.Column<int>(type: "int", nullable: true),
                    CommissionPercentage = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rating = table.Column<decimal>(type: "decimal(3,2)", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationManagerProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocationManagerProfiles_Users",
                        column: x => x.UserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LocationOwnerProfiles",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IBAN = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationOwnerProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocationOwnerProfiles_Users",
                        column: x => x.UserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConversationId = table.Column<long>(type: "bigint", nullable: false),
                    SenderUserId = table.Column<long>(type: "bigint", nullable: false),
                    MessageContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_Conversations",
                        column: x => x.ConversationId,
                        principalSchema: "FilmMaker",
                        principalTable: "Conversations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Messages_Users",
                        column: x => x.SenderUserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    NotificationType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelatedEntityType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RelatedEntityId = table.Column<long>(type: "bigint", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_Users",
                        column: x => x.UserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ServiceProviderProfiles",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IBAN = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ServiceTypeId = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartingPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ProfileImage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceProviderProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceProviderProfiles_ServiceTypes",
                        column: x => x.ServiceTypeId,
                        principalSchema: "FilmMaker",
                        principalTable: "ServiceTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceProviderProfiles_Users",
                        column: x => x.UserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProductionCompanyProfiles",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    ProductionCompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CountryId = table.Column<long>(type: "bigint", nullable: false),
                    CityId = table.Column<long>(type: "bigint", nullable: false),
                    ProductionCompanyDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Website = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Logo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionCompanyProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionCompanyProfiles_Cities",
                        column: x => x.CityId,
                        principalSchema: "FilmMaker",
                        principalTable: "Cities",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProductionCompanyProfiles_Countries",
                        column: x => x.CountryId,
                        principalSchema: "FilmMaker",
                        principalTable: "Countries",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProductionCompanyProfiles_Users",
                        column: x => x.UserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ModerationActions",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdminId = table.Column<long>(type: "bigint", nullable: false),
                    TargetEntityType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TargetEntityId = table.Column<long>(type: "bigint", nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModerationActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModerationActions_AdminProfiles",
                        column: x => x.AdminId,
                        principalSchema: "FilmMaker",
                        principalTable: "AdminProfiles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "VerificationRequests",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    ReviewedByAdminId = table.Column<long>(type: "bigint", nullable: true),
                    IdentityDocumentUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IbanDocumentUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Pending"),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VerificationRequests_AdminProfiles",
                        column: x => x.ReviewedByAdminId,
                        principalSchema: "FilmMaker",
                        principalTable: "AdminProfiles",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_VerificationRequests_Users",
                        column: x => x.UserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LocationManagerCities",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationManagerId = table.Column<long>(type: "bigint", nullable: false),
                    CityId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationManagerCities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocationManagerCities_Cities",
                        column: x => x.CityId,
                        principalSchema: "FilmMaker",
                        principalTable: "Cities",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LocationManagerCities_LocationManagerProfiles",
                        column: x => x.LocationManagerId,
                        principalSchema: "FilmMaker",
                        principalTable: "LocationManagerProfiles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LocationManagerProjects",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationManagerId = table.Column<long>(type: "bigint", nullable: false),
                    ProjectName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ProjectType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationManagerProjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocationManagerProjects_LocationManagerProfiles",
                        column: x => x.LocationManagerId,
                        principalSchema: "FilmMaker",
                        principalTable: "LocationManagerProfiles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationOwnerId = table.Column<long>(type: "bigint", nullable: false),
                    LocationTypeId = table.Column<long>(type: "bigint", nullable: false),
                    CityId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", nullable: true),
                    DailyPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HourlyPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsThisLocationPublic = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Locations_Cities",
                        column: x => x.CityId,
                        principalSchema: "FilmMaker",
                        principalTable: "Cities",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Locations_LocationOwnerProfiles",
                        column: x => x.LocationOwnerId,
                        principalSchema: "FilmMaker",
                        principalTable: "LocationOwnerProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Locations_LocationTypes",
                        column: x => x.LocationTypeId,
                        principalSchema: "FilmMaker",
                        principalTable: "LocationTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ServiceProviderCities",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceProviderId = table.Column<long>(type: "bigint", nullable: false),
                    CityId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceProviderCities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceProviderCities_Cities",
                        column: x => x.CityId,
                        principalSchema: "FilmMaker",
                        principalTable: "Cities",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceProviderCities_ServiceProviderProfiles",
                        column: x => x.ServiceProviderId,
                        principalSchema: "FilmMaker",
                        principalTable: "ServiceProviderProfiles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Services",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ServiceTypeId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartingPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Services_ServiceProviderProfiles",
                        column: x => x.ServiceProviderId,
                        principalSchema: "FilmMaker",
                        principalTable: "ServiceProviderProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Services_ServiceTypes",
                        column: x => x.ServiceTypeId,
                        principalSchema: "FilmMaker",
                        principalTable: "ServiceTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProductionCompanyProductionTypes",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionCompanyId = table.Column<long>(type: "bigint", nullable: false),
                    ProjectTypeId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionCompanyProductionTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionCompanyProductionTypes_ProductionCompanyProfiles",
                        column: x => x.ProductionCompanyId,
                        principalSchema: "FilmMaker",
                        principalTable: "ProductionCompanyProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProductionCompanyProductionTypes_ProjectTypes",
                        column: x => x.ProjectTypeId,
                        principalSchema: "FilmMaker",
                        principalTable: "ProjectTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionCompanyId = table.Column<long>(type: "bigint", nullable: false),
                    ProjectTypeId = table.Column<long>(type: "bigint", nullable: false),
                    ProjectName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Projects_ProductionCompanyProfiles",
                        column: x => x.ProductionCompanyId,
                        principalSchema: "FilmMaker",
                        principalTable: "ProductionCompanyProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Projects_ProjectTypes",
                        column: x => x.ProjectTypeId,
                        principalSchema: "FilmMaker",
                        principalTable: "ProjectTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LocationManagementAssignments",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationManagerId = table.Column<long>(type: "bigint", nullable: false),
                    LocationId = table.Column<long>(type: "bigint", nullable: false),
                    RequestMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedByOwnerId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationManagementAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocationManagementAssignments_LocationManagers",
                        column: x => x.LocationManagerId,
                        principalSchema: "FilmMaker",
                        principalTable: "LocationManagerProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LocationManagementAssignments_LocationOwners",
                        column: x => x.ApprovedByOwnerId,
                        principalSchema: "FilmMaker",
                        principalTable: "LocationOwnerProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LocationManagementAssignments_Locations",
                        column: x => x.LocationId,
                        principalSchema: "FilmMaker",
                        principalTable: "Locations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LocationMedia",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationId = table.Column<long>(type: "bigint", nullable: false),
                    FileUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MediaType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationMedia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocationMedia_Locations",
                        column: x => x.LocationId,
                        principalSchema: "FilmMaker",
                        principalTable: "Locations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ServiceImages",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceId = table.Column<long>(type: "bigint", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceImages_Services",
                        column: x => x.ServiceId,
                        principalSchema: "FilmMaker",
                        principalTable: "Services",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Itineraries",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationManagerId = table.Column<long>(type: "bigint", nullable: false),
                    ProjectId = table.Column<long>(type: "bigint", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Itineraries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Itineraries_LocationManagerProfiles",
                        column: x => x.LocationManagerId,
                        principalSchema: "FilmMaker",
                        principalTable: "LocationManagerProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Itineraries_Projects",
                        column: x => x.ProjectId,
                        principalSchema: "FilmMaker",
                        principalTable: "Projects",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProjectLocationManagerAssignments",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectId = table.Column<long>(type: "bigint", nullable: false),
                    LocationManagerId = table.Column<long>(type: "bigint", nullable: false),
                    AssignedByProductionCompanyId = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    AssignmentMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RespondedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcceptedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectLocationManagerAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectLocationManagerAssignments_LocationManagerProfiles",
                        column: x => x.LocationManagerId,
                        principalSchema: "FilmMaker",
                        principalTable: "LocationManagerProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProjectLocationManagerAssignments_ProductionCompanyProfiles",
                        column: x => x.AssignedByProductionCompanyId,
                        principalSchema: "FilmMaker",
                        principalTable: "ProductionCompanyProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProjectLocationManagerAssignments_Projects",
                        column: x => x.ProjectId,
                        principalSchema: "FilmMaker",
                        principalTable: "Projects",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItineraryCrewMembers",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItineraryId = table.Column<long>(type: "bigint", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    JobTitleId = table.Column<long>(type: "bigint", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItineraryCrewMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItineraryCrewMembers_Itineraries",
                        column: x => x.ItineraryId,
                        principalSchema: "FilmMaker",
                        principalTable: "Itineraries",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItineraryCrewMembers_JobTitles",
                        column: x => x.JobTitleId,
                        principalSchema: "FilmMaker",
                        principalTable: "JobTitles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItineraryDrivers",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItineraryId = table.Column<long>(type: "bigint", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LicenseNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItineraryDrivers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItineraryDrivers_Itineraries",
                        column: x => x.ItineraryId,
                        principalSchema: "FilmMaker",
                        principalTable: "Itineraries",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItineraryStops",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItineraryId = table.Column<long>(type: "bigint", nullable: false),
                    LocationId = table.Column<long>(type: "bigint", nullable: true),
                    ExternalLocationName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", nullable: true),
                    VisitDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ArrivalTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    DepartureTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    StopOrder = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItineraryStops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItineraryStops_Itineraries",
                        column: x => x.ItineraryId,
                        principalSchema: "FilmMaker",
                        principalTable: "Itineraries",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItineraryStops_Locations",
                        column: x => x.LocationId,
                        principalSchema: "FilmMaker",
                        principalTable: "Locations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BookingRequests",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectId = table.Column<long>(type: "bigint", nullable: false),
                    ProductionCompanyId = table.Column<long>(type: "bigint", nullable: false),
                    LocationId = table.Column<long>(type: "bigint", nullable: false),
                    RequestedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    ProjectAssignmentId = table.Column<long>(type: "bigint", nullable: true),
                    RecipientUserId = table.Column<long>(type: "bigint", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    RequestDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookingRequests_Locations",
                        column: x => x.LocationId,
                        principalSchema: "FilmMaker",
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BookingRequests_ProductionCompanies",
                        column: x => x.ProductionCompanyId,
                        principalSchema: "FilmMaker",
                        principalTable: "ProductionCompanyProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BookingRequests_ProjectAssignments",
                        column: x => x.ProjectAssignmentId,
                        principalSchema: "FilmMaker",
                        principalTable: "ProjectLocationManagerAssignments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BookingRequests_Projects",
                        column: x => x.ProjectId,
                        principalSchema: "FilmMaker",
                        principalTable: "Projects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BookingRequests_Users_Recipient",
                        column: x => x.RecipientUserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BookingRequests_Users_RequestedBy",
                        column: x => x.RequestedByUserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ServiceRequests",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectId = table.Column<long>(type: "bigint", nullable: false),
                    ProductionCompanyId = table.Column<long>(type: "bigint", nullable: false),
                    LocationId = table.Column<long>(type: "bigint", nullable: false),
                    ServiceTypeId = table.Column<long>(type: "bigint", nullable: false),
                    RequestedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    ProjectAssignmentId = table.Column<long>(type: "bigint", nullable: true),
                    AssignedLocationManagerId = table.Column<long>(type: "bigint", nullable: true),
                    RequestDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceRequests_LocationManagerProfiles",
                        column: x => x.AssignedLocationManagerId,
                        principalSchema: "FilmMaker",
                        principalTable: "LocationManagerProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceRequests_Locations",
                        column: x => x.LocationId,
                        principalSchema: "FilmMaker",
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceRequests_ProductionCompanyProfiles",
                        column: x => x.ProductionCompanyId,
                        principalSchema: "FilmMaker",
                        principalTable: "ProductionCompanyProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceRequests_ProjectAssignments",
                        column: x => x.ProjectAssignmentId,
                        principalSchema: "FilmMaker",
                        principalTable: "ProjectLocationManagerAssignments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceRequests_Projects",
                        column: x => x.ProjectId,
                        principalSchema: "FilmMaker",
                        principalTable: "Projects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceRequests_ServiceTypes",
                        column: x => x.ServiceTypeId,
                        principalSchema: "FilmMaker",
                        principalTable: "ServiceTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceRequests_Users",
                        column: x => x.RequestedByUserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "VisitRequests",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectId = table.Column<long>(type: "bigint", nullable: false),
                    ProductionCompanyId = table.Column<long>(type: "bigint", nullable: false),
                    LocationId = table.Column<long>(type: "bigint", nullable: false),
                    RequestedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    ProjectAssignmentId = table.Column<long>(type: "bigint", nullable: true),
                    RecipientUserId = table.Column<long>(type: "bigint", nullable: false),
                    RequestedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisitRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VisitRequests_Locations",
                        column: x => x.LocationId,
                        principalSchema: "FilmMaker",
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VisitRequests_ProductionCompanies",
                        column: x => x.ProductionCompanyId,
                        principalSchema: "FilmMaker",
                        principalTable: "ProductionCompanyProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VisitRequests_ProjectAssignments",
                        column: x => x.ProjectAssignmentId,
                        principalSchema: "FilmMaker",
                        principalTable: "ProjectLocationManagerAssignments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VisitRequests_Projects",
                        column: x => x.ProjectId,
                        principalSchema: "FilmMaker",
                        principalTable: "Projects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VisitRequests_Users_Recipient",
                        column: x => x.RecipientUserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VisitRequests_Users_RequestedBy",
                        column: x => x.RequestedByUserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItineraryVehicles",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItineraryId = table.Column<long>(type: "bigint", nullable: false),
                    DriverId = table.Column<long>(type: "bigint", nullable: true),
                    VehicleType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PlateNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItineraryVehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItineraryVehicles_Itineraries",
                        column: x => x.ItineraryId,
                        principalSchema: "FilmMaker",
                        principalTable: "Itineraries",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItineraryVehicles_ItineraryDrivers",
                        column: x => x.DriverId,
                        principalSchema: "FilmMaker",
                        principalTable: "ItineraryDrivers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CancellationRequests",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingRequestId = table.Column<long>(type: "bigint", nullable: false),
                    RequestedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CancellationStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RefundAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DeductedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CancellationRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CancellationRequests_BookingRequests",
                        column: x => x.BookingRequestId,
                        principalSchema: "FilmMaker",
                        principalTable: "BookingRequests",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CancellationRequests_Users",
                        column: x => x.RequestedByUserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DigitalContracts",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingRequestId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DigitalContracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DigitalContracts_BookingRequests",
                        column: x => x.BookingRequestId,
                        principalSchema: "FilmMaker",
                        principalTable: "BookingRequests",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ServiceBookings",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceRequestId = table.Column<long>(type: "bigint", nullable: false),
                    ServiceProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ServiceId = table.Column<long>(type: "bigint", nullable: false),
                    ProjectId = table.Column<long>(type: "bigint", nullable: false),
                    LocationId = table.Column<long>(type: "bigint", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    AgreedPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceBookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceBookings_Locations",
                        column: x => x.LocationId,
                        principalSchema: "FilmMaker",
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceBookings_Projects",
                        column: x => x.ProjectId,
                        principalSchema: "FilmMaker",
                        principalTable: "Projects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceBookings_ServiceProviderProfiles",
                        column: x => x.ServiceProviderId,
                        principalSchema: "FilmMaker",
                        principalTable: "ServiceProviderProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceBookings_ServiceRequests",
                        column: x => x.ServiceRequestId,
                        principalSchema: "FilmMaker",
                        principalTable: "ServiceRequests",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceBookings_Services",
                        column: x => x.ServiceId,
                        principalSchema: "FilmMaker",
                        principalTable: "Services",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ServiceProviderRequests",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceRequestId = table.Column<long>(type: "bigint", nullable: false),
                    ServiceProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ServiceId = table.Column<long>(type: "bigint", nullable: false),
                    SentByUserId = table.Column<long>(type: "bigint", nullable: false),
                    SentByRole = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RespondedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceProviderRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceProviderRequests_ServiceProviderProfiles",
                        column: x => x.ServiceProviderId,
                        principalSchema: "FilmMaker",
                        principalTable: "ServiceProviderProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceProviderRequests_ServiceRequests",
                        column: x => x.ServiceRequestId,
                        principalSchema: "FilmMaker",
                        principalTable: "ServiceRequests",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceProviderRequests_Services",
                        column: x => x.ServiceId,
                        principalSchema: "FilmMaker",
                        principalTable: "Services",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServiceProviderRequests_Users",
                        column: x => x.SentByUserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ContractApprovals",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    PartyRole = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ApprovalStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractApprovals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractApprovals_DigitalContracts",
                        column: x => x.ContractId,
                        principalSchema: "FilmMaker",
                        principalTable: "DigitalContracts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContractApprovals_Users",
                        column: x => x.UserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_DigitalContracts",
                        column: x => x.ContractId,
                        principalSchema: "FilmMaker",
                        principalTable: "DigitalContracts",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EscrowTransactions",
                schema: "FilmMaker",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentId = table.Column<long>(type: "bigint", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    HeldAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReleasedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefundedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RecipientUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscrowTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EscrowTransactions_Payments",
                        column: x => x.PaymentId,
                        principalSchema: "FilmMaker",
                        principalTable: "Payments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EscrowTransactions_Users",
                        column: x => x.RecipientUserId,
                        principalSchema: "FilmMaker",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "UQ_AdminProfiles_UserId",
                schema: "FilmMaker",
                table: "AdminProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookingRequests_LocationId",
                schema: "FilmMaker",
                table: "BookingRequests",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingRequests_ProductionCompanyId",
                schema: "FilmMaker",
                table: "BookingRequests",
                column: "ProductionCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingRequests_ProjectAssignmentId",
                schema: "FilmMaker",
                table: "BookingRequests",
                column: "ProjectAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingRequests_ProjectId",
                schema: "FilmMaker",
                table: "BookingRequests",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingRequests_RecipientUserId",
                schema: "FilmMaker",
                table: "BookingRequests",
                column: "RecipientUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingRequests_RequestedByUserId",
                schema: "FilmMaker",
                table: "BookingRequests",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CancellationRequests_BookingRequestId",
                schema: "FilmMaker",
                table: "CancellationRequests",
                column: "BookingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_CancellationRequests_RequestedByUserId",
                schema: "FilmMaker",
                table: "CancellationRequests",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_CountryId",
                schema: "FilmMaker",
                table: "Cities",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractApprovals_ContractId",
                schema: "FilmMaker",
                table: "ContractApprovals",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractApprovals_UserId",
                schema: "FilmMaker",
                table: "ContractApprovals",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationParticipants_ConversationId",
                schema: "FilmMaker",
                table: "ConversationParticipants",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationParticipants_UserId",
                schema: "FilmMaker",
                table: "ConversationParticipants",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DigitalContracts_BookingRequestId",
                schema: "FilmMaker",
                table: "DigitalContracts",
                column: "BookingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_EscrowTransactions_PaymentId",
                schema: "FilmMaker",
                table: "EscrowTransactions",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_EscrowTransactions_RecipientUserId",
                schema: "FilmMaker",
                table: "EscrowTransactions",
                column: "RecipientUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Itineraries_LocationManagerId",
                schema: "FilmMaker",
                table: "Itineraries",
                column: "LocationManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Itineraries_ProjectId",
                schema: "FilmMaker",
                table: "Itineraries",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_ItineraryCrewMembers_ItineraryId",
                schema: "FilmMaker",
                table: "ItineraryCrewMembers",
                column: "ItineraryId");

            migrationBuilder.CreateIndex(
                name: "IX_ItineraryCrewMembers_JobTitleId",
                schema: "FilmMaker",
                table: "ItineraryCrewMembers",
                column: "JobTitleId");

            migrationBuilder.CreateIndex(
                name: "IX_ItineraryDrivers_ItineraryId",
                schema: "FilmMaker",
                table: "ItineraryDrivers",
                column: "ItineraryId");

            migrationBuilder.CreateIndex(
                name: "IX_ItineraryStops_ItineraryId",
                schema: "FilmMaker",
                table: "ItineraryStops",
                column: "ItineraryId");

            migrationBuilder.CreateIndex(
                name: "IX_ItineraryStops_LocationId",
                schema: "FilmMaker",
                table: "ItineraryStops",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ItineraryVehicles_DriverId",
                schema: "FilmMaker",
                table: "ItineraryVehicles",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_ItineraryVehicles_ItineraryId",
                schema: "FilmMaker",
                table: "ItineraryVehicles",
                column: "ItineraryId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationManagementAssignments_ApprovedByOwnerId",
                schema: "FilmMaker",
                table: "LocationManagementAssignments",
                column: "ApprovedByOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationManagementAssignments_LocationId",
                schema: "FilmMaker",
                table: "LocationManagementAssignments",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationManagementAssignments_LocationManagerId",
                schema: "FilmMaker",
                table: "LocationManagementAssignments",
                column: "LocationManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationManagerCities_CityId",
                schema: "FilmMaker",
                table: "LocationManagerCities",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "UQ_LocationManagerCities",
                schema: "FilmMaker",
                table: "LocationManagerCities",
                columns: new[] { "LocationManagerId", "CityId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_LocationManagerProfiles_UserId",
                schema: "FilmMaker",
                table: "LocationManagerProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LocationManagerProjects_LocationManagerId",
                schema: "FilmMaker",
                table: "LocationManagerProjects",
                column: "LocationManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_LocationMedia_LocationId",
                schema: "FilmMaker",
                table: "LocationMedia",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "UQ_LocationOwnerProfiles_UserId",
                schema: "FilmMaker",
                table: "LocationOwnerProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Locations_CityId",
                schema: "FilmMaker",
                table: "Locations",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_LocationOwnerId",
                schema: "FilmMaker",
                table: "Locations",
                column: "LocationOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_LocationTypeId",
                schema: "FilmMaker",
                table: "Locations",
                column: "LocationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ConversationId",
                schema: "FilmMaker",
                table: "Messages",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SenderUserId",
                schema: "FilmMaker",
                table: "Messages",
                column: "SenderUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ModerationActions_AdminId",
                schema: "FilmMaker",
                table: "ModerationActions",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                schema: "FilmMaker",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_ContractId",
                schema: "FilmMaker",
                table: "Payments",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionCompanyProductionTypes_ProjectTypeId",
                schema: "FilmMaker",
                table: "ProductionCompanyProductionTypes",
                column: "ProjectTypeId");

            migrationBuilder.CreateIndex(
                name: "UQ_ProductionCompanyProductionTypes",
                schema: "FilmMaker",
                table: "ProductionCompanyProductionTypes",
                columns: new[] { "ProductionCompanyId", "ProjectTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionCompanyProfiles_CityId",
                schema: "FilmMaker",
                table: "ProductionCompanyProfiles",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionCompanyProfiles_CountryId",
                schema: "FilmMaker",
                table: "ProductionCompanyProfiles",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "UQ_ProductionCompanyProfiles_UserId",
                schema: "FilmMaker",
                table: "ProductionCompanyProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectLocationManagerAssignments_AssignedByProductionCompanyId",
                schema: "FilmMaker",
                table: "ProjectLocationManagerAssignments",
                column: "AssignedByProductionCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectLocationManagerAssignments_LocationManagerId",
                schema: "FilmMaker",
                table: "ProjectLocationManagerAssignments",
                column: "LocationManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectLocationManagerAssignments_ProjectId",
                schema: "FilmMaker",
                table: "ProjectLocationManagerAssignments",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ProductionCompanyId",
                schema: "FilmMaker",
                table: "Projects",
                column: "ProductionCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ProjectTypeId",
                schema: "FilmMaker",
                table: "Projects",
                column: "ProjectTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceBookings_LocationId",
                schema: "FilmMaker",
                table: "ServiceBookings",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceBookings_ProjectId",
                schema: "FilmMaker",
                table: "ServiceBookings",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceBookings_ServiceId",
                schema: "FilmMaker",
                table: "ServiceBookings",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceBookings_ServiceProviderId",
                schema: "FilmMaker",
                table: "ServiceBookings",
                column: "ServiceProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceBookings_ServiceRequestId",
                schema: "FilmMaker",
                table: "ServiceBookings",
                column: "ServiceRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceImages_ServiceId",
                schema: "FilmMaker",
                table: "ServiceImages",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceProviderCities_CityId",
                schema: "FilmMaker",
                table: "ServiceProviderCities",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "UQ_ServiceProviderCities",
                schema: "FilmMaker",
                table: "ServiceProviderCities",
                columns: new[] { "ServiceProviderId", "CityId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceProviderProfiles_ServiceTypeId",
                schema: "FilmMaker",
                table: "ServiceProviderProfiles",
                column: "ServiceTypeId");

            migrationBuilder.CreateIndex(
                name: "UQ_ServiceProviderProfiles_UserId",
                schema: "FilmMaker",
                table: "ServiceProviderProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceProviderRequests_SentByUserId",
                schema: "FilmMaker",
                table: "ServiceProviderRequests",
                column: "SentByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceProviderRequests_ServiceId",
                schema: "FilmMaker",
                table: "ServiceProviderRequests",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceProviderRequests_ServiceProviderId",
                schema: "FilmMaker",
                table: "ServiceProviderRequests",
                column: "ServiceProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceProviderRequests_ServiceRequestId",
                schema: "FilmMaker",
                table: "ServiceProviderRequests",
                column: "ServiceRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_AssignedLocationManagerId",
                schema: "FilmMaker",
                table: "ServiceRequests",
                column: "AssignedLocationManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_LocationId",
                schema: "FilmMaker",
                table: "ServiceRequests",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_ProductionCompanyId",
                schema: "FilmMaker",
                table: "ServiceRequests",
                column: "ProductionCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_ProjectAssignmentId",
                schema: "FilmMaker",
                table: "ServiceRequests",
                column: "ProjectAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_ProjectId",
                schema: "FilmMaker",
                table: "ServiceRequests",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_RequestedByUserId",
                schema: "FilmMaker",
                table: "ServiceRequests",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_ServiceTypeId",
                schema: "FilmMaker",
                table: "ServiceRequests",
                column: "ServiceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_ServiceProviderId",
                schema: "FilmMaker",
                table: "Services",
                column: "ServiceProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_ServiceTypeId",
                schema: "FilmMaker",
                table: "Services",
                column: "ServiceTypeId");

            migrationBuilder.CreateIndex(
                name: "UQ_Users_Email",
                schema: "FilmMaker",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequests_ReviewedByAdminId",
                schema: "FilmMaker",
                table: "VerificationRequests",
                column: "ReviewedByAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequests_UserId",
                schema: "FilmMaker",
                table: "VerificationRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_VisitRequests_LocationId",
                schema: "FilmMaker",
                table: "VisitRequests",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_VisitRequests_ProductionCompanyId",
                schema: "FilmMaker",
                table: "VisitRequests",
                column: "ProductionCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_VisitRequests_ProjectAssignmentId",
                schema: "FilmMaker",
                table: "VisitRequests",
                column: "ProjectAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_VisitRequests_ProjectId",
                schema: "FilmMaker",
                table: "VisitRequests",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_VisitRequests_RecipientUserId",
                schema: "FilmMaker",
                table: "VisitRequests",
                column: "RecipientUserId");

            migrationBuilder.CreateIndex(
                name: "IX_VisitRequests_RequestedByUserId",
                schema: "FilmMaker",
                table: "VisitRequests",
                column: "RequestedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CancellationRequests",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ContractApprovals",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ConversationParticipants",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "EscrowTransactions",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ItineraryCrewMembers",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ItineraryStops",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ItineraryVehicles",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "LocationManagementAssignments",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "LocationManagerCities",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "LocationManagerProjects",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "LocationMedia",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "Messages",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ModerationActions",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "Notifications",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ProductionCompanyProductionTypes",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ServiceBookings",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ServiceImages",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ServiceProviderCities",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ServiceProviderRequests",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "VerificationRequests",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "VisitRequests",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "Payments",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "JobTitles",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ItineraryDrivers",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "Conversations",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ServiceRequests",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "Services",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "AdminProfiles",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "DigitalContracts",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "Itineraries",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ServiceProviderProfiles",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "BookingRequests",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ServiceTypes",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "Locations",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ProjectLocationManagerAssignments",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "LocationOwnerProfiles",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "LocationTypes",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "LocationManagerProfiles",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "Projects",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ProductionCompanyProfiles",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "ProjectTypes",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "Cities",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "FilmMaker");

            migrationBuilder.DropTable(
                name: "Countries",
                schema: "FilmMaker");
        }
    }
}
