using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyBlog.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSignalRCommunicationChannelsFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChannelMessageModel_ChannelModel_ChannelId",
                table: "ChannelMessageModel");

            migrationBuilder.DropForeignKey(
                name: "FK_ChannelMessageModel_Users_UserId",
                table: "ChannelMessageModel");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ChannelModel",
                table: "ChannelModel");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ChannelMessageModel",
                table: "ChannelMessageModel");

            migrationBuilder.RenameTable(
                name: "ChannelModel",
                newName: "Channels");

            migrationBuilder.RenameTable(
                name: "ChannelMessageModel",
                newName: "ChannelMessages");

            migrationBuilder.RenameIndex(
                name: "IX_ChannelMessageModel_UserId",
                table: "ChannelMessages",
                newName: "IX_ChannelMessages_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ChannelMessageModel_ChannelId",
                table: "ChannelMessages",
                newName: "IX_ChannelMessages_ChannelId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Channels",
                table: "Channels",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ChannelMessages",
                table: "ChannelMessages",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChannelMessages_Channels_ChannelId",
                table: "ChannelMessages",
                column: "ChannelId",
                principalTable: "Channels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChannelMessages_Users_UserId",
                table: "ChannelMessages",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChannelMessages_Channels_ChannelId",
                table: "ChannelMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_ChannelMessages_Users_UserId",
                table: "ChannelMessages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Channels",
                table: "Channels");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ChannelMessages",
                table: "ChannelMessages");

            migrationBuilder.RenameTable(
                name: "Channels",
                newName: "ChannelModel");

            migrationBuilder.RenameTable(
                name: "ChannelMessages",
                newName: "ChannelMessageModel");

            migrationBuilder.RenameIndex(
                name: "IX_ChannelMessages_UserId",
                table: "ChannelMessageModel",
                newName: "IX_ChannelMessageModel_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ChannelMessages_ChannelId",
                table: "ChannelMessageModel",
                newName: "IX_ChannelMessageModel_ChannelId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ChannelModel",
                table: "ChannelModel",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ChannelMessageModel",
                table: "ChannelMessageModel",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChannelMessageModel_ChannelModel_ChannelId",
                table: "ChannelMessageModel",
                column: "ChannelId",
                principalTable: "ChannelModel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChannelMessageModel_Users_UserId",
                table: "ChannelMessageModel",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
