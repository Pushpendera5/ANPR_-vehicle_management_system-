using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VMFRAM.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDeviceConfigurationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChannelId",
                table: "Devices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CommunicationProtocol",
                table: "Devices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Direction",
                table: "Devices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PulseDurationMs",
                table: "Devices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RelayChannel",
                table: "Devices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RtspUrl",
                table: "Devices",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChannelId",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "CommunicationProtocol",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "Direction",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "PulseDurationMs",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "RelayChannel",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "RtspUrl",
                table: "Devices");
        }
    }
}
