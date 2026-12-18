using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.Chat.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnumsAsNumbers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_conversation_transfers_conversation_id",
                table: "conversation_transfers");

            // Rewrite stored names as numbers, then cast; the provider cannot cast text to integer on its own
            migrationBuilder.Sql(@"
                UPDATE conversation_assignments SET
                    outcome = CASE outcome WHEN 'Accepted' THEN '1' WHEN 'Cancelled' THEN '3' WHEN 'Completed' THEN '5' WHEN 'Expired' THEN '4' WHEN 'Rejected' THEN '2' ELSE outcome END,
                    action = CASE action WHEN 'Acceptance' THEN '1' WHEN 'Completion' THEN '3' WHEN 'Transfer' THEN '2' ELSE action END;
                UPDATE conversation_participants SET
                    status = CASE status WHEN 'Active' THEN '1' WHEN 'Left' THEN '2' WHEN 'Removed' THEN '3' ELSE status END,
                    role = CASE role WHEN 'Deputy' THEN '2' WHEN 'Member' THEN '3' WHEN 'Owner' THEN '1' ELSE role END,
                    notification_mode = CASE notification_mode WHEN 'All' THEN '1' WHEN 'Mentions' THEN '2' WHEN 'None' THEN '3' ELSE notification_mode END,
                    kind = CASE kind WHEN 'Guest' THEN '2' WHEN 'User' THEN '1' ELSE kind END;
                UPDATE conversation_transfers SET
                    status = CASE status WHEN 'Accepted' THEN '2' WHEN 'Cancelled' THEN '4' WHEN 'Expired' THEN '5' WHEN 'Pending' THEN '1' WHEN 'Rejected' THEN '3' ELSE status END;
                UPDATE conversations SET
                    type = CASE type WHEN 'Direct' THEN '1' WHEN 'Group' THEN '2' WHEN 'Support' THEN '3' ELSE type END,
                    status = CASE status WHEN 'Closed' THEN '3' WHEN 'Open' THEN '2' WHEN 'Queued' THEN '1' ELSE status END,
                    priority = CASE priority WHEN 'High' THEN '3' WHEN 'Low' THEN '1' WHEN 'Normal' THEN '2' WHEN 'Urgent' THEN '4' ELSE priority END;
                UPDATE message_attachments SET
                    type = CASE type WHEN 'Audio' THEN '4' WHEN 'File' THEN '2' WHEN 'Image' THEN '1' WHEN 'Video' THEN '3' ELSE type END;
                UPDATE message_reactions SET
                    type = CASE type WHEN 'Angry' THEN '7' WHEN 'Care' THEN '3' WHEN 'Haha' THEN '4' WHEN 'Like' THEN '1' WHEN 'Love' THEN '2' WHEN 'Sad' THEN '6' WHEN 'Wow' THEN '5' ELSE type END;
                UPDATE messages SET
                    type = CASE type WHEN 'File' THEN '3' WHEN 'Image' THEN '2' WHEN 'System' THEN '4' WHEN 'Text' THEN '1' ELSE type END,
                    status = CASE status WHEN 'Active' THEN '1' WHEN 'Recalled' THEN '2' ELSE status END,
                    sender_type = CASE sender_type WHEN 'Agent' THEN '4' WHEN 'Guest' THEN '2' WHEN 'System' THEN '3' WHEN 'User' THEN '1' ELSE sender_type END,
                    reference_type = CASE reference_type WHEN 'Forward' THEN '2' WHEN 'Reply' THEN '1' ELSE reference_type END,
                    format = CASE format WHEN 'Markdown' THEN '2' WHEN 'PlainText' THEN '1' ELSE format END;
                ALTER TABLE conversation_assignments
                    ALTER COLUMN outcome TYPE smallint USING outcome::smallint,
                    ALTER COLUMN action TYPE smallint USING action::smallint;
                ALTER TABLE conversation_participants
                    ALTER COLUMN status TYPE smallint USING status::smallint,
                    ALTER COLUMN role TYPE smallint USING role::smallint,
                    ALTER COLUMN notification_mode TYPE smallint USING notification_mode::smallint,
                    ALTER COLUMN kind TYPE smallint USING kind::smallint;
                ALTER TABLE conversation_transfers
                    ALTER COLUMN status TYPE smallint USING status::smallint;
                ALTER TABLE conversations
                    ALTER COLUMN type TYPE smallint USING type::smallint,
                    ALTER COLUMN status TYPE smallint USING status::smallint,
                    ALTER COLUMN priority TYPE smallint USING priority::smallint;
                ALTER TABLE message_attachments
                    ALTER COLUMN type TYPE smallint USING type::smallint;
                ALTER TABLE message_reactions
                    ALTER COLUMN type TYPE smallint USING type::smallint;
                ALTER TABLE messages
                    ALTER COLUMN type TYPE smallint USING type::smallint,
                    ALTER COLUMN status TYPE smallint USING status::smallint,
                    ALTER COLUMN sender_type TYPE smallint USING sender_type::smallint,
                    ALTER COLUMN reference_type TYPE smallint USING reference_type::smallint,
                    ALTER COLUMN format TYPE smallint USING format::smallint;
            ");

            migrationBuilder.CreateIndex(
                name: "ix_conversation_transfers_conversation_id",
                table: "conversation_transfers",
                column: "conversation_id",
                unique: true,
                filter: "status = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_conversation_transfers_conversation_id",
                table: "conversation_transfers");

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "messages",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "messages",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "sender_type",
                table: "messages",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "reference_type",
                table: "messages",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(byte),
                oldType: "smallint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "format",
                table: "messages",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "message_reactions",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "message_attachments",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "conversations",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "conversations",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "priority",
                table: "conversations",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "conversation_transfers",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "conversation_participants",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "conversation_participants",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "notification_mode",
                table: "conversation_participants",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "kind",
                table: "conversation_participants",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "outcome",
                table: "conversation_assignments",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<string>(
                name: "action",
                table: "conversation_assignments",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.CreateIndex(
                name: "ix_conversation_transfers_conversation_id",
                table: "conversation_transfers",
                column: "conversation_id",
                unique: true,
                filter: "status = 'Pending'");
        }
    }
}
