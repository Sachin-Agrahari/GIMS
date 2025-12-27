using EntityClass;
using GIMS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace GIMS.Maping
{
    public class CadMarkerDocumentMap : EntityTypeConfiguration<tblCadMarkerDocument> 
    {
        public CadMarkerDocumentMap()
        {
             HasKey(o => o.ID);
             Property(o => o.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
          //   Property(o => o.Name).HasMaxLength(200);
          //   Property(o => o.Latitude).HasMaxLength(15);
         //    Property(o => o.Longitude).HasMaxLength(15);
          //   HasRequired(c => c.CadMarkerMaster_Id).WithMany(o => o.tblCadMarkerDocument_MasterId).HasForeignKey(o => o.MasterId).WillCascadeOnDelete(false);
             ToTable("Final_Cutting_Avg");
 

        }
    }
}
