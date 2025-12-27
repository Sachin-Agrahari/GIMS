<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Approval_Approval" Codebehind="Approval.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
  
      <link href="Approval.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .MyImage {
            height: 20px;
            width: 10px;
            align-content: center;
            background-color: blue;
        }

        .loading {
            background-color: #eeeefd;
            width: 100%;
            text-align: center;
        }

            .loading img {
                margin-top: 120px;
            }

        .col1 {
            float: left;
            width: 140px;
            margin: 4px 0px 4px 0px;
            padding: 4px 5px 4px 0px;
            height: 14px;
        }

        .col2 {
            float: left;
            width: 280px;
            margin: 4px 0px 4px 0px;
            padding: 4px 0px 4px 0px;
            height: 14px;
        }

        .rcbHeader ul,
        .rcbFooter ul, .rcbItem ul, .rcbHovered ul, .rcbDisabled ul {
            width: 100%;
            display: inline-block;
            margin: 0;
            padding: 0;
            list-style-type: none;
        }

        .multipleRowsColumns .rcbItem, .multipleRowsColumns .rcbHovered {
            float: left;
            margin: 0 1px;
            min-height: 13px;
            overflow: hidden;
            padding: 2px 19px 2px 6px;
            width: 125px;
        }

        .auto-style2 {
            width: 60px;
        }

        .Imagestrech {
            font-stretch: expanded;
        }

        .NumericText {
            text-align: right;
            width: 20px;
            text-align: right;
            font-family: Calibri;
            font-size: 12px;
        }

        .CharText {
            text-align: left;
            height: 20px;
            font-family: Calibri;
            font-size: 12px;
        }

        .Btn {
            background-color: #008CBA;
            border: medium none;
            color: #FFF;
            padding: 4px 4px;
            text-align: center;
            text-decoration: none;
            display: inline-block;
            font-size: 14px;
            font-family: Calibri;
            cursor: pointer;
            border-radius: 5px;
        }

        .fileUpload {
            position: relative;
            overflow: hidden;
            font-family: Calibri;
            font-weight: normal;
            font-size: 10px;
            width: 50px;
            text-align: left;
        }
    </style>
    <script type="text/javascript">
        //<![CDATA[
        function openRadWin() {

            radopen("http://www.microsoft.com", "RadWindow1", 500, 500, 10, 10);
        }

        function openPopUp() {
            window.open("http://www.microsoft.com", "WindowPopup", "width=400px, height=400px, resizable");
        }

        function RefreshParentPage()//function in parent page
        {
            // var oWnd = GetRadWindow();
            //oWnd.close();
            // top.location.href = top.location.href;
            //document.location.reload();
        }

        function GetRadWindow() {
            var oWindow = null;
            if (window.radWindow)
                oWindow = window.radWindow;
            else if (window.frameElement.radWindow)
                oWindow = window.frameElement.radWindow;
            return oWindow;
        }

        function Close() {
            var oWindow = GetRadWindow();
            oWindow.argument = null;
            oWindow.close();
            return false;
        }

        //]]>
    </script>
    <script type="text/javascript">
        function Validate(rowindex) {
            var gridView = document.getElementById("<%=GridAccessoryAproval.ClientID %>");
            var image = gridView.rows[rowindex].getElementsByTagName("chkblank");
            var buyerid = gridView.rows[rowindex].getElementsByTagName('hiddenBuyerid');
            var hiddenStyleId = gridView.rows[rowindex].getElementsByTagName('hiddenStyleId');
            var hiddenDTTM = gridView.rows[rowindex].getElementsByTagName('HiddenDTTM');
            var lblkeyNumber = gridView.rows[rowindex].getElementsByTagName('lblkeyNumber');
            var HiddenAcc_id = gridView.rows[rowindex].getElementsByTagName('HiddenACCessoryId');
            var reason = gridView.rows[rowindex].getElementsByTagName('lblReason');
            image.image = "~/ExportOrder/Approval/Image/Tick.jpg";
            if (reason == "Extra Order") {
                var url = "/ExportOrder/Popup/BudgetingGrid_BuyerOrder.aspx?Buyer=" + buyerid.Value + "&StyleNo=" + hiddenStyleId.value + "&KeyNo=" + lblkeyNumber.Text + "&Acc_id=" + HiddenAcc_id.Value + "&Type=A&mode=Update";
                var s = "window.open('" + url + "', 'popup_window', 'width=1260,height=200,left=100,top=300,resizable=yes');";
                ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

            }
        }

        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;

        function restrictInput(myfield, e, restrictionType, checkdot) {
            if (!e) var e = window.event
            if (e.keyCode) code = e.keyCode;
            else if (e.which) code = e.which;
            var character = String.fromCharCode(code);

            // if user pressed esc... remove focus from field...
            if (code == 27) { this.blur(); return false; }

            // ignore if the user presses other keys
            // strange because code: 39 is the down key AND ' key...
            // and DEL also equals .
            if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
                if (character.match(restrictionType)) {
                    if (checkdot == "checkdot") {
                        return !isNaN(myfield.value.toString() + character);
                    } else {
                        return true;
                    }
                } else {
                    return false;
                }
            }
        }

    </script>
    <title>Approval Area</title>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table style="min-width: 1100px;">
        <tr id="tdHeader" runat="server" > 
            <td style="text-align: left; font-weight: bold; font-size: 15px;">
                Approve(REQ /PO / GRN / ISSUE)
            </td>
        </tr>
        <tr  id="tdHeader2" runat="server">
            <td class="align"><span>Approval Type :</span>
                <asp:DropDownList ID="DropSelection" runat="server" CssClass="DropSelection" OnSelectedIndexChanged="DropSelection_SelectedIndexChanged" AutoPostBack="true">
                    <asp:ListItem Text="-Select-" Value="-1"></asp:ListItem>
                    <asp:ListItem Text="Accessory Requsition Approval" Value="0"></asp:ListItem>
                    <asp:ListItem Text="Accessory Purchase Order Approval" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Fabric Purchase Order Approval" Value="2"></asp:ListItem>
                    <asp:ListItem Text="Accessory GRN Approval" Value="3"></asp:ListItem>
                    <asp:ListItem Text="Fabric GRN Approval" Value="4"></asp:ListItem>
                    <asp:ListItem Text="BOM Rate Updation" Value="5"></asp:ListItem>
                    <asp:ListItem Text="Fabric Requsition Approval" Value="6"></asp:ListItem>
                    <asp:ListItem Text="Accessory Requsition Approval Extra" Value="7"></asp:ListItem>
                    <asp:ListItem Text="Accessory Req. Approval Budgeting" Value="10"></asp:ListItem>
                    <asp:ListItem Text="Accessory Issue Approval Extra" Value="8"></asp:ListItem>
                    <asp:ListItem Text="Fabric Issue Approval Extra" Value="9"></asp:ListItem>
                    <asp:ListItem Text="Accessory PO Approval" Value="11"></asp:ListItem>
                    <asp:ListItem Text="Fabric PO Approval" Value="12"></asp:ListItem>
                       
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>
                <div id="AApproval" runat="server">

                    <telerik:RadWindowManager ID="RadWindowManager5" runat="server" Modal="True" KeepInScreenBounds="true" OnClientClose="RefreshParentPage">
                        <Windows>
                            <telerik:RadWindow ID="RadWindow1" VisibleOnPageLoad="false" runat="server" Width="1260px" Height="400px"
                                VisibleStatusbar="false" Skin="Office2007"
                                NavigateUrl="../popup/BudgetingGrid_BuyerOrder.aspx">
                            </telerik:RadWindow>
                        </Windows>
                    </telerik:RadWindowManager>
                    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server"
                        OnAjaxRequest="RadAjaxManager1_AjaxRequest">
                        <AjaxSettings>
                            <telerik:AjaxSetting AjaxControlID="RadGrid1">
                                <UpdatedControls>
                                    <telerik:AjaxUpdatedControl ControlID="RadGrid1" />
                                </UpdatedControls>
                            </telerik:AjaxSetting>
                            <telerik:AjaxSetting AjaxControlID="RadAjaxManager1">
                                <UpdatedControls>
                                    <telerik:AjaxUpdatedControl ControlID="RadGrid1" />
                                </UpdatedControls>
                            </telerik:AjaxSetting>
                        </AjaxSettings>
                    </telerik:RadAjaxManager>
                    <table width="100%">
                        <tr>
                            <td>
                                <asp:GridView ID="GridAccessoryAproval" runat="server" AutoGenerateColumns="false" AllowPaging="true" CssClass="gridborder" OnRowDataBound="GridAccessoryAproval_RowDataBound" OnRowCommand="GridAccessoryAproval_RowCommand" Width="100%" OnRowCreated="GridAccessoryAproval_RowCreated" OnPageIndexChanging="GridAccessoryAproval_PageIndexChanging">
                                    <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="10" Mode="NumericFirstLast" />
                                    <PagerStyle CssClass="cssPager" />

                                    <Columns>
                                        <asp:TemplateField HeaderText="Select" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_Row" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Req No.<br>Req Date" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblreqno" runat="server" Text='<%#Eval("Req_no") %>' CssClass="headerCssStr"></asp:Label>
                                                <asp:HiddenField ID="hiddenBuyerid" runat="server" Value='<%#Eval("Buyer") %>' />
                                                <asp:HiddenField ID="HiddenDTTM" runat="server" Value='<%#Eval("DTTM") %>' />
                                                <asp:HiddenField ID="HiddenCompCode" runat="server" Value='<%#Eval("CompCode") %>' />
                                                <asp:HiddenField ID="HiddenACCessoryId" runat="server" Value='<%#Eval("acc_id") %>' />
                                                <asp:HiddenField ID="HReq_No" runat="server" Value='<%#Eval("Req_No")%>' />
                                                <asp:HiddenField ID="HGroupAccessory" runat="server" Value='<%#Eval("GroupAccessory")%>' />

                                                <asp:Label ID="lblreqDate" runat="server" Text='<%#Eval("req_date") %>' CssClass="headerCssStr" Height="5px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Buyer" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="220px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBuyer" runat="server" Text='<%#Eval("BuyerName") %>' CssClass="headerCssStr" Height="10px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Style" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStyle" runat="server" Text='<%#Eval("Styleno") %>' CssClass="headerCssStr"></asp:Label>
                                                <asp:HiddenField ID="hiddenStyleId" runat="server" Value='<%#Eval("StyleId") %>' />
                                                <asp:Label ID="lblkeyNumber" runat="server" CssClass="headerCssStr" Text='<%#Eval("Key_number") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="40px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItem" runat="server" CssClass="headerCssStr" Text='<%#Eval("Item") %>'></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="100px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Order Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOrderQty" runat="server" CssClass="headerCssStr" Text='<%#Eval("OrderQty") %>'></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="100px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Avg." HeaderStyle-CssClass="headerCss" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAvg" runat="server" CssClass="headerCssStr" Text='<%#Eval("Avg_Rate") %>'></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="100px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBoQty" runat="server" CssClass="headerCssVal" Text='<%#Eval("BOQTy") %>'></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="35px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="AVG." HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBudgetAvg" runat="server" CssClass="headerCssVal" Text='<%#Eval("BudAvg") %>'>'   ></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="50px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBudUOM" runat="server" CssClass="headerCssStr" Text='<%#Eval("Units") %>'></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="30px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Conv. Unit" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblConvUnit" runat="server" CssClass="headerCssStr" Text='<%#Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="40px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="%" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExtraPer" runat="server" CssClass="headerCssVal" Text='<%#Eval("average") %>'></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="30px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Allowed" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="45px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBudgetQtyWithExtra" runat="server" CssClass="headerCssVal" Text='<%#Eval("Budgeted_Qty_With_Extra") %>'></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="45px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUOM" runat="server" CssClass="headerCssStr" Text='<%#Eval("UOM") %>'></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="30px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Already Made" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAlreadyMade" runat="server" CssClass="headerCssVal" Text='<%#Eval("AlreadyMade") %>'></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="50px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Current" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCurrentReqQty" runat="server" CssClass="headerCssVal" Text='<%#Eval("Ordered_Qty") %>'></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="50px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Total" runat="server" CssClass="headerCssVal" Text="0"></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="50px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Extra Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExtraQty" runat="server" CssClass="headerCssVal" Text='<%#Eval("Ordered_Qty") %>'></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="30px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Reason" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReason" runat="server" CssClass="Reason" Text='<%#Eval("Reason") %>'></asp:Label>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Width="100px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks" HeaderStyle-Width="100px" HeaderStyle-Height="7px" HeaderStyle-CssClass="headerCss">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="dropRemarks" runat="server" CssClass="remarks"></asp:DropDownList>
                                            </ItemTemplate>

                                            <HeaderStyle CssClass="headerCss" Height="7px" Width="100px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Approve" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" Visible="false">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:ImageButton ID="ImageButton1" runat="server" Width="20px" OnClick="chkblank_Click" ImageUrl="~/ExportOrder/Approval/Image/Blank.jpg" />

                                            </ItemTemplate>
                                            <HeaderStyle CssClass="headerCss" Width="35px"></HeaderStyle>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        No Data Found
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </td>



                        </tr>
                        <tr>
                            <td class="Button">
                                <asp:Button ID="btnApprove" runat="server" Text="Approve" OnClick="btnApprove_Click" CssClass="Btn" />
                                <asp:Button ID="btnQuit" runat="server" Text="Quit" OnClick="btnQuit_Click" Visible="false" CssClass="Btn" />
                            </td>
                        </tr>

                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td>
                <div id="AGRNApproval" runat="server">
                    <table cellpadding="0" cellspacing="3" style="border: 1px solid; border-collapse: collapse; border-color: #00ffff">
                        <tr>
                            <td align="left" class="headerCssStr">
                                <asp:RadioButtonList ID="rdGRNApproval" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem Text="With Out Debit Challan" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="With Debit Challan" Value="1"></asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:GridView ID="GridAccessoryGRNApproval" runat="server" AutoGenerateColumns="false" Width="1000px" AllowPaging="true" OnPageIndexChanging="GridAccessoryGRNApproval_PageIndexChanging">
                                    <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="10" Mode="NumericFirstLast" />
                                    <PagerStyle CssClass="cssPager" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Select" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_Row" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="GRN NO<br>GRN Date" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="70px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGrNOA" runat="server" Text='<%#Eval("grn_no") %>' CssClass="headerCssStr"></asp:Label>

                                                <asp:Label ID="lblGrnDateA" runat="server" Text='<%#Eval("Grn_DT") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PO No." HeaderStyle-CssClass="headerCss" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="HPOID" runat="server" Value='<%#Eval("po_id")%>' />
                                                <asp:HiddenField ID="Hfid" runat="server" Value='<%#Eval("fid")%>' />
                                                <asp:HiddenField ID="Hgrnid" runat="server" Value='<%#Eval("grnid")%>' />
                                                <asp:HiddenField ID="HPid" runat="server" Value='<%#Eval("Pid")%>' />
                                                <asp:HiddenField ID="Hcid" runat="server" Value='<%#Eval("cid")%>' />
                                                <asp:HiddenField ID="Hqid" runat="server" Value='<%#Eval("qid")%>' />
                                                <asp:HiddenField ID="Himport" runat="server" Value='<%#Eval("Import")%>' />
                                                <asp:HiddenField ID="HBuyerID" runat="server" Value='<%#Eval("Buy_id")%>' />
                                                <asp:HiddenField ID="HSty_id" runat="server" Value='<%#Eval("Sty_id")%>' />
                                                <asp:Label ID="lblPOGrnA" runat="server" Text='<%#Eval("PO_NO") %>' CssClass="headerCssVal"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Vender" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="150px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVenderGRNA" runat="server" Text='<%#Eval("Vendor") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Buyer" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBuyerGRNA" runat="server" CssClass="headerCssStr" Text='<%#Eval("buyer") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="StyleNo" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="HKey_Number" runat="server" Value='<%#Eval("Key_number") %>'></asp:HiddenField>
                                                <asp:Label ID="lblStyleNoGRNA" runat="server" CssClass="headerCssStr" Text='<%#Eval("StyleNo") %>' Height="30px"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="130px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemGRNA" runat="server" CssClass="headerCssStr" Text='<%#Eval("Item") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Process" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProcessGRNA" runat="server" CssClass="headerCssStr" Text='<%#Eval("Process") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="HUOMID" runat="server" Value='<%#Eval("UOM_id") %>'></asp:HiddenField>
                                                <asp:Label ID="lblUOMGRNA" runat="server" CssClass="headerCssStr" Text='<%#Eval("UOM") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PO Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPOQtyGRNA" runat="server" CssClass="headerCssVal" Text='<%#Eval("pO_Qty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Already Made" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAlreadymadeGRNA" runat="server" CssClass="headerCssVal" Text='<%#Eval("Alreadymade") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Iss Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="60px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblISSQtyGRNA" runat="server" CssClass="headerCssVal" Text='<%#Eval("iss_qty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Air Iss In Reuse" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAirIssInReuseGRNA" runat="server" CssClass="headerCssStr" Text='<%#Eval("Alrissinresuse") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Current GRN Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="70px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCurrentGRNQtyA" runat="server" CssClass="headerCssVal" Text='<%#Eval("CurrentGrnQty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Extra Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="70px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExtraQty" runat="server" CssClass="headerCssVal" Text='<%#Eval("ExtraQty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Debit Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="lblDebitQtyGRNA" runat="server" Height="15px" Width="25px" CssClass="headerCssVal" Text='<%#Eval("DebitQty") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="FOC Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="lblFOCQtyA" runat="server" Height="15px" Width="25px" CssClass="headerCssVal" Text='<%#Eval("FOCQty") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Reuse Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:TextBox ID="lblReuseQtyGRNA" runat="server" Height="15px" Width="25px" CssClass="headerCssVal" Text='<%#Eval("ReusableQty") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Rate" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrate" runat="server" CssClass="headerCssVal" Text='<%#Eval("Rate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Extra Value" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExtraVal" runat="server" CssClass="headerCssVal" Text='<%#Eval("Extravalue") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Reason" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReasonGRnA" runat="server" CssClass="headerCssStr" Text='<%#Eval("Extra_Reason") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Approve" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" Visible="false">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgeAGrnApproval" runat="server" Width="20px" OnClick="imgeAGrnApproval_Click" ImageUrl="~/ExportOrder/Approval/Image/Blank.jpg" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-size: 13px; font-family: Calibri; float: right; font-weight: bold">
                                <asp:Button ID="btnAccessoryGRNApproval" runat="server" Text="Approve" OnClick="btnAccessoryGRNApproval_Click" Height="26px" CssClass="Btn" />
                                <asp:Button ID="btnAccessoryGRNApprovalQuit" runat="server" Text="Quit" OnClick="btnAccessoryGRNApprovalQuit_Click" Visible="false" CssClass="Btn" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblmsg" runat="server"></asp:Label>
                            </td>
                        </tr>

                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td>

                <div id="DivAccessoryPurchaseApproval" runat="server">
                    <table>
                        <tr>
                            <td>
                                <asp:GridView ID="GridAccessoryPOA" runat="server" AutoGenerateColumns="false" AllowPaging="true" OnPageIndexChanging="GridAccessoryPOA_PageIndexChanging" Width="1000px">
                                    <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="10" Mode="NumericFirstLast" />
                                    <PagerStyle CssClass="cssPager" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Select" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_Row" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PO NO<br>PO Date" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="70px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPONOFPP" runat="server" Text='<%#Eval("PO_NO") %>' CssClass="headerCssStr"></asp:Label>

                                                <asp:Label ID="lblPODateFPP" runat="server" Text='<%#Eval("PO_DATE") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Vendor" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVenderFPP" runat="server" Text='<%#Eval("Vendor") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Buyer" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="170px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBuyerFPP" runat="server" Text='<%#Eval("Buyer") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="StyleNo" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStylenoFPP" runat="server" CssClass="headerCssStr" Text='<%#Eval("StyleNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemFPP" runat="server" CssClass="headerCssStr" Text='<%#Eval("Item") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Process" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProcessFPP" runat="server" CssClass="headerCssVal" Text='<%#Eval("Process") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUOMFPP" runat="server" CssClass="headerCssStr" Text='<%#Eval("UOM") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Req. Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReqQtyFpp" runat="server" CssClass="headerCssVal" Text='<%#Eval("Req_Qty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Already Made" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAlreadyMadeFPP" runat="server" CssClass="headerCssStr" Text='<%#Eval("Alr_Made") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Current PO Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCurrentPoQtyFPP" runat="server" CssClass="headerCssVal" Text='<%#Eval("Po_Qty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Extra Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="60px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEtraQtyFPP" runat="server" CssClass="headerCssVal" Text='<%#Eval("Extra_Qty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Rate" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRateFPP" runat="server" CssClass="headerCssStr" Text='<%#Eval("Rate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Extra Value" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="70px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEtravalueFPP" runat="server" CssClass="headerCssVal" Text='<%#Eval("poAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Reason" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReasonFPP" runat="server" CssClass="headerCssVal" Text='<%#Eval("Extra_Reason") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Approve" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" Visible="false">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgACCPOA" runat="server" Width="20px" OnClick="imgACCPOA_Click" ImageUrl="~/ExportOrder/Approval/Image/Blank.jpg" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-size: 13px; font-family: Calibri; float: right; font-weight: bold">
                                <asp:Button ID="btnAccessoryPOA" runat="server" OnClick="btnAccessoryPOA_Click" Text="Approve" CssClass="Btn" />
                                <asp:Button ID="btnQuitPOA" runat="server" Text="Quit" OnClick="btnQuitPOA_Click" Visible="false" CssClass="Btn" />
                            </td>
                        </tr>
                    </table>

                </div>
            </td>

        </tr>
        <tr>
            <td>
                <div id="DivBOMRateUpdation" runat="server">
                    <%--  <table cellspacing="0" cellpadding="3" style='border: solid; border-width: 1px; border-color: #6297BC; border-collapse: collapse;'>--%>
                    <table>
                        <tr>
                            <td>
                                <asp:GridView ID="GridBOMRateUpdation" runat="server" AutoGenerateColumns="false" AllowPaging="true" OnPageIndexChanging="GridBOMRateUpdation_PageIndexChanging" Width="1000px">
                                    <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="10" Mode="NumericFirstLast" />
                                    <PagerStyle CssClass="cssPager" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Select" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_Row" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Buyer" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBuyerBOMUP" runat="server" Text='<%#Eval("Buyer") %>' CssClass="headerCssStr"></asp:Label>
                                                <asp:HiddenField ID="HiddenBOMID" runat="server" Value='<%#Eval("ID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Style" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="120px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBOMStyleUP" runat="server" Text='<%#Eval("Styleno") %>' CssClass="headerCssStr"></asp:Label>

                                                <asp:Label ID="lblkeyNumberBOMUP" runat="server" Text='<%#Eval("Key_number") %>' CssClass="headerCssStr" Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="150px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemBOMUP" runat="server" Text='<%#Eval("Item") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Vendor" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVendorBOMUP" runat="server" CssClass="headerCssStr" Text='<%#Eval("Vendor") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Avg. On" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAVGONBOMUP" runat="server" CssClass="headerCssVal" Text='<%#Eval("AvgON") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Avg." HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAVGBOMUP" runat="server" CssClass="headerCssVal" Text='<%#Eval("Avg") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Required For" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRequiredForBOMUP" runat="server" CssClass="headerCssStr" Text='<%#Eval("Required_For") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Comsum. UOM" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblComsumeUOMBOMUP" runat="server" CssClass="headerCssStr" Text='<%#Eval("UOM") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Purchase UOM" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPurchaseUOMBOMUP" runat="server" CssClass="headerCssStr" Text='<%#Eval("PurchaseUOM") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Purchase Type" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="60px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPurchaseTypeBOMUP" runat="server" CssClass="headerCssStr" Text='<%#Eval("PurchaseType") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Rate" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRateBOmUP" runat="server" CssClass="headerCssVal" Text='<%#Eval("Rate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Update In Rate Master" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" Visible="false">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgBOMrateUpdation" runat="server" Width="20px" OnClick="imgBOMrateUpdation_Click" ImageUrl="~/ExportOrder/Approval/Image/Blank.jpg" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-size: 13px; font-family: Calibri; float: right; font-weight: bold">
                                <asp:Button ID="BtnBOMApproval" OnClick="BtnBOMApproval_Click" runat="server" Text="Approve" CssClass="Btn" />
                                <asp:Button ID="BtnBOmQuitApproval" runat="server" Text="Quit" OnClick="BtnBOmQuitApproval_Click" Visible="false" CssClass="Btn" />
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td>
                <div id="DivFabReq" runat="server">
                    <table>
                        <tr>
                            <td>
                                <asp:GridView ID="GrdFabRequision" runat="server" AutoGenerateColumns="false" AllowPaging="true" CssClass="gridborder"
                                    OnPageIndexChanging="GrdFabRequision_PageIndexChanging" OnRowDataBound="GrdFabRequision_RowDataBound" OnRowCreated="GrdFabRequision_RowCreated" Width="1000px">
                                    <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="10" Mode="NumericFirstLast" />
                                    <PagerStyle CssClass="cssPager" />

                                    <Columns>
                                        <asp:TemplateField HeaderText="Select" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_Row" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Req No.<br>Req Date" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblReq_No" runat="server" Text='<%#Eval("Req_no") %>' CssClass="headerCssStr"></asp:Label>
                                                <br />
                                                <asp:Label ID="LblReq_Date" runat="server" Text='<%#Eval("req_date") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%-- <asp:TemplateField HeaderText="Req Date" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblReq_Date" runat="server" Text='<%#Eval("req_date") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Buyer" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="60px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblBuyer" runat="server" Text='<%#Eval("BuyerName") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Style" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="60px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblStyle" runat="server" Text='<%#Eval("Styleno") %>' CssClass="headerCssStr"></asp:Label>
                                                <%-- </ItemTemplate>
                                            </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Key Number" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="60px" Visible="false">
                                            <itemtemplate>--%>
                                                <asp:Label ID="LblKey_Number" runat="server" CssClass="headerCssStr" Text='<%#Eval("Key_number") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="130px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblItem" runat="server" CssClass="headerCssStr" Text='<%#Eval("Item") %>'></asp:Label>
                                                <asp:HiddenField ID="HFabID" runat="server" Value='<%#Eval("Fabric") %>' />
                                                <asp:HiddenField ID="HPrint" runat="server" Value='<%#Eval("Print") %>' />
                                                <asp:HiddenField ID="HColour" runat="server" Value='<%#Eval("Colour") %>' />
                                                <asp:HiddenField ID="HQuality" runat="server" Value='<%#Eval("Quality") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Process" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblProcess" runat="server" CssClass="headerCssStr" Text='<%#Eval("Process") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Order Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblOrderQty" runat="server" CssClass="headerCssStr" Text='<%#Eval("OrderQty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Avg." HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblAvg" runat="server" CssClass="headerCssStr" Text='<%#Eval("Avg_Rate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Required Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblReq_Qty" runat="server" CssClass="headerCssVal" Text='<%#Eval("Req_Qty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblUOM" runat="server" CssClass=" headerCssStr" Text='<%#Eval("UOM") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="%" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblAllowedPer" runat="server" CssClass="headerCssVal" Text='<%#Eval("AllowedPer") %>'></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblExtraAllowedQty" runat="server" CssClass="headerCssVal" Text="0"></asp:Label>

                                                <asp:Label ID="LblTotalReq_QtyFirst" runat="server" CssClass="headerCssVal" Text="0" Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="%" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px" HeaderStyle-ForeColor="Red" HeaderStyle-HorizontalAlign="Right">
                                            <ItemStyle HorizontalAlign="Center" />
                                            <ItemTemplate>
                                                <asp:Label ID="LblExtraper" runat="server" CssClass="headerCssVal" Text='<%#Eval("RequiredPer") %>' ForeColor="Red" Visible="false"></asp:Label>
                                                <asp:TextBox ID="txtExtraPer" runat="server" Text='<%#Eval("RequiredPer") %>' CssClass="NumericText" onkeypress="return restrictInput(this, event, integerOnly);" Enabled="false"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px" HeaderStyle-ForeColor="Red"
                                            HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblExtraReqAboveAllowed" runat="server" CssClass="headerCssVal" Text="0" ForeColor="Red"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Approx Rate" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px" HeaderStyle-ForeColor="Red"
                                            HeaderStyle-HorizontalAlign="Right">
                                            <ItemStyle HorizontalAlign="Center" />
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_BudRate" runat="server" CssClass="headerCssVal" Text='<%#Eval("Bud_Rate") %>' Visible="false"></asp:Label>
                                                <asp:TextBox ID="Txt_BudRate" runat="server" Text='<%#Eval("Bud_Rate") %>' Width="20px" CssClass="NumericText" onkeypress="return restrictInput(this, event, integerOnly);" Enabled="false"></asp:TextBox>

                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Approx Values" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-ForeColor="Red"
                                            HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblApproxValue" runat="server" CssClass="headerCssVal" ForeColor="Red"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="Sample Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="45px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblSampQty" runat="server" CssClass="headerCssVal" Text='<%#Eval("Sample_Qty") %>'></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Already Made" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="45px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblAlreadyMade" runat="server" CssClass="headerCssVal" Text='<%#Eval("AlreadyMade") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Current" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblTotalReq_Qty" runat="server" CssClass="headerCssVal" Text='<%#Eval("Total_Qty") %>'></asp:Label>

                                                <asp:Label ID="LblFRequired" runat="server" CssClass="headerCssVal" Text='<%#Eval("FinalRequired") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblTotalAlreadyMadePlusCurrent" runat="server" CssClass="headerCssVal" Text="0"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Reason" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="Lllreason" runat="server" CssClass="headerCssStr" Text='<%#Eval("Reason") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblRemarks" runat="server" CssClass="headerCssStr" Text='<%#Eval("Remark") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Select" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" Visible="false">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:ImageButton ID="ImgFabReq" runat="server" Width="20px" OnClick="ImgFabReq_Click" ImageUrl="~/ExportOrder/Approval/Image/Blank.jpg" />
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Approval Remarks" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="120px">
                                            <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Width="120px" Height="40px" CssClass="CharText" Text='<%#Eval("Approval_Remark") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Approval Remarks" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemStyle HorizontalAlign="Center" />
                                            <ItemTemplate>

                                                <telerik:GridHTMLEditorColumnEditor ID="GridHTMLEditorColumnEditor1" runat="server"></telerik:GridHTMLEditorColumnEditor>


                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </td>

                        </tr>
                        <tr>
                            <td style="font-size: 13px; font-family: Calibri; float: right; font-weight: bold">
                                <asp:Button ID="BtnApproveFabReq" runat="server" Text="Approve" OnClick="BtnApproveFabReq_Click" CssClass="Btn" />
                            </td>

                        </tr>
                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td>
                <div id="DivAccReq" runat="server">
                    <table>
                        <tr>
                            <td>
                                <asp:GridView ID="GrdAccRequision" runat="server" AutoGenerateColumns="false" AllowPaging="true" CssClass="gridborder" OnPageIndexChanging="GrdAccRequision_PageIndexChanging" OnRowDataBound="GrdAccRequision_RowDataBound" OnRowCreated="GrdAccRequision_RowCreated" Width="100%">
                                    <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="8" Mode="NumericFirstLast" />
                                    <PagerStyle CssClass="cssPager" />

                                    <Columns>
                                        <asp:TemplateField HeaderText="Select" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_Row" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Req No.<br>Req Date" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblReq_No" runat="server" Text='<%#Eval("Req_no") %>' CssClass="headerCssStr"></asp:Label><br />
                                                <asp:Label ID="LblReq_Date" runat="server" Text='<%#Eval("req_date") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%-- <asp:TemplateField HeaderText="Req Date" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="80px" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="LblReq_Date2" runat="server" Text='<%#Eval("req_date") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Buyer" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="60px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblBuyer" runat="server" Text='<%#Eval("BuyerName") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Style" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="60px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblStyleNo" runat="server" Text='<%#Eval("Styleno") %>' CssClass="headerCssStr"></asp:Label>

                                                <asp:Label ID="LblKey_Number" runat="server" CssClass="headerCssStr" Text='<%#Eval("Key_number") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="135px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblItem" runat="server" CssClass="headerCssStr" Text='<%#Eval("Item") %>'></asp:Label>
                                                <asp:HiddenField ID="HAccID" runat="server" Value='<%#Eval("accessory") %>' />
                                                <asp:HiddenField ID="HType" runat="server" Value='<%#Eval("Type") %>' />
                                                <asp:HiddenField ID="HSize" runat="server" Value='<%#Eval("Size") %>' />
                                                <asp:HiddenField ID="Hcolour" runat="server" Value='<%#Eval("colour") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Process" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblProcess" runat="server" CssClass="headerCssStr" Text='<%#Eval("Process") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Order Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblOrderQty" runat="server" CssClass="headerCssStr" Text='<%#Eval("OrderQty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Avg." HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblAvg" runat="server" CssClass="headerCssStr" Text='<%#Eval("Avg_Rate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Required Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblreqQty" runat="server" CssClass="headerCssVal" Text='<%#Eval("Req_Qty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblUOM" runat="server" CssClass=" headerCssStr" Text='<%#Eval("UOM") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="%" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblAllowed" runat="server" CssClass="headerCssVal" Text='<%#Eval("AllowedPer") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblExtraAllowedQty" runat="server" CssClass="headerCssVal" Text="0"></asp:Label>

                                                <asp:Label ID="LblTotalReq_QtyFirst" runat="server" CssClass="headerCssVal" Text="0" Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="%" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px" HeaderStyle-ForeColor="Red" HeaderStyle-HorizontalAlign="Right">
                                            <ItemStyle HorizontalAlign="Center" />
                                            <ItemTemplate>
                                                <asp:Label ID="LblExtraper" runat="server" CssClass="headerCssVal" Text='<%#Eval("RequiredPer") %>' ForeColor="Red" Visible="false"></asp:Label>
                                                <asp:TextBox ID="txtExtraPer" runat="server" CssClass="NumericText" Text='<%#Eval("RequiredPer") %>' onkeypress="return restrictInput(this, event, integerOnly);" Enabled="false"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px" HeaderStyle-ForeColor="Red" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblExtraReqAboveAllowed" runat="server" CssClass="headerCssVal" Text="0" ForeColor="Red"></asp:Label>

                                                <asp:Label ID="LblFinalReq" runat="server" CssClass="headerCssVal" Text='<%#Eval("FinalRequired") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Approve Rate" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px" HeaderStyle-ForeColor="Red" HeaderStyle-HorizontalAlign="Right">
                                            <ItemStyle HorizontalAlign="Center" />
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_BudRate" runat="server" CssClass="headerCssVal" Text='<%#Eval("Bud_Rate") %>' Visible="false"></asp:Label>
                                                <asp:TextBox ID="txtAppRate" runat="server" CssClass="NumericText" Text='<%#Eval("Bud_Rate") %>' onkeypress="return restrictInput(this, event, integerOnly);" Enabled="true"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Approve Value" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="40px" HeaderStyle-ForeColor="Red" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblAppValue" runat="server" CssClass="headerCssVal" ForeColor="Red"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sample Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="45px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblSamplQty" runat="server" CssClass="headerCssVal" Text='<%#Eval("Sample_Qty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Already Made" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="45px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblAlreadyMade" runat="server" CssClass="headerCssVal" Text='<%#Eval("AlreadyMade") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Current" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblTotReqQty" runat="server" CssClass="headerCssVal" Text='<%#Eval("Total_Qty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblTotalAlreadyMadePlusCurrent" runat="server" CssClass="headerCssVal" Text="0"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Reason" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblReason" runat="server" CssClass="headerCssStr" Text='<%#Eval("Reason") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblRemarks" runat="server" CssClass="headerCssStr" Text='<%#Eval("Remark") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Select" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" Visible="false">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:ImageButton ID="ImgAccreq" runat="server" Width="20px" OnClick="ImgFabReq_Click" ImageUrl="~/ExportOrder/Approval/Image/Blank.jpg" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Approval Remarks" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemStyle HorizontalAlign="Center" />
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Text='<%#Eval("Approval_Remark") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Approval Remarks" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemStyle HorizontalAlign="Center" />
                                            <ItemTemplate>
                                                <telerik:GridHTMLEditorColumnEditor ID="GridHTMLEditorColumnEditor1" runat="server"></telerik:GridHTMLEditorColumnEditor>


                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </td>

                        </tr>
                        <tr>
                            <td style="font-size: 13px; font-family: Calibri; float: right; font-weight: bold">
                                <asp:Button ID="BtnAccreqApproval" runat="server" Text="Approve" OnClick="BtnAccreqApproval_Click" Style="height: 26px" CssClass="Btn" />

                            </td>

                        </tr>
                    </table>
                </div>

                <div id="DivAccReqBudget" runat="server">
                    <table>
                        <tr>
                            <td>
                                <asp:GridView ID="GrdAccReq_Budget" runat="server" AutoGenerateColumns="false" AllowPaging="true" CssClass="gridborder" OnPageIndexChanging="GrdAccReq_Budget_PageIndexChanging" OnRowDataBound="GrdAccReq_Budget_RowDataBound" OnRowCreated="GrdAccReq_Budget_RowCreated" Width="1000px">
                                    <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="10" Mode="NumericFirstLast" />
                                    <PagerStyle CssClass="cssPager" />

                                    <Columns>
                                        <asp:TemplateField HeaderText="Select" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_Row" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Req No.<br>Req Date" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblReq_No" runat="server" Text='<%#Eval("Req_no") %>' CssClass="headerCssStr"></asp:Label><br />
                                                <asp:Label ID="LblReq_Date" runat="server" Text='<%#Eval("req_date") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Buyer" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="60px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblBuyer" runat="server" Text='<%#Eval("BuyerName") %>' CssClass="headerCssStr"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Style" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="60px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblStyleNo" runat="server" Text='<%#Eval("Styleno") %>' CssClass="headerCssStr"></asp:Label>

                                                <asp:Label ID="LblKey_Number" runat="server" CssClass="headerCssStr" Text='<%#Eval("Key_number") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="135px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblItem" runat="server" CssClass="headerCssStr" Text='<%#Eval("Item") %>'></asp:Label>
                                                <asp:HiddenField ID="HAccID" runat="server" Value='<%#Eval("accessory") %>' />
                                                <asp:HiddenField ID="HType" runat="server" Value='<%#Eval("Type") %>' />
                                                <asp:HiddenField ID="HSize" runat="server" Value='<%#Eval("Size") %>' />
                                                <asp:HiddenField ID="Hcolour" runat="server" Value='<%#Eval("colour") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Process" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblProcess" runat="server" CssClass="headerCssStr" Text='<%#Eval("Process") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Order Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblOrderQty" runat="server" CssClass="headerCssStr" Text='<%#Eval("OrderQty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Avg." HeaderStyle-CssClass="headerCss" HeaderStyle-Width="35px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblAvg" runat="server" CssClass="headerCssStr" Text='<%#Eval("Avg_Rate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Required Qty" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblreqQty" runat="server" CssClass="headerCssVal" Text='<%#Eval("Req_Qty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblUOM" runat="server" CssClass=" headerCssStr" Text='<%#Eval("UOM") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Already Made" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="45px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblAlreadyMade" runat="server" CssClass="headerCssVal" Text='<%#Eval("AlreadyMade") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Current" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblTotReqQty" runat="server" CssClass="headerCssVal" Text='<%#Eval("Total_Qty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblTotalAlreadyMadePlusCurrent" runat="server" CssClass="headerCssVal" Text='<%#Eval("Total_Qty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Rate" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblBudRate" runat="server" CssClass="headerCssVal" Text='<%#Eval("BudRate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Amount" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblBudAmount" runat="server" CssClass="headerCssVal" Text='<%#Eval("BudAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Prescribed Limit" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="30px" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="LblPrescribed" runat="server" CssClass="headerCssVal" Text='<%#Eval("Max_Value") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField HeaderText="Reason" Visible="false" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="50px" >
                                            <ItemTemplate>
                                                <asp:Label ID="LblReason" runat="server" CssClass="headerCssStr" Text='<%#Eval("Reason") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Approval Remarks" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="100px">
                                            <ItemStyle HorizontalAlign="Center" />
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Text='<%#Eval("Approval_Remark") %>' Style="resize: none"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Upload" HeaderStyle-CssClass="headerCss" HeaderStyle-Width="65px">
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <ItemTemplate>
                                                <asp:FileUpload ID="ImgUploadBud" runat="server" Width="65px" CssClass="fileUpload" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                    

                                    </Columns>
                                </asp:GridView>
                            </td>

                        </tr>
                        <tr>
                            <td style="font-size: 13px; font-family: Calibri; float: right; font-weight: bold">
                                <asp:Button ID="Button1" runat="server" Text="Approve" OnClick="BtnAccreqApproval_Click" Style="height: 26px" CssClass="Btn" />

                            </td>

                        </tr>
                    </table>
                </div>
            </td>
        </tr>

    </table>
</asp:Content>

