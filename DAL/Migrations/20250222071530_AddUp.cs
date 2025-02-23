using Microsoft.EntityFrameworkCore.Migrations;

namespace DAL.Migrations
{
    public partial class AddUp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Security_EN",
                table: "aboutcompays",
                newName: "Security_EN_3");

            migrationBuilder.RenameColumn(
                name: "Security_Ar",
                table: "aboutcompays",
                newName: "Security_EN_2");

            migrationBuilder.AddColumn<string>(
                name: "Job_title",
                table: "OurTeams",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "image",
                table: "OurTeams",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Security_Ar_1",
                table: "aboutcompays",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Security_Ar_2",
                table: "aboutcompays",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Security_Ar_3",
                table: "aboutcompays",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Security_EN_1",
                table: "aboutcompays",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Job_title",
                table: "OurTeams");

            migrationBuilder.DropColumn(
                name: "image",
                table: "OurTeams");

            migrationBuilder.DropColumn(
                name: "Security_Ar_1",
                table: "aboutcompays");

            migrationBuilder.DropColumn(
                name: "Security_Ar_2",
                table: "aboutcompays");

            migrationBuilder.DropColumn(
                name: "Security_Ar_3",
                table: "aboutcompays");

            migrationBuilder.DropColumn(
                name: "Security_EN_1",
                table: "aboutcompays");

            migrationBuilder.RenameColumn(
                name: "Security_EN_3",
                table: "aboutcompays",
                newName: "Security_EN");

            migrationBuilder.RenameColumn(
                name: "Security_EN_2",
                table: "aboutcompays",
                newName: "Security_Ar");
        }
    }
}
