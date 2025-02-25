using DAL.entiti;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DashContext:DbContext
    {


        public DashContext(DbContextOptions<DashContext> options) : base(options)
        {

        }

        public DbSet<About_Company> aboutcompays { get; set; }
        public DbSet<BastSeurity_ServiceDetails> BastseuritySerivedetailses { get; set; }

        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Blog_Details> BlogDetails { get; set; }
        public DbSet<BlogDetails_Mastar> BlogDetailsMastars { get; set; }

        public DbSet<Category_BlogDetails> CategoryBlogDetails { get; set; }
        public DbSet<Comment_Blog_Details> CommentBlogDetails { get; set; }

        public DbSet<Companies> Companies { get; set; }

        public DbSet<ContactUS> ContactUS { get; set; }

        public DbSet<Content_SeriviceDetails> Content_SeriviceDetails { get; set; }


        public DbSet<Home_Badeg> HomeBadegas { get; set; }
        public DbSet<layoutmastar> layoutmastars { get; set; }
        public DbSet<NeedHelp_ServiceDetails> NeedHelpServiceDetails { get; set; }
        public DbSet<Our_Strategy> OurStrategys { get; set; }
        public DbSet<OurTeam> OurTeams { get; set; }

        public DbSet<People_s_opinions> Peoples_opinions { get; set; }
        public DbSet<Rate> Rates { get; set; }
        public DbSet<Services> Services { get; set; }
        public DbSet<Tags_BlogDetails> TagsBlogDetails { get; set; }
        public DbSet<Verticalhealthheadlines_SeriviceDetails> VerticalhealthheadlinesSeriviceDetails { get; set; }

        public DbSet<What_We_Ofer> WhatWeOfers { get; set; }
        public DbSet<Why_Choose> WhyChooses { get; set; }
















    }
}
