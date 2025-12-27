<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="Production_Report_Master_Chart_Default" Codebehind="Default.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />

    <script src="../../../JS/CommnUserControl/jquery-1.12.4.js"></script>
    <%--    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>--%>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <link href="../../../css/GRN/Fabric/Receiving.css" rel="stylesheet" />
    <script src="../../../JS/Masterchart_js/Masterchart_Js.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>

    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/fixedheader/3.1.2/css/fixedHeader.dataTables.min.css">
    <link href="../../../css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="../../../JS/CommnUserControl/jquery.dataTables.min.js" type="text/javascript"></script>

    <style type="text/css">
        #TblReport td {
            padding-left: 2px;
            padding-right: 2px;
        }

        #TblReport th {
            padding-left: 2px;
            padding-right: 2px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <input type="hidden" id="HCompcode" />
    <input type="hidden" id="HCompName" />
    <input type="hidden" id="HUserName" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HSoftUser" />
    <input type="hidden" id="HUserId" />
    <input type="hidden" id="HCompanyName" />

    <input type="hidden" id="HCompanyUnit" />
    <table align="left" >
        <tr>


            <td>
                <%-- <label style="float: left; font-weight: bold; padding-left: 10px; padding-right: 10px;">From</label>
                :--%>
                <input type="text" id="TxtFromDate" class="textDate" style="width: 77px;" />

            </td>

            <td>
                <%-- <label style="float: left; font-weight: bold; padding-left: 10px; padding-right: 10px;">To</label>--%>
                <input type="text" id="TxtToDate" class="textDate" style="width: 77px;" />

            </td>

            <td>
                <label style="float: left; font-weight: bold; padding-left: 10px; padding-right: 10px;">Buyer</label>
            </td>
            <td>
                <div id="dvBuyer" style="float: left;"></div>

            </td>

            <td>
                <label style="float: left; font-weight: bold; padding-left: 10px; padding-right: 10px;">Style</label>
            </td>
            <td>
                <div id="dvStyle" style="float: left;"></div>

            </td>

            <td>
                <label style="float: left; font-weight: bold; padding-left: 10px; padding-right: 10px;">Process</label>
                <div id="dvProductionProcess" style="float: left;"></div>

            </td>

            <td>
                <label style="float: left; font-weight: bold; padding-left: 10px; padding-right: 10px;">Unit</label>
                <div id="dvUnit" style="float: left;"></div>

            </td>
            <td>
                <%--       <label style="float: left; font-weight: bold; padding-left: 10px; padding-right: 10px;">Job work</label>--%>
                <label >
                <input type="checkbox" id="chkJobwork" value="0" />Job work</label>
                <label style="display:none;">
                  <input type="radio" id="chkSummary" name="RepType" value="0" />
                Summary</label> 
              <label  style="display:none;">
                  <input type="radio" id="chkDetail" name="RepType" checked="checked"  value="1" />
                Detail</label>

            </td>
            <td>
                <input type="button" id="BtnShowReport" value="Show" class="btnNew" />
                <input type="button" id="BtnPrint" value="Print" class="btnNew" />

            </td>

        </tr>

    </table>
    <table width="100%">
        <tr>
            <td>
                <div id="DvReport" style="max-height: 500px; min-width: 1000px; max-width: 1300px; overflow: auto" align="center">
                </div>
            </td>
        </tr>
    </table>
</asp:Content>

