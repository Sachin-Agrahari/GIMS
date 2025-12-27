<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Controls_Budgeting_Insert_UC"  Codebehind="Budgeting_Insert_UC.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register  Src="../../Global_Control/BuyerOrderHeader.ascx" TagName="BuyerOrder_Header" TagPrefix="uc2" %>
<%--<script src="../../../JS/jquery-1.4.2.min.js"></script>--%>
<link href="../../../css/Menustyles.css" rel="stylesheet" />
<style type="text/css">
    .divWaiting {
        position: absolute;
        background-color: #bdb9b9;
        z-index: 2147483647 !important;
        opacity: 0.8;
        overflow: hidden;
        text-align: center;
        top: 0;
        left: 0;
        height: 50%;
        width: 100%;
        padding-top: 20%;
    }
</style>
<style type="text/css">
    .upperString {
        font-family: Calibri;
        font-size: 13px;
        width: 75px;
    }

    .dropdown {
        font-family: Calibri;
        font-size: 13px;
        width: 150px;
    }

    .droptype {
        font-family: Calibri;
        font-size: 13px;
    }

    .purchasetype {
        font-family: Calibri;
        font-size: 13px;
        width: 70px;
    }


    .tbc {
        font-family: Calibri;
        font-size: 13px;
        width: 50px;
    }

    .val {
        font-family: Calibri;
        font-size: 13px;
        width: 58px;
        text-align: right;
    }

    .timedate {
        font-family: Calibri;
        font-size: 13px;
        width: 60px;
        text-align: right;
    }

    .rihdays {
        font-family: Calibri;
        font-size: 13px;
        width: 24px;
        text-align: right;
    }

    .tick {
        font-family: Calibri;
        font-size: 13px;
        width: 18px;
        text-align: right;
    }

    .authorized {
        font-family: Calibri;
        font-size: 13px;
        width: 110px;
    }

    .BudgetQuantity {
        font-family: Calibri;
        font-size: 13px;
        width: 50px;
        text-align: right;
    }

    .HeaderCss {
        Font-Size: 11px;
        width: 40px;
        text-align: center;
        color: darkgreen;
    }

    .Type {
        font-family: Calibri;
        font-size: 13px;
        width: 85px;
    }

    .headerBudget {
        Font-Size: 11px;
        width: 15px;
        text-align: center;
        color: darkgreen;
    }

    .leadTime {
        font-family: Calibri;
        font-size: 13px;
        width: 35px;
        text-align: right;
    }

    .SelectHeader {
        Font-Size: 11px;
        width: 30px;
        text-align: center;
        color: darkgreen;
    }

    .Button {
        font-family: Calibri;
        font-size: 12px;
        color: white;
        font-weight: bold;
        height: 30px;
        width: 70px;
        background-color: gray;
    }

    .tbl {
        font-family: Calibri;
        color: gray;
        font-size: 12px;
        width: 130px;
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

    .Pnl_Show {
        border: 3px #becbcb solid;
        -webkit-border-radius: 10px;
        -moz-border-radius: 10px;
        border-radius: 10px;
        -moz-box-shadow: 0px -6px 11px 2px #888888;
        -webkit-box-shadow: 0px -6px 11px 2px #888888;
        box-shadow: 0px -6px 11px 2px #888888;
        display: normal;
        padding-left: 10px;
    }

    .modalBackground {
        background-color: white;
        filter: alpha(opacity=0);
        opacity: 0.7;
        width: 50px;
        height: 50px;
        z-index: 800000;
    }
</style>
<style>
    .B_DropDown {
        width: 100px;
        height: 20px;
        font-size: 12px;
        font-family: Calibri;
        text-align: left;
        padding-left: 1px;
        border-radius: 3px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
        padding-bottom: 4px;
    }

    .text {
        width: 30px;
        font-size: 12px;
        font-family: Calibri;
        text-align: left;
        padding-left: 2px;
        height: 15px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }

    .boxShadow {
        box-shadow: inset 0 0 1em gold, 0 0 1em red;
    }

    .text_val {
        width: 30px;
        font-size: 12px;
        font-family: Calibri;
        text-align: right;
        padding-right: 2px;
        height: 15px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }

    .text_Cal {
        width: 80px;
        font-size: 12px;
        font-family: Calibri;
        text-align: left;
        padding-left: 2px;
        height: 15px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }

    .Label {
        width: 50px;
        font-size: 12px;
        font-family: Calibri;
        text-align: left;
        padding-left: 1px;
    }

    .auto-style1 {
        width: 138px;
    }

    .auto-style2 {
        width: 50%;
    }

    .auto-style3 {
        width: 170px;
    }

    .tabs input[type=radio] {
        position: absolute;
        top: -9999px;
        left: -9999px;
    }

    .tabrowActive {
        border: 1px solid #f00;
        background: #D1D1D1;
        background: linear-gradient(top, #ECECEC 50%, #D1D1D1 100%);
        display: inline-block;
        position: relative;
        z-index: 0;
        border-bottom-left-radius: 6px;
        border-bottom-right-radius: 6px;
        box-shadow: 0 1px 3px rgba(0, 0, 0, 0.4), inset 0 1px 0 #FFF;
        text-shadow: 0 1px #FFF;
        margin: 0 -5px;
        padding: 0 30px;
    }

    .tabrow {
        text-align: left;
        list-style: none;
        /*margin: 200px 0 20px;*/
        padding: 0;
        line-height: 35px;
        height: 37px;
        overflow: hidden;
        font-size: 12px;
        position: relative;
        top: 12px;
        left: 2px;
    }

        .tabrow li {
            /*font: bold 11px Arial,Helvetica,sans-serif;
            color: #FFF;
            text-align: center;
            width: 133px;
            height: 40px;
            cursor: pointer;
            border: medium none;
            border-bottom-right-radius: 90px;
            border-top-right-radius: 90px;*/
            background: transparent url("../../../images/btn1.png") no-repeat scroll 0px 0px;
            border: 1px solid #AAA;
            display: inline-block;
            position: relative;
            z-index: 0;
            border-bottom-left-radius: 6px;
            border-bottom-right-radius: 6px;
            text-shadow: 0 1px #FFF;
            margin: 0 -5px;
            padding: 0 30px;
            color: white;
            font: bolder;
        }

        .tabrow a {
            color: white;
            text-decoration: none;
            font: bolder;
            font-family: Calibri;
            font-size: 15px;
        }

        .tabrow li.selected {
            background: #FFF;
            color: white;
            z-index: 2;
            border-top-color: #FFF;
            font: bolder;
        }

        .tabrow:before {
            position: absolute;
            content: "";
            width: 100%;
            top: 0;
            left: 0;
            border-top: 1px solid #AAA;
            z-index: 1;
        }

        .tabrow li:before,
        .tabrow li:after {
            border: 1px solid #AAA;
            position: absolute;
            top: -1px;
            width: 6px;
            height: 6px;
            content: "";
        }

        .tabrow li:before {
            left: -7px;
            border-top-right-radius: 6px;
            border-width: 1px 1px 0px 0px;
            box-shadow: 2px 0px 0 #ECECEC;
        }

        .tabrow li:after {
            right: -7px;
            border-top-left-radius: 6px;
            border-width: 1px 0px 0px 1px;
            box-shadow: -2px 0px 0 #ECECEC;
        }

        .tabrow li.selected:before {
            box-shadow: 2px 0px 0 #FFF;
        }

        .tabrow li.selected:after {
            box-shadow: -2px 0px 0 #FFF;
        }
</style>
 <script language="javascript" type="text/javascript">
     function validate() {

         var rdtype = document.getElementById("<%=rdtype.ClientID%>");
         var rdItem = document.getElementById("<%=rdItem.ClientID%>");
         var rdpurchasetype = document.getElementById("<%=rdpurchasetype.ClientID%>");
         var rdTBC = document.getElementById("<%=rdTBC.ClientID%>");
         var rdAuthorizedPerson = document.getElementById("<%=rdAuthorizedPerson.ClientID%>");
         var txtLeadTime = document.getElementById("<%=txtLeadTime.ClientID%>");
         var txtBudgeted_Qty_Per_Garment = document.getElementById("<%=txtBudgeted_Qty_Per_Garment.ClientID%>");
         var rdUOM = document.getElementById("<%=rdUOM.ClientID%>");
         var rdFreeOfCost = document.getElementById("<%=rdFreeOfCost.ClientID%>");
         var txtRate = document.getElementById("<%=txtRate.ClientID%>");
         var txtRequired_In_house_Date = document.getElementById("<%=txtRequired_In_house_Date.ClientID%>");
         var txtBudgeted_rate_Allowed_Per_unit = document.getElementById("<%=txtBudgeted_rate_Allowed_Per_unit.ClientID%>");
         var txtCost = document.getElementById("<%=txtCost.ClientID%>");
         var txtMustOrderDate = document.getElementById("<%=txtMustOrderDate.ClientID%>");
         var txtpcdDate = document.getElementById("<%=txtpcdDate.ClientID%>");
         var txtRIH_Days = document.getElementById("<%=txtRIH_Days.ClientID%>");
         var rdRIH_Days_Type = document.getElementById("<%=rdRIH_Days_Type.ClientID%>");
         if (rdtype.value == "0") {
             alert("Please Item Type.");
             rdtype.focus();
             rdtype.style.boxShadow = 'inset 0 0 1em gold, 0 0 1em red';
             return false;
         }
         else {
             rdtype.style.boxShadow = 'none';
         }
         if (rdItem.value == "0") {
             alert("Please Select Item.");
             rdItem.focus();
             rdItem.style.boxShadow = 'inset 0 0 1em gold, 0 0 1em red';
             return false;
         }
         else {
             rdItem.style.boxShadow = 'none';
         }
         if (rdpurchasetype.value == "0") {
             alert("Please Select Purchase Type.");
             rdpurchasetype.focus();
             rdpurchasetype.style.boxShadow = 'inset 0 0 1em gold, 0 0 1em red';
             return false;
         }
         else {
             rdpurchasetype.style.boxShadow = 'none';
         }

         if (rdTBC.value == "1") {
             if (rdAuthorizedPerson.value == "0") {
                 alert("Please Select Purchase Authorized Person.");
                 rdAuthorizedPerson.focus();
                 rdAuthorizedPerson.style.boxShadow = 'inset 0 0 1em gold, 0 0 1em red';
                 return false;
             }
         }
         else {
             rdAuthorizedPerson.style.boxShadow = 'none';
         }

         if (txtBudgeted_Qty_Per_Garment.value == "" || txtBudgeted_Qty_Per_Garment.value == "0") {
             alert("Please Enter Budgeted Qty Per Garment.");
             txtBudgeted_Qty_Per_Garment.focus();
             txtBudgeted_Qty_Per_Garment.style.boxShadow = 'inset 0 0 1em gold, 0 0 1em red';
             return false;
         }
         else {
             txtBudgeted_Qty_Per_Garment.style.boxShadow = 'none';
         }


         if (rdUOM.value == "0") {
             alert("Please Select UOM.");
             rdUOM.focus();
             rdUOM.style.boxShadow = 'inset 0 0 1em gold, 0 0 1em red';
             return false;
         }
         else {
             rdUOM.style.boxShadow = 'none';
         }


         if (rdFreeOfCost.value == "0") {

             if (txtRate.value == "") {
                 alert("Please Enter Rate.");
                 txtRate.focus();
                 txtRate.style.boxShadow = 'inset 0 0 1em gold, 0 0 1em red';
                 return false;
             }
         }
         else {
             txtRate.style.boxShadow = 'none';
         }


         if (txtBudgeted_rate_Allowed_Per_unit.value == "") {
             alert("Please Enter Budgeted Rate Allowed Per Unit.");
             txtBudgeted_rate_Allowed_Per_unit.focus();
             txtBudgeted_rate_Allowed_Per_unit.style.boxShadow = 'inset 0 0 1em gold, 0 0 1em red';
             return false;
         }
         else {
             txtBudgeted_rate_Allowed_Per_unit.style.boxShadow = 'none';
         }



         if (txtCost.value == "") {
             alert("Please Enter Cost.");
             txtCost.focus();
             txtCost.style.boxShadow = 'inset 0 0 1em gold, 0 0 1em red';
             return false;
         }
         else {
             txtCost.style.boxShadow = 'none';
         }



         if (txtLeadTime.value == "") {
             alert("Please Enter Lead Time.");
             txtLeadTime.focus();
             txtLeadTime.style.boxShadow = 'inset 0 0 1em gold, 0 0 1em red';
             return false;
         }
         else {
             txtLeadTime.style.boxShadow = 'none';
         }


         if (txtRIH_Days.value == "") {
             alert("Please Enter RIH Days.");
             txtRIH_Days.focus();
             txtRIH_Days.style.boxShadow = 'inset 0 0 1em gold, 0 0 1em red';
             return false;
         }


         else {
             return true;
             txtRIH_Days.style.boxShadow = 'none';
         }
     }

     function Promt() {
         if (confirm("Are You Sure To Delete!") == true) {
             return true;
         }
         else {
             return false;
         }
     }
     function PromtUpdate() {
         if (confirm("Are You Sure To Update!") == true) {
             return true;
         }
         else {
             return false;
         }
     }

     function checkNumeric(control) {
         if (isNaN(control.value)) {
             alert('Please enter  numeric/decimal value.');
             control.value = "0";
             control.focus();
             control.style.boxShadow = 'inset 0 0 1em gold, 0 0 1em red';
         }
         else {
             return true;
             control.style.boxShadow = 'none';
         }
     }

       </script>

<%--<asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>--%>
<asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="10" runat="server" AssociatedUpdatePanelID="UPnewpopup">
    <ProgressTemplate>
  <%--      <div class="divWaiting">
            <asp:Image ID="imgWait" runat="server"
                ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />
        </div>--%>
    </ProgressTemplate>
</asp:UpdateProgress>
<asp:UpdatePanel ID="UPnewpopup" runat="server">
    <ContentTemplate>
         <asp:HiddenField ID="HFabric" runat="server" />
                    <asp:HiddenField ID="HImport" runat="server" />
                    <asp:HiddenField ID="HUOM" runat="server" />
                      <asp:HiddenField ID="HConsumption" runat="server" />
 <asp:HiddenField ID="HRate" runat="server" />
 <asp:HiddenField ID="HAuthID" runat="server" />
        <asp:HiddenField ID="hmainId" runat="server" />

        <table style="width: 1170px">
            <tr>
                  <td>
                    <uc2:BuyerOrder_Header ID="BuyerOrder_Header" runat="server" />                   
                </td>
             <%--   <td style="font-size: smaller; text-align: Left"><b>Buyer:</b><asp:Label ID="LblBuyer" runat="server"></asp:Label></td>
                <td style="font-size: smaller; text-align: Left"><b>Style:</b><asp:Label ID="LblStyle" runat="server"></asp:Label></td>
                <td style="font-size: smaller; text-align: Left"><b>Key_Number:</b><asp:Label ID="LblKey_Number" runat="server"></asp:Label></td>
                <td style="font-size: smaller; text-align: Left"><b>Order Qty:</b><asp:Label ID="LblQty" runat="server"></asp:Label></td>--%>
                <td style=" padding-right:0px;" align="right">
                    <table>
                        <tr>
                            <td style="text-align: right">
                                 
                                  <asp:ImageButton ID="ImgBtnPrint" runat="server" CssClass="myButtons" Height="25px" ImageUrl="~/images/printerImage.jpg" OnClick="ImgBtnPrint_Click" ToolTip="Print Budgeting Report"/>
                                </td>
                            <td>
                                  <asp:Button ID="btnrefresh" runat="server"  Text="Add New" OnClick="btnrefresh_Click" CssClass="Button" /> 
                            </td><td><asp:Button ID="btnFinalSave" runat="server"  Text="Final Save"  CssClass="Button" OnClick="btnFinalSave_Click"/></td>
                          <asp:Label ID="lblitemnamedt" runat="server" Visible="false"></asp:Label>
                        </tr>
                    </table>
                 
                </td>
                <%-- <td style="text-align: right">
                    <asp:ImageButton ID="BtnDeleteEDP_Number" runat="server" ImageUrl="~/TandAapproval/images/Delete.gif" Width="25px" Height="25px" OnClick="BtnDeleteEDP_Number_Click" ToolTip="Delete selected Record" />
                            <asp:ImageButton ID="BtnAddEDP" runat="server" ImageUrl="~/ExportOrder/Images/Add.jpg" Width="25px" Height="25px" OnClick="BtnAddEDP_Click" ToolTip="Add New EDP Number" />
                            <asp:ImageButton ID="BtnCopy" runat="server" ImageUrl="~/ExportOrder/Images/Copy.jpg" Width="25px" Height="25px" OnClick="BtnCopy_Click" ToolTip="Copy of the selected record" />
                    <asp:ImageButton ID="BtnMulUpdate" runat="server" ImageUrl="~/images/UpdateButton.png" Width="50px" OnClick="BtnMulUpdate_Click" />
                </td>
                --%>
            </tr>
            <tr><td align="Left">
                
          
   
              

           <%--     <asp:LinkButton ID="LnkBtnFabric" runat="server" OnClick="LnkBtnFabric_Click" Text="Fabric" Visible="false"></asp:LinkButton>

                  <asp:LinkButton ID="LnkBtnProd" runat="server" OnClick="LnkBtnProd_Click" Text="Production" Visible="false"></asp:LinkButton>

                 <asp:LinkButton ID="LnkBtnOther" runat="server" OnClick="LnkBtnOther_Click" Text="Other" Visible="false"></asp:LinkButton>--%>



<%--                <ul class="tabrow">
                  <li class=""><asp:LinkButton ID="LnkBtnAccessory" runat="server" OnClick="LnkBtnAccessory_Click" Text="Accessory" ></asp:LinkButton></li>

                  <li class=""> <asp:LinkButton ID="LnkBtnFabric" runat="server" OnClick="LnkBtnFabric_Click" Text="Fabric" ></asp:LinkButton></li>

                  <li class=""> <asp:LinkButton ID="LnkBtnProd" runat="server" OnClick="LnkBtnProd_Click" Text="Production" ></asp:LinkButton></li>

                  <li class=""><asp:LinkButton ID="LnkBtnOther" runat="server" OnClick="LnkBtnOther_Click" Text="Other" ></asp:LinkButton></li>

                </ul>      --%>                       
                             
                
                </td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
        </table>
        <table>
            
            <tr><td>





   <div class="menu3">
    <a href="#1"><asp:LinkButton ID="LnkBtnAccessory" runat="server" OnClick="LnkBtnAccessory_Click" Text="Accessory" Width="120px" ></asp:LinkButton></a>
    <a href="#2"><asp:LinkButton ID="LnkBtnFabric" runat="server" OnClick="LnkBtnFabric_Click" Text="Fabric" Width="120px"></asp:LinkButton></a>
    <a href="#3"><asp:LinkButton ID="LnkBtnProd" runat="server" OnClick="LnkBtnProd_Click"  Text="Production" Width="120px"></asp:LinkButton></a>
    <a href="#4"><asp:LinkButton ID="LnkBtnOther" runat="server" OnClick="LnkBtnOther_Click" Text=" Other " Width="120px"></asp:LinkButton></a>

</div>

<%--                <div class="menu3">
    <a href="#1">CSS</a>
    <a href="#2" class="current">CSS Menus</a>
    <a href="#3">Menu</a>
    <a href="#4">Single Level</a>
    <a href="#5">CSS Menu</a>
</div>--%>
<div class="menu3sub"> </div>

        <telerik:RadGrid ID="Grd_Budgeting" runat="server" Skin="Office2007" Width="1170px"   Height="310px" AutoGenerateColumns="False" GridLines="Horizontal" ClientSettings-EnablePostBackOnRowClick="true" OnItemCommand="Grd_Budgeting_ItemCommand" ClientSettings-Scrolling-AllowScroll="true" OnItemDataBound="Grd_Budgeting_ItemDataBound"  >
            <ClientSettings EnablePostBackOnRowClick="True">
                <Selecting AllowRowSelect="True" />
            </ClientSettings>
            <MasterTableView>
                <RowIndicatorColumn>
                    <HeaderStyle Width="20px"></HeaderStyle>
                </RowIndicatorColumn>
                <ExpandCollapseColumn>
                    <HeaderStyle Width="20px"></HeaderStyle>
                </ExpandCollapseColumn>
                <Columns>
                    <telerik:GridTemplateColumn HeaderText="Item Type" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="40px">
                        <ItemTemplate>
                            <asp:Label ID="lbltype" runat="server" Text='<%#Eval("MatType") %>'></asp:Label>
                            <asp:HiddenField ID="hidden_id" runat="server" Value='<%#Eval("id") %>' />
                              <asp:HiddenField ID="HFabricAccID" runat="server" Value='<%#Eval("FabricID") %>' />
                              <asp:HiddenField ID="HimportID" runat="server" Value='<%#Eval("importID") %>' />
                              <asp:HiddenField ID="HUOMID" runat="server" Value='<%#Eval("UOMID") %>' />
                              <asp:HiddenField ID="HAuthorised_By" runat="server" Value='<%#Eval("AuthID") %>' />
                              <asp:HiddenField ID="Hrate" runat="server" Value='<%#Eval("Rate") %>' />
                              <asp:HiddenField ID="HShippedStatus" runat="server" Value='<%#Eval("ShippedStatus") %>' />
                              <asp:HiddenField ID="HStatus" runat="server" Value='<%#Eval("Status") %>' />

                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Item" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="120px">
                        <ItemTemplate>
                            <asp:Label ID="lblitemname" runat="server" Text='<%#Eval("Fabric") %>'></asp:Label>
                            <asp:HiddenField ID="hiddenItemId" runat="server" Value='<%#Eval("itemid") %>'/> 
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Purchase Type" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="20px">
                        <ItemTemplate>
                            <asp:Label ID="lblpurchaseType" runat="server" Text='<%#Eval("import") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </telerik:GridTemplateColumn>


                    <telerik:GridTemplateColumn HeaderText="TBC" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="20px" >
                        <ItemTemplate>
                            <asp:Label ID="lblTBC" runat="server" Text='<%#Eval("Confirmed") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Authorized Person" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width ="100px">
                        <ItemTemplate>
                            <asp:Label ID="lblAuthorizedPerson" runat="server" Text='<%#Eval("Authorised_By") %>' Enabled="false"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Budgeted Qty Per Garment" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="30px">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Bud_Qty_PGarment" runat="server" Text='<%#Eval("Consumption") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="UOM" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="20px">
                        <ItemTemplate>
                            <asp:Label ID="lblUOM" runat="server" Text='<%#Eval("UOM") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Free of cost" HeaderStyle-HorizontalAlign="Left" Visible="false" ItemStyle-HorizontalAlign="right" ItemStyle-Width="40px">
                        <ItemTemplate>
                            <asp:Label ID="lblFreeOfCost" runat="server" Text='<%#Eval("Rate_FOC") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                        <ItemStyle HorizontalAlign="right"></ItemStyle>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="Rate" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="20px">
                        <ItemTemplate>
                            <asp:Label ID="lblRate" runat="server" Text='<%#Eval("ItemRate") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                        <ItemStyle HorizontalAlign="right"></ItemStyle>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Rate Allowed Per Grmt(In Rs.)" HeaderStyle-HorizontalAlign="Left"   ItemStyle-HorizontalAlign="Right" ItemStyle-Width="80px">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Bd_Allowed_PGmt" runat="server" Text='<%#Eval("Rate") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Right"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Cost(In %)" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="20px">
                        <ItemTemplate>
                            <asp:Label ID="lblcost" runat="server" Text='<%#Eval("Cost") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                        <ItemStyle HorizontalAlign="right"></ItemStyle>
                    </telerik:GridTemplateColumn>


                    <telerik:GridTemplateColumn HeaderText="Lead Time" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="10px">
                        <ItemTemplate>
                            <asp:Label ID="lbl_LeadTime" runat="server" Text='<%#Eval("LeadTime") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="PCD" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80px">
                        <ItemTemplate>
                            <asp:Label ID="lbl_PCD" runat="server" Text='<%#Eval("pcd_Min") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="RIH Type" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="25px">
                        <ItemTemplate>
                            <asp:Label ID="lbl_RihD_Type" runat="server" Text='<%#Eval("DaysType") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="RIH Days" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="20px">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Rih_Days" runat="server" Text='<%#Eval("FabricDays") %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="RIH Date" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="70px">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Required_HDate" runat="server" Text='<%#Eval("RIH") %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn HeaderText="MOD" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="70px">
                        <ItemTemplate>
                            <asp:Label ID="lbl_mustOrderDate" runat="server" Text='<%#Eval("MOD") %>'></asp:Label>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                </Columns>
            </MasterTableView>
            <FilterMenu Skin="Office2007" EnableTheming="True">
                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
            </FilterMenu>
            <HeaderContextMenu Skin="Office2007" EnableTheming="True">
                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
            </HeaderContextMenu>
        </telerik:RadGrid>
            </td></tr></table>
        <table>
            <tr>
                <td></td>
            </tr>
                        <tr>
                <td></td>
            </tr>
        </table>
            <asp:Panel ID="pnlDetails" runat="server" CssClass="Pnl"  Width="1160px">
        <table   style="width:1160px" height: 203px;">
            <tr>
                <td style="width:700px"></td>
                  
                <td style="padding-right:5px;text-align:right">                
           <%--  <asp:Button ID="BtnReset" runat="server" CssClass="Button" OnClick="BtnReset_Click"  Text="Reset"  ToolTip="Reset all control"/>                                                                                                                    --%>
                 <%--<asp:Button ID="BtnMulUpdate" runat="server" TabIndex="17" OnClientClick="return PromtUpdate();" CssClass="Button" Text="Update" OnClick="BtnMulUpdate_Click" ToolTip="Update" />--%>
                  <asp:Button ID="btnDelete" runat="server" TabIndex="18" Text="Delete" OnClientClick="return Promt();" CssClass="Button" Visible="false" OnClick="btnDelete_Click" /> 
                              
                </td>
                   
                <td style="padding-right:5px;text-align:right; width:150px">
                      <%--<asp:Button ID="btnadd" Visible="false" runat="server" OnClick="btnadd_Click" Text="Save" TabIndex="17" CssClass="Button" OnClientClick="return validate()" /> --%>
                    
                    <asp:Button ID="BtnMulUpdate" runat="server" CssClass="Button" OnClick="BtnMulUpdate_Click" OnClientClick="return PromtUpdate();" TabIndex="17" Text="Update" ToolTip="Update" />                                                                                                                    
                    <asp:Button ID="btnadd" runat="server" CssClass="Button" OnClick="btnadd_Click" OnClientClick="return validate();" TabIndex="17" Text="Save" />                                                                                                                    
                </td>

                   
            </tr>
            <tr>
                <td class="auto-style2" colspan="3">
                    <table  style="width: 1150px;" border="1">
                        <tr>
                            <td style="font-size: smaller; text-align: Left;padding-left:5px">Type <font color="Red" size="3">*</font></td>
                            <td>
                                <asp:DropDownList ID="rdtype" runat="server" AutoPostBack="true" CssClass="B_DropDown" TabIndex="0"  onkeypress="return event.keyCode != 13;"
                                    OnSelectedIndexChanged="rdtype_SelectedIndexChanged"  Enabled ="false" >
                                   
                                    <asp:ListItem Text="- Select -" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="FABRIC" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="ACCESSORY" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="PRODUCTION" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="OTHER" Value="4"></asp:ListItem>
                                </asp:DropDownList></td>
                            <td style="font-size: smaller; text-align: Left; padding-left:5px" class="auto-style3">BudQty Per Garment <font color="Red" size="3">*</font></td>
                            <td>
                                <asp:TextBox ID="txtBudgeted_Qty_Per_Garment" onKeyup="checkNumeric(this);" TabIndex="5" OnTextChanged="txtBudgeted_Qty_Per_Garment_TextChanged" AutoPostBack="true" runat="server" CssClass="text_val" Enabled="false" onkeypress="return event.keyCode != 13;"></asp:TextBox>
                            </td>
                         
                            <td style="font-size: smaller; text-align: Left; width: 150px;padding-left:5px">Cost(In %)</td>
                            <td>
                                <asp:TextBox ID="txtCost" onKeyup="checkNumeric(this);" TabIndex="10" runat="server" CssClass="text_val" Width="40px" Enabled="false" onkeypress="return event.keyCode != 13;"></asp:TextBox>
                            </td>
                            <td style="font-size: smaller; text-align: Left;padding-left:5px" class="auto-style1">Required In-House Date</td>
                            <td>
                                <asp:TextBox ID="txtRequired_In_house_Date"  runat="server" TabIndex="15" CssClass="text_Cal" Enabled="false" onkeypress="return event.keyCode != 13;"></asp:TextBox>
                                <asp:CalendarExtender ID="txtRequired_In_house_Date_CalendarExtender" runat="server" Format="dd-MMM-yyyy" TargetControlID="txtRequired_In_house_Date">
                                </asp:CalendarExtender>
                            </td>

                          

                        </tr>
                        <tr>
                            <td style="font-size: smaller; text-align: Left; padding-left:5px">Item <font color="Red" size="3">*</font></td>
                            <%--  <td class="tbl">
                                    <asp:DropDownList ID="rdItem" runat="server" AutoPostBack="true" CssClass="B_DropDownnew">
                                    </asp:DropDownList></td>--%>
                            <td class="tbl">
                                <asp:DropDownList ID="rdItem" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rdItem_SelectedIndexChanged" CssClass="B_DropDown" TabIndex="1"  onkeypress="return event.keyCode != 13;"  Enabled ="false"></asp:DropDownList>
                            </td>

                            <td style="font-size: smaller; text-align: Left; padding-left:5px" class="auto-style3">&nbsp;UOM <font color="Red" size="3">*</font></td>
                            <td>
                                <asp:DropDownList ID="rdUOM" runat="server"  TabIndex="6" CssClass="B_DropDown" Enabled="false" onkeypress="return event.keyCode != 13;">
                                </asp:DropDownList>
                            </td>
                            <td style="font-size: smaller; text-align: Left; width: 200px;padding-left:5px"">Lead Time</td>
                            <td class="tbl">
                                <asp:TextBox ID="txtLeadTime" onKeyup="checkNumeric(this);" TabIndex="11" runat="server" CssClass="text_val" Width="40px" AutoPostBack="true"  OnTextChanged="txtLeadTime_TextChanged" Enabled="false" onkeypress="return event.keyCode != 13;"></asp:TextBox>
                            </td>
                            
                            <td style="font-size: smaller; text-align: Left;padding-left:5px" class="auto-style1">Must Order Date</td>
                            <td>
                                <asp:TextBox ID="txtMustOrderDate" runat="server" TabIndex="16"  CssClass="text_Cal" Enabled="false" onkeypress="return event.keyCode != 13;"></asp:TextBox>
                                <asp:CalendarExtender ID="txtMustOrderDate_CalendarExtender" runat="server" Format="dd-MMM-yyyy" TargetControlID="txtMustOrderDate">
                                </asp:CalendarExtender>
                            </td>
                           
                        </tr>
                        <tr>
                            <td style="font-size: smaller; text-align: Left;padding-left:5px"">Purchase Type <font color="Red" size="3">*</font></td>
                            <td>
                                <asp:DropDownList ID="rdpurchasetype" runat="server"  CssClass="B_DropDown" TabIndex="2" onkeypress="return event.keyCode != 13;" Enabled ="false">
                                </asp:DropDownList></td>

                            <td style="font-size: smaller; text-align: Left;padding-left:5px"" class="auto-style3">Free Of Cost</td>
                            <td>
                                <asp:DropDownList ID="rdFreeOfCost" runat="server" AutoPostBack="true"  TabIndex="7" CssClass="B_DropDown" Enabled="false" onkeypress="return event.keyCode != 13;" OnSelectedIndexChanged="rdFreeOfCost_SelectedIndexChanged">
                                    <asp:ListItem Text="No" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td style="font-size: smaller; text-align: Left;padding-left:5px"">PCD</td>
                            <td>
                                <asp:TextBox ID="txtpcdDate" runat="server" TabIndex="12" CssClass="text_Cal" Enabled="false" onkeypress="return event.keyCode != 13;"></asp:TextBox>
                                <asp:CalendarExtender ID="txtpcdDate_CalendarExtender" runat="server" Format="dd-MMM-yyyy" TargetControlID="txtpcdDate">
                                </asp:CalendarExtender>
                            </td>     
                        </tr>
                        <tr>
                            <td style="font-size: smaller; text-align: Left;padding-left:5px"">TBC</td>
                            <td>
                                <asp:DropDownList ID="rdTBC" runat="server" AutoPostBack="true" onkeypress="return event.keyCode != 13;" TabIndex="3" OnSelectedIndexChanged="rdTBC_SelectedIndexChanged"  CssClass="B_DropDown" Enabled ="false">
                                    <asp:ListItem Text="- Select -" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="TBC" Value="1"></asp:ListItem>

                                </asp:DropDownList>
                            </td>
                            <td style="font-size: smaller; text-align: Left;padding-left:5px"" class="auto-style3">Rate</td>
                            <td>
                                <asp:TextBox ID="txtRate" onKeyup="checkNumeric(this);" runat="server" TabIndex="8" AutoPostBack="true" CssClass="text_val" Enabled="False" onkeypress="return event.keyCode != 13;" OnTextChanged="txtRate_TextChanged"></asp:TextBox>
                            </td>
                            <td style="font-size: smaller; text-align: Left;padding-left:5px"">RIH Days Type</td>
                            <td>
                                <asp:DropDownList ID="rdRIH_Days_Type" runat="server" AutoPostBack="true" TabIndex="13" CssClass="B_DropDown" Enabled="false" onkeypress="return event.keyCode != 13;" OnSelectedIndexChanged="rdRIH_Days_Type_SelectedIndexChanged">
                                    <asp:ListItem Selected="True" Text="- Select -" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="BEFORE" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="AFTER" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </td>


                        </tr>

                        <tr>
                            <td style="font-size: smaller; text-align: Left; width: 120px;padding-left:5px"">Authorized Person</td>
                            <td>
                                <asp:DropDownList ID="rdAuthorizedPerson" TabIndex="4" runat="server" onkeypress="return event.keyCode != 13;"  CssClass="B_DropDown" Enabled ="false">
                                </asp:DropDownList>
                            </td>
                            <td style="font-size: smaller; text-align: Left;padding-left:5px" class="auto-style3">Bud Rate Per Garment(In Rs.)</td>
                            <td class="tbl">
                                <asp:TextBox ID="txtBudgeted_rate_Allowed_Per_unit" onKeyup="checkNumeric(this);" TabIndex="9" runat="server" AutoPostBack="true" CssClass="text_val" Enabled="false" onkeypress="return event.keyCode != 13;" OnTextChanged="txtBudgeted_rate_Allowed_Per_unit_TextChanged"></asp:TextBox>
                            </td>
                             <td style="font-size: smaller; text-align: Left;padding-left:5px"">RIH Days</td>
                            <td>
                                <asp:TextBox ID="txtRIH_Days" runat="server" TabIndex="14" AutoPostBack="true" CssClass="text_val" Enabled="false" onkeypress="return event.keyCode != 13;" OnTextChanged="txtRIH_Days_TextChanged"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </td>
              
            </tr>
            <tr><td colspan="3"><asp:Label ID="lblcost" runat="server" Visible="false"></asp:Label></td></tr>
        </table>
        </asp:Panel>
    </ContentTemplate>
</asp:UpdatePanel>
