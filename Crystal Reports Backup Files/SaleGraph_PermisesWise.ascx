<%@ Control Language="C#" AutoEventWireup="True" Inherits="ShippedOrder_SaleGraph_PermisesWise" CodeBehind="SaleGraph_PermisesWise.ascx.cs" %>




<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<link href="../../css/Css_New.css" rel="stylesheet" />
<link href="../../../JS/CommnUserControl/CommonClass.css" rel="stylesheet" />

<style type="text/css">
    .span {
        word-spacing: normal;
        letter-spacing: normal;
        display: inline-block;
    }

    .TrStyle {
        border-bottom-style: solid;
        border-width: thin;
        border-bottom-color: #D08AD9;
        width: 100%;
    }

    .TrStyle_None {
        border-bottom-style: none;
        border-width: thin;
        border-bottom-color: #D08AD9;
        border-right-style: solid;
        border-right-color: #D08AD9;
        width: 90px;
    }

    .LastRow {
        border-right-style: solid;
        border-right-color: #D08AD9;
        height: 380px;
        border-width: thin;
    }

    .LastRow_None {
        border-right-style: solid;
        border-right-color: white;
        height: 380px;
        border-width: thin;
    }

    .Padding {
        float: left;
        text-align: left;
        padding-left: 30px;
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

    .rotate2 {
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

    .auto-style1 {
        width: 654px;
    }

    .auto-style2 {
        float: left;
        text-align: left;
        padding-left: 30px;
        width: 654px;
    }

    .div {
        word-spacing: -3px;
        letter-spacing: -3px;
    }

    .span {
        word-spacing: normal;
        letter-spacing: normal;
        display: inline-block;
    }

    .main {
        border: 0px solid #000000;
        display: flex;
        flex-flow: row wrap;
        align-content: flex-end;
    }
</style>
<script>
    function OpenPop(type, KeyNo) {


        var URL = "";
        if (type == "1")
            URL = "/Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=0&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + KeyNo + "&StyleId=";
        if (type == "2")
            URL = "/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + KeyNo + "&KeyVisibility=1";
        if (type == "3")
            URL = "/ExportOrder/Report/Budgeting/BudgetComparison.aspx?KeyNumber=" + KeyNo + "&NReport=1&shipped=1";

        window.open(URL, 'Shipped'
                   , 'width=1000,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');

    }
</script>

    <asp:HiddenField ID="hdKeyNo" runat="server" />
<table >
    <tr>
        <td style="font-family: Calibri; text-align: left; font-weight: bold;" >
            <asp:Label ID="lbl_PageTitle" runat="server"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
        <td>Date From : </td>
        <td>&nbsp;&nbsp;<asp:TextBox ID="txt_DateFrom" runat="server" CssClass="input" AutoPostBack="true" OnTextChanged="txt_DateFrom_TextChanged" Width="100px"> </asp:TextBox>
            <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txt_DateFrom" Format="dd-MMM-yyyy"></asp:CalendarExtender>
            <td>Date To :</td>
        <td>&nbsp;&nbsp;<asp:TextBox ID="txt_DateTo" runat="server" CssClass="input" AutoPostBack="true" OnTextChanged="txt_DateTo_TextChanged" Width="100px"> </asp:TextBox>
            <asp:CalendarExtender ID="Cal_DateTo" runat="server" TargetControlID="txt_DateTo" Format="dd-MMM-yyyy"></asp:CalendarExtender>
            <td>&nbsp;</td>
        <td>
            <asp:ImageButton ID="imgbtn_Home" runat="server" Width="38px" Height="34px" AlternateText="Home" ImageAlign="Middle" ImageUrl="~/images/Home Button.jpg" ToolTip="Home" OnClick="imgbtn_Home_Click" /></td>
        <td>
            <asp:ImageButton ID="imgbtn_Refress" runat="server" Width="41px" Height="39px" AlternateText="Refress" ImageAlign="Middle" ImageUrl="~/images/Refresh-2-icon.jpg" ToolTip="Refresh" OnClick="imgbtn_Refress_Click" /></td>
        <td>
            <asp:ImageButton ID="imbbtn_Back" runat="server" Width="41px" Height="39px" AlternateText="Back" ImageAlign="Middle" OnClick="imbbtn_Back_Click" ImageUrl="~/images/BackbtnImg.png" ToolTip="Back" /></td>
        <td>
            <asp:ImageButton ID="imgbtn_Export" runat="server" Width="31px" Height="31px" AlternateText="Export To Excel" ImageAlign="Middle" ImageUrl="~/images/excel_icon.jpg" ToolTip="Export" OnClick="imgbtn_Export_Click" /></td>

        <td>
            <asp:ImageButton ID="imgbtn_StyleView" runat="server" Width="31px" Height="31px" AlternateText="View All" ImageAlign="Middle" ImageUrl="~/images/GridView.jpg" ToolTip="View All" OnClick="imgbtn_StyleView_Click" />
        </td>
    </tr>
</table>
<br />
    <div style="width:1050px;overflow-x:auto;" >
<table style="border: 1px; border-color: black; border-style: solid; border-width: thin; float: left;" width:"1000px" height="450px">
    <tr>
        <td style="font-family: Calibri; font-size: large; text-align: center">
            <span style="text-align: left; float: left; padding-left: 25px">
                <asp:Label ID="lbl_Head" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lbl_BarAreaName" runat="server"></asp:Label></span>      
            <span style="text-align: right; float: Left; padding-left: 160px; " >  
               
                <asp:RadioButton ID="ChkGreen" runat="server" BackColor="Green" AutoPostBack="true" GroupName="a" OnCheckedChanged="ChkGreen_CheckedChanged1" />                
                 <asp:LinkButton ID="lnkGreen" runat="server"  Font-Size="Smaller" ForeColor="Green" Text="Positive" OnClick="lnkGreen_Click"  Enabled="false" ></asp:LinkButton>
                &nbsp;                
                <asp:RadioButton ID="ChkRed" runat="server" BackColor="Red" AutoPostBack="true"  GroupName="a" OnCheckedChanged="ChkRed_CheckedChanged"  />
                <asp:LinkButton ID="lnkRed" runat="server"    Font-Size="Smaller" ForeColor="Red" Text="Negative" OnClick="lnkRed_Click"  Enabled="false" ></asp:LinkButton> 
                &nbsp;                 
                <asp:RadioButton ID="ChkBoth" runat="server" BackColor="Black" AutoPostBack="true"  GroupName="a" OnCheckedChanged="ChkBoth_CheckedChanged"  />                
                <asp:LinkButton ID="lnkBoth" runat="server"  Font-Size="Smaller"  Text="Both" OnClick="lnkBoth_Click" Enabled="false" ></asp:LinkButton> 
                &nbsp;
                <asp:Label ID="lbl_DateHead" runat="server"></asp:Label></span>
        </td>
    </tr>
    <tr>
        <td colspan="2" id="td_PaddingDatalist" runat="server" style="padding-left: 26px; float: left; text-align: left" >
            <asp:Panel ID="Panel_Scroll" runat="server" ScrollBars="Auto"  HorizontalAlign="Left" BorderStyle="Solid" BorderWidth="1px" BorderColor="#D08AD9">
                <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" HorizontalAlign="Left" Height="300" BorderColor="White" BorderWidth="1px"
                     BorderStyle="Solid" OnItemDataBound="DataList1_ItemDataBound">
                    <ItemStyle VerticalAlign="Bottom" CssClass="Grid-Image" HorizontalAlign="Left" />
                    <ItemTemplate>
                        <asp:Table ID="tbl_DL" runat="server"  Style="border-collapse: collapse; border-spacing: 0px; column-span: none">
                            <asp:TableRow ID="tr_1" runat="server">
                                <asp:TableCell ID="td_1" runat="server" valign="bottom" CssClass="TrStyle">
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lbl_Bar1" runat="server" Text='<%#Eval("Cost") %>' CssClass="rotate"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lbl_Bar2_2nd" runat="server" Text='<%#Eval("Net") %>' CssClass="rotate"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <div id="main" class="main">
                                                    <asp:LinkButton ID="lnkbtn_Bar2_2nd" runat="server" BackColor="#6C1E83" Width="40px" BorderWidth="1" Font-Size="0"
                                                        BorderColor="Green" OnClick="lnkbtn_Bar2_2nd_Click" ToolTip='<%# (ifTrue(Eval("Stage").ToString(),Eval("Mode").ToString())  ) ? Eval("KEY_NUMBER").ToString() : "" %>' ></asp:LinkButton>
                                                    <asp:LinkButton ID="lnkbtn_Bar1" runat="server" BackColor="#ff9933" Width="40px" BorderWidth="1" BorderColor="Brown" Font-Size="0"
                                                        OnClick="lnkbtn_Bar1_Click" ToolTip='<%# (ifTrue(Eval("Stage").ToString(),Eval("Mode").ToString())  ) ? Eval("KEY_NUMBER").ToString() : "" %>'></asp:LinkButton>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:TableCell>
                                <asp:TableCell ID="td_1_2" runat="server" valign="bottom" CssClass="TrStyle">
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lbl_Bar2" runat="server" Text='<%#Eval("Net") %>' CssClass="rotate"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>                                                
                                                    <u> <asp:LinkButton ID="lnkbtn_Bar2" runat="server" BackColor="#6C1E83" Width="40px" BorderWidth="1" ToolTip='<%# (ifTrue(Eval("Stage").ToString(),Eval("Mode").ToString())  ) ? Eval("KEY_NUMBER").ToString() : "" %>'
                                                        BorderColor="Green" OnClick="lnkbtn_Bar2_Click"></asp:LinkButton>   </u>                                                                                                    
                                            </td>
                                        </tr>
                                    </table>
                                </asp:TableCell>

                                <asp:TableCell ID="td_1_3" runat="server" class="LastRow">
                                &nbsp;&nbsp;</asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow ID="tr_4" runat="server" Height="80px" VerticalAlign="Top">
                                <asp:TableCell ID="td_4" runat="server" colspan="3" Style="text-align: center; background-color: white; font-family: Calibri; font-size: small">

                                   

                                            <%# (ifTrue(Eval("Stage").ToString(),Eval("Mode").ToString()) ) ? " <div class='dropdown'>" + Eval("BarAreaName") 
                                            + " <div class='dropdown-content'>  <a href='javascript:void(0);' onClick='OpenPop(1,\""+ Eval("KEY_NUMBER") 
                                            + "\")' >Style Detail</a>  <a href='javascript:void(0);' onClick='OpenPop(2,\""+ Eval("KEY_NUMBER") 
                                            + "\")' >Costing Summary</a><a href='javascript:void(0);' onClick='OpenPop(3,\""+ Eval("KEY_NUMBER") 
                                            + "\")' >Budgeting comparison</a>  </div> </div> " : "" %> 

                                              <asp:LinkButton ID="lnkbtn_BarAreaName" runat="server" BackColor="White" Width="100%" Font-Size="Medium" 
                                                Font-Names="Calibri" Text='<%#Eval("BarAreaName") %>'  ToolTip='<%# (ifTrue(Eval("Stage").ToString(),Eval("Mode").ToString())  ) ? Eval("KEY_NUMBER").ToString() : "" %>'
                                                  Visible=<%# (ifTrue(Eval("Stage").ToString(),Eval("Mode").ToString()) ) ? false : true %>  OnClick="lnkbtn_BarAreaName_Click"></asp:LinkButton>  
                                          

                               
                                           

                                          
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow ID="TableRow1" runat="server" VerticalAlign="Top">
                                <asp:TableCell ID="TableCell1" runat="server" colspan="3" Style="text-align: center; background-color: white; font-family: Calibri; font-size: small">
                                    <asp:Label ID="lbl_Per" runat="server" BackColor="White" Width="100%" Font-Size="Small" Font-Names="Calibri"></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </ItemTemplate>
                </asp:DataList>
            </asp:Panel>
        </td>

    </tr>
    <tr id="tr_BottamGraph" runat="server">
        <td colspan="2" style="font-family: Calibri; font-size: medium; vertical-align: middle; text-align: left; padding-left: 24px" valign="middle">
            <table style="width: 800px">
                <tr>
                    <td style="vertical-align: middle; font-family: Calibri">
                        <asp:Label ID="lbl_Bar1_Total" runat="server"> </asp:Label>
                    </td>


                    <td style="vertical-align: middle; font-family: Calibri">:</td>
                    <td align="left" style="vertical-align: middle">
                        <asp:Label ID="lbl_bottamBar1" runat="server" Text="" Width="450" Height="20px" Font-Size="Smaller" BackColor="#ff9933" BorderWidth="1" BorderColor="Brown"></asp:Label>
                        <asp:Label ID="lbl_bottamBar1Value" runat="server" Font-Size="Smaller"></asp:Label>
                        <span style="text-align: right; float: right; padding-right: 10px">
                            <asp:Label ID="lbl_AmountCurrency" runat="server" Font-Size="Small"></asp:Label></span></td>


                </tr>
                <tr>
                    <td style="vertical-align: middle; font-family: Calibri;">
                        <asp:Label ID="lbl_Bar2_Total" runat="server"> </asp:Label>
                    </td>
                    <td style="vertical-align: middle; font-family: Calibri">:</td>
                    <td align="left" style="vertical-align: middle">
                        <asp:Label ID="lbl_bottamBar2" runat="server" Text="" Height="20px" Font-Size="Smaller" BackColor="#6C1E83" BorderWidth="1" BorderColor="Green"></asp:Label>
                        <asp:Label ID="lbl_bottamBar2Value" runat="server" Font-Size="Smaller"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
        </div>
<asp:Button ID="Button2" runat="server" Style="display: none" />
<asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="Panel2"
    TargetControlID="Button2" BackgroundCssClass="modalBackground" CancelControlID="Button1">
</asp:ModalPopupExtender>
<asp:Panel ID="Panel2" runat="server" Style="display:none; text-align: right" ScrollBars="Auto" Height="400px" BackColor="White">
    <asp:Button ID="Button1" runat="server" Text="X" BackColor="White" BorderColor="White"
        BorderStyle="None" Style="text-align: right" />
    <telerik:RadGrid ID="GVShippingDetails" runat="server" AutoGenerateColumns="false"
        ShowFooter="true" Skin="Vista" Style="margin-bottom: 0px; margin-left: 5px" Width="900px" OnItemDataBound="GVShippingDetails_ItemDataBound">
         <HeaderContextMenu Skin="Telerik">
            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
        </HeaderContextMenu>
        <MasterTableView AutoGenerateColumns="False" GridLines="Vertical">
            <RowIndicatorColumn>
                <HeaderStyle Width="20px" />
            </RowIndicatorColumn>
            <ExpandCollapseColumn>
                <HeaderStyle Width="20px" />
            </ExpandCollapseColumn>
            <Columns>
                <telerik:GridBoundColumn DataField="KEY_NUMBER" HeaderText="Key No." ItemStyle-HorizontalAlign="Left">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="EDP_NUMBER" HeaderText="EDP No." ItemStyle-HorizontalAlign="Left">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="PONUMBER" HeaderText="PO No." ItemStyle-HorizontalAlign="Left">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Buyer" HeaderText="Buyer" ItemStyle-HorizontalAlign="Left">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="STYLENO" HeaderText="Style No." ItemStyle-HorizontalAlign="Left">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="DESCRIPTION" HeaderText="Desc." ItemStyle-HorizontalAlign="Left">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Color" HeaderText="Color" ItemStyle-HorizontalAlign="Left">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="POQty" HeaderText="PO Qty" ItemStyle-HorizontalAlign="Right">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Delv Date" HeaderText="Del. Date" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="70px">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Shipped_Quantity" HeaderText="Shipped Qty" ItemStyle-HorizontalAlign="Right">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Shipped_Date" HeaderText="Shipped Date" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="70px">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Premises" HeaderText="Premises" ItemStyle-HorizontalAlign="Left">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="ProdPremises" HeaderText="Prod. Premises" ItemStyle-HorizontalAlign="Left">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="Status" HeaderText="Status" ItemStyle-HorizontalAlign="Left">
                </telerik:GridBoundColumn>
                <telerik:GridBoundColumn DataField="DelayDays" HeaderText="DelayDays" ItemStyle-HorizontalAlign="Left">
                </telerik:GridBoundColumn>
            </Columns>
            <HeaderStyle Font-Bold="true" />
            <FooterStyle Font-Bold="true" />
        </MasterTableView>
        <FilterMenu Skin="Telerik" EnableTheming="True">
            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
        </FilterMenu> 
    </telerik:RadGrid>
</asp:Panel>

<asp:Literal ID="ltrReport" runat="server" Visible="false" />
