namespace DoAnLTW_WebQuanLyTourDuLich.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ThemCotIsAdminVaoUserTour : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User_tour", "IsAdmin", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.User_tour", "IsAdmin");
        }
    }
}
