using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class IssueFixes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cable_tickets_app_users_assignee_user_id",
                table: "cable_tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_cable_tickets_app_users_created_by_user_id",
                table: "cable_tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_cable_tickets_network_sites_site_id",
                table: "cable_tickets");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "network_sites",
                type: "character varying(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "app_users",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "login",
                table: "app_users",
                type: "character varying(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "password_hash",
                table: "app_users",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.DropIndex(name: "IX_cable_tickets_number", table: "cable_tickets");
            migrationBuilder.DropColumn(name: "number", table: "cable_tickets");
            migrationBuilder.AddColumn<string>(name: "number", table: "cable_tickets", type: "character varying(20)", maxLength: 20, nullable: false, computedColumnSql: "'КБ-' || (100 + id)::text", stored: true);
            migrationBuilder.CreateIndex(name: "IX_cable_tickets_number", table: "cable_tickets", column: "number", unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_cable_tickets_app_users_assignee_user_id",
                table: "cable_tickets",
                column: "assignee_user_id",
                principalTable: "app_users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_cable_tickets_app_users_created_by_user_id",
                table: "cable_tickets",
                column: "created_by_user_id",
                principalTable: "app_users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_cable_tickets_network_sites_site_id",
                table: "cable_tickets",
                column: "site_id",
                principalTable: "network_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cable_tickets_app_users_assignee_user_id",
                table: "cable_tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_cable_tickets_app_users_created_by_user_id",
                table: "cable_tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_cable_tickets_network_sites_site_id",
                table: "cable_tickets");

            migrationBuilder.DropColumn(
                name: "password_hash",
                table: "app_users");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "network_sites",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(120)",
                oldMaxLength: 120);

            migrationBuilder.DropIndex(name: "IX_cable_tickets_number", table: "cable_tickets");
            migrationBuilder.DropColumn(name: "number", table: "cable_tickets");
            migrationBuilder.AddColumn<string>(name: "number", table: "cable_tickets", type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "");
            migrationBuilder.Sql("UPDATE cable_tickets SET number = 'КБ-' || (100 + id)::text");
            migrationBuilder.CreateIndex(name: "IX_cable_tickets_number", table: "cable_tickets", column: "number", unique: true);

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "app_users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "login",
                table: "app_users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(80)",
                oldMaxLength: 80);

            migrationBuilder.AddForeignKey(
                name: "FK_cable_tickets_app_users_assignee_user_id",
                table: "cable_tickets",
                column: "assignee_user_id",
                principalTable: "app_users",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_cable_tickets_app_users_created_by_user_id",
                table: "cable_tickets",
                column: "created_by_user_id",
                principalTable: "app_users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cable_tickets_network_sites_site_id",
                table: "cable_tickets",
                column: "site_id",
                principalTable: "network_sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
