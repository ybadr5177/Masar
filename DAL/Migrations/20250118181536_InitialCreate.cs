using Microsoft.EntityFrameworkCore.Migrations;

namespace DAL.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "aboutcompays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    imageName_1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    imageName_2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    logo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Logo_title_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Logo_title_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Security_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Security_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_aboutcompays", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BastseuritySerivedetailses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    imageName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BastseuritySerivedetailses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BlogDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_Ar_1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN_1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    imageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Video = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlogDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BlogDetailsMastars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Catgory_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_Catgory_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_Tage_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_Tage_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_RecentPosts_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_RecentPosts_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_Comment_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_Comment_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_Home_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_Home_EN = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlogDetailsMastars", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Blogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    imageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    content_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    content_EN = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CategoryBlogDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    description_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    namber = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryBlogDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CommentBlogDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommentBlogDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    imageName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactUS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_2_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_2_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    buttom_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    buttom_EN = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactUS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Content_SeriviceDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    imageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_Ar_1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN_1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_Ar_2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_EN_2 = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Content_SeriviceDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HomeBadegas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    subject_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    subject_En = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndText_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndText_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Video = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomeBadegas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "layoutmastars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Emil = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    phoneNamber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    tiktok = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    insta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    snap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    linkedin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    imageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WebsitName_AR = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WebsitName_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    lastText_AR = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    lastText_EN = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_layoutmastars", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NeedHelpServiceDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phon = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NeedHelpServiceDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OurStrategys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    subject_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    subject_EN = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OurStrategys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OurTeams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_1_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_2_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameOfpepol = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    fac = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    insta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    twetr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    linkedin = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OurTeams", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Peoples_opinions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Big_Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bige_Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    samll_Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    samll_Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Peoples_opinions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    imageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YearsSince = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_1_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_2_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    imageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Service_Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Service_Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Service_content_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Service_content_EN = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TagsBlogDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TagsBlogDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VerticalhealthheadlinesSeriviceDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_Donlowed_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_Donlowed_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Donlowed_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Donlowed_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Copey_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    copey_Tage_EN = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerticalhealthheadlinesSeriviceDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WhatWeOfers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_1_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_2_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    imageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    logo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    content_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    content_EN = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WhatWeOfers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WhyChooses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Primary_Address_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Primary_Address_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    imageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    subtitle_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    subtitle_EN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sub_description_Ar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sub_description_EN = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WhyChooses", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "aboutcompays");

            migrationBuilder.DropTable(
                name: "BastseuritySerivedetailses");

            migrationBuilder.DropTable(
                name: "BlogDetails");

            migrationBuilder.DropTable(
                name: "BlogDetailsMastars");

            migrationBuilder.DropTable(
                name: "Blogs");

            migrationBuilder.DropTable(
                name: "CategoryBlogDetails");

            migrationBuilder.DropTable(
                name: "CommentBlogDetails");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "ContactUS");

            migrationBuilder.DropTable(
                name: "Content_SeriviceDetails");

            migrationBuilder.DropTable(
                name: "HomeBadegas");

            migrationBuilder.DropTable(
                name: "layoutmastars");

            migrationBuilder.DropTable(
                name: "NeedHelpServiceDetails");

            migrationBuilder.DropTable(
                name: "OurStrategys");

            migrationBuilder.DropTable(
                name: "OurTeams");

            migrationBuilder.DropTable(
                name: "Peoples_opinions");

            migrationBuilder.DropTable(
                name: "Rates");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "TagsBlogDetails");

            migrationBuilder.DropTable(
                name: "VerticalhealthheadlinesSeriviceDetails");

            migrationBuilder.DropTable(
                name: "WhatWeOfers");

            migrationBuilder.DropTable(
                name: "WhyChooses");
        }
    }
}
