<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_Controls_PlannedVsProduction_Graph" Codebehind="Graph_PremisesWise.ascx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Charting" TagPrefix="cc1" %>
<%@ Register Src="~/Production/Graph/Graph/GraphDetailUC.ascx" TagPrefix="uc1" TagName="GraphDetailUC" %>


<style type="text/css">
    .textbox {
        background-image: url(images/bg.png);
        border: 1px solid #6297BC;
        width: 100px;
    }

    /*.Grid-Image {
            background-image: url('../images/Graph_BCN.png');
            background-repeat: repeat;
        }*/
</style>
<style type="text/css">
    .span {
        word-spacing: normal;
        letter-spacing: normal;
        display: inline-block;
    }
 
     .LastRow {
        border-right-style: solid;
        border-right-color: #D08AD9;
        height: 340px;
        border-width: thin;
    }

    .TrStyle {
        border-bottom-style: solid;
        border-width: thin;
        border-bottom-color: #D08AD9;
        border-right-style: solid;
        border-right-color: #D08AD9;
        width: 90px;
    }

    .TrStyle_None {
        border-bottom-style: none;
        border-width: thin;
        border-bottom-color: #D08AD9;
        border-right-style: solid;
        border-right-color: #D08AD9;
        width: 90px;
    }

    .LastRow_None {
        border-right-style: solid;
        border-right-color: white;
        height: 340px;
        border-width: thin;
    }

    .Padding {
        float: left;
        text-align: left;
        padding-left: 0px;
    }

    .Padding_40 {
        float: left;
        text-align: left;
        padding-left: 45px;
    }

    .Padding_130 {
        float: left;
        text-align: left;
        padding-left: 130px;
    }
        
    .rotate {
        color: black;
        border: 0px solid red;
        -webkit-transform: rotate(-90deg);
        -moz-transform: rotate(-90deg);
        -o-transform: rotate(-90deg);
        white-space: nowrap;
        display: block;
        bottom: 0;
        width: 20px;
        height: 20px;
        font-family: Calibri;
        font-size: small;
        font-weight: normal;
    }
</style>
<style type="text/css">
    @media screen {
        .myButtons {
            visibility: visible;
        }
    }

    @media print {
        .myButtons {
            visibility: hidden;
        }
    }
</style>
 
 <table style="border: 1px; border-color: black; border-style: solid; border-width: thin; float: left" width="1380px" height="450px">
    <tr>
        <td colspan="2" style="font-family: Calibri; font-size: large; text-align: center">
            <asp:Label ID="lbl_HeadName" runat="server" Text="Planed Vs Production"></asp:Label>(<asp:Label ID="lblHead" runat="server" Text="All Premises"></asp:Label>)&nbsp;&nbsp;&nbsp;&nbsp;
                                                            <asp:Label ID="lbl_DateDeptHead" runat="server"></asp:Label>
            &nbsp;&nbsp;&nbsp;
                                                            <asp:LinkButton ID="LnkBack" runat="server" Text="Previous" OnClick="LnkBack_Click" Visible="false"></asp:LinkButton>&nbsp;&nbsp;&nbsp; 
                                                          
         <span style="float: right; font-size: small; padding-right: 100px">
             <asp:CheckBox ID="chkbox_Cost" Text="Cost" runat="server" AutoPostBack="True" OnCheckedChanged="chkbox_Cost_CheckedChanged"  />
             <asp:CheckBox ID="chkbox_Shortfall" Text="Short Fall" runat="server" AutoPostBack="True" OnCheckedChanged="chkbox_Shortfall_CheckedChanged" />
             &nbsp;&nbsp;&nbsp;
           <asp:Label ID="lbl_EffFrom" runat="server" Text="Effective From" Visible="false"></asp:Label>
             <asp:TextBox ID="txtShortFallDate" runat="server" CssClass="textbox" AutoPostBack="True" OnTextChanged="txtShortFallDate_TextChanged" Visible="False"></asp:TextBox>
             <asp:CalendarExtender ID="Cal_txtShortFallDate" runat="server" TargetControlID="txtShortFallDate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
         </span>
        </td>
    </tr>

    <tr>
        <%-- <td valign="top" style="font-size: smaller; font-family: Calibri; ">
            <asp:Panel ID="Panel_UpperText" runat="server">
                Tailor Eff 
                                                              <br />

                Per PCS Cost
            </asp:Panel>
        </td>--%>
        <td id="td_PaddingDatalist" runat="server" class="Padding">
           <%-- <telerik:RadToolTipManager runat="server" AutoTooltipify="false" ID="RadToolTip"
                Animation="Slide" RelativeTo="Element" Width="230px" Height="230px" HideEvent=""
                AutoCloseDelay="5000" RenderInPageRoot="true"
                ManualClose="True" HideDelay="200" Position="MiddleRight" OnAjaxUpdate="RadToolTip_AjaxUpdate">
            </telerik:RadToolTipManager>

            <telerik:RadToolTipManager runat="server" AutoTooltipify="false" ID="RadToolTip2"
                Animation="Slide" RelativeTo="Element" Width="850px" Height="350px" HideEvent=""
                AutoCloseDelay="5000" RenderInPageRoot="true"
                ManualClose="True" HideDelay="200" Position="MiddleRight" OnAjaxUpdate="RadToolTip2_AjaxUpdate">
            </telerik:RadToolTipManager>--%>
            <asp:Label ID="lbl_Head" runat="server" Text=" <span style='color:red'> Tailor Eff% </span>   / <span style='color:darkblue'>  Per PCS cost </span> "> </asp:Label>
            <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" Width="100%" HorizontalAlign="Center" Height="300" 
                BorderColor="#D08AD9" BorderWidth="1px" BorderStyle="Solid" OnItemDataBound="DataList1_ItemDataBound">
                <ItemStyle VerticalAlign="Bottom" CssClass="Grid-Image" HorizontalAlign="Center" />
                <ItemTemplate>
                  
                    <asp:Table ID="tbl_DL" runat="server" Width="100%" Style="border-collapse: collapse; border-spacing: 0px; column-span: none">
                       

                        <asp:TableRow ID="tr_1" runat="server" class="TrStyle" Width="90px">
                            
                            <asp:TableCell ID="td_1" runat="server" colspan="3" valign="top" Style="font-size: small;" Width="150px">
                                <span style="text-align: left">
                                    <asp:Label ID="lbl_TailerEffHead" runat="server" Text=" " Font-Size="Small" Visible="false"></asp:Label></span>
                                <span style="text-align: right; float: right;color:red">
                                    <asp:Label ID="lbl_TailorEff" runat="server" Text="0"></asp:Label></span>
                            </asp:TableCell>
                        </asp:TableRow>

                        <asp:TableRow ID="tr_2" runat="server" class="TrStyle">                                                          
                            <asp:TableCell ID="td_2" runat="server" colspan="3" valign="top" Style="font-size: x-small;" Width="150px">
                               
                                
                             <span style="text-align: left">
                                    <asp:Label ID="lbl_PerPCSCostHEad" runat="server" Text="" Font-Size="Small" Visible="false"></asp:Label></span>

                                <span style="text-align: right; float: right;color:darkblue">
                                    <asp:Label ID="lbl_SewingCost" runat="server" Text="0" Visible="false"  ></asp:Label>
                                    <asp:Label ID="lbl_PERPCSCOST" runat="server" Text="0" Font-Size="Small" ></asp:Label>

                                </span>
                            </asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow ID="tr_3" runat="server">
                            <asp:TableCell ID="td_3" runat="server" valign="bottom">
                                <table>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lbl_PlanQty" runat="server" Text='<%#Eval("PlanQty") %>' CssClass="rotate"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:LinkButton ID="lnkbtn_PlanQty" runat="server" BackColor="#ff9933" Width="25px" BorderWidth="1" BorderColor="Brown" OnClick="lnkbtn_PlanQty_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>

                            </asp:TableCell>
                            <asp:TableCell ID="td_3_2" runat="server" valign="bottom">
                                <table>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lbl_ProdQty" runat="server" Text='<%#Eval("Total") %>' CssClass="rotate"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:LinkButton ID="lnkbtn_ProdQty" runat="server" BackColor="#6C1E83" Width="25px" BorderWidth="1" BorderColor="Green" OnClick="lnkbtn_ProdQty_Click"></asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
                            </asp:TableCell>
                            <asp:TableCell ID="td_3_3" runat="server" valign="bottom">
                                <table>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lbl_ShortFall" runat="server" Text='<%#Eval("ShortFall") %>' CssClass="rotate"></asp:Label>
                                        </td>
                                    </tr>
                               
                                    <tr>
                                        <td>
                                            <asp:LinkButton ID="lnkbtn_ShortFall" runat="server" Width="25px" BorderWidth="1" BorderColor="Yellow"></asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
                            </asp:TableCell>
                            <asp:TableCell ID="td_3_4" runat="server" class="LastRow">
                                &nbsp;&nbsp;</asp:TableCell>
                        </asp:TableRow>

                        <asp:TableRow ID="tr_4" runat="server">
                            <asp:TableCell ID="td_4" runat="server" colspan="3" Style="text-align: center; background-color: white; font-family: Calibri; font-size: small">
                                <asp:LinkButton ID="lnkbtn_Premises" runat="server" BackColor="White" Width="100%" Text='<%#Eval("CompCode") %>' OnClick="lnkbtn_Premises_Click" Font-Underline="false" Font-Size="Medium" Font-Names="Calibri" ForeColor="Black"></asp:LinkButton>
                                <br />
                                <asp:Label ID="lbl_Premises" runat="server" BackColor="White" Width="100%" Text='<%#Eval("CompCode") %>'></asp:Label>
                                <asp:Label ID="lbl_CompCODEID" runat="server" BackColor="White" Width="100%" Text='<%#Eval("CompCodeID") %>' Visible="false"></asp:Label>
                            </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:DataList>
        </td>
        
    </tr>
    <tr id="tr_BottamGraph" runat="server">
        <td colspan="2" style="font-family: Calibri; font-size: medium; vertical-align: middle; text-align: left; padding-left: 44px" valign="middle">
            <table style="width: 1120px">
                <tr>
                    <td style="vertical-align: middle; font-family: Calibri">Planned  </td>
                    <td rowspan="2">
                        <asp:Image ID="img_Brackets" runat="server" ImageUrl="~/images/Brackets.png" Height="70px" /></td>
                    <td style="font-size: x-small" rowspan="2">excluding GI198</td>
                    <td style="vertical-align: middle; font-family: Calibri">:</td>
                    <td align="left" style="vertical-align: middle">
                        <asp:Label ID="lbl_PlanGraph" runat="server" Text="" Width="500" Height="20px" Font-Size="Smaller" BackColor="#ff9933" BorderWidth="1" BorderColor="Brown"></asp:Label>
                        <asp:Label ID="lbl_PlanTotalQty" runat="server" Font-Size="Smaller"></asp:Label>
                    </td>
                    <td rowspan="3" style="">
                        <table style="width: 100%" id="tbl_BottamBlock" runat="server">
                            <tr>
                                <td>Total Cost</td>
                                <td>:</td>
                                <td style="text-align: right">
                                    <asp:LinkButton ID="lbl_TotalCost" runat="server" OnClick="lbl_TotalCost_Click"></asp:LinkButton></td>
                            </tr>
                            <tr>
                                <td>Per PCS Cost</td>
                                <td>:</td>
                                <td style="text-align: right">
                                    <asp:LinkButton ID="lbl_PerPCSCost" runat="server" OnClick="lbl_PerPCSCost_Click"></asp:LinkButton></td>
                            </tr>
                            <tr>
                                <td>Avg. Tailor Hour Eff</td>
                                <td>:</td>
                                <td style="text-align: right">
                                    <asp:LinkButton ID="lbl_AvgHourEff" runat="server" OnClick="lbl_AvgHourEff_Click"></asp:LinkButton></td>
                            </tr>
                        </table>
                    </td>
                    <td rowspan="3">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
                </tr>
                <tr>
                    <td style="vertical-align: middle; font-family: Calibri;">Production </td>
                    <td style="vertical-align: middle; font-family: Calibri">:</td>
                    <td align="left" style="vertical-align: middle">
                        <asp:Label ID="lbl_ProdGraph" runat="server" Text="" Height="20px" Font-Size="Smaller" BackColor="#6C1E83" BorderWidth="1" BorderColor="Green"></asp:Label>
                        <asp:Label ID="lbl_ProdTotalQty" runat="server" Font-Size="Smaller"></asp:Label>
                    </td>
                </tr>
                <tr id="tr_ShortFall" runat="server">
                    <td style="vertical-align: middle; font-family: Calibri;">Short Fall </td>
                    <td style="vertical-align: middle; font-family: Calibri"></td>
                    <td style="vertical-align: middle; font-family: Calibri"></td>
                    <td style="vertical-align: middle; font-family: Calibri">:</td>
                    <td align="left" style="vertical-align: middle">
                        <asp:Label ID="lbl_ShortFallGraph" runat="server" Text="" Height="20px" Font-Size="Smaller" BackColor="Green" BorderWidth="1" BorderColor="Yellow"></asp:Label>
                        <asp:Label ID="lbl_ShortFallGraphQty" runat="server" Font-Size="Smaller"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
