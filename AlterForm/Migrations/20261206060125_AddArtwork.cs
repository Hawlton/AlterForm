using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AlterForm.Migrations;

/// <inheritdoc />
public partial class _20261206060125_AddArtwork : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "artwork",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                res_x = table.Column<int>(type: "integer", nullable: false),
                res_y = table.Column<int>(type: "integer", nullable: false),
                thumbnail = table.Column<byte[]>(type: "bytea", nullable: true),
                title = table.Column<string>(type: "text", nullable: true),
                description = table.Column<string>(type: "text", nullable: true),
                content_type = table.Column<string>(type: "text", nullable: false),
                file_path = table.Column<string>(type: "text", nullable: true),
                size = table.Column<long>(type: "bigint", nullable: false),
                kind = table.Column<int>(type: "integer", nullable: false),
                rating = table.Column<int>(type: "integer", nullable: false),
                visibility = table.Column<int>(type: "integer", nullable: false),
                mod_state = table.Column<int>(type: "integer", nullable: false),
                enable_comments = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_artwork", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "tags",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                slug = table.Column<string>(type: "text", nullable: false),
                display_name = table.Column<string>(type: "text", nullable: false),
                kind = table.Column<int>(type: "integer", nullable: false),
                description = table.Column<string>(type: "text", nullable: true),
                use_count = table.Column<int>(type: "integer", nullable: false),
                is_locked = table.Column<bool>(type: "boolean", nullable: false),
                canonical_id = table.Column<int>(type: "integer", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                artworkid = table.Column<Guid>(type: "uuid", nullable: true),
                tagid = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_tags", x => x.id);
                table.ForeignKey(
                    name: "fk_tags_artwork_artworkid",
                    column: x => x.artworkid,
                    principalTable: "artwork",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_tags_tags_tagid",
                    column: x => x.tagid,
                    principalTable: "tags",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "tag_implication",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                parent_id = table.Column<int>(type: "integer", nullable: false),
                child_id = table.Column<int>(type: "integer", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                tagid = table.Column<int>(type: "integer", nullable: true),
                tagid1 = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_tag_implication", x => x.id);
                table.ForeignKey(
                    name: "fk_tag_implication_tags_tagid",
                    column: x => x.tagid,
                    principalTable: "tags",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_tag_implication_tags_tagid1",
                    column: x => x.tagid1,
                    principalTable: "tags",
                    principalColumn: "id");
            });

        migrationBuilder.CreateIndex(
            name: "ix_tag_implication_tagid",
            table: "tag_implication",
            column: "tagid");

        migrationBuilder.CreateIndex(
            name: "ix_tag_implication_tagid1",
            table: "tag_implication",
            column: "tagid1");

        migrationBuilder.CreateIndex(
            name: "ix_tags_artworkid",
            table: "tags",
            column: "artworkid");

        migrationBuilder.CreateIndex(
            name: "ix_tags_tagid",
            table: "tags",
            column: "tagid");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "tag_implication");

        migrationBuilder.DropTable(
            name: "tags");

        migrationBuilder.DropTable(
            name: "artwork");
    }
}
