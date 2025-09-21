namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Added_address : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Patients", "Address", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Patients", "Address");
        }
    }
}
