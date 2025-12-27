<%@ Page Language="C#" AutoEventWireup="true" CodeFile="StockReport.aspx.cs" Inherits="StockReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link href="Styles/bootstrap.min.css" rel="stylesheet" />
    <script src="JS/StockReport/bootstrap.min.js" type="text/javascript"></script>
    <script src="JS/StockReport/jquery.min.js" type="text/javascript"></script>
    <link href="Styles/StockReport.css" rel="stylesheet" />
    <script src="JS/FabReqJs/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../JS/StockReport/StockReport-3.0.js"></script>
    <%--<script src="JS/StockReport/StockReport-1.8.js"></script>--%>
    <link href="JS/FabReqJs/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="JS/FabReqJs/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>

    <style type="text/css">
        .Stylemultiselect {
            width: 183px;
            height: 200px;
            /*overflow: auto;*/
            border-radius: 0px;
            border: 1px solid #6bbad7;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 0px 0px 0px #6bbad7;
            background-color: white;
            position: absolute;
            margin-top: -3px;
            /*z-index:1;*/
        }

        .select-editable {
            position: relative;
            background-color: white;
            border: 1px solid #CCC;
            width: 120px;
            height: 18px;
            height: 24px;
        }

            .select-editable input {
                border-style: none;
                border-color: inherit;
                border-width: medium;
                position: absolute;
                top: 0px;
                left: 0px;
                width: 100px;
                padding: 1px;
                font-size: 12px;
                height: 22px;
                right: 16px;
            }



        .Typemultiselect {
            width: 183px;
            height: 200px;
            /*overflow: auto;*/
            border-radius: 0px;
            border: 1px solid #6bbad7;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 0px 0px 0px #6bbad7;
            background-color: white;
            position: absolute;
            margin-top: -3px;
            /*z-index:1;*/
        }

        .blink_me {
            padding: 2px;
            -webkit-animation-name: blinker;
            -webkit-animation-duration: 1s;
            -webkit-animation-timing-function: steps(1, start);
            -webkit-animation-iteration-count: infinite;
            -moz-animation-name: blinker;
            -moz-animation-duration: 1s;
            -moz-animation-timing-function: steps(1, start);
            -moz-animation-iteration-count: infinite;
            animation-name: blinker;
            animation-duration: 1s;
            animation-timing-function: steps(1, start);
            animation-iteration-count: infinite;
        }

        @-moz-keyframes blinker {
            0% {
                background-color: none;
            }

            50% {
                background-color: #35d732;
            }

            100% {
                background-color: none;
            }
        }

        @-webkit-keyframes blinker {
            0% {
                background-color: none;
            }

            50% {
                background-color: #35d732;
            }

            100% {
                background-color: none;
            }
        }

        @keyframes blinker {
            0% {
                background-color: none;
            }

            50% {
                /*width: 500px;
                height: 200px;*/
                background: red;
                -moz-border-radius: 50px;
                -webkit-border-radius: 50px;
                border-radius: 50px;
                background-color: #35d732;
            }

            100% {
                background-color: none;
            }
        }

        body {
            /*overflow: hidden;*/
        }

        .Normalbutton {
            background-color: #6395E0;
            border: none;
            color: white;
            padding: 3px 22px;
            text-align: center;
            text-decoration: none;
            display: inline-block;
            font-size: 13px;
            margin: 2px 1px;
            -webkit-transition-duration: 0.4s;
            transition-duration: 0.4s;
            cursor: pointer;
            border-radius: 5px;
        }

        .HighLightbutton {
            background-color: red;
            border: none;
            color: white;
            padding: 3px 22px;
            text-align: center;
            text-decoration: none;
            display: inline-block;
            font-size: 13px;
            margin: 2px 1px;
            -webkit-transition-duration: 0.4s;
            transition-duration: 0.4s;
            cursor: pointer;
            border-radius: 5px;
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
                padding: 0px 6px 0px 6px;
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

        .TdOrderQty {
            display: none;
        }

        .Imgaetd1 {
            width: 147px;
        }

        .Imgaetd2 {
            width: 294px;
        }

        .Imgaetd3 {
            width: 176px;
        }

        .Imgaetd4 {
            width: 86px;
        }

        .Imgaetd5 {
            width: 368px;
        }

        .OrderQty {
            width: 147px;
            display: normal;
        }

        .OrderQty1 {
            width: 94px;
            display: normal;
        }

        .ADQty {
            padding-right: 11px;
        }

        .TD0 {
            width: 40px;
        }

        .TD1 {
            width: 250px;
        }

        .TD2 {
            width: 160px;
        }

        .TD3 {
            width: 278px;
        }

        .TD4 {
            width: 150px;
        }

        .TD5 {
            width: 99px;
        }

        .CpendingChallan {
            position: absolute;
            border: 1px solid black;
            margin-left: 77%;
            margin-top: 20%;
            background-color: InfoBackground;
            opacity: 0.9;
            filter: alpha(opacity=50);
            width: 300px;
            border-radius: 5px;
        }

        /*.ui-dialog-content {
            height: 500px !important;
        }

        .ui-dialog-titlebar {
            background-color: #1DADE6 !important;
            color: white !important;
            padding-left:5px !important;
        }*/


        .tabs input[type=radio] {
            position: absolute;
            top: -9999px;
            left: -9999px;
        }

        .tabs {
            width: 650px;
            float: none;
            list-style: none;
            position: relative;
            padding: 0;
            /*margin: 75px auto;*/
        }

            .tabs li {
                float: left;
            }

            .tabs label {
                display: block;
                padding: 10px 20px;
                border-radius: 2px 2px 0 0;
                color: #08C;
                font-size: 24px;
                font-weight: normal;
                font-family: 'Lily Script One', helveti;
                background: rgba(255,255,255,0.2);
                cursor: pointer;
                position: relative;
                top: 0px;
                -webkit-transition: all 0.2s ease-in-out;
                -moz-transition: all 0.2s ease-in-out;
                -o-transition: all 0.2s ease-in-out;
                transition: all 0.2s ease-in-out;
                background-color: lightblue;
            }

                .tabs label:hover {
                    background: rgba(255,255,255,0.5);
                    top: 0;
                }

        [id^=tab]:checked + label {
            background: #08C;
            color: white;
            top: 0;
        }

        [id^=tab]:checked ~ [id^=tab-content] {
            display: block;
        }

        .tab-content {
            z-index: 2;
            display: none;
            text-align: left;
            width: 100%;
            font-size: 20px;
            line-height: 140%;
            padding-top: 10px;
            background: #08C;
            padding: 15px;
            color: white;
            position: absolute;
            top: 53px;
            left: 0;
            box-sizing: border-box;
            -webkit-animation-duration: 0.5s;
            -o-animation-duration: 0.5s;
            -moz-animation-duration: 0.5s;
            animation-duration: 0.5s;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">


        <div>


            <center>
                <input type="hidden" id="HAllSelType" value="1" />
                <input type="hidden" id="IPLogin" />
                <input type="hidden" id="HSortBy" />
                <input type="hidden" id="HSortType" />
                <input type="hidden" id="HOldId" />
                <input type="hidden" id="HLogin" />
                <input type="hidden" id="HYarn" />
    

                <div id="DvPendingcart" class="CpendingChallan" style="display: none;">
                    <table width="100%" border="1" cellpadding="0" cellspacing="0">
                        <tr>
                            <td style="float: right; border: none;" colspan="3">
                                <input type="button" id="BtnPendingCart" style="width: 55px; height: 25px; background-color: #6395E0; color: white" value="Save" />

                                <input type="button" id="BtnCancelCart" style="width: 60px; height: 25px; background-color: #6395E0; color: white" value="Discard" />

                            </td>

                        </tr>

                        <%--    <tr>
                            <td style="font-weight: bold">Item 
                            </td>

                            <td style="font-weight: bold; text-align: right">Qty 
                            </td>

                        </tr>--%>
                    </table>
                    <div style="height: 200px; width: 100%; overflow-y: auto">
                        <table id="TblPendingCart" border="1" cellpadding="0" cellspacing="0" width="100%">
                        </table>
                    </div>
                </div>

                <table style="max-width: 1000px; min-width: 750px" width="100%" class="table">
                    <tr>
                        <td colspan="10" style="width:100%"  align="right">
                              <ul class="tabs">
                                    <li>
                                      <input type="radio" checked name="tabs" id="tab1">
                                      <label for="tab1">Fabric</label>
                                    </li>                                  
                                    <li>
                                      <input type="radio" name="tabs" id="tab2">
                                      <label for="tab2">Accessory</label>                 
                                    </li>
                                    <li>
                                      <input type="radio" name="tabs" id="tab3">
                                      <label for="tab3">Yarn</label>
                                    </li>
                            </ul>
                        </td>
                    </tr>
                    <tr>
                        
                        <td colspan="10">
                            <table>
                                <tr>
                                    <td class="HeadrStyle" style="width: 180px; border-right: 1px solid black">
                                        <input type="hidden" id="HScannedKeyNumber" />
                                        <input id="RDAssorted" type="radio" value="1" name="AssFav" checked="checked" />
                                        <label class="lblrd">Process</label>
                                        <input id="RDFabric" type="radio" value="0" name="AssFav" />
                                        <label class="lblrd">Grey</label>
                                    </td>
                                    <td colspan="2" align="center">
                                        <span class="HeadrStyle">Status</span>
                                        <select id="DDLStatus" class="DropDown" name="D3" style="width: 80px">
                                            <option selected="selected" value="5"></option>
                                            <option value="0">UnShipped</option>
                                            <option value="1">Shipped</option>
                                        </select></td>
                                    <td class="HeadrStyle" style="width: 70px">From Date </td>
                                    <td>
                                        <input type="text" id="TxtFromDate" style="width: 80px; font-size: 12px; margin-left: 4px; border: 1px solid #808080; height: 23px;" /></td>
                                    <td class="HeadrStyle" style="width: 70px">To Date</td>
                                    <td style="border-right: 1px solid black; width: 100px">
                                        <input type="text" id="TxtToDate" style="width: 80px; font-size: 12px; border: 1px solid #808080; height: 23px;" /></td>
                                    <td class="HeadrStyle" style="padding-left: 10px !important">Bar Code:</td>
                                    <td colspan="2">
                                        <input type="password" id="TxtScanned" style="width:100px; border:1px solid black" /></td>
                                    <td align="right" style="width: 160px">
                                        <input id="BtnSketch" type="button" value="Catalogue" title="Catalogue" class="Normalbutton" style="width: 70px; padding-left: 7px !important" />
                                        
                                        <input id="BtnExcel" type="button" value="Excel" title="Excel" class="Normalbutton" style="width: 50px;display:none; padding-left: 10px !important" />
                                        
                                    </td>
                                   <%-- <td><input id="BtnAcc" type="button" value="Accessory" title="Excel" class="Normalbutton" style="width: 75px; padding-left: 10px !important" />
                                    <img src="../images/Flash_new.gif" alt="new" style="width:30px;height:30px;position:absolute;margin-top: -10px;" />
                                          
                                    </td>--%>

                                </tr>
                            </table>
                        </td>
                    </tr>

                    <tr>
                        <td class="HeadrStyle">Type
                        </td>
                        <td class="HeadrStyle"><span style="margin-left: 22px;">Process</span>
                        </td>
                        <td class="HeadrStyle" style="padding-left: 25px !important;">Premises
                        </td>
                        <td class="HeadrStatus" style="padding-left: 10px !important;">Buyer </td>
                        <td class="HeadrStyle" style="padding-left: 20px !important;">Fabric</td>
                        <td class="HeadrStyle" style="padding-left: 10px !important">Search </td>

                        <td class="HeadrStyle">&nbsp;</td>
                        <td class="HeadrStyle">&nbsp;</td>
                        <td class="HeadrStyle">&nbsp;</td>
                    </tr>
                    <tr>
                        <td style="width: 130px">
                            <div id="HideShow">
                                <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                    <select id="DDLMType" name="D2" style="width: 120px; border-radius: 3px; height: 24px">
                                        <option style="display: none"></option>
                                    </select>
                                    <input id="txtType" type="text" />
                                </div>
                                <div id="DDL_Type" class="Typemultiselect" style="width: 119px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                    <div id="DDLType" style="width: 120px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
                                        <%--  <input id="TypeSelAll" onchange="CheckedAll();" type="checkbox" />
                                        Select All<br />

                                        <input id="TypeSample" type="checkbox" value="5" checked="checked" class='cType'  />
                                        Sample<br />
                                        <input id="TypeFresh" type="checkbox" value="0" class='cType'  />
                                        Fresh<br />
                                        <input id="TypeAssorted" type="checkbox" value="1" checked="checked" class='cType'  />
                                        Assorted<br />
                                        <input id="TypeReusable" type="checkbox" value="4" class='cType'  />
                                        Reusable<br />
                                        <input id="TypeDead" type="checkbox" value="2" class='cType' />
                                        Dead<br />
                                        <input id="TypeLiability" type="checkbox" value="3" class='cType'  />
                                        Liability<br />--%>
                                    </div>
                                </div>
                            </div>
                        </td>
                        <td style="width: 135px;">

                            <select id="DDLProcess" class="DropDown" style="width: 118px; float: right; top: 1px; left: 2px;">
                                <option value="">-Select-</option>
                            </select>
                        </td>
                        <td style="width: 160px; padding-left: 20px !important;">
                            <select id="DDLPremises" class="DropDown" style="width: 113px;">
                                <option value=""></option>
                            </select>
                        </td>
                        <td style="width: 161px">
                            <div id="DivStyle">
                                <div id="DDL_ALLKey1" class="input-group" style="width: 144px;">
                                    <select id="DDLBuyer" class="DropDown">
                                        <option value="0"></option>
                                    </select>

                                    <div id="DDL_ALLKey" class="Stylemultiselect" style="background-color: whitesmoke; display: none; width: 144px; height: 164px; margin-left: 3px; border: 1px solid #DCDCDC; margin-top: 0px; z-index: 9999990; position: absolute;">
                                        <table style="margin-top: 6px;">
                                            <tr>
                                                <td style="height: 35px;">
                                                    <label class="lblSlide">Style:</label>
                                                    <select id="DDLStyle" class="DropDownSlide">
                                                        <option value="0"></option>
                                                    </select>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 35px;">
                                                    <label class="lblSlide">Key Number:</label>
                                                    <select id="DDLKeyNo" class="DropDownSlide">
                                                        <option value=""></option>
                                                    </select>
                                                </td>
                                            </tr>

                                        </table>
                                    </div>
                                </div>
                            </div>
                        </td>

                        <td style="padding-left: 15px ! important; padding-right: 23px ! important; width: 17px;">
                            <%--  <select id="DDLContent" class="DropDown"> <option value="">-Select-</option></select>--%>
                            <div id="DivFabric">
                                <div class="input-group" style="width: 144px;">
                                    <select id="DDLFabric" class="DropDown" name="D4">
                                        <option value="0"></option>
                                    </select>
                                </div>
                                <div id="DDL_ALL" class="Stylemultiselect" style="background-color: whitesmoke; display: none; width: 144px; height: 164px; margin-left: 4px; border: 1px solid #DCDCDC; margin-top: 0px; z-index: 9990; position: absolute;">
                                    <table style="margin-top: 6px;">
                                        <tr>
                                            <td style="height: 35px;">
                                                <label class="lblSlide">
                                                    Print:</label>
                                                <select id="DDLPrint" class="DropDownSlide" name="D5">
                                                    <option value="0"></option>
                                                </select>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="height: 35px;">
                                                <label class="lblSlide">
                                                    Color:</label>
                                                <select id="DDLColor" class="DropDownSlide" name="D6">
                                                    <option value="0"></option>
                                                </select>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="height: 35px;">
                                                <label class="lblSlide">
                                                    Quality:</label>
                                                <select id="DDLQuality" class="DropDownSlide" name="D7">
                                                    <option value="0"></option>
                                                </select>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                        </td>
                        <td align="right" style="width: 80px">
                            <input id="TxtUniversalSearch" type="text" />

                        </td>
                        <td></td>
                        <td></td>
                        <td align="right" style="padding-right: 8px !important">

                            <input type="button" value="Execute" id="BtnExecute" class="Normalbutton" /></td>
                    </tr>
                </table>

                <div style="width: 1000px">
                    <table width="100%" style="max-width: 1000px; min-width: 750px; margin-top: -15px;">
                        <thead style="background-color: white; margin-top: -26px">
                            <tr>
                                <td class="TD0"><b>#</b> </td>
                                <td id="Imgaetd"></td>
                                <td class="TD1" id="Imgaetd5"><b>Material
                                
                                    <img src="images/Down1.png" id="Sortmaterial" style="width: 16px; height: 14px; cursor: pointer" /></b></td>
                                <td class="TD2" id="Imgaetd1"><b>Process
                                    <img src="images/Down1.png" id="SortProcess" style="width: 16px; height: 14px; cursor: pointer" /></b></td>
                                <td class="TD3" id="Imgaetd2"><b>Print/Color
                                    <img src="images/Down1.png" id="SortPrintColour" style="width: 16px; height: 14px; cursor: pointer" /></b></td>
                                <td class="TD4" id="Imgaetd3"><b style="padding-left: 38px;">LastShipDt
                                    <img src="images/Down1.png" id="LastShippDt" style="width: 16px; height: 14px; cursor: pointer" /></b></td>


                                <td id="TdOrderQty" class="TdOrderQty"><b>Order Qty
                                    <img src="images/Down1.png" id="OrderQty" style="width: 16px; height: 14px; cursor: pointer" /></b></td>
                                <td id="TdShipPer" class="TdOrderQty"><b>Ship%
                                    <img src="images/Down1.png" id="ShipPer" style="width: 16px; height: 14px; cursor: pointer" /></b></td>

                                <td class="TD5" id="Imgaetd4" style="text-align: right;"><b id="AQty">Qty
                                    <img src="images/Down1.png" id="SortQty" style="width: 16px; height: 14px; cursor: pointer" /></b></td>
                                <td style="text-align: right; width: 22px;"></td>
                            </tr>

                        </thead>

                    </table>

                </div>

                <div style="overflow-y: auto; max-height: 400px; width: 990px; margin-top: 14px;">
                    <table id="TblStockReport" width="100%" style="max-width: 1000px; min-width: 750px; margin-top: -5px;" class="table">

                        <%--    <thead style="position: fixed; background-color: white; margin-top: -26px">
                            <tr>
                                <td><b>#</b> </td>
                                <td id="Imgaetd"></td>
                                <td style="width: 260px;"><b>Material
                                    <img src="../images/SortAsc.png" id="Sortmaterial" style="width: 12px; height: 10px; cursor: pointer" /></b></td>
                                <td style="width: 150px;"><b>Process
                                    <img src="../images/SortAsc.png" id="SortProcess" style="width: 12px; height: 10px; cursor: pointer" /></b></td>
                                <td style="width: 250px;"><b>Print/Color
                                    <img src="../images/SortAsc.png" id="SortPrintColour" style="width: 12px; height: 10px; cursor: pointer" /></b></td>
                                <td style="width: 150px;"><b>Rack No/Bin No
                                    <img src="../images/SortAsc.png" id="SortRackBin" style="width: 12px; height: 10px; cursor: pointer" /></b></td>
                                <td style="text-align: right; width: 140px;"><b>Qty
                                    <img src="../images/SortAsc.png" id="SortQty" style="width: 12px; height: 10px; cursor: pointer" /></b></td>
                                <td style="text-align: right; width: 50px;"></td>
                            </tr>

                        </thead>--%>
                        <tr>
                            <td colspan="8"></td>
                        </tr>

                    </table>

                </div>


                <hr />
                <span style="padding-left: 810px; color: #337AB7; vertical-align: top">Grand Total:
                        <label id="LblGrandTotal" style="color: #337AB7; text-decoration: none; font-size: 14px !important;">0</label>
                </span>

                <div class="DivOpen" style="display: none">
                    <img alt="ImgeOpen" src="images/No_Image_Available.png" style="width: 215px; height: 215px; border-radius: 0px;" id="Imge1Open" />
                </div>

                <div id="DivBaleDetail" style="display: none">
                    <table id="TblBaleDetail" style="width: 100%">
                    </table>
                </div>
            </center>
        </div>


        <div id="Catalogdialog" class="window" style="display: none">


            <table border="1" cellpadding="0" cellspacing="0" style="width: 100%">
                <tr>
                    <td colspan="2" style="height: 30px; text-align: center;">
                        <label class="lblrd">VIEW CATALOGUE</label></td>

                </tr>
                <tr>
                    <td>
                        <label class="lblrd" style="margin-left: 15px;">Filter:</label></td>
                    <td>
                        <select id="DLLFilter" style="margin-left: 14px; border: 1px solid #D1C7AC;">
                            <option value="1">With Filter</option>
                            <option value="0">Without Filter</option>
                        </select></td>
                </tr>

                <tr>
                    <td>
                        <label class="lblrd" style="margin-left: 15px;">Index:</label></td>
                    <td>
                        <select id="DLLIndex" style="margin-left: 14px; border: 1px solid #D1C7AC;">
                            <option value="1">Qty</option>
                            <option value="2">Shipping Date</option>
                        </select></td>
                </tr>

                <tr>
                    <td class="lblrd"><%--<input id="ChkQty" type="checkbox" style="margin-left: 15px;" />--%>
                        <label class="lblrd" style="margin-left: 15px;">Qty:</label>
                    </td>
                    <td>
                        <select id="DDLQtyLessGreater" style="margin-left: 15px;">
                            <option value=">" selected="selected">></option>
                            <option value="<"><</option>
                        </select>
                        <input type="text" id="TxtGreaterQty" style="border: 1px solid #D1C7AC; width: 80px; text-align: right" value="0" />
                    </td>
                </tr>

                <tr>
                    <td class="lblrd"><%--<input id="ChkShipped" type="checkbox" style="margin-left: 15px;" />--%>
                        <label class="lblrd" style="margin-left: 15px;">Date:</label>
                    </td>
                    <td>
                        <select id="DDLDateLessGreater" style="margin-left: 15px;">
                            <option value=">">></option>
                            <option value="<" selected="selected"><</option>
                        </select>
                        <input type="text" id="TxtGreaterDate" style="border: 1px solid #D1C7AC; width: 80px; text-align: right; font-size: 13px" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;</td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <input type="button" value="View" id="BtnView" style="width: 68px; margin-bottom: 5px; background-color: rgb(230, 231, 236); border: none; color: black; text-align: center; text-decoration: none; font-size: 14px;" />


                    </td>

                </tr>

                <%--        <td colspan="4">
                        <br />
                        <br />

                         <label id="LblGreaterQty" class="lblrd"  style="margin-left: 15px; ">Qty >:</label><input type="text"  id="TxtGreaterQty" style="margin-left: 15px; border: 1px solid #D1C7AC;width:120px;text-align:right" value="0" />                        
                       <br />

                        <input type="button" value="View" id="BtnView" style="margin-left: 116px; width: 68px; margin-bottom: 5px; background-color: rgb(230, 231, 236); border: none; color: black; text-align: center; text-decoration: none; font-size: 14px;" />
                            </td>
                </tr>--%>

                <%--                       <input id="RWithfillter" type="radio" value="1" name="Withfillter"  />
                                <label class="lblrd">With Fillter</label>
                                <input id="Rwithoutfillter" type="radio" value="0" name="Withfillter" />
                                <label class="lblrd">Without Fillter</label>--%>
            </table>
        </div>




    </form>
</body>
</html>
