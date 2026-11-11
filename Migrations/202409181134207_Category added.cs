namespace BlogDemo.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Categoryadded : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Posts", "Category", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Posts", "Category");
        }
    }
}
