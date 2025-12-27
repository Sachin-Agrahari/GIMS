<%@ Page Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_Fab_Sum_Before_Cut_FabricComplete" CodeFile="FabricComplete.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%--<script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>--%>

    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="/css/Budgeting_Css/Budgeting_css.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script type="text/javascript">
        var URL = "FabricComplete.aspx"

        $(document).ready(function () {
            var contents = {}, text;
            $("#test td").each(function () {

                text = $(this).text();

                if (!(text in contents)) {
                    contents[text] = true;
                }
                else {
                    $(this.parentNode).remove();
                }

            });

            $("#btnSaveRemark").click(function () {
                var Row = $("#hdRow").val();

                if ($("#txtRemark").val() == $("#hdActRemark-" + Row).text()) {
                    alert("no change Found");
                    return false;
                }

                var Remark = $("#txtRemark").val();

                var KeyNo = $("#hdKey_number-" + Row).val();
                var StyleID = $("#hdStyleID-" + Row).val();
                var Description = $("#hdDescription-" + Row).val();
                var Fabric = $("#hdFabric-" + Row).val();
                var Color = $("#hdColor-" + Row).val();
                var Print = $("#hdPrint-" + Row).val();
                var Quality = $("#hdQuality-" + Row).val();
                var Fab_Acc_Process = $("#hdFab_Acc_Process-" + Row).val();
                var Style_Fab_ID = $("#hdStyle_Fab_ID-" + Row).val();

                $.ajax({
                    type: 'POST',
                    url: URL + "/Save",
                    data: "{KeyNo:" + JSON.stringify(KeyNo) + ", StyleID:" + JSON.stringify(StyleID) + ", Description:" + JSON.stringify(Description)
                        + ", Fabric:" + JSON.stringify(Fabric) + ", Colour:" + JSON.stringify(Color) + ", Print:" + JSON.stringify(Print)
                        + " , Quality:" + JSON.stringify(Quality) + ", Fab_Acc_Process:" + JSON.stringify(Fab_Acc_Process)
                        + " , Style_Fab_ID: " + JSON.stringify(Style_Fab_ID) + ", Remark: " + JSON.stringify(Remark)
                        + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        if (response.d == "1") {
                            $("#lblRemark-" + Row).text(Remark);
                            alert("Data Saved Successfully");
                        }
                        else
                            alert("Try After SomeTime");

                        $("#dvRemark").dialog("close");
                    },
                    error: function (err) {
                        alert(err.statusText);
                    }
                });

            });

        });

        function OpenRemark(Row) {

            $("#hdRow").val(Row);
            if ($("#lblRemark-" + Row).text() == "")
                $("#txtRemark").val($("#hdActRemark-" + Row).text());
            else
                $("#txtRemark").val($("#lblRemark-" + Row).text());

            $("#dvRemark").dialog({
                title: "Edit Remark",
                width: 280,
                height: 150,
                resizable: false,
                modal: true,
                autoOpen: true,
                position: ['center', 'center']
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

        };

    </script>
    <style>
        .HeaderStyle {
            background-color: none;
        }

        .headCellStyle {
            font-weight: bold;
            border: solid 1px #808080;
            text-align: left;
            padding-left: 5px;
        }

        .BorderLeft {
            border-left: solid;
        }

        .BorderRight {
            border-right: solid;
        }

        .BorderTop {
            border-top: solid;
        }

        .BorderBottom {
            border-bottom: solid;
        }

        .CellStyleLeft {
            border: solid 1px #808080;
            text-align: left;
        }

        .CellStyleLeftTop {
            border: solid 1px #808080;
            text-align: left;
            border-top: solid;
        }

        .CellStyleLeftSideTop {
            border: solid 1px #808080;
            text-align: right;
            padding-right: 10px;
            border-left: solid;
            border-top: solid;
        }

        .CellStyleCenterSideTop {
            border: solid 1px #808080;
            text-align: center;
            padding-right: 10px;
            border-left: solid;
            border-top: solid;
        }

        .CellStyleLeftSide {
            border: solid 1px #808080;
            text-align: right;
            padding-right: 10px;
            border-left: solid;
        }

        .CellStyleRightSideTop {
            border: solid 1px #808080;
            text-align: right;
            border-right: solid;
            border-top: solid;
        }

        .CellStyleRightSide {
            border: solid 1px #808080;
            text-align: right;
            border-right: solid;
        }

        .CellStyleRight {
            border: solid 1px #808080;
            text-align: right;
        }

        .CellStyleRightTop {
            border: solid 1px #808080;
            text-align: right;
            border-top: solid;
        }

        .CellStyleFooter {
            text-align: right;
            vertical-align: top;
            font-weight: bold;
            border: solid 1px #808080;
            border-bottom: solid;
            background-color: #c0c0c0;
        }

        .CellStyleFooterLeft {
            text-align: right;
            vertical-align: top;
            font-weight: bold;
            border: solid 1px #808080;
            border-bottom: solid;
            border-left: solid;
            background-color: #c0c0c0;
        }

        .CellStyleFooterRight {
            text-align: right;
            vertical-align: top;
            font-weight: bold;
            border: solid 1px #808080;
            border-bottom: solid;
            border-right: solid;
            background-color: #c0c0c0;
        }

        .Header {
            font-size: x-large;
            font-weight: bold;
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="hdRow" />
        <div>
            <asp:Table ID="Tblfabric" runat="server" Width="100%" CellSpacing="0" Height="123px" Style="font: normal 12px Arial, Helvetica, sans-serif;">
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="4" CssClass="headCellStyle BorderLeft BorderTop BorderRight Header">
                
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle BorderLeft BorderTop BorderRight ">
                        Buyer Order
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle BorderLeft BorderTop BorderRight ">
                        Requirement 
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle BorderLeft BorderTop BorderRight ">
                        Fabric
                    </asp:TableCell>
                    <asp:TableCell ColumnSpan="3" CssClass="headCellStyle BorderLeft BorderTop BorderRight Header">
                        FABRIC DETAIL
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>

                    <asp:TableCell RowSpan="3" CssClass="headCellStyle BorderLeft  BorderTop" Width="50px">
                            Sr. no.               
                    </asp:TableCell>
                    <asp:TableCell RowSpan="3" CssClass="headCellStyle   BorderTop" Width="100px">
                     Buyer <br /><br />  Style No <br /> <br />     Key Number     <br /><br />Delivery date            
                    </asp:TableCell>


                    <asp:TableCell RowSpan="3" CssClass="headCellStyle   BorderTop" Width="100px">
                         Sample Merchant <br/> <br/> Prod. Merchant <br /> <br />     Prod Premises    
                    </asp:TableCell>
                    <%--    <asp:TableCell CssClass="headCellStyle   BorderTop" RowSpan="3" Width="100px">
                       Buyer<br /> <br />  <br /> <br />  Desc.
                    </asp:TableCell>--%>
                    <%--  <asp:TableCell RowSpan="3" CssClass="headCellStyle   BorderTop" Width="100px">
                       Style No <br /> <br />     Key Number     <br /> <br />     Prod Premises               
                    </asp:TableCell>--%>

                    <asp:TableCell RowSpan="3" CssClass="headCellStyle   BorderTop" Width="100px">
                      Fabric Details
                    </asp:TableCell>

                    <asp:TableCell CssClass="headCellStyle BorderTop">
                     BO Qty                  
                    </asp:TableCell>
                                 <asp:TableCell CssClass="headCellStyle  BorderTop">
                      Required As Per Sample Avg.                    
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle  BorderTop">
                     PO Raised                    
                    </asp:TableCell>
       

                    <asp:TableCell CssClass="headCellStyle   BorderTop" Width="250px" RowSpan="3">
                                                          
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle  BorderTop " Width="120px" RowSpan="3">
                 
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle  BorderTop BorderTop BorderRight" Width="120px">
                     Shipped Qty   
                    </asp:TableCell>

                </asp:TableRow>

                <asp:TableRow>
                                        <asp:TableCell CssClass="headCellStyle">
                      Extra Cut             
                    </asp:TableCell>

                    <asp:TableCell CssClass="headCellStyle">
                       Extra Raised                    
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle">
                      Extra %               
                    </asp:TableCell>


                    <asp:TableCell CssClass="headCellStyle   BorderRight">
                           Shipped Status 
                    </asp:TableCell>

                </asp:TableRow>

                <asp:TableRow>
                                    <asp:TableCell CssClass="headCellStyle  ">
                     Cut Docket / Cut Qty             
                    </asp:TableCell>

                    <asp:TableCell CssClass="headCellStyle ">
                        Requisition Raised                 
                    </asp:TableCell>
                    <asp:TableCell CssClass="headCellStyle  ">
                       Received / RP Bal. / Cut & Waste
                    </asp:TableCell>
    
                    <asp:TableCell CssClass="headCellStyle   BorderRight  ">                              
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </div>

        <div id="dvRemark" style="display: none;">
            <table>
                <tr>
                    <td>
                        <textarea id="txtRemark" cols='28' rows='2' style='resize: none' title=''></textarea>
                    </td>
                </tr>
                <tr>
                    <td>
                        <input id="btnSaveRemark" type="button" style="float: right;" class="btnNew" value="Save" />
                    </td>
                </tr>
            </table>
        </div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    </form>
</body>
</html>

