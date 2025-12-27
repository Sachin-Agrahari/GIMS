using EntityClass;
using GIMS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace GIMS.Models
{
    public class SIContext : DbContext
    {
        public SIContext()
            : base("name=ConnectionString")
        {
        }


        public virtual DbSet<tblCadMarkerMaster> tblCadMarkerMasters { get; set; }
        public virtual DbSet<tblCadMarkerDocument> tblCadMarkerDocuments { get; set; }
        public virtual DbSet<tblCadMarkerDetail> tblCadMarkerDetails { get; set; } 

        //
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

            modelBuilder.Configurations.Add(new GIMS.Maping.CadMarkerMap());
            modelBuilder.Configurations.Add(new GIMS.Maping.CadMarkerDocumentMap());
            modelBuilder.Configurations.Add(new GIMS.Maping.CadMarkerDetailMap());

            base.OnModelCreating(modelBuilder);
        }
        //
    }
}
 
