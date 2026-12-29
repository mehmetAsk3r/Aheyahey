using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class MediaPublicationReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "SongId",
                table: "MusicLicenses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ApprovedAt",
                table: "MusicLicenses",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedById",
                table: "MusicLicenses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MediaAssetId",
                table: "MusicLicenses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewNote",
                table: "MusicLicenses",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Version",
                table: "MusicLicenses",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<string>(
                name: "WorkTitle",
                table: "MusicLicenses",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MusicLicenses_ApprovedById",
                table: "MusicLicenses",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_MusicLicenses_MediaAssetId",
                table: "MusicLicenses",
                column: "MediaAssetId",
                unique: true,
                filter: "[MediaAssetId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_MusicLicenses_AspNetUsers_ApprovedById",
                table: "MusicLicenses",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MusicLicenses_MediaAssets_MediaAssetId",
                table: "MusicLicenses",
                column: "MediaAssetId",
                principalTable: "MediaAssets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MusicLicenses_AspNetUsers_ApprovedById",
                table: "MusicLicenses");

            migrationBuilder.DropForeignKey(
                name: "FK_MusicLicenses_MediaAssets_MediaAssetId",
                table: "MusicLicenses");

            migrationBuilder.DropIndex(
                name: "IX_MusicLicenses_ApprovedById",
                table: "MusicLicenses");

            migrationBuilder.DropIndex(
                name: "IX_MusicLicenses_MediaAssetId",
                table: "MusicLicenses");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "MusicLicenses");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "MusicLicenses");

            migrationBuilder.DropColumn(
                name: "MediaAssetId",
                table: "MusicLicenses");

            migrationBuilder.DropColumn(
                name: "ReviewNote",
                table: "MusicLicenses");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "MusicLicenses");

            migrationBuilder.DropColumn(
                name: "WorkTitle",
                table: "MusicLicenses");

            migrationBuilder.AlterColumn<int>(
                name: "SongId",
                table: "MusicLicenses",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
