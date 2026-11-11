namespace BlogDemo.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class sharefeature : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Shares",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PostId = c.Int(nullable: false),
                        UserId = c.String(maxLength: 128),
                        SharedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Posts", t => t.PostId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.PostId)
                .Index(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Shares", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.Shares", "PostId", "dbo.Posts");
            DropIndex("dbo.Shares", new[] { "UserId" });
            DropIndex("dbo.Shares", new[] { "PostId" });
            DropTable("dbo.Shares");
        }
    }
}
