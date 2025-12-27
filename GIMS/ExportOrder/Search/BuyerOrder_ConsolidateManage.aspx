<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_BuyerOrder_ConsolidateManage" CodeBehind="BuyerOrder_ConsolidateManage.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--    <script src="../../JS/CommnUserControl/jquery-1.12.4.js"></script>
    <link href="../../css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/jquery.dataTables.min.js"></script>--%>

    <link href="../../css/BuyerOrder/Consolidate_css.css" rel="stylesheet" />
    <script src="../../JS/BuyerOrder/Consolidate_Js-3.3.js" type="text/javascript"></script>
    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>

    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxmenu.js"></script>

    <style type="text/css">
        .apexcharts-legend-marker {
            position: relative;
            display: inline-block;
            cursor: pointer;
            margin-right: 3px;
            border-style: solid;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="ImageHandle" style="display: none; position: absolute; width: 180px; height: 140px"></div>
    <div style="width: 100%; height: 100%">
        <input type="hidden" id="HCompcode" />
        <input type="hidden" id="HLoginUser" />
        <input type="hidden" id="HStyle" />
        <input type="hidden" id="HTDate" />
        <input type="hidden" id="HFDate" />
        <input type="hidden" id="HIsProjected" />
        <input type="hidden" id="HCompCodeR" />
        <input type="hidden" id="HBuyer" />
        <input type="hidden" id="HMerchant" />
        <input type="hidden" id="HFormType" />
        <input type="hidden" id="HSMV" />
        <table style="width: 1150px;">
            <tr>
                <td align="left" style="height: 22px; font-family: Calibri; font-size: 20px; font-weight: bold" colspan="10">
                    <label id="lblHead">Buyer Order</label>
                </td>
                <td colspan="3">
                    <input type="button" id="BtnHelp" value="Help" class="btnNew" style="font-size: 11px !important; float: right; display: none;" />
                    <input type="button" id="BtnExport" value="Report" class="btnNew" style="font-size: 11px !important; float: right;" />
                    <input type="button" id="btnNew" class="btnNew hide" value="New" style="font-size: 11px !important; float: right;" />


                    <%--   <div id="DvShowList" style="z-index: 9999; position: absolute; width: 80px; height: 80px; border-radius: 5px; margin-left: 80px; display: none;">
                        <ul id="menu" style="margin-top: 0px;">Pending SMV
                            <li>
                                <a class="Menu" id="APremises" href="javascript:void(0)">Premises</a>
                            </li>
                            <li>
                                <a class="Menu" id="ABuyer" href="javascript:void(0)">Buyer</a>
                            </li>
                            <li>
                                <a class="Menu" id="AMerchant" href="javascript:void(0)">Merchant</a>
                            </li>
                        </ul>
                    </div>--%>

                </td>
            </tr>
            <tr>
                <td colspan="12">
                    <hr style="margin-bottom: 0px; margin-top: 0px;" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lbl_Year" runat="server" Text="Year" CssClass="labelstyle"></asp:Label></td>
                <td>:</td>
                <td>
                    <select class="selectY" id="ddl_Year"></select>
                </td>

                <td>
                    <asp:Label ID="Label1" runat="server" Text="Buyer" CssClass="labelstyle"></asp:Label>
                </td>
                <td>:</td>
                <td>
                    <select class="selectB" id="ddl_BuyerSearch"></select>
                </td>
                <td>
                    <asp:Label ID="lbl_KeyNumber" runat="server" Text="Key Number" CssClass="labelstyle"></asp:Label><asp:Label ID="lblmainkeyno" runat="server" Visible="false"></asp:Label>
                </td>
                <td>
                    <div class="select-editable">
                        <select class="select-editable" id="ddl_Keynumber" onchange="this.nextElementSibling.value=this.value">
                        </select>
                        <input type="text" id="txtKey" value="" style="height: 20px; right: 18px;" autocomplete="off" />
                    </div>
                </td>
                <td>
                    <asp:Label ID="Label2" runat="server" Text="Style" CssClass="labelstyle"></asp:Label></td>
                <td>:</td>
                <td>
                    <div class="selectS">
                        <select class="selectS" id="ddl_Style"></select>
                        <input type="text" id="txtstyle" style="height: 20px" autocomplete="off" />
                    </div>
                </td>
                <td align="right">
                    <input type="button" id="BtnExecute" class="btn" value="Execute" />&nbsp;</td>
            </tr>
            <tr>
                <td colspan="12">
                    <hr style="margin-top: -1px;" />
                </td>
            </tr>
            <tr>
                <td colspan="12" class="auto-style1">
                    <div id="BindTable" style="height: 450px; overflow: scroll">
                    </div>
                    <div style="display: none">
                        <table id="dataGrid"></table>
                        <div id="pagingGrid"></div>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="12">
                    <div class="apexcharts-legend-series" style="margin: 2px 5px; float: right;" rel="1" seriesname="2020xx743x26x" data:collapsed="false">
                        <span class="apexcharts-legend-marker" style="background: #0ff3 none repeat scroll 0% 0% !important; color: rgb(0, 143, 251); height: 12px; width: 12px; left: 0px; top: 0px; border-width: 1px; border-color: rgb(23, 22, 22); border-radius: 0px;"></span>
                        <span class="apexcharts-legend-text" style="color: rgb(55, 61, 63); font-size: 12px; font-weight: 400; font-family: Helvetica, Arial, sans-serif;">Projected</span>

                        <span class="apexcharts-legend-marker" style="background: #f4f7f333 none repeat scroll 0% 0% !important; color: rgb(0, 143, 251); height: 12px; width: 12px; left: 0px; top: 0px; border-width: 1px; border-color: rgb(23, 22, 22); border-radius: 0px;"></span>
                        <span class="apexcharts-legend-text" style="color: rgb(55, 61, 63); font-size: 12px; font-weight: 400; font-family: Helvetica, Arial, sans-serif;">Un Shipped</span>

                        <span class="apexcharts-legend-marker" style="background: #33961f33 none repeat scroll 0% 0% !important; color: rgb(0, 143, 251); height: 12px; width: 12px; left: 0px; top: 0px; border-width: 1px; border-color: rgb(23, 22, 22); border-radius: 0px;"></span>
                        <span class="apexcharts-legend-text" style="color: rgb(55, 61, 63); font-size: 12px; font-weight: 400; font-family: Helvetica, Arial, sans-serif;">Shipped</span>

                        <span class="apexcharts-legend-marker" style="background: #f5c1c1 none repeat scroll 0% 0% !important; color: rgb(0, 143, 251); height: 12px; width: 12px; left: 0px; top: 0px; border-width: 1px; border-color: rgb(23, 22, 22); border-radius: 0px;"></span>
                        <span class="apexcharts-legend-text" style="color: rgb(55, 61, 63); font-size: 12px; font-weight: 400; font-family: Helvetica, Arial, sans-serif;">Cancelled</span>


                    </div>
                </td>
            </tr>
        </table>

        <div id="boxes">
            <div id="dialog" class="window">
                <b>Financial Year Detail </b>

                <table border="1" cellpadding="0" cellspacing="0">

                    <tr>
                        <td colspan="2" style="height: 30px; width: 170px; padding-left: 5px">Financial Year</td>

                        <td colspan="2" style="height: 30px; width: 170px; padding-left: 5px">
                            <select id="DDLFinyear" class="Select"></select>
                        </td>

                    </tr>
                </table>
                <div id="popupfoot">
                    <input type="button" id="BtnRedirect" value="Submit" class="btnCssPage" />
                </div>

            </div>
            <div id="mask">
            </div>
        </div>
        <div id="Dvconfirmdialog" style="display: none">
            <label id="Lblmsg">Are you sure to Handover current Key Number ?</label>

        </div>



    </div>


</asp:Content>

