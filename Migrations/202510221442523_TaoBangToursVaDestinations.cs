namespace DoAnLTW_WebQuanLyTourDuLich.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TaoBangToursVaDestinations : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Destinations",
                c => new
                    {
                        DestinationID = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Description = c.String(),
                        ImageUrl = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.DestinationID);
            
            CreateTable(
                "dbo.Tours",
                c => new
                    {
                        TourID = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 200),
                        Description = c.String(),
                        BasePrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        StartDate = c.DateTime(nullable: false),
                        DurationDays = c.Int(nullable: false),
                        DeparturePoint = c.String(),
                        AvailableSlots = c.Int(nullable: false),
                        ImageUrl = c.String(maxLength: 500),
                        DestinationID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.TourID)
                .ForeignKey("dbo.Destinations", t => t.DestinationID, cascadeDelete: true)
                .Index(t => t.DestinationID);
            
            
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tours", "DestinationID", "dbo.Destinations");
            DropIndex("dbo.Tours", new[] { "DestinationID" });
            DropTable("dbo.Tours");
            DropTable("dbo.Destinations");
        }
    }
}
