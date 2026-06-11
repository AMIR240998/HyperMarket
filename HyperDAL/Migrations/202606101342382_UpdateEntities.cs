namespace HyperDAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateEntities : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Customers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FirstName = c.String(nullable: false, maxLength: 30),
                        LastName = c.String(nullable: false, maxLength: 30),
                        Email = c.String(nullable: false, maxLength: 1000),
                        Address = c.String(nullable: false, maxLength: 1000),
                        UserName = c.String(nullable: false),
                        Password = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Errors",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Message = c.String(nullable: false),
                        UserId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.MyProducts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        Title = c.String(nullable: false, maxLength: 50),
                        Price = c.Int(nullable: false),
                        Number = c.Int(nullable: false),
                        Picture = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Sellers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FirstName = c.String(nullable: false, maxLength: 30),
                        LastName = c.String(nullable: false, maxLength: 30),
                        Email = c.String(nullable: false, maxLength: 1000),
                        UserName = c.String(nullable: false),
                        Password = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Products", "SellerId", c => c.Int(nullable: false));
            AddColumn("dbo.Users", "CustomId", c => c.Int(nullable: false));
            AddColumn("dbo.Users", "SallerId", c => c.Int(nullable: false));
            DropColumn("dbo.Users", "UserName");
            DropColumn("dbo.Users", "Password");
            DropColumn("dbo.Users", "Email");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Users", "Email", c => c.String(nullable: false, maxLength: 60));
            AddColumn("dbo.Users", "Password", c => c.String(nullable: false, maxLength: 40));
            AddColumn("dbo.Users", "UserName", c => c.String(nullable: false, maxLength: 40));
            DropColumn("dbo.Users", "SallerId");
            DropColumn("dbo.Users", "CustomId");
            DropColumn("dbo.Products", "SellerId");
            DropTable("dbo.Sellers");
            DropTable("dbo.MyProducts");
            DropTable("dbo.Errors");
            DropTable("dbo.Customers");
        }
    }
}
