<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Popup_FabricSketchPopUp" CodeFile="FabricSketchPopUpView.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint="">
<head>
    <title id="Title" runat="server">FabricSketch</title>
    <script src="http://192.168.41.4:89/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <link href="http://192.168.41.4:89/css/StockReport_css/FabricSketch.css" rel="stylesheet" />

    <script type="text/javascript">
        function Print() {
            var count = $('[id*=dl_tvolunteer]').length;
            var pagebreakcount = 3;
            var j = 1;

            var $rows = $('#dl_tvolunteer>tbody>tr');
            $rows.each(function (i, item) {

                $this = $(item);
                if (j % pagebreakcount == 0)
                    $this.addClass('PageBreakAfter');

                j++;
            });
        }

        function OnLoadCallMethod(ShowFillter) {
            if (ShowFillter == 1)
                $("#dvFillter").show();
            else
                $("#dvFillter").hide();
            

            //if (PremisesShow == 1)
            //    $("#chkPremises").prop("checked", true);
            //else
            //    $("#chkPremises").prop("checked", false);

            //if (LastShipDateShow == 1)
            //    $("#chkLastShipDate").prop("checked", true);
            //else
            //    $("#chkLastShipDate").prop("checked", false);

            //if (BOQtyShow == 1)
            //    $("#chkBOQty").prop("checked", true);
            //else
            //    $("#chkBOQty").prop("checked", false);

            //if (ShipQtyShow == 1)
            //    $("#chkShipQty").prop("checked", true);
            //else
            //    $("#chkShipQty").prop("checked", false);

            //if (CancelledShow == 1)
            //    $("#chkCancelled").prop("checked", true);
            //else
            //    $("#chkCancelled").prop("checked", false);

            $("#btnPrint").click(function () {
                // var html = " <style> .ChkChallan{ display:none;} tr{ height:100px;}  </style>" + $("#dv_Report").html();
                // window.open('data:application/vnd.ms-excel,' + escape(html));

                //var panel = document.getElementById("dv_Report");
                //var body = panel.innerHTML;            
                //var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
                //printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
                //printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
                //printWindow.document.write('.table { font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;}.table ');
                //printWindow.document.write('td {padding-left: 3px;padding-right: 3px;}');
                //printWindow.document.write('.btnNew {');
                //printWindow.document.write('font: bold 11px Arial, Helvetica, sans-serif;');
                //printWindow.document.write('color: #FFFFFF;');
                //printWindow.document.write('text-align: center;');
                //printWindow.document.write('width: 75px;');
                //printWindow.document.write('height: 25px; cursor: pointer;');
                //printWindow.document.write(' background: url(/images/btn1.png);');
                //printWindow.document.write('}');
                //printWindow.document.write('.anchertag {        text-decoration: none;color: black;}');
                //printWindow.document.write('@media print { a[href] {  text-decoration: none;color: black;}    }');
                //printWindow.document.write('</style><title>Fabric Status Report</title>');
                //printWindow.document.write('</head><body>');
                //printWindow.document.write('<br/><br/>' + body);
                //printWindow.document.write('</body></html>');
                //printWindow.document.close();

                //// setTimeout(function () {
                //printWindow.print();

                //var panel = document.getElementById("dv_Report");
                //var printWindow = window.open('', "Left Over", ",top=0,width=0,height=0");
                //printWindow.document.write('<html moznomarginboxes="" mozdisallowselectionprint=""><body>');
                //printWindow.document.write("<style type='text/css'> @page    {   size : landscape;      margin: 2mm;  };  ");
                //printWindow.document.write(" @media print{ .headerColor { background-color: #c0c0c0 !important;   -webkit-print-color-adjust: exact; }  } ");
                //printWindow.document.write(" </style> <body style='-webkit-print-color-adjust: exact !important;'>");
                //printWindow.document.write('  <br /><br />  <br /><br />' + panel.outerHTML);
                //printWindow.document.write('</body></html>');
                //printWindow.document.close();
                window.print();

                //setTimeout(function () {
                //    printWindow.print();
                //}, 500);
                //setTimeout(function () {
                //    printWindow.close();
                //}, 500);
                //return false;

            });

            $("#btnExecute").click(function () {

                //  var currentUrl = window.location.href;

               // var url = new URL(currentUrl);
                //url.searchParams.set("PremisesShow", $("#chkPremises").is(':checked') ? 1 : 0);
                //url.searchParams.set("LastShipDateShow", $("#chkLastShipDate").is(':checked') ? 1 : 0);
                //url.searchParams.set("BOQtyShow", $("#chkBOQty").is(':checked') ? 1 : 0);
                //url.searchParams.set("ShipQtyShow", $("#chkShipQty").is(':checked') ? 1 : 0);
                //url.searchParams.set("CancelledShow", $("#chkCancelled").is(':checked') ? 1 : 0);

                $("#chkPremises").is(':checked') ? $(".PremisesShow").show() : $(".PremisesShow").hide();
                $("#chkLastShipDate").is(':checked') ? $(".LastShipDateShow").show() : $(".LastShipDateShow").hide();
                $("#chkBOQty").is(':checked') ? $(".BOQtyShow").show() : $(".BOQtyShow").hide();
                $("#chkShipQty").is(':checked') ? $(".ShipQtyShow").show() : $(".ShipQtyShow").hide();
                $("#chkCancelled").is(':checked') ? $(".CancelledShow").show() : $(".CancelledShow").hide();
                 $("#chkBuyer").is(':checked') ? $(".BuyerShow").show() : $(".BuyerShow").hide();
                //   var newUrl = url.href;
                // window.open(newUrl, "_self");

            });
        }


    </script>
    <style type="text/css">
        @page {
            size: A4;
            margin: 0;
        }

        @media print {
            html, body {
                width: 210mm;
                height: 497mm;
            }
            /* ... the rest of the rules ... */
            table {
                page-break-inside: avoid;
            }

            .no-print, .no-print * {
                display: none !important;
            }
        }

        .MainImage {
            height: 160px;
            width: 180px;
            border-width: 0px;
        }

        .styleCL {
            text-align: Left;
            font-family: Raavi;
            font-size: small;
            padding-left: 10px;
        }

        .styleCLR {
            font: normal 11px Arial, Helvetica, sans-serif;
            border-collapse: collapse;
            border: 1px solid #000000;
            padding: 1px;
            color: Black;
            text-align: left;
        }

        .styleCLN {
            text-align: Left;
            font-family: Arial, Helvetica, sans-serif;
        }

        .loading {
            background-color: #eeeefd;
            height: 100%;
            width: 100%;
            text-align: Left;
        }

            .loading img {
                margin-top: 120px;
                height: 33px;
            }

        .Display {
            display: none;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }
    </style>
    <style type="text/css">
        .DLClass {
            margin-top: -22px;
        }

        .style1 {
            border: 1px solid #000000;
            padding: 1px;
        }

        .style2 {
            border: 1px solid #000000;
            padding: 1px;
            color: #000000;
            background-color: #F9F9F9;
        }

        .style3 {
            border: 1px solid #000000;
            padding: 1px;
            color: #000000;
            background-color: #F9F9F9;
        }

        .style14 {
            color: #363636;
            line-height: 12px;
            font-style: normal;
            font-variant: normal;
            font-weight: normal;
            font-size: 12px;
            font-family: Arial, Helvetica, sans-serif;
            height: 26px;
        }

        .style5 {
            border: 1px solid #000000;
            padding: 1px;
            color: #000000;
            background-color: #F9F9F9;
            width: 160px;
            height: 24px;
        }

        .style15 {
            text-align: left;
            width: 83px;
        }
    </style>
    <style type="text/css">
        #menu-bar1 {
            line-height: 100%;
            width: 40px;
            position: relative;
        }

            #menu-bar1 li {
                margin: 0px 0px 0px 0px;
                padding: 0px 0px 0px 0px;
                /*float: left;*/
                position: relative;
                list-style: none;
            }

            #menu-bar1 a {
                font-weight: bold;
                font-family: arial;
                font-style: normal;
                font-size: 15px;
                text-decoration: none;
                display: block;
                padding: 0px 0px 0px 0px;
                margin: 0;
                margin-bottom: 2px;
                color: #373535;
            }

            #menu-bar1 ul li:hover a, #menu-bar li:hover li a {
                background: none;
                border: none;
                color: #666;
                -box-shadow: none;
            }

            #menu-bar1 ul a:hover {
                /*border-radius: 0;
                -webkit-border-radius: 0;
                -moz-border-radius: 0;
                text-shadow: 2px 2px 3px #FFFFFF;*/
            }

            #menu-bar1 li:hover > ul {
                display: block;
            }

            #menu-bar1 ul {
                display: none;
                margin: 0;
                padding: 0;
                position: absolute;
                top: 30px;
                /*right: 20px;*/
                border: solid 1px #B4B4B4;
                border-radius: 0px;
            }

                #menu-bar1 ul li {
                    float: none;
                    margin: 0;
                    padding: 0;
                }

                #menu-bar1 ul a {
                    padding: 10px 10px 10px 15px;
                    font-size: 12px;
                    font-style: normal;
                    font-family: arial;
                    font-weight: normal;
                }



            #menu-bar1:after {
                content: ".";
                display: block;
                clear: both;
                visibility: hidden;
                line-height: 0;
                height: 0;
            }



        #menu-bar {
            line-height: 100%;
            width: 40px;
            position: relative;
        }

            #menu-bar li {
                margin: 0px 0px 0px 0px;
                /*padding: 0px 6px 0px 6px;*/
                /*float: left;*/
                position: relative;
                list-style: none;
            }

            #menu-bar a {
                /*font-weight: bold;
                font-family: arial;
                font-style: normal;*/
                font-size: 15px;
                text-decoration: none;
                display: block;
                padding: 0px 0px 0px 0px;
                margin: 5px 1px 2px;
                /*color: #373535;*/
            }

            #menu-bar ul li:hover a, #menu-bar li:hover li a {
                background: none;
                border: none;
                color: #666;
                -box-shadow: none;
            }

            #menu-bar ul a:hover {
                /*border-radius: 0;
                -webkit-border-radius: 0;
                -moz-border-radius: 0;
                text-shadow: 2px 2px 3px #FFFFFF;*/
            }

            #menu-bar li:hover > ul {
                display: block;
            }

            #menu-bar ul {
                display: none;
                margin: 0;
                padding: 0;
                position: absolute;
                top: 0px;
                right: 20px;
                border: solid 1px #B4B4B4;
                border-radius: 0px;
            }

                #menu-bar ul li {
                    float: none;
                    margin: 0;
                    padding: 0;
                }

                #menu-bar ul a {
                    padding: 10px 10px 10px 15px;
                    font-size: 12px;
                    font-style: normal;
                    font-family: arial;
                    font-weight: normal;
                    width: 200px;
                }



            #menu-bar:after {
                content: ".";
                display: block;
                clear: both;
                visibility: hidden;
                line-height: 0;
                height: 0;
            }

        * html #menu-bar {
            height: 0%;
        }

        .lblChk {
            float: left;
        }

        .PageBreak {
            page-break-inside: initial;
        }

        .PageBreakBefore {
            page-break-before: always;
        }

        .PageBreakAfter {
            page-break-after: always;
        }

        @page {
            size: auto;
            margin: 1 !important;
        }

        #wait {
            text-align: center;
            display: none;
            width: 200px;
            height: 89px;
            border: 0px solid black;
            position: absolute;
            top: 50%;
            left: 50%;
            padding: 2px;
            z-index: 1005;
        }
    </style>

</head>

<body>


    <form id="form1" runat="server">


        <div id="dvFillter" style="height: 40px;" class="no-print">
            <table>
                <tr>
                    <td>
                        <input id="chkPremises" value="1" type="checkbox" checked />
                        Show Premises
                    </td>
                    <td>
                        <input id="chkLastShipDate" value="1" type="checkbox" checked />
                        Show LastShipDate
                    </td>
                    <td>
                        <input id="chkBuyer" value="1" type="checkbox" checked  />
                        Show Buyer
                    </td>
                    <td>
                        <input id="chkBOQty" value="1" type="checkbox" checked />
                        Show BO Qty
                    </td>
                    <td>
                        <input id="chkShipQty" value="1" type="checkbox" checked />
                        Show Ship.Qty
                    </td>
                    <td>
                        <input id="chkCancelled" value="1" type="checkbox" checked />
                        Show Cancelled
                    </td>
                    <td>
                        <input id="btnExecute" value="Execute" type="button" />
                        <input id="btnPrint" value="Print" type="button" />
                    </td>
                </tr>
            </table>
        </div>
        <div id="dv_Report">
            <asp:DataList ID="dl_tvolunteer" runat="server" CellPadding="5" ForeColor="#333333" CssClass="DLClass"
                RepeatColumns="3" RepeatDirection="Horizontal" Width="375px" OnItemDataBound="dl_tvolunteer_ItemDataBound">
                <ItemTemplate>
                    <%--    <div   class='<%# (Container.ItemIndex +1)%10 == 0 ? "PageBreakAfter" :"" %>'></div> --%>
                    <%-- margin-top: 11px;--%>
                    <table style="border: 1px solid #0489B1; border-collapse: collapse; margin-top: 11px;" width="250px">
                        <tr class="styleCL">
                            <th style="text-align: left; font-weight: bold; font-size: 13px; width: 100%">
                                <div style="text-align: left; width: 100%; font-weight: bold; padding-left: 10px;">
                                    <span style="float: left;" class="PremisesShow"><%# Eval("Premises") %></span>

                                    <span style="padding-right: 15px; float: right;"><%# Eval("FileIndex") %></span>
                                    <span style="padding-right: 15px; float: right;"><%# Eval("Process") %></span>
                                </div>
                                <%-- <div style="text-align:right;width:35px;font-weight:bold;float:left"><%# Eval("FileIndex") %></div>--%>
                            </th>
                        </tr>
                        <tr>
                            <th style="height: 160px">
                                <asp:ImageButton ID="img1" runat="server" CommandName="KeyDetail" AlternateText="Image Not Found" CssClass="MainImage"
                                    Height="160px" Width="180px" ImageUrl='<%# DataBinder.Eval(Container.DataItem, "ImgID","http://" + HttpContext.Current.Request.Url.Authority+ "/Test/ImageHanderView.ashx?ImgID={0}") %>' />

                                <asp:HiddenField ID="HFabricId" runat="server" Value='<%# Eval("FABRIC") %>' />
                                <asp:HiddenField ID="HPrintId" runat="server" Value='<%# Eval("print") %>' />
                                <asp:HiddenField ID="HColourId" runat="server" Value='<%# Eval("Colour") %>' />
                                <asp:HiddenField ID="HQualityId" runat="server" Value='<%# Eval("Quality") %>' />
                                <asp:HiddenField ID="HProcess" runat="server" Value='<%# Eval("Process") %>' />
                                <asp:HiddenField ID="HRowId" runat="server" Value='<%# Eval("RowId") %>' />

                            </th>
                        </tr>
                        <tr>
                            <td>
                                <table style="width: 100%; font-weight: bold; float: left; font-size: 13px;">
                                    <tr class="styleCLN" style="vertical-align: top;">
                                        <td style="height: 48px;" colspan="4">
                                            <asp:Label ID="lbl_Name" runat="server" Text='<%# Eval("Material") %>'></asp:Label>
                                        </td>
                                        <td>
                                    </tr>

                                    <tr class="styleCLN">
                                        <td colspan="4">
                                            <div style="float: left;">
                                             <%--   <%# Request.QueryString["BuyerShow"] == null ? "":Eval("buyername").ToString().Trim()  %>--%>
                                                  <div style="float: left;" class="BuyerShow">
                                                      <%# (Eval("buyername").ToString().Trim() != "") ?  (Eval("buyername").ToString().Trim()) : "" %>
                                                    </div>
                                                
                                            </div>
                                        </td>
                                    </tr>

                                    <tr class="styleCLN">
                                        <td colspan="4">
                                            <div style="float: left;" class="LastShipDateShow">
                                                <%# (Eval("LastShippedDt").ToString().Trim() == "") ?  
                                           ( (Eval("FIRST_DELIVERY_DATE").ToString().Trim() == "") ?  "<br/>"  :  "To be Shipped :")   :  "Last shipped Date : " %>
                                            </div>
                                            &nbsp;
                                            <div style="float: right;" class="LastShipDateShow">
                                                <%# (Eval("LastShippedDt").ToString().Trim() == "") ?   Eval("FIRST_DELIVERY_DATE").ToString().Trim() :  
                                                Eval("LastShippedDt").ToString().Trim() %>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr class="styleCLN">
                                        <td colspan="2">
                                            <div style="float: left;" class="BOQtyShow">
                                                <%# (Eval("OrderQty").ToString().Trim() != "0" && Eval("OrderQty").ToString().Trim() != "") ?  ("BO Qty:") : " " %>

                                                <%# ((Eval("OrderQty").ToString().Trim() == "0" || Eval("OrderQty").ToString().Trim() == "") 
                                            && (Eval("Shipped_Quantity").ToString().Trim() == "0" || Eval("Shipped_Quantity").ToString().Trim() == "")
                                            )
                                        ?  ("<br/>") : " " %>
                                            </div>
                                            &nbsp;
                                            <div style="float: right;" class="BOQtyShow">
                                                <%# (Eval("OrderQty").ToString().Trim() != "0") ?  Eval("OrderQty").ToString().Trim() : "" %>
                                            </div>
                                        </td>
                                        <td colspan="2">
                                            <div style="float: left;" class="ShipQtyShow">
                                                <%# (Eval("Shipped_Quantity").ToString().Trim() != "0" && Eval("Shipped_Quantity").ToString().Trim() != "") ?  ("Ship.Qty:") : "" %>
                                            </div>
                                            &nbsp;
                                            <div style="float: right;" class="ShipQtyShow">
                                                <%# (Eval("Shipped_Quantity").ToString().Trim() != "0") ? Eval("Shipped_Quantity").ToString().Trim(): "" %>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr class="styleCLN">
                                        <td colspan="2">
                                            <div style="float: left;" class="CancelledShow">
                                                <%# (Eval("CancelledQty").ToString().Trim() != "0" && Eval("CancelledQty").ToString().Trim() != "") ?  ("Cancelled:") : "" %>
                                            </div>
                                            &nbsp;
                                            <div style="float: right;" class="CancelledShow">
                                                <%# (Eval("CancelledQty").ToString().Trim() != "0") ?  (Eval("CancelledQty").ToString().Trim()) : "" %>
                                            </div>
                                        </td>
                                        <td colspan="2">
                                            <div style="float: left;" class="ShipQtyShow">
                                                <%# (Eval("ShortShipped").ToString().Trim() != "0") ?                                             
                                               (  ( int.Parse(Eval("ShortShipped").ToString().Trim()) > 0 )                                                
                                                ? ( "<span style='color:red'>Short Ship:</span>")                                            
                                                : ("Extra Ship:") 
                                                )                                            
                                            : "<br/>" %>
                                            </div>
                                            &nbsp;
                                            <div style="float: right;" class="ShipQtyShow">
                                                <%# (Eval("ShortShipped").ToString().Trim() != "0") ?                                             
                                               (  ( int.Parse(Eval("ShortShipped").ToString().Trim()) > 0 )                                                
                                                ? ( "<span style='color:red'>" + Eval("ShortShipped").ToString().Trim() + "</span>")                                            
                                                : (  Math.Abs(int.Parse(Eval("ShortShipped").ToString().Trim())).ToString() ) 
                                                )                                            
                                            : "<br/>" %>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr class="styleCLN">
                                        <td colspan="4">
                                            <div style="float: left;">
                                                Qty Available : <%# Eval("Act_LeftOver").ToString().Trim() %>
                                            </div>
                                            <div style="float: right;">
                                                <%# (Eval("Width").ToString().Trim() != "0") ?  (   "W :"+ Eval("Width").ToString().Trim() ) : "" %>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                    </table>
                    <asp:Literal ID="ltrBreak" runat="server" />

                </ItemTemplate>
            </asp:DataList>
        </div>


    </form>
</body>
</html>


