using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    

    public class tblPTY_MT
    {
        public int id { get; set; }
        public float Premises { get; set; }
        public int BuyingHouse { get; set; }
        public float SampleFlag { get; set; }
        public float UnitInterTransfer { get; set; }
        public int LocalSale { get; set; }
        public int ProduceSample { get; set; }
        public int Sampling { get; set; }
        public int PImport { get; set; }
        public int TotalCount { get; set; }
        public int PartyID { get; set; }


        public string Name { get; set; }
        public string Alias { get; set; }
        public string MSME_No { get; set; }
        public string Category { get; set; }
        public string FirstAddress { get; set; }
        public string SecondAddress { get; set; }
        public string ThirdAddress { get; set; }
        public string FourthAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string Telephone { get; set; }
        public string Store { get; set; }
        public string StNo { get; set; }
        public string PostalCode { get; set; }
        public string IncCost { get; set; }
        public string MvRecBill { get; set; }
        public string IEParty { get; set; }
        public string IssueCheck { get; set; }
        public string GSTNo { get; set; }
        public string ITC { get; set; }
        public string Type { get; set; }
        public string PartyType { get; set; }
        public string MSME { get; set; }
    }
}