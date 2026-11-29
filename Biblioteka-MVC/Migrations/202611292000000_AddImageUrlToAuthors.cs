namespace Biblioteka_MVC.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddImageUrlToAuthors : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Authors", "ImageUrl", c => c.String());
            AddColumn("dbo.Books", "ImageUrl", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.Books", "ImageUrl");
            DropColumn("dbo.Authors", "ImageUrl");
        }
    }
}
