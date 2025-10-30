using System.Data.Entity;

namespace TipoCambioGT.Models
{
    public class TipoCambioContext : DbContext
    {
        public TipoCambioContext() : base("DefaultConnection") { }

        public DbSet<TipoCambio> TiposCambio { get; set; }
    }
}
