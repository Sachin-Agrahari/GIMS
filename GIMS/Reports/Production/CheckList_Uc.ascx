<%@ Control Language="C#" AutoEventWireup="true" Inherits="Reports_Production_CheckList_Uc" Codebehind="CheckList_Uc.ascx.cs" %>
<%@ Register  Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit"  TagPrefix="asp"%>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<style type="text/css">
    .Label
    {
         font-family:Calibri; font-size:15px; width:100px;font-weight:bold;padding-left:8px
    }
       h1 {
	padding:0px;
	margin:0px;
	font:Normal 20px Arial, Helvetica, sans-serif;
	color:#000000;
	line-height:36px;
	}
     .B_DropDown 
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
    .chkChoice input 
{ 
    
    font-size:10px;
    font-family:Calibri;
     
}
.chkChoice td 
{ 
    padding-left: 6px; 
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
<script src="../../JS/jquery-1.11.2.js"></script>
<script language="JavaScript" type="text/javascript">
    $(document).ready(function () {
        $('#imgExpand').click(function () {
            $('#DivAdFilter').slideToggle('fast');

           
        });
    });

</script>

        <table style="width: 1126px">
     <tr>
    <td align="right"><asp:Button ID="btnShow" runat="server" Text="View/Print"  CssClass="button"  OnClick="btnShow_Click"/></td>
   </tr>
    </table>
 <table>
    <tr>
        <td>
           <table>
               <tr>
                  
                   <td class="Label">Buyer</td><td>:</td><td><asp:DropDownList ID="ddl_Buyer" CssClass="B_DropDown" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_Buyer_SelectedIndexChanged"></asp:DropDownList></td><td></td>
                   <td class="Label">Style</td><td>:</td><td><asp:DropDownList ID="ddl_Style" CssClass="B_DropDown" runat="server" OnSelectedIndexChanged="ddl_Style_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList></td><td></td>
                    <td class="Label">From Dt</td><td>:</td><td><asp:TextBox ID="txtFromDt" runat="server" CssClass="text"></asp:TextBox><asp:CalendarExtender ID="calfrom" runat="server" TargetControlID="txtFromDt" Format="dd-MMM-yyyy"></asp:CalendarExtender></td>
                   <td class="Label">To Dt</td><td>:</td><td><asp:TextBox ID="txtToDt" CssClass="text" runat="server"></asp:TextBox><asp:CalendarExtender ID="CalTo" runat="server" TargetControlID="txtToDt" Format="dd-MMM-yyyy"></asp:CalendarExtender></td>
               </tr>
           </table>
        </td>
    </tr>
    <tr><td style="padding-left:5px;"><img src="../../images/ExpandAdd.jpg" id="imgExpand" width="20" height="20"   title="Advance Filter" /><span id="s" style="font-size:12px; font-family:Calibri;">Advance Filter</span></td></tr>
    <tr>
        <td>
             <div id="DivAdFilter" class="Hide"  >
                 <table>
                    <tr>
                        <td class="Label">Fabric </td><td>:</td><td><asp:DropDownList ID="ddl_Fabric" runat="server" CssClass="B_DropDown"></asp:DropDownList></td><td></td>
                         <td class="Label">Print </td><td>:</td><td><asp:DropDownList ID="ddl_Print" runat="server" CssClass="B_DropDown"></asp:DropDownList></td><td></td>
                         <td class="Label">Colour </td><td>:</td><td><asp:DropDownList ID="ddl_Colour" runat="server" CssClass="B_DropDown"></asp:DropDownList></td><td></td>
                         <td class="Label">Quality </td><td>:</td><td><asp:DropDownList ID="ddl_Quality" runat="server" CssClass="B_DropDown"></asp:DropDownList></td><td></td>
                       
                    </tr>
                    <tr>
                         <td class="Label">Key No </td><td>:</td><td><asp:DropDownList ID="ddl_KeyNo" runat="server" CssClass="B_DropDown"></asp:DropDownList></td><td></td>
                         <td class="Label">EDP</td><td>:</td><td><asp:DropDownList ID="ddl_EdpNo" runat="server" CssClass="B_DropDown"></asp:DropDownList></td><td></td>
                        <td class="Label">Party</td><td>:</td><td><asp:DropDownList ID="ddl_Party" runat="server" CssClass="B_DropDown"></asp:DropDownList></td><td></td>
                        <td class="Label">Unit</td><td>:</td><td><asp:DropDownList ID="ddl_Unit" runat="server" CssClass="B_DropDown" ></asp:DropDownList></td><td></td>

                    </tr>
                     <tr>
                        <td class="Label">Unit </td><td>:</td>
                         <td>
                             <asp:Panel ID="pcom" runat="server" Width="250px" Height="100px" ScrollBars="Auto">
                                  <asp:CheckBoxList ID="chkcompany" RepeatDirection="Vertical"   CssClass="chkChoice" runat="server" ></asp:CheckBoxList>
                             </asp:Panel>
                            

                         </td>
                         <td></td>
                     </tr>
                </table>
             </div>
        </td>
    </tr>
    <tr>
        <td>
            <%--<asp:UpdatePanel ID="update1" runat="server">
                <ContentTemplate>--%>
                    <table>
                 <tr>
                   <td class="Label">Select Job</td><td>:</td>
                   <td style="font-family:Calibri; font-size:12px; padding-left:3px;"><asp:ListBox ID="lstfirst" runat="server"  Width="300px" Height="200px" BackColor="WhiteSmoke" CssClass="text" ></asp:ListBox></td>
                     <td>
                         <table>
                             <tr><td><asp:Button ID="btnNext" runat="server" Text=">" Width="50px" Font-Bold="true"  OnClick="btnNext_Click"/></td></tr>
                              <tr><td><asp:Button ID="btnNextMulti" runat="server" Text=">>" Width="50px"  Font-Bold="true" OnClick="btnNextMulti_Click" /></td></tr>
                              <tr><td><asp:Button ID="btnPrev" runat="server" Text="<" Width="50px"  Font-Bold="true"  OnClick="btnPrev_Click"/></td></tr>
                              <tr><td><asp:Button ID="btnPrevMulti" runat="server" Text="<<" Width="50px"  Font-Bold="true" OnClick="btnPrevMulti_Click" /></td></tr>
                         </table>
                     </td>
                      <td class="Label">Selected Job</td><td>:</td>
                   <td><asp:ListBox ID="lstTo" runat="server"  Width="300px" Height="200px" BackColor="WhiteSmoke" CssClass="text"></asp:ListBox></td><td></td>
               </tr>
            </table>
               <%-- </ContentTemplate>
            </asp:UpdatePanel>--%>
           
        </td>
    </tr>
</table>
    