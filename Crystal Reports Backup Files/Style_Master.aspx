<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="ExportOrder_UpDation_IEStyleSMVUpdation_Style_Master" Codebehind="Style_Master.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../../../JS/Style_Master/Style_Master-1.1.js"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>

    <style style="text-css">
        * {
            box-sizing: border-box;
        }

        .img-zoom-container {
            position: relative;
        }

        .img-zoom-lens {
            position: absolute;
            border: 1px solid #d4d4d4;
            /*set the size of the lens:*/
            width: 40px;
            height: 40px;
        }

        .img-zoom-result {
            border: 1px solid #d4d4d4;
            /*set the size of the result div:*/
            width: 300px;
            height: 300px;
        }

        .drop-area {
            width: 100px;
            height: 25px;
            border: 1px solid #999;
            text-align: center;
            padding-top: -10px;
            cursor: pointer;
        }

        #thumbnail img {
            width: 210px;
            height: 140px;
            margin: 5px;
            border-radius: 10px;
            border: 1px solid #dfeffc;
        }

        canvas {
            border: 1px solid red;
        }

        #thumbnail1 img {
            width: 210px;
            height: 140px;
            margin: 5px;
            border-radius: 10px;
            border: 1px solid #dfeffc;
        }

        canvas1 {
            border: 1px solid red;
        }

        .BTextbox {
            border: 1px solid #c5dbec;
            border-radius: 4px;
            width: 200px;
            height: 24px;
            font-family: Calibri;
        }

        .STextbox {
            border: 1px solid #c5dbec;
            border-radius: 4px;
            width: 40px;
            height: 24px;
            font-family: Calibri;
            vertical-align: top;
            text-align: right;
        }

        .DateText {
            border: 1px solid #c5dbec;
            border-radius: 4px;
            width: 90%;
            height: 24px;
            font-family: Calibri;
            text-align: center;
        }

        .NText {
            border: 1px solid #c5dbec;
            border-radius: 4px;
            width: 90%;
            height: 24px;
            font-family: Calibri;
            text-align: right;
        }

        .GIcon {
            height: 22px;
            width: 22px;
        }

        .CHead {
            font-family: Calibri;
            font-weight: bold;
            font-size: 12px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompcode" value="" />
    <input type="hidden" id="HUserName" value="" />
    <input type="hidden" id="HSMVPer" value="0" />
    <%--    <div class="img-zoom-container">

        <img id="myimage" src="../../../images/26image.jpg" width="300" height="240" alt="Girl">
        <div id="myresult" class="img-zoom-result"></div>
    </div>--%>

    <table>

        <thead>
            <tr>
                <th colspan="4" style="font-size: 16px; text-align: left;">Style Master</th>
            </tr>
        </thead>
        <tbody>
            <tr>

                <td colspan="4">
                    <table id="GrdStyleMaster"></table>
                    <div id="GrdStyleMasterPaging"></div>

                </td>

            </tr>

        </tbody>
    </table>

    <div id="DvSMVEdit" style="display: none">
        <table>

            <thead>
                <tr>
                    <th colspan="3" style="font-size: 16px; text-align: right;">
                        <input type="button" id="BtnSave" value="Save" class="btnNew" style="font-size:11px;" />
                    </th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td class="CHead">Buyer
                    </td>
                    <td>
                        <div id="DDLBuyer"></div>
                    </td>
                    <td rowspan="5" id="TRFirstimage">

                        <div id="thumbnail" class="img-zoom-container">
                            <img src="../../../images/NoImageAvailable.jpg" id="Img1" />
                        </div>


                        <%--<div class="img-zoom-container">
                             <div id="myresult" class="img-zoom-result"></div>
                        </div>--%>


                        <input type="file" id="upload-image" style="display:none"/>
                        
                    </td>
                </tr>

                <tr>
                    <td class="CHead">Style
                    </td>
                    <td>
                        <div id="DDLStyle"></div>
                    </td>
                </tr>
                <tr>
                    <td class="CHead">Style Description
                    </td>
                    <td>
                        <input type="text" id="TxtStyleDesc" class="BTextbox" />
                    </td>
                </tr>

                <tr>
                    <td class="CHead">Style Design
                    </td>
                    <td>
                        <input type="text" id="TxtStyleDesign" class="BTextbox" />
                    </td>
                </tr>

                <tr>
                    <td class="CHead">Style Alias
                    </td>
                    <td>
                        <input type="text" id="TxtStyleAlias" class="BTextbox" />
                    </td>
                </tr>

                <tr>
                    <td class="CHead">Style Cat. / PCD Days
                    </td>
                    <td>
                        <div id="DvStyleCat"></div>
                        <input type="text" id="TxtPCDDays" value="0" class="STextbox" />
                    </td>
                    <td rowspan="4">
                        <div id="thumbnail1">
                            <img src="../../../images/NoImageAvailable.jpg" id="Img2" />
                        </div>
                        <input type="file" id="upload-image1" style="display:none"  />

                    </td>
                </tr>

                <tr>
                    <td class="CHead">Group Name 
                    </td>
                    <td>
                        <div id="DvGroupName"></div>

                    </td>
                </tr>
                <tr>
                    <td class="CHead">Sampling Merchant 
                    </td>
                    <td>
                        <div id="DvSamplingMerchant"></div>

                    </td>
                </tr>
                <tr>
                    <td class="CHead">Production Merchant 
                    </td>
                    <td>
                        <div id="DvProductionMerchant"></div>

                    </td>
                </tr>


                <tr>
                    <td colspan="3">
                        <div id="dvSMV" style="display: none">
                            <table>
                                <tr>
                                    <td colspan="3" align="right">
                                        <input type="button" id="BtnSaveIEdata" value="Save IE" class="btnNew" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table id="GrdIETarget"></table>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </td>
                </tr>

            </tbody>
        </table>
    </div>

</asp:Content>

