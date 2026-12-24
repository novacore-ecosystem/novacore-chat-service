using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.Chat.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MessageExternalId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "external_message_id",
                table: "messages",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_messages_external_message_id",
                table: "messages",
                column: "external_message_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_messages_external_message_id",
                table: "messages");

            migrationBuilder.DropColumn(
                name: "external_message_id",
                table: "messages");
        }
    }
}
