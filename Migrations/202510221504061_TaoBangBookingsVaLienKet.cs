namespace DoAnLTW_WebQuanLyTourDuLich.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TaoBangBookingsVaLienKet : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Bookings",
                c => new
                    {
                        BookingID = c.Int(nullable: false, identity: true),
                        ID_user = c.String(nullable: false, maxLength: 10, unicode: false),
                        TourID = c.Int(nullable: false),
                        NumberOfPeople = c.Int(nullable: false),
                        TotalPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BookingDate = c.DateTime(nullable: false),
                        Status = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.BookingID)
                .ForeignKey("dbo.Tours", t => t.TourID, cascadeDelete: true)
                .ForeignKey("dbo.User_tour", t => t.ID_user, cascadeDelete: true)
                .Index(t => t.ID_user)
                .Index(t => t.TourID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Bookings", "ID_user", "dbo.User_tour");
            DropForeignKey("dbo.Bookings", "TourID", "dbo.Tours");
            DropIndex("dbo.Bookings", new[] { "TourID" });
            DropIndex("dbo.Bookings", new[] { "ID_user" });
            DropTable("dbo.Bookings");
        }
    }
}
