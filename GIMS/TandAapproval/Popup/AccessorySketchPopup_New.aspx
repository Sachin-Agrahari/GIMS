<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Popup_AccessorySketchPopup_New" Codebehind="AccessorySketchPopup_New.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../../JS/AccessorySketch/AccessorySketchReport-1.0.js"></script>

    <style>
        .tdAcc {
            text-align: left;
            font-family: Raavi;
            font-size: small;
            font-weight: bold;
        }

        input[type="file"] {
            display: none;
        }

        .custom-file-upload {
            border: 1px solid #ccc;
            display: inline-block;
            padding: 6px 12px;
            cursor: pointer;
        }

        .Button {
            background-color: #6395E0;
            border: medium none;
            color: #FFF;
            padding: 3px 22px;
            text-align: center;
            text-decoration: none;
            display: inline-block;
            font-size: 13px;
            margin: 2px 1px;
            transition-duration: 0.4s;
            cursor: pointer;
            border-radius: 5px;
        }

        .tddesignH {
            font-family: calibri;
            font-size: 14px;
            font-weight: bold;
            color: #63F;
        }

        .tddesign {
            font-size: 10px;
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

        #DivBaleDetail {
            background-color: #FFF;
            width: 350px;
            height: 300px;
            position: absolute;
            box-shadow: 1px 1px 5px #CCC;
            border-radius: 7px;
            border: 1px solid #CCC;
            padding-left: 23px;
            display: block;
            top: 200px;
            left: 350px;
            z-index: 99999;
        }

        .Trcl {
            font-size: 11px;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HLoginName" />
        <input type="hidden" id="HPremises" />
        <input type="hidden" id="HShippedStatus" />
        <input type="hidden" id="HType" />
        <input type="hidden" id="HDateFrom" />
        <input type="hidden" id="HDateTo" />
        <input type="hidden" id="PType" />
        <input type="hidden" id="Index" />
        <input type="hidden" id="FilterRowID" />
        <input type="hidden" id="CheckBox" />
        <div>
            <input type="button" id="BtnView" value="View" class="Button" />
            <input type="button" id="SelectAll" value="Select All" class="Button" />
            <table id="ViewSaktch">
                <tr>
                    <td>
                        <div id="DivShowDetailToolTip" style="position: absolute; background-color: white; z-index: 99999; display: none; top: 200px; left: 350px; width: 552px; border: 1px solid black">
                        </div>
                    </td>
                </tr>
            </table>

            <div id="DivBaleDetail" style="display: none; overflow: auto;">
                <table id="TblBaleDetail" style="width: 100%; margin-left: -13px;">
                </table>
            </div>
        </div>
    </form>

</body>
</html>
