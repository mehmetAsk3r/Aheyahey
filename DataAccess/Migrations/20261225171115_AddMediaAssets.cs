using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddMediaAssets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AudioAssetId",
                table: "Songs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ImageAssetId",
                table: "Banners",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ImageAssetId",
                table: "Artists",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CoverAssetId",
                table: "Albums",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MediaAssets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OriginalFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    StoredFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    MediaType = table.Column<int>(type: "int", nullable: false),
                    Duration = table.Column<TimeSpan>(type: "time", nullable: true),
                    Bitrate = table.Column<int>(type: "int", nullable: true),
                    UploadedById = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MediaAssets", x => x.Id);
                    table.CheckConstraint("CK_MediaAssets_Bitrate", "[Bitrate] IS NULL OR [Bitrate] > 0");
                    table.CheckConstraint("CK_MediaAssets_Duration", "[Duration] IS NULL OR [Duration] > '00:00:00'");
                    table.CheckConstraint("CK_MediaAssets_Size", "[FileSize] > 0 AND (([MediaType] = 1 AND [FileSize] <= 104857600) OR ([MediaType] = 2 AND [FileSize] <= 5242880))");
                    table.ForeignKey(
                        name: "FK_MediaAssets_AspNetUsers_UploadedById",
                        column: x => x.UploadedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Songs_AudioAssetId",
                table: "Songs",
                column: "AudioAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_Banners_ImageAssetId",
                table: "Banners",
                column: "ImageAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_Artists_ImageAssetId",
                table: "Artists",
                column: "ImageAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_Albums_CoverAssetId",
                table: "Albums",
                column: "CoverAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_MediaAssets_StorageKey",
                table: "MediaAssets",
                column: "StorageKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MediaAssets_UploadedById",
                table: "MediaAssets",
                column: "UploadedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Albums_MediaAssets_CoverAssetId",
                table: "Albums",
                column: "CoverAssetId",
                principalTable: "MediaAssets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Artists_MediaAssets_ImageAssetId",
                table: "Artists",
                column: "ImageAssetId",
                principalTable: "MediaAssets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Banners_MediaAssets_ImageAssetId",
                table: "Banners",
                column: "ImageAssetId",
                principalTable: "MediaAssets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Songs_MediaAssets_AudioAssetId",
                table: "Songs",
                column: "AudioAssetId",
                principalTable: "MediaAssets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Albums_MediaAssets_CoverAssetId",
                table: "Albums");

            migrationBuilder.DropForeignKey(
                name: "FK_Artists_MediaAssets_ImageAssetId",
                table: "Artists");

            migrationBuilder.DropForeignKey(
                name: "FK_Banners_MediaAssets_ImageAssetId",
                table: "Banners");

            migrationBuilder.DropForeignKey(
                name: "FK_Songs_MediaAssets_AudioAssetId",
                table: "Songs");

            migrationBuilder.DropTable(
                name: "MediaAssets");

            migrationBuilder.DropIndex(
                name: "IX_Songs_AudioAssetId",
                table: "Songs");

            migrationBuilder.DropIndex(
                name: "IX_Banners_ImageAssetId",
                table: "Banners");

            migrationBuilder.DropIndex(
                name: "IX_Artists_ImageAssetId",
                table: "Artists");

            migrationBuilder.DropIndex(
                name: "IX_Albums_CoverAssetId",
                table: "Albums");

            migrationBuilder.DropColumn(
                name: "AudioAssetId",
                table: "Songs");

            migrationBuilder.DropColumn(
                name: "ImageAssetId",
                table: "Banners");

            migrationBuilder.DropColumn(
                name: "ImageAssetId",
                table: "Artists");

            migrationBuilder.DropColumn(
                name: "CoverAssetId",
                table: "Albums");
        }
    }
}
