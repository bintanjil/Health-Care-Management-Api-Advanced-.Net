namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdatedFees : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Appointments", "AppointmentFee", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Doctors", "AppointmentFee", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Doctors", "AppointmentFee", c => c.Single(nullable: false));
            AlterColumn("dbo.Appointments", "AppointmentFee", c => c.Single(nullable: false));
        }
    }
}
