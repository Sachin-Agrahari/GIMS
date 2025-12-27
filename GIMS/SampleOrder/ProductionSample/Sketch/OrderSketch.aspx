<%@ Page Language="C#" AutoEventWireup="true" Inherits="SampleOrder_ProductionSample_Sketch_OrderSketch" Codebehind="OrderSketch.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../../JS/SampleOrder_Js/OrderDetail/OrderSketch-1.3.js"></script>

    <link href="../../../../css/NanoGallery/nanogallery.css" rel="stylesheet" />
    <link href="../../../../css/NanoGallery/themes/clean/nanogallery_clean.css" rel="stylesheet" />
    <link href="../../../../css/NanoGallery/themes/light/nanogallery_light.css" rel="stylesheet" />
    <script src="../../../JS/SampleOrder_Js/DesignSample/jquery.nanogallery.js"></script>

    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>


    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>

    <title>Production Design Sketch</title>
    <style type="text/css">
        .nanoLogo {
            display: none !important;
        }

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
            height: 22px;
        }

            .select-editable input {
                border-style: none;
                border-color: inherit;
                border-width: medium;
                position: absolute;
                top: 0px;
                left: 0px;
                width: 98px;
                padding: 1px;
                font-size: 12px;
                height: 20px;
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

        #container {
            display: table;
        }

        #row {
            display: table-row;
        }

        #left, #right, #middle {
            display: table-cell;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">


        <input type="hidden" id="HDirect" />
        <%-- <div id="container" style="padding-left: 5%;">
            <div id="row">

             <div id="left">
                    <table>
                        <tr>

                            <td class="Heading">Date
                            </td>
                            <td>
                                <input type="text" id="TxtFromDate" class="Datetext" />
                            </td>
                            <td>-</td>
                            <td>
                                <input type="text" id="TxtToDate" class="Datetext" />
                            </td>
                            <td class="Heading">Buyer</td>
                            <td>
                                <div id="BuyerHideshow">
                                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLMBuyer" name="D2" style="width: 120px; border-radius: 3px; height: 24px" class="BDropDropDown">
                                            <option style="display: none"></option>
                                        </select>
                                        <input id="txtBuyer" type="text" readonly="readonly" placeholder="-Select-" />
                                    </div>
                                    <div id="DDL_Buyer" class="Typemultiselect" style="width: 119px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                        <div id="DDLBuyer" style="width: 120px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
                                        </div>
                                    </div>
                                </div>

                            </td>

                        </tr>
                    </table>
                </div>

                <div id="middle">
                    <table>
                        <tr>
                            <td class="Heading">Style</td>
                            <td>
                                <div id="StyleHideshow">
                                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLMStyle" name="D2" style="width: 120px; border-radius: 3px; height: 24px" class="BDropDropDown">
                                            <option style="display: none"></option>
                                        </select>
                                        <input id="txtStyle" type="text" readonly="readonly" placeholder="-Select-" />
                                    </div>
                                    <div id="DDL_Style" class="Typemultiselect" style="width: 119px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                        <div id="DDLStyle" style="width: 120px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
                                        </div>
                                    </div>
                                </div>

                            </td>
                            <td class="Heading">Fabric</td>
                            <td>
                                <div id="FabricHideshow">
                                    <div class="select-editable" style="width: 118px; border-radius: 3px;">
                                        <select id="DDLMFabric" name="D2" style="width: 120px; border-radius: 3px; height: 24px" class="BDropDropDown">
                                            <option style="display: none"></option>
                                        </select>
                                        <input id="txtFabric" type="text" readonly="readonly" placeholder="-Select-" />
                                    </div>
                                    <div id="DDL_Fabric" class="Typemultiselect" style="width: 119px; height: 285px; margin-top: 0px; z-index: 9990; position: absolute; display: none">
                                        <div id="DDLFabric" style="width: 120px; height: 285px; overflow: auto; z-index: 9990; margin-left: 2px; text-align: left; position: relative; font-family: Calibri; font-size: 13px">
                                        </div>
                                    </div>
                                </div>

                            </td>
                            <td class="Heading">Search</td>
                            <td>
                                <input type="text" id="TxtUniversalSearch" class="Normaltext" />
                            </td>
                            <td>
                                <input type="button" id="BtnExecute" class="Button" value="Execute" />
                            </td>

                        </tr>
                    </table>
                </div>


            </div>
        </div>--%>
        <div id="nanoGallery2">
        </div>

        <div id="DivStyle" style="display: none; width: 1000px;">
            <table id="JqGridStyleWise"></table>
            <div id="JqGridStyleWisePagging"></div>
        </div>

        <input type="file" id="TxtFileupload" style="display: none" />
    </form>
</body>
</html>
