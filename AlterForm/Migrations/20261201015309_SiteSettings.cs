using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AlterForm.Migrations;

/// <inheritdoc />
public partial class _20261201015309_SiteSettings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "liked_content",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "published_content",
            table: "AspNetUsers");

        migrationBuilder.CreateTable(
            name: "settings",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                size_limit = table.Column<long>(type: "bigint", nullable: false),
                pixel_limit = table.Column<long>(type: "bigint", nullable: false),
                tag_limit = table.Column<int>(type: "integer", nullable: false),
                post_rate_limit = table.Column<int>(type: "integer", nullable: false),
                comment_rate_limit = table.Column<int>(type: "integer", nullable: false),
                message_rate_limit = table.Column<int>(type: "integer", nullable: false),
                comment_limit = table.Column<int>(type: "integer", nullable: false),
                theme = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_by = table.Column<string>(type: "text", nullable: false),
                update_reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_settings", x => x.id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "settings");

        migrationBuilder.AddColumn<List<Guid>>(
            name: "liked_content",
            table: "AspNetUsers",
            type: "uuid[]",
            nullable: false);

        migrationBuilder.AddColumn<List<Guid>>(
            name: "published_content",
            table: "AspNetUsers",
            type: "uuid[]",
            nullable: false);
    }
}
