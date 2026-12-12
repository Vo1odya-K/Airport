using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ExtendFlightDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "flights",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "timezone('utc', now())");

            migrationBuilder.AddColumn<string>(
                name: "attributes",
                table: "flights",
                type: "jsonb",
                nullable: false,
                defaultValue: "{}");

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "flights",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "title",
                table: "flights",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "flights",
                type: "timestamp with time zone",
                nullable: true);
            
            migrationBuilder.CreateTable(
                name: "flight_categories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_flight_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "flight_images",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    flight_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_flight_images", x => x.id);
                    table.ForeignKey(
                        name: "fk_flight_images_flights_flight_id",
                        column: x => x.flight_id,
                        principalTable: "flights",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "flight_category_links",
                columns: table => new
                {
                    flight_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_flight_category_links", x => new { x.flight_id, x.category_id });
                    table.ForeignKey(
                        name: "fk_flight_category_links_flight_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "flight_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_flight_category_links_flights_flight_id",
                        column: x => x.flight_id,
                        principalTable: "flights",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql("""
                                 UPDATE flights
                                 SET title = flight_number,
                                     description = 'Flight to ' || destination,
                                     attributes = '{}'::jsonb;
                                 """);
            
            migrationBuilder.CreateIndex(
                name: "ix_flights_title",
                table: "flights",
                column: "title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_flight_categories_name",
                table: "flight_categories",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_flight_category_links_category_id",
                table: "flight_category_links",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_flight_images_flight_id",
                table: "flight_images",
                column: "flight_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "flight_category_links");

            migrationBuilder.DropTable(
                name: "flight_images");

            migrationBuilder.DropTable(
                name: "flight_categories");

            migrationBuilder.DropIndex(
                name: "ix_flights_title",
                table: "flights");

            migrationBuilder.DropColumn(
                name: "attributes",
                table: "flights");

            migrationBuilder.DropColumn(
                name: "description",
                table: "flights");

            migrationBuilder.DropColumn(
                name: "title",
                table: "flights");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "flights");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "flights",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "timezone('utc', now())",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "now()");
        }
    }
}
