<%@ Control Language="C#" AutoEventWireup="True" CodeFile ="Order_Size_Break_Up_UC.ascx.cs" Inherits="ExportOrder_Controls_Order_Size_Break_Up_UC" %>
<%--<link rel="stylesheet" type="text/css" href="http://192.168.41.4:89/TandAapproval/css/WebResource_006.css" />--%>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="../../Global_Control/BuyerOrderHeader.ascx" TagName="buyer_header" TagPrefix="uc3" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>


<link href="../../../css/SizeBreakupNormal.css" rel="stylesheet" />

<%--<link href="../../../css/SizeBreakup1280.css" rel="stylesheet" media="only screen and (max-width: 1280px)" />
<link href="../../../css/SizeBreakup1024.css" rel="stylesheet" media="only screen and (max-width: 1024px)" />--%>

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
</style>


<script language="JavaScript" type="text/javascript">

    function ConfirmOnDelete() {

        var lblProdCheck = document.getElementById('<%=lblProdCheck.ClientID%>');
        var lblPermission = document.getElementById('<%=lblPermission.ClientID%>');

        if (lblProdCheck.value == "1") {

            if (lblPermission.value == "1") {
                if (confirm("Production Docket Already Created Want to continuee.. ") == true)
                    return true;
                else
                    return false;
            }
            else {
                alert("Production Docket Already Created");
                return false;
            }
        }

        return true;
    }
    
    function checkMaxPrice(control, index) {
        var Label1;
        if (index == 1) {
            Label1 = document.getElementById('<%=Label1.ClientID%>');
        }
        else if (index == 2) {
            Label1 = document.getElementById('<%=Label2.ClientID%>');
        }
        else if (index == 3) {
            Label1 = document.getElementById('<%=Label3.ClientID%>');
        }
        else if (index == 4) {
            Label1 = document.getElementById('<%=Label4.ClientID%>');
        }
        else if (index == 5) {
            Label1 = document.getElementById('<%=Label5.ClientID%>');
        }
        else if (index == 6) {
            Label1 = document.getElementById('<%=Label6.ClientID%>');
        }
        else if (index == 7) {
            Label1 = document.getElementById('<%=Label7.ClientID%>');
        }
        else if (index == 8) {
            Label1 = document.getElementById('<%=Label8.ClientID%>');
        }
        else if (index == 9) {
            Label1 = document.getElementById('<%=Label9.ClientID%>');
        }
        else if (index == 10) {
            Label1 = document.getElementById('<%=Label10.ClientID%>');
        }
        else if (index == 11) {
            Label1 = document.getElementById('<%=Label11.ClientID%>');
        }
        else if (index == 12) {
            Label1 = document.getElementById('<%=Label12.ClientID%>');
        }
        else if (index == 13) {
            Label1 = document.getElementById('<%=Label13.ClientID%>');
        }
        else if (index == 14) {
            Label1 = document.getElementById('<%=Label14.ClientID%>');
        }
        else if (index == 15) {
            Label1 = document.getElementById('<%=Label15.ClientID%>');
        }
    if (Label1.innerHTML != "0" && parseInt(Label1.innerHTML) < parseInt(control.value)) {
        alert("Maximum  Existing Price of  Current Size is " + Label1.innerHTML);
    }
    control.focus();
}
</script>


<script type="text/javascript">
    $telerik.disposeElement = function (element) {
        if (typeof (Sys.WebForms) == "undefined")
            return;
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm && prm._destroyTree)
            prm._destroyTree(element);
        else if (Sys.Application.disposeElement)
            Sys.Application.disposeElement(element, true);
    };
    Telerik.Web.UI.RadComboBox.prototype._removeDropDown = function () {
        var slide = this.get_dropDownElement().parentNode;
        slide.parentNode.removeChild(slide);
        if (this._disposeChildElements)
            $telerik.disposeElement(slide);
        if (!$telerik.isSafari)
            slide.outerHTML = null;
        this._dropDownElement = null;
    };
</script>
<script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>

<script language="JavaScript" type="text/javascript">
    function Validation(index, id) {

        var masterTable = $find("<%=Grd_Order_Size_Break_Up.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var total_Quantity = row[index].findElement("hin_Quantityval");
        var txt_S1 = parseInt($("[id*=txt_s1]").val());
        var txt_S2 = parseInt($("[id*=txt_s2]").val());
        var txt_S3 = parseInt($("[id*=txt_s3]").val());
        var txt_S4 = parseInt($("[id*=txt_s4]").val());
        var txt_S5 = parseInt($("[id*=txt_s5]").val());
        var txt_S6 = parseInt($("[id*=txt_s6]").val());
        var txt_S7 = parseInt($("[id*=txt_s7]").val());
        var txt_S8 = parseInt($("[id*=txt_s8]").val());
        var txt_S9 = parseInt($("[id*=txt_s9]").val());
        var txt_S10 = parseInt($("[id*=txt_s10]").val());
        var txt_S11 = parseInt($("[id*=txt_s11]").val());
        var txt_S12 = parseInt($("[id*=txt_s12]").val());
        var txt_S13 = parseInt($("[id*=txt_s13]").val());
        var txt_S14 = parseInt($("[id*=txt_s14]").val());
        var txt_S15 = parseInt($("[id*=txt_s15]").val());
        var s1 = document.getElementById('<%=txt_s1.ClientID%>');
        var s2 = document.getElementById('<%=txt_s2.ClientID%>');
        var s3 = document.getElementById('<%=txt_s3.ClientID%>');
        var s4 = document.getElementById('<%=txt_s4.ClientID%>');
        var s5 = document.getElementById('<%=txt_s5.ClientID%>');
        var s6 = document.getElementById('<%=txt_s6.ClientID%>');
        var s7 = document.getElementById('<%=txt_s7.ClientID%>');
        var s8 = document.getElementById('<%=txt_s8.ClientID%>');
        var s9 = document.getElementById('<%=txt_s9.ClientID%>');
        var s10 = document.getElementById('<%=txt_s10.ClientID%>');
        var s11 = document.getElementById('<%=txt_s11.ClientID%>');
        var s12 = document.getElementById('<%=txt_s12.ClientID%>');
        var s13 = document.getElementById('<%=txt_s13.ClientID%>');
        var s14 = document.getElementById('<%=txt_s14.ClientID%>');
        var s15 = document.getElementById('<%=txt_s15.ClientID%>');
        var tot = document.getElementById('<%=lb_TotalVal.ClientID %>');


        if (s1.disabled == true)

            if (isNaN(txt_S1)) { txt_S1 = 0 }
        if (isNaN(txt_S2)) { txt_S2 = 0 }
        if (isNaN(txt_S3)) { txt_S3 = 0 }
        if (isNaN(txt_S4)) { txt_S4 = 0 }
        if (isNaN(txt_S5)) { txt_S5 = 0 }
        if (isNaN(txt_S6)) { txt_S6 = 0 }
        if (isNaN(txt_S7)) { txt_S7 = 0 }
        if (isNaN(txt_S8)) { txt_S8 = 0 }
        if (isNaN(txt_S9)) { txt_S9 = 0 }
        if (isNaN(txt_S10)) { txt_S10 = 0 }
        if (isNaN(txt_S11)) { txt_S11 = 0 }
        if (isNaN(txt_S12)) { txt_S12 = 0 }
        if (isNaN(txt_S13)) { txt_S13 = 0 }
        if (isNaN(txt_S14)) { txt_S14 = 0 }
        if (isNaN(txt_S15)) { txt_S15 = 0 }


        // var result = parseInt((txt_S1 == 'Nan') ? '0' : txt_S1) + parseInt((txt_S2 == 'Nan') ? '0' : txt_S2) + parseInt((txt_S3 == 'NaN') ? '0' : txt_S3) + parseInt((txt_S4 == 'NaN') ? '0' : txt_S4) + parseInt((txt_S5 == '') ? '0' : txt_S5) + parseInt((txt_S6 == '') ? '0' : txt_S6) + parseInt((txt_S7 == '') ? '0' : txt_S7) + parseInt((txt_S8 == '') ? '0' : txt_S8) + parseInt((txt_S9 == '') ? '0' : txt_S9) + parseInt((txt_S10 == '') ? '0' : txt_S10) + parseInt((txt_S11 == '') ? '0' : txt_S11) + parseInt((txt_S12 == '') ? '0' : txt_S12) + parseInt((txt_S13 == '') ? '0' : txt_S13) + parseInt((txt_S14 == '') ? '0' : txt_S14) + parseInt((txt_S15 == '') ? '0' : txt_S15);

        var result = parseInt(txt_S1) + parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S14) + parseInt(txt_S15);
        tot.innerHTML = result;
        if (result > total_Quantity.value) {
            if (id == s1.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s1.value = "0";
                var left = parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S14) + parseInt(txt_S15);
                tot.innerHTML = left;
                return false;
            }
            else if (id == s2.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s2.value = "0";
                var left = parseInt(txt_S1) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S14) + parseInt(txt_S15);
                tot.innerHTML = left;
                return false;
            }
            else if (id == s3.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s3.value = "0";
                var left = parseInt(txt_S2) + parseInt(txt_S1) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S14) + parseInt(txt_S15);
                tot.innerHTML = left;
                return false;
            }
            else if (id == s4.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s4.value = "0";
                var left = parseInt(txt_S1) + parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S14) + parseInt(txt_S15);
                tot.innerHTML = left;
                return false;
            }
            else if (id == s5.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s5.value = "0";
                var left = parseInt(txt_S1) + parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S14) + parseInt(txt_S15);
                tot.innerHTML = left;
                return false;
            }
            else if (id == s6.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s6.value = "0";
                var left = parseInt(txt_S1) + parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S14) + parseInt(txt_S15);
                tot.innerHTML = left;
                return false;
            }
            else if (id == s7.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s7.value = "0";
                var left = parseInt(txt_S1) + parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S14) + parseInt(txt_S15);
                tot.innerHTML = left;
                return false;
            }
            else if (id == s8.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s8.value = "0";
                var left = parseInt(txt_S1) + parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S14) + parseInt(txt_S15);
                tot.innerHTML = left;
                return false;
            }
            else if (id == s9.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s9.value = "0";
                var left = parseInt(txt_S1) + parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S14) + parseInt(txt_S15);
                tot.innerHTML = left;
                return;
            }
            else if (id == s10.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s10.value = "0";
                var left = parseInt(txt_S1) + parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S14) + parseInt(txt_S15);
                tot.innerHTML = left;
                return false;
            }
            else if (id == s11.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s11.value = "0";
                var left = parseInt(txt_S1) + parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S14) + parseInt(txt_S15);
                tot.innerHTML = left;
                return false;
            }
            else if (id == s12.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s12.value = "0";
                var left = parseInt(txt_S1) + parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S13) + parseInt(txt_S14) + parseInt(txt_S15);
                tot.innerHTML = left;
                return false;
            }
            else if (id == s13.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s13.value = "0";
                var left = parseInt(txt_S1) + parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S14) + parseInt(txt_S15);
                tot.innerHTML = left;
                return false;
            }
            else if (id == s14.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s14.value = "0";
                var left = parseInt(txt_S1) + parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S15);
                tot.innerHTML = left;
                return;
            }
            else if (id == s15.id) {
                alert("Enter Quantity Can Not Be More Than Total Quantity");
                s15.value = "0";
                var left = parseInt(txt_S1) + parseInt(txt_S2) + parseInt(txt_S3) + parseInt(txt_S4) + parseInt(txt_S5) + parseInt(txt_S6) + parseInt(txt_S7) + parseInt(txt_S8) + parseInt(txt_S9) + parseInt(txt_S10) + parseInt(txt_S11) + parseInt(txt_S12) + parseInt(txt_S13) + parseInt(txt_S14);
                tot.innerHTML = left;
                return;
            }
        }

        if (s1.value == 0) { (document.getElementById('<%=Txt_P1.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P1.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P1.ClientID%>')).disabled = false }
        if (s2.value == 0) { (document.getElementById('<%=Txt_P2.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P2.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P2.ClientID%>')).disabled = false }
        if (s3.value == 0) { (document.getElementById('<%=Txt_P3.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P3.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P3.ClientID%>')).disabled = false }
        if (s4.value == 0) { (document.getElementById('<%=Txt_P4.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P4.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P4.ClientID%>')).disabled = false }
        if (s5.value == 0) { (document.getElementById('<%=Txt_P5.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P5.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P5.ClientID%>')).disabled = false }
        if (s6.value == 0) { (document.getElementById('<%=Txt_P6.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P6.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P6.ClientID%>')).disabled = false }
        if (s7.value == 0) { (document.getElementById('<%=Txt_P7.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P7.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P7.ClientID%>')).disabled = false }
        if (s8.value == 0) { (document.getElementById('<%=Txt_P8.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P8.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P8.ClientID%>')).disabled = false }
        if (s9.value == 0) { (document.getElementById('<%=Txt_P9.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P9.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P9.ClientID%>')).disabled = false }
        if (s10.value == 0) { (document.getElementById('<%=Txt_P10.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P10.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P10.ClientID%>')).disabled = false }
        if (s11.value == 0) { (document.getElementById('<%=Txt_P11.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P11.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P11.ClientID%>')).disabled = false }
        if (s12.value == 0) { (document.getElementById('<%=Txt_P12.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P12.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P12.ClientID%>')).disabled = false }
        if (s13.value == 0) { (document.getElementById('<%=Txt_P13.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P13.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P13.ClientID%>')).disabled = false }
        if (s14.value == 0) { (document.getElementById('<%=Txt_P14.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P14.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P14.ClientID%>')).disabled = false }
        if (s15.value == 0) { (document.getElementById('<%=Txt_P15.ClientID%>')).disabled = true; (document.getElementById('<%=Txt_P15.ClientID%>')).value = ""; } else { (document.getElementById('<%=Txt_P15.ClientID%>')).disabled = false }

    }
    function onlyNumbers(event) {
        var charCode = (event.which) ? event.which : event.keyCode
        if (charCode > 31 && (charCode < 48 || charCode > 57) && (charCode < 95 || charCode > 105))
            return false;

        return true;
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


<div>
    <asp:ScriptManager ID="ScriptManager" runat="server"></asp:ScriptManager>
</div>
<%--<asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="10"
    runat="server" AssociatedUpdatePanelID="UPnewpopup" >
    <ProgressTemplate>
        <div class="divWaiting">

            <asp:Image ID="imgWait" runat="server"
                ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />
        </div>
    </ProgressTemplate>
</asp:UpdateProgress>--%>
<asp:UpdatePanel ID="UPnewpopup" runat="server">
    <ContentTemplate>
        <div style="padding-left: 27px;">
            <table>
                <tr>
                    <td>
                        <uc3:buyer_header ID="Buyer_OrderHeader" runat="server" />
                    </td>

                </tr>
            </table>
            <table border="0">
                <tr>
                    <td>

                        <telerik:RadGrid ID="Grd_Order_Size_Break_Up" runat="server" ShowHeader="true" Skin="Office2007" CssClass="GridStyle" Height="380px"
                            AutoGenerateColumns="False" GridLines="None" OnItemDataBound="Grd_Order_Size_Break_Up_ItemDataBound"
                            OnItemCommand="Grd_Order_Size_Break_Up_ItemCommand" ClientSettings-Scrolling-AllowScroll="true" ClientSettings-EnablePostBackOnRowClick="true"
                            ClientSettings-Scrolling-SaveScrollPosition="true" Width="1050px" OnPreRender="Grd_Order_Size_Break_Up_PreRender"
                            HeaderStyle-Height="50px">
                            <ClientSettings>
                                <Selecting AllowRowSelect="True" />
                                <Scrolling AllowScroll="True" UseStaticHeaders="true" />
                            </ClientSettings>

                            <MasterTableView>
                                <RowIndicatorColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </RowIndicatorColumn>
                                <ExpandCollapseColumn>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </ExpandCollapseColumn>

                                <Columns>

                                    <telerik:GridTemplateColumn HeaderText="STYLENO" UniqueName="STYLENO" HeaderStyle-HorizontalAlign="Left"
                                        HeaderStyle-Width="100px" ItemStyle-Width="100px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-CssClass="TdStyle" HeaderStyle-CssClass="TdStyle Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_STYLE" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                            <asp:HiddenField ID="HStyleID" runat="server" Value='<%#Eval("STYLE") %>' />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>


                                    <telerik:GridTemplateColumn HeaderText="EDP Number <br/> PONUMBER" UniqueName="Edp" HeaderStyle-HorizontalAlign="Left"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-CssClass="TdPONo" HeaderStyle-CssClass="TdPONo Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="ddl_EdpNumber" runat="server" Text='<%#Eval("Edp_Number") %>' Width="100px"></asp:Label>
                                            <asp:Label ID="LblPONo" runat="server" Text='<%#Eval("PONUMBER") %>' Width="60px"></asp:Label>
                                            <asp:HiddenField ID="HFabric" runat="server" Value='<%#Eval("Fabric") %>' />
                                            <asp:HiddenField ID="HPrint" runat="server" Value='<%#Eval("PrintName") %>' />
                                            <asp:HiddenField ID="HColor" runat="server" Value='<%#Eval("ColorName") %>' />
                                            <asp:HiddenField ID="HQuality" runat="server" Value='<%#Eval("QUALITY") %>' />
                                            <asp:HiddenField ID="Hdesc" runat="server" Value='<%#Eval("[DESCRIPTION]") %>' />
                                            <asp:HiddenField ID="HAlreadySize" runat="server" Value='<%#Eval("AlreadySize") %>' />
                                            <asp:HiddenField ID="hin_sizeId" runat="server" Value='<%#Eval("ID") %>' />

                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" Width="120px"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="Color /Print" UniqueName="print" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-CssClass="TdEDPNumber" HeaderStyle-CssClass="TdEDPNumber Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="Label17" runat="server" Text='<%#Eval("ColorName") %>'></asp:Label>
                                            <asp:Label ID="Label16" runat="server" Text='<%#Eval("PrintName") %>'></asp:Label>

                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" Width="120px"></HeaderStyle>

                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </telerik:GridTemplateColumn>


                                    <telerik:GridTemplateColumn HeaderText="Size Type" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-CssClass="TdSizeType" HeaderStyle-CssClass="TdSizeType Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lblsize_type" runat="server" Text='<%#Eval("Size_type") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S1" UniqueName="S1" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_S1" runat="server" Text='<%#Eval("S1") %>'></asp:Label>
                                        </ItemTemplate>

                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S2" UniqueName="S2" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_S2" runat="server" Text='<%#Eval("S2") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S3" UniqueName="S3" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_S3" runat="server" Text='<%#Eval("S3") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="S4" UniqueName="S4" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_S4" runat="server" Text='<%#Eval("S4") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S5" UniqueName="S5" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_S5" runat="server" Text='<%#Eval("S5") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S6" UniqueName="S6" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_S6" runat="server" Text='<%#Eval("S6") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S7" UniqueName="S7" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_S7" runat="server" Text='<%#Eval("S7") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S8" UniqueName="S8" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_S8" runat="server" Text='<%#Eval("S8") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S9" UniqueName="S9" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_S9" runat="server" Text='<%#Eval("S9") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S10" UniqueName="S10" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>

                                            <asp:Label ID="lbl_S10" runat="server" Text='<%#Eval("S10") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S11" UniqueName="S11" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_S11" runat="server" Text='<%#Eval("S11") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S12" UniqueName="S12" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>

                                            <asp:Label ID="lbl_S12" runat="server" Text='<%#Eval("S12") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S13" UniqueName="S13" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_S13" runat="server" Text='<%#Eval("S13") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S14" UniqueName="S14" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_S14" runat="server" Text='<%#Eval("S14") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="S15" UniqueName="S15" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_S15" runat="server" Text='<%#Eval("S15") %>'></asp:Label>
                                            <asp:HiddenField ID="hin_Quantityval" runat="server" Value='<%#Eval("QUANTITY") %>' />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Total Quantity" UniqueName="TotalQuantity" ItemStyle-CssClass="TdS" HeaderStyle-CssClass="TdS Newcss">
                                        <ItemTemplate>
                                            <asp:Label ID="hin_Quantity" runat="server" Text='<%#Eval("QUANTITY") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                </Columns>
                            </MasterTableView>
                            <EditItemStyle HorizontalAlign="Center" />

                            <FilterMenu Skin="Office2007" EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </FilterMenu>

                            <HeaderContextMenu Skin="Office2007" EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </HeaderContextMenu>
                        </telerik:RadGrid>

                    </td>
                </tr>
            </table>
          
            <br />
            <asp:Panel ID="pnl_Size_Breakup" runat="server" Height="175px" CssClass="Pnl">
                <table class="TableMain">
                    <tr>
                        <td>
                            <table>
                                <tr>
                                    <td class="LabelEdp">EDP Number :</td>
                                    <td class="Label" colspan="2">
                                        <asp:Label ID="lblEdpNumber" runat="server"></asp:Label></td>

                                    <td>
                                        <asp:Button ID="BtnReset" runat="server" Width="70px" ToolTip="Reset All control" Text="Reset" CssClass="Button" Height="30px" OnClick="BtnReset_Click" />
                                    </td>
                                    <td class="tbl" style="text-align: right">

                                        <asp:Button ID="BtnMulUpdate" runat="server" Width="70px" OnClick="BtnMulUpdate_Click" ToolTip="Update" 
                                            Text="Update" CssClass="Button" Height="30px" OnClientClick="return ConfirmOnDelete();" />

                                        <%--<cc1:ConfirmButtonExtender ID="cbe" runat="server" ConfirmText="Warning!"
                                            TargetControlID="BtnMulUpdate" Enabled="True">
                                        </cc1:ConfirmButtonExtender>--%>

                                    </td>
                                    <td>
                                        <asp:Button ID="btncal" runat="server" OnClick="btnCal_Click" ToolTip="Calculate" Width="70px" Text="Calculate" Height="30px" CssClass="Button" /></td>
                                </tr>
                                <tr>
                                    <td class="LabelEdp">Size Type :</td>
                                    <td colspan="4">
                                        <telerik:RadComboBox runat="server" ID="ddl_SizeType_Edit" Height="190px" Width="120px" DropDownWidth="900px"
                                            MarkFirstMatch="true" EnableLoadOnDemand="false"
                                            HighlightTemplatedItems="true" Label="Grid-like multi-column:" Skin="Office2007"
                                            OnSelectedIndexChanged="ddl_SizeType_Edit_SelectedIndexChanged" AutoPostBack="true">
                                            <HeaderTemplate>
                                                <ul>
                                                    <li class="col1" style="width: 60px">Size_Type</li>
                                                    <li class="col2">S1</li>
                                                    <li class="col3">S2</li>
                                                    <li class="col1">S3</li>
                                                    <li class="col2">S4</li>
                                                    <li class="col3">S5</li>
                                                    <li class="col1">S6</li>
                                                    <li class="col2">S7</li>
                                                    <li class="col3">S8</li>
                                                    <li class="col1">S9</li>
                                                    <li class="col2">S10</li>
                                                    <li class="col3">S11</li>
                                                    <li class="col1">S12</li>
                                                    <li class="col2">S13</li>
                                                    <li class="col3">S14</li>
                                                    <li class="col3">S15</li>
                                                </ul>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <ul>
                                                    <li class="col1" style="width: 60px">
                                                        <%# DataBinder.Eval(Container.DataItem, "SIZE_TYPE") %></li>
                                                    <asp:HiddenField ID="hin_id" runat="server" Value='<%#Eval("id") %>' />
                                                    <li class="col2">
                                                        <%# DataBinder.Eval(Container.DataItem, "S1") %></li>
                                                    <li class="col3">
                                                        <%# DataBinder.Eval(Container.DataItem, "S2") %></li>
                                                    <li class="col1">
                                                        <%# DataBinder.Eval(Container.DataItem, "s3") %></li>
                                                    <li class="col2">
                                                        <%# DataBinder.Eval(Container.DataItem, "S4") %></li>
                                                    <li class="col3">
                                                        <%# DataBinder.Eval(Container.DataItem, "S5") %></li>
                                                    <li class="col1">
                                                        <%# DataBinder.Eval(Container.DataItem, "s6") %></li>
                                                    <li class="col2">
                                                        <%# DataBinder.Eval(Container.DataItem, "S7") %></li>
                                                    <li class="col3">
                                                        <%# DataBinder.Eval(Container.DataItem, "S8") %></li>
                                                    <li class="col1">
                                                        <%# DataBinder.Eval(Container.DataItem, "s9") %></li>
                                                    <li class="col2">
                                                        <%# DataBinder.Eval(Container.DataItem, "S10") %></li>
                                                    <li class="col3">
                                                        <%# DataBinder.Eval(Container.DataItem, "S11") %></li>
                                                    <li class="col1">
                                                        <%# DataBinder.Eval(Container.DataItem, "s12") %></li>
                                                    <li class="col2">
                                                        <%# DataBinder.Eval(Container.DataItem, "S13") %></li>
                                                    <li class="col3">
                                                        <%# DataBinder.Eval(Container.DataItem, "S14") %></li>
                                                    <li class="col3">
                                                        <%# DataBinder.Eval(Container.DataItem, "S15") %></li>
                                                </ul>
                                            </ItemTemplate>
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>

                                        </telerik:RadComboBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="LabelEdp">Total Quantity :</td>
                                    <td class="Label">
                                        <asp:Label ID="lblTotalQty" runat="server"></asp:Label></td>
                                    <td>                                        
                                        <asp:Label ID="lblError" runat="server" Font-Bold="True" ForeColor="#CC0000" ></asp:Label>
                                    </td>
                                     
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <table border="1" cellspacing="0" cellpadding="0">
                    <tr>
                        <td class="LabelEdp" style="padding-left: 5px">Size :</td>
                        <td id="s1" runat="server">
                            <asp:Label ID="lbl_s1" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s2" runat="server">
                            <asp:Label ID="lbl_s2" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s3" runat="server">
                            <asp:Label ID="lbl_s3" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s4" runat="server">
                            <asp:Label ID="lbl_s4" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s5" runat="server">
                            <asp:Label ID="lbl_s5" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s6" runat="server">
                            <asp:Label ID="lbl_s6" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s7" runat="server">
                            <asp:Label ID="lbl_s7" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s8" runat="server">
                            <asp:Label ID="lbl_s8" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s9" runat="server">
                            <asp:Label ID="lbl_s9" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s10" runat="server">
                            <asp:Label ID="lbl_s10" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s11" runat="server">
                            <asp:Label ID="lbl_s11" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s12" runat="server">
                            <asp:Label ID="lbl_s12" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s13" runat="server">
                            <asp:Label ID="lbl_s13" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s14" runat="server">
                            <asp:Label ID="lbl_s14" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="s15" runat="server">
                            <asp:Label ID="lbl_s15" runat="server" CssClass="Label show"></asp:Label></td>
                        <td id="tdTotlal" runat="server">
                            <asp:Label ID="lbTotal" runat="server" CssClass="labelTot show"></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="LabelEdp" style="padding-left: 5px">Quantity :</td>
                        <td id="t_s1" runat="server">
                            <asp:TextBox ID="txt_s1" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s2" runat="server">
                            <asp:TextBox ID="txt_s2" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s3" runat="server">
                            <asp:TextBox ID="txt_s3" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s4" runat="server">
                            <asp:TextBox ID="txt_s4" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s5" runat="server">
                            <asp:TextBox ID="txt_s5" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s6" runat="server">
                            <asp:TextBox ID="txt_s6" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s7" runat="server">
                            <asp:TextBox ID="txt_s7" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s8" runat="server">
                            <asp:TextBox ID="txt_s8" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s9" runat="server">
                            <asp:TextBox ID="txt_s9" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s10" runat="server">
                            <asp:TextBox ID="txt_s10" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s11" runat="server">
                            <asp:TextBox ID="txt_s11" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s12" runat="server">
                            <asp:TextBox ID="txt_s12" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s13" runat="server">
                            <asp:TextBox ID="txt_s13" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s14" runat="server">
                            <asp:TextBox ID="txt_s14" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_s15" runat="server">
                            <asp:TextBox ID="txt_s15" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox></td>
                        <td id="t_Total" runat="server">
                            <asp:Label ID="lb_TotalVal" runat="server" CssClass="labelTot show"></asp:Label>
                            <asp:HiddenField ID="lblPermission" runat="server" ></asp:HiddenField>
                            <asp:HiddenField ID="lblProdCheck" runat="server" ></asp:HiddenField>
                        </td>
                    </tr>

                    <tr>
                        <td class="LabelEdp" style="padding-left: 5px">Price :</td>
                        <td id="Td1" runat="server">
                            <asp:TextBox ID="Txt_P1" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7" onKeyup="checkMaxPrice(this,1);"></asp:TextBox>
                            <asp:Label ID="Label1" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td2" runat="server">
                            <asp:TextBox ID="Txt_P2" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7" onKeyup="checkMaxPrice(this,2);"></asp:TextBox>
                            <asp:Label ID="Label2" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td3" runat="server">
                            <asp:TextBox ID="Txt_P3" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7" onKeyup="checkMaxPrice(this,3);"></asp:TextBox>
                            <asp:Label ID="Label3" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td4" runat="server">
                            <asp:TextBox ID="Txt_P4" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7" onKeyup="checkMaxPrice(this,4);"></asp:TextBox>
                            <asp:Label ID="Label4" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td5" runat="server">
                            <asp:TextBox ID="Txt_P5" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7" onKeyup="checkMaxPrice(this,5);"></asp:TextBox>
                            <asp:Label ID="Label5" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td6" runat="server">
                            <asp:TextBox ID="Txt_P6" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7" onKeyup="checkMaxPrice(this,6);"></asp:TextBox>
                            <asp:Label ID="Label6" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td7" runat="server">
                            <asp:TextBox ID="Txt_P7" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7" onKeyup="checkMaxPrice(this,7);"></asp:TextBox>
                            <asp:Label ID="Label7" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td8" runat="server">
                            <asp:TextBox ID="Txt_P8" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7" onKeyup="checkMaxPrice(this,8);"></asp:TextBox>
                            <asp:Label ID="Label8" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td9" runat="server">
                            <asp:TextBox ID="Txt_P9" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7" onKeyup="checkMaxPrice(this,9);"></asp:TextBox>
                            <asp:Label ID="Label9" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td10" runat="server">
                            <asp:TextBox ID="Txt_P10" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" onKeyup="checkMaxPrice(this,10);"></asp:TextBox>
                            <asp:Label ID="Label10" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td11" runat="server">
                            <asp:TextBox ID="Txt_P11" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" onKeyup="checkMaxPrice(this,11);"></asp:TextBox>
                            <asp:Label ID="Label11" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td12" runat="server">
                            <asp:TextBox ID="Txt_P12" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" onKeyup="checkMaxPrice(this,12);"></asp:TextBox>
                            <asp:Label ID="Label12" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td13" runat="server">
                            <asp:TextBox ID="Txt_P13" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7" onKeyup="checkMaxPrice(this,13);"></asp:TextBox>
                            <asp:Label ID="Label13" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td14" runat="server">
                            <asp:TextBox ID="Txt_P14" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7" onKeyup="checkMaxPrice(this,14);"></asp:TextBox>
                            <asp:Label ID="Label14" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td15" runat="server">
                            <asp:TextBox ID="Txt_P15" runat="server" CssClass="text_value show" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7" onKeyup="checkMaxPrice(this,15);"></asp:TextBox>
                            <asp:Label ID="Label15" runat="server" Text="0" CssClass="none"></asp:Label>
                        </td>
                        <td id="Td16" runat="server">
                            <asp:Label ID="LblTotPrice" runat="server" CssClass="labelTot show"></asp:Label></td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>




