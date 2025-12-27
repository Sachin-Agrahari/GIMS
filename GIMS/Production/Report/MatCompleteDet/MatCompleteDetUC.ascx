<%@ Control Language="C#" AutoEventWireup="True" Inherits="Production_Report_MatCompleteDet_MatCompleteDetUCA" CodeFile="MatCompleteDetUC.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>

<script type="text/javascript">
    function PrintPanel() {
        var panel = document.getElementById("<%=Panel1.ClientID %>");
        var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
        printWindow.document.write('<html><head><title></title>');
        printWindow.document.write('</head><body >');
        printWindow.document.write(panel.innerHTML);
        printWindow.document.write('</body></html>');
        printWindow.document.close();
        setTimeout(function () {
            printWindow.print();
        }, 500);
        setTimeout(function () {
            printWindow.close();
        }, 500);
        return false;
    }
    $(document).ready(function () {
        $('#tab-wrapper li:first').addClass('active');
        $('#tab-body > div').hide();
        $('#tab-body > div:first').show();
        $('#tab-wrapper a').click(function () {
            $('#tab-wrapper li').removeClass('active');
            $(this).parent().addClass('active');
            var activeTab = $(this).attr('href');
            $('#tab-body > div:visible').hide();
            $(activeTab).show();
            return false;
        });
    });
    function OnLoadCallEditMethod(STYLEWISESUMMARY, HEADWISE) {

        if (STYLEWISESUMMARY == 1) {
            $('#LIStyleWiseSummary').show();
            $('#tab2').show();
        }
        else {
            $('#LIStyleWiseSummary').hide();
            $('#tab2').hide();
        }
        if (HEADWISE == 1) {
            $('#LIHeadWiseDetails').show();
            $('#tab4').show();
        }
        else {
            $('#LIHeadWiseDetails').hide();
            $('#tab4').hide();
        }
    }
</script>

<style type="text/css">
    .TabHeaderCSS {
        font-family: @FangSong, Arial, "Courier New";
        font-size: 50px;
        background-color: Silver;
        text-align: center;
        cursor: pointer;
    }

    .auto-style1 {
        font-family: Calibri;
        font-weight: 600;
    }

    .DropDown {
        width: 120px;
        font-family: Calibri;
        font-size: 12px;
    }

    .TextBox {
        width: 80px;
        font-family: Calibri;
        font-size: 12px;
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
            display: none;
        }
    }

    #tab-outer {
        position: relative;
        font: normal 12px Arial,Sans-Serif;
    }

        #tab-outer * {
            margin: 0px 0px;
            /*padding-left: 0px 0px;*/
            padding-left: 4px;
        }

    #tab-wrapper {
        list-style: none;
        height: 30px;
    }

        #tab-wrapper li {
            margin: 0px 0px 0px 2px;
            float: left;
            font-weight: bold;
        }

            #tab-wrapper li a {
                display: block;
                padding: 0px 15px;
                line-height: 30px;
                text-decoration: none;
                color: white;
                background-color: #808080;
            }

            #tab-wrapper li.active a {
                background-color: #A23E0D;
            }

    #tab-body > div {
        /*background-color: #A23E0D;
        color: white;*/
        /*padding: 10px 15px;
        border-bottom: 4px solid #CD4A07;*/
        /*height: 200px; /* Contoh */ */;
    }
</style>


<asp:Panel ID="Panel1" runat="server">
    <asp:HiddenField ID="HMattYpe" runat="server" />
    <table rowspan="0" class="myButtons" border='0' style="font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;" id="TblCrl" runat="server">
        <tr id="TrFabricHead" runat="server">
            <td class="auto-style1">Fabric</td>
            <td class="auto-style1">Print</td>
            <td class="auto-style1">Colour</td>
            <td class="auto-style1">Quality</td>
            <td class="auto-style1">Process</td>
            <td class="auto-style1">From</td>
            <td class="auto-style1">To</td>
            <td class="auto-style1">&nbsp;</td>
            <td class="auto-style1"></td>
        </tr>

        <tr id="TrAccessoryHead" runat="server" style="display: none">
            <td class="auto-style1">Accessory</td>
            <td class="auto-style1">Type</td>
            <td class="auto-style1">Size</td>
            <td class="auto-style1">Colour</td>
            <td class="auto-style1">From</td>
            <td class="auto-style1">To</td>
            <td class="auto-style1">&nbsp;</td>
            <td class="auto-style1"></td>
        </tr>

        <tr id="TrFabric" runat="server">

            <td class="auto-style1">
                <asp:DropDownList ID="DDLFabric" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DDLFabric_SelectedIndexChanged" CssClass="DropDown"></asp:DropDownList></td>

            <td class="auto-style1">
                <asp:DropDownList ID="DDLPrint" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DDLPrint_SelectedIndexChanged" CssClass="DropDown"></asp:DropDownList></td>

            <td class="auto-style1">
                <asp:DropDownList ID="DDLColor" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DDLColor_SelectedIndexChanged" CssClass="DropDown"></asp:DropDownList></td>

            <td class="auto-style1">
                <asp:DropDownList ID="DDLQuality" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DDLQuality_SelectedIndexChanged" CssClass="DropDown"></asp:DropDownList></td>

            <td class="auto-style1">
                <asp:DropDownList ID="DDLProcess" runat="server" AutoPostBack="true"   CssClass="DropDown" OnSelectedIndexChanged="DDLProcess_SelectedIndexChanged"></asp:DropDownList></td>

            <td>
                <asp:TextBox ID="txtFDate" runat="server" CssClass="TextBox"></asp:TextBox>
                <asp:CalendarExtender ID="txtFDate_CalendarExtender" runat="server" TargetControlID="txtFDate" Format="dd-MMM-yyyy">
                </asp:CalendarExtender>
            </td>

            <td>
                <asp:TextBox ID="TxtToDate" runat="server" CssClass="TextBox"></asp:TextBox>
                <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TxtToDate" Format="dd-MMM-yyyy">
                </asp:CalendarExtender>
            </td>

            <td class="auto-style1">
                <asp:RadioButton ID="rdReportTypeStyle" runat="server" GroupName="rdReportType" Checked="true" Text="Style Wise" />
                <asp:RadioButton ID="rdReportTypeAll" runat="server" GroupName="rdReportType" Text="All" OnCheckedChanged="rdReportTypeAll_CheckedChanged" />
            </td>

            <td class="auto-style1">
                <asp:Button ID="BtnExecute" runat="server" OnClick="BtnExecute_Click" Text="Execute" />
            </td>
        </tr>

        <tr id="TrAccessory" runat="server" style="display: none">

            <td class="auto-style1">
                <asp:DropDownList ID="DDLAccessory" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DDLFabric_SelectedIndexChanged" CssClass="DropDown"></asp:DropDownList></td>

            <td class="auto-style1">
                <asp:DropDownList ID="DDLType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DDLPrint_SelectedIndexChanged" CssClass="DropDown"></asp:DropDownList></td>

            <td class="auto-style1">
                <asp:DropDownList ID="DDLSize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DDLColor_SelectedIndexChanged" CssClass="DropDown"></asp:DropDownList></td>

            <td class="auto-style1">
                <asp:DropDownList ID="DDLAccColour" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DDLQuality_SelectedIndexChanged" CssClass="DropDown"></asp:DropDownList></td>
            <td>
                <asp:TextBox ID="TxtFdateAccessory" runat="server" CssClass="TextBox"></asp:TextBox>
                <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="TxtFdateAccessory" Format="dd-MMM-yyyy">
                </asp:CalendarExtender>

            </td>
            <td>
                <asp:TextBox ID="TxtTdateAccessory" runat="server" CssClass="TextBox"></asp:TextBox>
                <asp:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="TxtTdateAccessory" Format="dd-MMM-yyyy">
                </asp:CalendarExtender>

            </td>

            <td class="auto-style1">
                <asp:RadioButton ID="rdReportTypeAccStyle" runat="server" GroupName="rdReportAccType" Checked="true" Text="Style Wise" />
                <asp:RadioButton ID="RadioButton2" runat="server" GroupName="rdReportAccType" Text="All" OnCheckedChanged="RadioButton2_CheckedChanged" />
            </td>
            <td class="auto-style1">
                <asp:Button ID="Button1" runat="server" OnClick="BtnExecute_Click" Text="Execute" />
                <asp:HiddenField ID="HKey_number" runat="server" />
                <asp:HiddenField ID="HFabric" runat="server" />
                <asp:HiddenField ID="HPrint" runat="server" />
                <asp:HiddenField ID="Hcolor" runat="server" />
                <asp:HiddenField ID="HQuality" runat="server" />
                <asp:HiddenField ID="HProcess" runat="server" />
                <asp:HiddenField ID="Himport" runat="server" />
                <asp:HiddenField ID="HUnit" runat="server" />
                <asp:HiddenField ID="HStyleID" runat="server" />
            </td>
        </tr>

    </table>
    <br class="myButtons" />

    <div id="tab-outer">
        <ul id="tab-wrapper">
            <li id="LISummary"><a href="#tab1">Summary</a></li>
            <li id="LIStyleWiseSummary"><a href="#tab2">StyleWise Summary</a></li>
            <li id="LIColourWiseSummary"><a href="#tab5">ColourWise Summary</a></li>
            <li id="LIColourWiseRunningBalance"><a href="#tab6">ColourWise Running Bal.</a></li>
            <li id="LIRunningBalance"><a href="#tab3">Running Balance</a></li>
            <li id="LIHeadWiseDetails"><a href="#tab4">HeadWise Details</a></li>
        </ul>
        <div id="tab-body">
            <div id="tab1">
                <asp:Literal ID="Literal1" runat="server"></asp:Literal>
            </div>
            <div id="tab2">
                <div style="text-align: Left; padding-left: 645px">
                    <asp:Button ID="BtnFabDetail" runat="server" Text="Fabric Report" OnClick="BtnFabDetail_Click" />
                </div>
                <asp:Literal ID="Literal2" runat="server" Text=""></asp:Literal>
            </div>
            <div id="tab5">
                <asp:Literal ID="Literal5" runat="server" Text=""></asp:Literal>
            </div>
            <div id="tab6">
                <asp:Literal ID="Literal6" runat="server" Text=""></asp:Literal>
            </div>
            <div id="tab3">

                <asp:Literal ID="Literal3" runat="server" Text=""></asp:Literal>
            </div>
            <div id="tab4">

                <asp:Literal ID="Literal4" runat="server" Text=""></asp:Literal>
            </div>
        </div>
    </div>



    <%-- <div class="demo-container no-bg">
        <telerik:RadSkinManager ID="RadSkinManager1" runat="server" Skin="Vista"></telerik:RadSkinManager>
        <telerik:RadTabStrip runat="server" ID="RadTabStrip1" MultiPageID="RadMultiPage1" SelectedIndex="0" Skin="Vista" ReorderTabsOnSelect="false">
            <Tabs>
                <telerik:RadTab Text="Summary" Width="185px" CssClass="myButtons" Selected="True"></telerik:RadTab>
                <telerik:RadTab Text="StyleWise Summary" Width="185px" CssClass="myButtons"></telerik:RadTab>
                <telerik:RadTab Text="Running Balance" Width="190px" CssClass="myButtons"></telerik:RadTab>
                <telerik:RadTab Text="HeadWise Details" Width="190px" CssClass="myButtons"></telerik:RadTab>
            </Tabs>
        </telerik:RadTabStrip>
        <telerik:RadMultiPage runat="server" ID="RadMultiPage1" SelectedIndex="0" CssClass="outerMultiPage">
            <telerik:RadPageView runat="server" ID="RadPageView1">
                <asp:Literal ID="Literal11" runat="server"></asp:Literal>
            </telerik:RadPageView>
            <telerik:RadPageView runat="server" ID="RadPageView2">
                <div style="text-align: Left; padding-left: 645px">
                    <asp:Button ID="BtnFabDetail1" runat="server" Text="Fabric Report" OnClick="BtnFabDetail_Click" />
                </div>
                <asp:Literal ID="Literal21" runat="server" Text=""></asp:Literal>

            </telerik:RadPageView>
            <telerik:RadPageView runat="server" ID="RadPageView3">
                <asp:Literal ID="Literal31" runat="server" Text=""></asp:Literal>

            </telerik:RadPageView>
            <telerik:RadPageView runat="server" ID="RadPageView4">
                <asp:Literal ID="Literal41" runat="server" Text=""></asp:Literal>
            </telerik:RadPageView>
        </telerik:RadMultiPage>

    </div>--%>
</asp:Panel>


