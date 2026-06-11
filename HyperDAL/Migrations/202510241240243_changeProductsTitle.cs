namespace HyperDAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class changeProductsTitle : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Products", "Title", c => c.String(nullable: false, maxLength: 50));
            DropColumn("dbo.Products", "Name");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Products", "Name", c => c.String(nullable: false, maxLength: 50));
            DropColumn("dbo.Products", "Title");
        }
    }
}
