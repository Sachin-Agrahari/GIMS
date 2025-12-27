<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_New_Production" Codebehind="Production.aspx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <style type="text/css">
    .Label
    {
         font-family:Calibri; font-size:18px; width:450px;font-weight:bold;padding-left:8px
    }
    .Label1
    {
         font-family:Calibri; font-size:15px; width:200px;font-weight:bold;padding-left:8px
    }
       h1 {
	padding:0px;
	margin:0px;
	font:Normal 20px Arial, Helvetica, sans-serif;
	color:#000000;
	line-height:36px;
	}
     .B_DropDown1
        {
           width:150px;
           height:20px;
           font-size:12px;
           font-family:Calibri;
           text-align:left; 
           padding-left:1px;
           border-radius:3px;
           box-shadow: 1px 1px 5px #CCC;
           border:1px solid #CCC;
         padding-bottom:4px;   
        }
       .B_DropDown
        {
           width:230px;
           height:25px;
           font-size:12px;
           font-family:Calibri;
           text-align:left; 
           padding-left:1px;
           border-radius:3px;
           box-shadow: 1px 1px 5px #CCC;
           border:1px solid #CCC;
         padding-bottom:4px;   
        }
     .button {font:bold 11px Arial, Helvetica, sans-serif; color:#FFFFFF; text-align:center; width:59px; height:20px; cursor:pointer; border:none; }

 
        .B_DropDown option
        {
            background-color:ButtonFace;padding-left:2px; border-radius:5px; 
        }
         .Pnl_Show {
        border: 3px #becbcb solid;
        -webkit-border-radius: 10px;
        -moz-border-radius: 10px;
        border-radius: 10px;
        -moz-box-shadow: 0px -6px 11px 2px #888888;
        -webkit-box-shadow: 0px -6px 11px 2px #888888;
        box-shadow: 0px -6px 11px 2px #888888;
        display: normal;
    }
                .Pnl {
    border: 3px #becbcb solid;
    -webkit-border-radius: 10px;
    -moz-border-radius: 10px;
    border-radius: 10px;
    -moz-box-shadow: 0px -6px 11px 2px #888888;
    -webkit-box-shadow: 0px -6px 11px 2px #888888;
    box-shadow: 0px -6px 11px 2px #888888;
    display: none;
}
                  .text
        {
             width:150px; font-size:12px;font-family:Calibri; text-align:left; padding-left:2px; height:15px;border-radius:4px;box-shadow: 1px 1px 5px #CCC;
           border:1px solid #CCC;
        }
        .boxShadow
        {
            box-shadow:inset 0 0 1em gold, 0 0 1em red;
        }
        .text_val
        {
             width:120px; font-size:12px;font-family:Calibri; text-align:right; padding-right:2px; height:15px;border-radius:4px;box-shadow: 1px 1px 5px #CCC;
           border:1px solid #CCC;
        }
        .Hide
        {
            display:none;
        }


</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table >
       <tr>
           <td align="left">
               <table>
                   <tr>
                        <td class="Label1">Production Type</td><td>:</td><td><asp:DropDownList ID="ddl_Type" CssClass="B_DropDown1" runat="server" AutoPostBack="true"  OnSelectedIndexChanged="ddl_Type_SelectedIndexChanged"></asp:DropDownList></td><td></td> 
                  <td class="Label1">Job</td><td>:</td><td><asp:DropDownList ID="ddl_Job" CssClass="B_DropDown" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_Job_SelectedIndexChanged" ></asp:DropDownList></td><td></td>    
                    <td><asp:Button ID="btnShow" runat="server" Text="Submit"  CssClass="button" OnClick="btnShow_Click"  /></td>
                   </tr>
                  
                  
               </table>
            
           </td>
                  
               </tr>
    </table>
    <table>
        <tr>
           <td>
                <iframe runat="server" id="iframe1" width="1400px"  height="1000px" scrolling="yes" visible="false"></iframe>
              
           </td>
        </tr>
    </table>
   
</asp:Content>

