namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdatedPatient : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Patients", "Problem");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Patients", "Problem", c => c.String(nullable: false, maxLength: 200, unicode: false));
        }
    }
}
