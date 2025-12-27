using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EntityClass
{
    public class Budgeting
    {
    public  string Key_number{get;set;} 
    public  string FabAcc {get;set;}    
    public  decimal  Consumption {get;set;}
    public  decimal Rate_FOC { get; set; } 
    public  float  Rate {get;set;} 
    public  string   DaysType {get;set;} 
    public  int   FabricDays {get;set;} 
    public  decimal   Cost {get;set;} 
    public  string  PCD {get;set;} 
    public  int   Import {get;set;} 
    public  int  LeadTime {get;set;} 
    public  DateTime  RIH {get;set;} 
    public  DateTime  MOD {get;set;} 
    public  int          Extra_Per {get;set;} 
    public  string Confirmed {get;set;} 
    public  string  Authorised_By {get;set;} 
    public  int  ID {get;set;} 
    public  string  Type {get;set;} 
    public  char  BudGroup {get;set;} 
    public  string UOM {get;set;} 
    public  string ImpExp {get;set;} 
    public  string Inhouse {get;set;} 
    public  DateTime  PCD1 {get;set;} 
    public  DateTime RIH1 {get;set;} 
    public  DateTime  MOD1 {get;set;} 
    public  int Style_Ref_ID {get;set;}       
    public  int FabricID {get;set;} 
    public  int  ActualValue  {get;set;} 
    public  int ActualPer {get;set;} 
              
    }
}
