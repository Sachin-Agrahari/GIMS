using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblShpTrackDetail
    {
        public int id { get; set; }
        public string ChallanNo { get; set; }

        [DisplayName("Driver Name")]
        public string FullLoad_DriverName { get; set; }
        [DisplayName("Transporter")]
        public string FullLoad_Transporter { get; set; }
        [DisplayName("VehicleNo")]
        public string FullLoad_VehicleNo { get; set; }
        [DisplayName("Seal No")]
        public string FullLoad_SealNo { get; set; }

        [DisplayName("Driver Name")]
        public string Air_FlyToAirport_DriverName { get; set; }
        [DisplayName("Transporter")]
        public string Air_FlyToAirport_Transporter { get; set; }
        [DisplayName("VehicleNo")]
        public string Air_FlyToAirport_VehicleNo { get; set; }
        [DisplayName("Seal No")]
        public string Air_FlyToAirport_SealNo { get; set; }

        [DisplayName("Driver Name")]
        public string Air_MumbaiPort_DriverName { get; set; }
        [DisplayName("Transporter")]
        public string Air_MumbaiPort_Transporter { get; set; }
        [DisplayName("VehicleNo")]
        public string Air_MumbaiPort_VehicleNo { get; set; }
        [DisplayName("Seal No")]
        public string Air_MumbaiPort_SealNo { get; set; }

        [DisplayName("Driver Name")]
        public string LTL_FlyToAirport_DriverName { get; set; }
        [DisplayName("Transporter")]
        public string LTL_FlyToAirport_Transporter { get; set; }
        [DisplayName("VehicleNo")]
        public string LTL_FlyToAirport_VehicleNo { get; set; }
        [DisplayName("Seal No")]
        public string LTL_FlyToAirport_SealNo { get; set; }

        [DisplayName("Driver Name")]
        public string LTL_MumbaiTransport_DriverName { get; set; }
        [DisplayName("Transporter")]
        public string LTL_MumbaiTransport_Transporter { get; set; }
        [DisplayName("VehicleNo")]
        public string LTL_MumbaiTransport_VehicleNo { get; set; }
        [DisplayName("Seal No")]
        public string LTL_MumbaiTransport_SealNo { get; set; }

        [DisplayName("Driver Name")]
        public string LTL_MumbaiPort_DriverName { get; set; }
        [DisplayName("Transporter")]
        public string LTL_MumbaiPort_Transporter { get; set; }
        [DisplayName("VehicleNo")]
        public string LTL_MumbaiPort_VehicleNo { get; set; }
        [DisplayName("Seal No")]
        public string LTL_MumbaiPort_SealNo { get; set; }

        
        public string Rail_FlyToRail_DriverName { get; set; }
        public string Rail_FlyToRail_Transporter { get; set; }
        public string Rail_FlyToRail_VehicleNo { get; set; }
        public string Rail_FlyToRail_SealNo { get; set; }

        public string Rail_MumbaiPort_DriverName { get; set; }
        public string Rail_MumbaiPort_Transporter { get; set; }
        public string Rail_MumbaiPort_VehicleNo { get; set; }
        public string Rail_MumbaiPort_SealNo { get; set; }

        public Nullable<DateTime> EntryUser { get; set; }
        public Nullable<DateTime> EntryDTTM { get; set; }
        public Nullable<DateTime> DTTM { get; set; }
        public Nullable<DateTime> UpdateUser { get; set; }

    }

}