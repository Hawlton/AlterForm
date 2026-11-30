using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AlterForm.Migrations;

/// <inheritdoc />
public partial class _20261129230749_BigrMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<List<Guid>>(
            name: "blocked_users",
            table: "AspNetUsers",
            type: "uuid[]",
            nullable: false);

        migrationBuilder.AddColumn<List<Guid>>(
            name: "followed_users",
            table: "AspNetUsers",
            type: "uuid[]",
            nullable: false);

        migrationBuilder.AddColumn<List<Guid>>(
            name: "liked_content",
            table: "AspNetUsers",
            type: "uuid[]",
            nullable: false);

        migrationBuilder.AddColumn<int>(
            name: "mod_state",
            table: "AspNetUsers",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "mod_state_reason",
            table: "AspNetUsers",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<List<string>>(
            name: "moderation_notes",
            table: "AspNetUsers",
            type: "text[]",
            nullable: false);

        migrationBuilder.AddColumn<List<Guid>>(
            name: "published_content",
            table: "AspNetUsers",
            type: "uuid[]",
            nullable: false);

        migrationBuilder.CreateTable(
            name: "data_protection_keys",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                friendly_name = table.Column<string>(type: "text", nullable: true),
                xml = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_data_protection_keys", x => x.id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "data_protection_keys");

        migrationBuilder.DropColumn(
            name: "blocked_users",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "followed_users",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "liked_content",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "mod_state",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "mod_state_reason",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "moderation_notes",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "published_content",
            table: "AspNetUsers");
    }
}
