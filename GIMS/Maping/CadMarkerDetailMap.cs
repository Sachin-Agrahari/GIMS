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
    public class CadMarkerDetailMap : EntityTypeConfiguration<tblCadMarkerDetail>
    {
        public CadMarkerDetailMap()
        {
             HasKey(o => o.id);
             Property(o => o.id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
          //   Property(o => o.Name).HasMaxLength(200);
          //   Property(o => o.Latitude).HasMaxLength(15);
         //    Property(o => o.Longitude).HasMaxLength(15);
            // HasRequired(c => c.State_StateId).WithMany(o => o.City_StateIds).HasForeignKey(o => o.StateId).WillCascadeOnDelete(false);
          //   HasRequired(c => c.tblCadMarkerDocument_MasterId).WithMany(o => o.CadMarkerMaster_Id).HasForeignKey(o => o.id).WillCascadeOnDelete(false);
             ToTable("Final_Cutting_Avg_Detail");
 

        }
    }
}
