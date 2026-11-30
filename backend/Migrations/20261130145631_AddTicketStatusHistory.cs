using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketStatusHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ticket_status_history",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ticket_id = table.Column<int>(type: "integer", nullable: false),
                    from_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    to_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    changed_by_user_id = table.Column<int>(type: "integer", nullable: false),
                    changed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_status_history", x => x.id);
                    table.CheckConstraint("ticket_status_history_from_status_check", "from_status IS NULL OR from_status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                    table.CheckConstraint("ticket_status_history_to_status_check", "to_status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                    table.ForeignKey(
                        name: "FK_ticket_status_history_app_users_changed_by_user_id",
                        column: x => x.changed_by_user_id,
                        principalTable: "app_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_status_history_cable_tickets_ticket_id",
                        column: x => x.ticket_id,
                        principalTable: "cable_tickets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.Sql("""
                INSERT INTO ticket_status_history (ticket_id, from_status, to_status, changed_by_user_id, changed_at)
                SELECT id, NULL, status, created_by_user_id, created_at
                FROM cable_tickets;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_ticket_status_history_changed_by_user_id",
                table: "ticket_status_history",
                column: "changed_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_status_history_ticket_id_changed_at",
                table: "ticket_status_history",
                columns: new[] { "ticket_id", "changed_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ticket_status_history");
        }
    }
}
