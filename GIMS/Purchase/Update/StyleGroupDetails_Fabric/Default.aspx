<%@ Page Language="C#" AutoEventWireup="true" Inherits="Purchase_Update_StyleGroupDetailFabric_Default" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" Codebehind="Default.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Richa Group</title>
    <link href="css/main.css" rel="stylesheet" type="text/css" />

    <telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
        <script type="text/javascript">
            function CloseAndRebind(args) {
                //alert(GetRadWindow());
                GetRadWindow().BrowserWindow.refreshGrid(args);
                GetRadWindow().close();
            }
            function CloseAndRebindFab(args) {
                //alert(GetRadWindow());
                GetRadWindow().BrowserWindow.refreshGridFab(args);
                GetRadWindow().close();
            }

            function GetRadWindow() {
                var oWindow = null;
                if (window.radWindow) oWindow = window.radWindow; //Will work in Moz in all cases, including clasic dialog
                else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow; //IE (and Moz as well)

                return oWindow;
            }

            function CancelEdit() {
                GetRadWindow().close();
            }
            function Popup(sender, args) {
                sender.Owner.showPopup();
            }
        </script>
    </telerik:RadCodeBlock>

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
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }

        .BorderStyle2 {
            /*background-color: #FFFFFF;
            width: 750px;
            height: 650px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            position: absolute;
            z-index: 2147483647 !important;
            overflow: hidden;
            text-align: center;
            top: 30%;
            left: 25%;
            padding-left: 20px;*/
            background-color: #FFFFFF;
            width: 750px;
            height: 650px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            padding: 0;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.8;
        }


        .loading {
            background-color: #eeeefd;
            height: 100%;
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
    </style>

    <telerik:RadCodeBlock runat="server" ID="CodeBlock1">
        <script language="javascript" type="text/javascript">

            function Popup(sender, args) {
                sender.Owner.showPopup();
            }

            function CheckValidDataFab(sender, args) {
                var count = 0;
                var tot = document.getElementById('<%=hdn12345.ClientID%>').value;
                for (var i = 0; i < parseInt(tot) ; i++) {

                    var objChk = document.getElementById(arrChk[i]);
                    var objRemark = document.getElementById(arrRemark[i]);
                    var objRevisedDt = document.getElementById(arrRevisedDt[i]);
                    var objExpectedDt = document.getElementById(arrExpectedOn[i]);

                    var objStartDt = document.getElementById(arrOstart[i]);
                    var objEndDt = document.getElementById(arrOend[i]);

                    var RevDt = objRevisedDt.value;
                    var ExpDt = objExpectedDt.value;

                    var startDt = objStartDt.value;
                    var endDt = objEndDt.value;

                    if (objChk.checked) {
                        count = count + 1;



                        if (objRemark.value == "" && (objRevisedDt.value != "" || objExpectedDt.value != "")) {
                            if (objExpectedDt.value == "") {

                                alert('Enter Revised Start Date');
                                objExpectedDt.focus();
                                args.IsValid = false;
                                CheckAllMandatory = "false";
                                break;
                            }


                            else if (objRevisedDt.value == "") {

                                alert('Enter Revised End Date');
                                objRevisedDt.focus();
                                args.IsValid = false;
                                CheckAllMandatory = "false";
                                break;
                            }
                            else if (objRemark.value == "") {
                                alert('Enter Del Date Comment.');
                                objRemark.focus();
                                args.IsValid = false;
                                CheckAllMandatory = "false";
                                break;
                            }
                            else
                                if ((Date.parse(startDt)) >= (Date.parse(ExpDt))) {
                                    alert('Revised Start Date must be greater than Start Date!!');
                                    args.IsValid = false;
                                    CheckAllMandatory = "false";
                                    break;
                                }

                                else if ((Date.parse(endDt)) >= (Date.parse(RevDt))) {
                                    alert('Revised End Date must be greater than End Date!!');
                                    args.IsValid = false;
                                    CheckAllMandatory = "false";
                                    break;
                                }


                                else {

                                    if ((Date.parse(ExpDt)) >= (Date.parse(RevDt))) {
                                        alert('Revised End Date must be greater than Revised Start Date!!');
                                        args.IsValid = false;
                                        CheckAllMandatory = "false";
                                        break;
                                    }
                                    else {
                                        CheckAllMandatory = "true";
                                    }
                                }
                        }
                    }

                }

                if (count == 0) {

                    alert("Select Rows For PO Date Revision");
                    CheckAllMandatory = "false";
                    args.IsValid = false;
                }

            }




            function checkValues(sender, args) {
                var objCheckbox = document.getElementById(arrChkHead[0]);
                if (objCheckbox.checked) {
                    for (var i = 0; i < arrChk.length; i++) {

                        var objChk = document.getElementById(arrChk[i]);
                        objChk.checked = true;
                    }
                }
                else {
                    for (var i = 0; i < arrChk.length; i++) {
                        var objChk = document.getElementById(arrChk[i]);
                        objChk.checked = false;
                    }
                }
            }


            function checkValuesFab(sender, args) {
                var objCheckbox = document.getElementById(arrChkHead[0]);
                if (objCheckbox.checked) {
                    for (var i = 0; i < arrChk.length; i++) {

                        var objChk = document.getElementById(arrChk[i]);
                        objChk.checked = true;
                    }
                }
                else {
                    for (var i = 0; i < arrChk.length; i++) {
                        var objChk = document.getElementById(arrChk[i]);
                        objChk.checked = false;
                    }
                }
            }






            function onlyNumbers(event) {
                var charCode = (event.which) ? event.which : event.keyCode
                if (charCode > 31 && (charCode < 36 || charCode > 57)) {
                    return false;
                }

                return true;
            }

            function Chk_SelectAcc(rowindex) {
                var masterTable = $find("<%= GV_PODateReviseFab.ClientID %>").get_masterTableView();
                masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;

            }

        </script>

    </telerik:RadCodeBlock>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <div>
            <asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="10"
                runat="server" AssociatedUpdatePanelID="update2">
                <ProgressTemplate>
                    <div class="divWaiting">

                        <asp:Image ID="imgWait" runat="server"
                            ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>

            <asp:UpdatePanel runat="server" ID="update2">
                <Triggers>
                </Triggers>
                <ContentTemplate>
                    <asp:HiddenField runat="server" ID="hdn12345" />
                    <table width="990" border="0" cellspacing="0" cellpadding="0" align="center">
                        <tr>
                            <td>
                                <%--  <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
                                </telerik:RadScriptManager>--%>
                            </td>
                        </tr>

                        <tr>
                            <td>
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="validRevise"
                                    ShowMessageBox="True" ShowSummary="False" />

                                <tr>
                                    <td>
                                        <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_PODateReviseFab"
                                            runat="server" GridLines="None" Width="1200px"
                                            Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"
                                            AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                                            AllowPaging="false" OnNeedDataSource="GV_PODateReviseFab_NeedDataSource"
                                            AllowFilteringByColumn="True" AllowCustomPaging="true" OnItemDataBound="GV_PODateReviseFab_ItemDataBound" OnItemCommand="GV_PODateReviseFab_ItemCommand">
                                            <PagerStyle Mode="NextPrevAndNumeric" />
                                            <HeaderContextMenu EnableTheming="True">
                                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                            </HeaderContextMenu>

                                            <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                                                <CommandItemTemplate>
                                                    <div>
                                                        <asp:Button ID="BTN_ReviseFab" runat="server" Text="Revise" Width="78px" padding="6px 10px" Font-Size="10px"
                                                            OnClick="BTN_ReviseFab_Click" ValidationGroup="ValidSaveFab" />

                                                    </div>
                                                </CommandItemTemplate>
                                                <RowIndicatorColumn>
                                                    <HeaderStyle Width="20px"></HeaderStyle>
                                                </RowIndicatorColumn>

                                                <ExpandCollapseColumn>
                                                    <HeaderStyle Width="20px"></HeaderStyle>
                                                </ExpandCollapseColumn>
                                                <Columns>
                                                    <telerik:GridTemplateColumn SortExpression="Select" UniqueName="Select"
                                                        EditFormColumnIndex="1" AllowFiltering="false">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="CHK_Select" runat="server" Checked="true" />
                                                            <asp:HiddenField ID="HD_Expon" runat="server" Value='<%# Eval("deldate") %>' />
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer" Visible="false">
                                                       
                                                    </telerik:GridBoundColumn>
                                                    <%--    <telerik:GridBoundColumn UniqueName="FabricID" HeaderText="FabricID" DataField="FabricID" AllowFiltering="false" Visible ="false" > 
       </telerik:GridBoundColumn>--%>
                                                    <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo" FilterControlWidth="45px">
                                                      
                                                    </telerik:GridBoundColumn>

                                                    <telerik:GridBoundColumn UniqueName="FIRST_DELIVERY_DATE" HeaderText="Garment Delivery Date" DataField="FIRST_DELIVERY_DATE2" FilterControlWidth="45px">
                                                       
                                                    </telerik:GridBoundColumn>

                                                    <telerik:GridBoundColumn UniqueName="po_no" HeaderText="PO NO" DataField="po_no" FilterControlWidth="45px" Visible="false">
                                                       
                                                    </telerik:GridBoundColumn>

                                                    <telerik:GridBoundColumn UniqueName="vendor" HeaderText="Vendor" DataField="vendor" FilterControlWidth="60px" Visible="false">
                                                       
                                                    </telerik:GridBoundColumn>


                                                    <telerik:GridBoundColumn UniqueName="Req_No" HeaderText="Req_No" DataField="Req_No" FilterControlWidth="40px">
                                                       
                                                    </telerik:GridBoundColumn>

                                                    <telerik:GridBoundColumn UniqueName="Req_Date" HeaderText="Req_Date" DataField="Req_Date2" FilterControlWidth="40px">
                                                         
                                                    </telerik:GridBoundColumn>

                                                    <telerik:GridBoundColumn UniqueName="Merchandiser" HeaderText="Merchandiser" DataField="Merchandiser" FilterControlWidth="40px">
                                                         
                                                    </telerik:GridBoundColumn>

                                                    <telerik:GridBoundColumn UniqueName="Item1" HeaderText="Item" DataField="Item" AllowFiltering="false">
 
                                                    </telerik:GridBoundColumn>

                                                    <telerik:GridBoundColumn UniqueName="Process" HeaderText="Process" DataField="Process" AllowFiltering="false">
 
                                                    </telerik:GridBoundColumn>

                                                    <telerik:GridTemplateColumn HeaderText="Is Approx Rate"
                                                        EditFormColumnIndex="1" AllowFiltering="false" SortExpression="Rate" ItemStyle-HorizontalAlign="Right"
                                                        HeaderStyle-HorizontalAlign="Center">
                                                        <HeaderStyle Wrap="true" />
                                                       
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_IsApproxRate" runat="server" Text='<%# Eval("Approx") %>' Visible="false"></asp:Label>
                                                            <asp:DropDownList ID="dd_RateCheck" runat="server">
                                                                <asp:ListItem Value="1" Text="Y"></asp:ListItem>
                                                                <asp:ListItem Value="0" Text="N"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="Rate"
                                                        EditFormColumnIndex="1" AllowFiltering="false" SortExpression="Rate" ItemStyle-HorizontalAlign="Right"
                                                        HeaderStyle-HorizontalAlign="Right">
                                                        <HeaderStyle Wrap="true" />

                                                       
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="TxtRate" runat="server" MaxLength="5" Width="30px" Style="text-align: right" Text='<%# Eval("Rate") %>' onkeypress="return onlyNumbers(event)" Font-Names="Calibri"></asp:TextBox>
                                                            <br />
                                                            <asp:Label ID="lbl_Currency" runat="server" Text='<%# Eval("Currency") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridTemplateColumn HeaderText="Ord"
                                                        EditFormColumnIndex="1" AllowFiltering="false">
                                                        <HeaderStyle Wrap="true" />
                                                        <ItemStyle  HorizontalAlign="Right" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="LblOrdQty" runat="server" Text='<%# Eval("Ordered_qty") %>'></asp:Label>
                                                            <asp:Label ID="LblUOM" runat="server" Text='<%# Eval("UOM") %>'></asp:Label>
                                                            <asp:Label ID="lbl_Rate" runat="server" Text='<%# Eval("Rate") %>' Visible="false"></asp:Label>
                                                            <asp:Label ID="lbl_balance_qty" runat="server" Text='<%# Eval("balance_qty") %>' Visible="false"></asp:Label>
                                                            <asp:Label ID="lbl_buyer" runat="server" Text='<%# Eval("buyer") %>' Visible="false"></asp:Label>
                                                            <asp:Label ID="lbl_po_no" runat="server" Text='<%# Eval("po_no") %>' Visible="false"></asp:Label>
                                                            <asp:Label ID="lbl_Item" runat="server" Text='<%# Eval("Item") %>' Visible="false"></asp:Label>
                                                            <asp:Label ID="lbl_styleNo" runat="server" Text='<%# Eval("styleNo") %>' Visible="false"></asp:Label>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                         <telerik:GridTemplateColumn HeaderText="Rec"
                                                        EditFormColumnIndex="1" AllowFiltering="false">
                                                        <HeaderStyle Wrap="true" />
                                                        <ItemStyle  HorizontalAlign="Right" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="LblTotrecvd_qty" runat="server" Text='<%# Eval("Totrecvd_qty") %>'></asp:Label>
                                                           
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                   


                                                   
                                                    <%-- ************************* --%>
                                                    <telerik:GridBoundColumn UniqueName="balance_qty" HeaderText="Bal" DataField="balance_qty" AllowFiltering="false" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                                                       
                                                    </telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn UniqueName="DaysDelayed" HeaderText="Days Del." DataField="DaysDelayed" AllowFiltering="false" Visible="false">
                                                        <ItemStyle HorizontalAlign="Center" Width="6%" />
                                                    </telerik:GridBoundColumn>


                                                    <telerik:GridTemplateColumn HeaderText="Supplier StartDt/ Rev.StartDt"
                                                        EditFormColumnIndex="1" AllowFiltering="false" SortExpression="deldate">
                                                        <HeaderStyle Wrap="true" />
                                                       
                                                        <ItemTemplate>

                                                            <asp:Label ID="lbl_StartDt" runat="server" Text='<%# Eval("delDateStr") %>'></asp:Label>
                                                            / 
                                                       <telerik:RadDatePicker ID="DP_RevStartDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
                                                           <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_RevStartDt" runat="server" DisplayDateFormat="dd-MM-yyyy" />
                                                       </telerik:RadDatePicker>
                                                            <asp:Label ID="lbl_DP_RevStartDate" runat="server" Text='<%# Eval("Rev_Del_Date") %>' Visible="false"></asp:Label>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridTemplateColumn HeaderText="Supplier EndDt/ Rev.EndDt"
                                                        EditFormColumnIndex="1" AllowFiltering="false" SortExpression="NuDel_Date">
                                                        <HeaderStyle Wrap="true" />
                                                        
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_EndDt" runat="server" Text='<%# Eval("Nu_delDateStr") %>'></asp:Label>
                                                            /
           <telerik:RadDatePicker ID="DP_ReviseDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
               <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_ReviseDt" runat="server" DisplayDateFormat="dd-MM-yyyy" />
           </telerik:RadDatePicker>
                                                            <asp:Label ID="lbl_DP_ReviseDate" runat="server" Text='<%# Eval("Rev_NuDel_Date") %>' Visible="false"></asp:Label>
                                                            <asp:HiddenField ID="HD_Expon2" runat="server" Value='<%# Eval("deldate") %>' />
                                                            <asp:HiddenField ID="HD_EndOn" runat="server" Value='<%# Eval("NuDel_Date") %>' />
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridTemplateColumn AllowFiltering="false" UniqueName="PoDateRevisionRemarks">
                                                        <HeaderTemplate>
                                                            Del. Date Comment 
                                                        </HeaderTemplate>
                                                        <ItemStyle Width="6%" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_DelDateCmnt" runat="server" Text='<%# ((Eval("PoDateRevisionRemarks").ToString().Trim()=="")?"Edit":"View") %>' ForeColor='<%# ((Eval("PoDateRevisionRemarks").ToString().Trim()=="")?System.Drawing.Color.Blue:System.Drawing.Color.Black) %>' ToolTip='<%# Eval("PoDateRevisionRemarks") %>'></asp:Label>
                                                            <asp:ModalPopupExtender ID="ModalPopup_DelDateCmnt" runat="server" BackgroundCssClass="modalBackground" PopupControlID="Panel_DelDateComnt"
                                                                TargetControlID="lbl_DelDateCmnt" CancelControlID="imgbtn_CloseDelDateCmnt">
                                                            </asp:ModalPopupExtender>

                                                            <asp:Panel ID="Panel_DelDateComnt" runat="server" CssClass="BorderStyle2" ScrollBars="Auto" Height="260px" Width="280px" Style="display: none">

                                                                <span style="padding-right: 15px; float: right">
                                                                    <asp:ImageButton ID="imgbtn_CloseDelDateCmnt" runat="server" Width="15px" Height="20px" ImageUrl="~/Purchase/images/ClosebuttonImage.jpg" AlternateText="Close" /></span>
                                                                <br />


                                                                <span style="font-size: 15px; font-weight: bold; padding-left: 8px; float: left">Del. Date Comment</span>
                                                                <br />
                                                                <span style="padding-left: 8px; float: left">
                                                                    <telerik:RadTextBox ID="tbRemarks" runat="server" Skin="Office2007" Width="260" Height="210" Font-Size="13px" Text='<%# Eval("PoDateRevisionRemarks") %>' TextMode="MultiLine">
                                                                    </telerik:RadTextBox></span>

                                                                <br />
                                                            </asp:Panel>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>




                                                    <telerik:GridTemplateColumn AllowFiltering="false" UniqueName="Remark2">
                                                        <HeaderTemplate>
                                                            Remarks 
                                                        </HeaderTemplate>
                                                        <ItemStyle Width="6%" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lbl_Remark2" runat="server" Text='<%# ((Eval("Remark2").ToString().Trim()=="")?"Edit":"View") %>' ForeColor='<%# ((Eval("Remark2").ToString().Trim()=="")?System.Drawing.Color.Blue:System.Drawing.Color.Black) %>' ToolTip='<%# Eval("Remark2") %>'></asp:Label>
                                                            <asp:ModalPopupExtender ID="ModalPopup_Remark2" runat="server" BackgroundCssClass="modalBackground" PopupControlID="Panel_Remark2"
                                                                TargetControlID="lbl_Remark2" CancelControlID="imgbtn_CloseRemark2">
                                                            </asp:ModalPopupExtender>

                                                            <asp:Panel ID="Panel_Remark2" runat="server" CssClass="BorderStyle2" ScrollBars="Auto" Height="260px" Width="280px" Style="display: none">

                                                                <span style="padding-right: 15px; float: right">
                                                                    <asp:ImageButton ID="imgbtn_CloseRemark2" runat="server" Width="15px" Height="20px" ImageUrl="~/Purchase/images/ClosebuttonImage.jpg"  AlternateText="Close"  /></span>
                                                                <br />

                                                                <span style="font-size: 15px; font-weight: bold; padding-left: 8px; float: left">Remarks</span>
                                                                <br />
                                                                <span style="padding-left: 8px; float: left">
                                                                    <telerik:RadTextBox ID="tbRemarks2" runat="server" Skin="Office2007" Width="260" Height="210" Font-Size="11px" Text='<%# Eval("Remark2") %>' TextMode="MultiLine">
                                                                    </telerik:RadTextBox>

                                                                    <br />
                                                            </asp:Panel>

                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>
                                                    <telerik:GridTemplateColumn HeaderText="Fabric- Flow." AllowFiltering="false">
                                                        <ItemStyle Width="20px" />
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="IMGFabFlow" runat="server" ImageUrl="~/Purchase/images/arrow.png" CommandName="IMG_Fabric" Width="26" Height="25" />
                                                            <asp:HiddenField ID="HKey_Number" runat="server" Value='<%# Eval("Key_Number") %>' />
                                                            <asp:HiddenField ID="HItemID" runat="server" Value='<%# Eval("ItemID") %>' />
                                                            <asp:HiddenField ID="HPrintID" runat="server" Value='<%# Eval("PrintID") %>' />
                                                            <asp:HiddenField ID="HColorID" runat="server" Value='<%# Eval("ColorID") %>' />
                                                            <asp:HiddenField ID="HQualityID" runat="server" Value='<%# Eval("QualityID") %>' />
                                                            <asp:HiddenField ID="HBuyerID" runat="server" Value='<%# Eval("BuyerID") %>' />
                                                            <asp:HiddenField ID="HStyleID" runat="server" Value='<%# Eval("StyleID") %>' />
                                                            <asp:HiddenField ID="HUOM" runat="server" Value='<%# Eval("Punitid") %>' />
                                                            <asp:HiddenField ID="HCompCode" runat="server" Value='<%# Eval("CompCode") %>' />
                                                            <asp:HiddenField ID="HProcess" runat="server" Value='<%# Eval("process") %>' />
                                                            <asp:HiddenField ID="HProcessWF" runat="server" Value='<%# Eval("processwf") %>' />
                                                            <asp:HiddenField ID="HPO_Date" runat="server" Value='<%# Eval("Po_Date") %>' />
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>


                                                </Columns>

                                            </MasterTableView>

                                        </telerik:RadGrid>
                                    </td>
                                </tr>
                        </tr>
                        <tr>
                            <td>


                                <telerik:RadWindowManager ID="RadWindowManager4" runat="server" Modal="True">
                                    <Windows>
                                        <telerik:RadWindow ID="RadWindow4" runat="server" Height="600px" NavigateUrl="~/Purchase/Update/BreakupPage_Fabric/BreakupPage.aspx" Skin="Office2007" Top="100px" VisibleOnPageLoad="false" VisibleStatusbar="false" Width="500px">
                                        </telerik:RadWindow>
                                    </Windows>
                                </telerik:RadWindowManager>
                            </td>
                            <tr>
                                <td>
                                    <asp:CustomValidator ID="custValidFab" runat="server" ClientValidationFunction="CheckValidDataFab" Display="None" ValidationGroup="ValidSaveFab"></asp:CustomValidator>
                                    <asp:CustomValidator ID="custValidFabClose" runat="server" ClientValidationFunction="CheckValidDataFabClose" Display="None" ValidationGroup="ValidSaveFabClose"></asp:CustomValidator>
                                    <asp:CustomValidator ID="CustomValidator2" runat="server" ClientValidationFunction="CheckValidDataFab" Display="None" ValidationGroup="ValidSaveFab"></asp:CustomValidator>
                                    <asp:CustomValidator ID="CustomValidator4" runat="server" ClientValidationFunction="CheckValidDataFabClose" Display="None" ValidationGroup="ValidSaveFabClose"></asp:CustomValidator>
                                </td>
                            </tr>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
