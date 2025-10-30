namespace TipoCambioGT.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ActualizacionModelo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TipoCambios", "Venta", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.TipoCambios", "Compra", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            DropColumn("dbo.TipoCambios", "Cambio");
        }
        
        public override void Down()
        {
            AddColumn("dbo.TipoCambios", "Cambio", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            DropColumn("dbo.TipoCambios", "Compra");
            DropColumn("dbo.TipoCambios", "Venta");
        }
    }
}
