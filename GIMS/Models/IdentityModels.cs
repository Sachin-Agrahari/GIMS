using EntityClass;
using Microsoft.AspNet.Identity.EntityFramework;

namespace GIMS.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit http://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection")
        {
        }

        public System.Data.Entity.DbSet<En_BuyerOrder> En_BuyerOrder { get; set; }

        public System.Data.Entity.DbSet<tblConsumptionSheet> tblConsumptionSheets { get; set; }

        public System.Data.Entity.DbSet<EntityClass.tblStitchEntry> tblStitchEntries { get; set; }

        public System.Data.Entity.DbSet<DataAccess.Proforma_Invoice_Fab> Proforma_Invoice_Fab { get; set; }

        public System.Data.Entity.DbSet<EntityClass.tblPTY_MT> tblPTY_MT { get; set; }
    }
}