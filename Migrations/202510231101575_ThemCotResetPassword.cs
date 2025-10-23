namespace DoAnLTW_WebQuanLyTourDuLich.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ThemCotResetPassword : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.User_tour", "ResetPasswordToken", c => c.String());
            AddColumn("dbo.User_tour", "ResetPasswordTokenExpiry", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.User_tour", "ResetPasswordTokenExpiry");
            DropColumn("dbo.User_tour", "ResetPasswordToken");
        }
    }
}
