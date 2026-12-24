using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.Chat.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ChannelAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "external_channel",
                table: "contacts",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "external_id",
                table: "contacts",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "channel_accounts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    channel = table.Column<byte>(type: "smallint", nullable: false),
                    external_id = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    app_id = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    secret_key = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    access_token = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    queue_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_channel_accounts", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_contacts_external_channel_external_id",
                table: "contacts",
                columns: new[] { "external_channel", "external_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_channel_accounts_channel_external_id",
                table: "channel_accounts",
                columns: new[] { "channel", "external_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "channel_accounts");

            migrationBuilder.DropIndex(
                name: "ix_contacts_external_channel_external_id",
                table: "contacts");

            migrationBuilder.DropColumn(
                name: "external_channel",
                table: "contacts");

            migrationBuilder.DropColumn(
                name: "external_id",
                table: "contacts");
        }
    }
}
