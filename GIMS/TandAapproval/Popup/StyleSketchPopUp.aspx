<%@ Page Language="C#" AutoEventWireup="True" Inherits="TandAapproval_StyleSketchPopUp" Codebehind="StyleSketchPopUp.aspx.cs" %>



<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../JS/FabricSketch/FabricSketch_1.1.js" type="text/javascript"></script>
    <link href="../../css/StockReport_css/FabricSketch.css" rel="stylesheet" />

    <style type="text/css">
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

        .auto-style1 {
            width: 113px;
        }

        .auto-style2 {
            width: 235px;
        }

        .auto-style3 {
            width: 232px;
        }

        .auto-style4 {
            width: 129px;
        }

        .lblChk {
            float: left;
        }
    </style>

    <script>
        function CallServer(rowindex) {
            if (rowindex < 10)
                rowindex = "0" + rowindex;

            var BtnSaveImage = document.getElementById("dl_tvolunteer_ctl" + rowindex + "_BtnSaveImage");
            var Browse = document.getElementById("dl_tvolunteer_ctl" + rowindex + "_FileUpload1");
            BtnSaveImage.style.display = "inline";
            Browse.style.display = "none";

        }

        $(document).ready(function () {
            $("#ChkAll").change(function () {
                debugger;
                if ($("#ChkAll").prop('checked')) {
                    $('input[type="checkbox"]').attr('checked', true);
                }
                else {
                    $('input[type="checkbox"]').attr('checked', false);
                }
            });

            $("#lblFillter").click(function () {

                $("#Dv_MoreFilter").toggle();
            });

        });
    </script>
</head>
<body>
    <form id="form1" runat="server">

        <div>
            <input type="hidden" id="HPremises" />
            <input type="hidden" id="HFromDate" />
            <input type="hidden" id="HToDate" />
            <input type="hidden" id="HType" />
            <input type="hidden" id="HShipped" />
            <input type="hidden" id="HFilterID" />
            <div>
                <table cellspacing="5" cellpadding="5">
                    <tr>
                        <td style="width:50px;" >Fabric</td>
                        <td>
                            <asp:DropDownList ID="ddlFabric" Width="150px" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlFabric_SelectedIndexChanged"></asp:DropDownList></td>
                        <td Style="width:50px;">Quality</td>
                        <td>
                            <asp:DropDownList ID="ddlQuality" Width="150px" runat="server"></asp:DropDownList></td>
                        <td>
                            <label id="lblFillter" style="color: blue;"><u>More Filter</u>  </label>
                        </td>
                        <td>
                            <asp:Button runat="server" ID="btnGetdata" Width="80px" Text="Get Data" OnClick="btnGetdata_Click" />
                        </td>
                    </tr>
                </table>
            </div>
            <div id="Dv_MoreFilter" style="display: none;">
                <table cellspacing="5" cellpadding="5" style="width: 500px">
                    <tr>
                        <td Style="width:50px;" >Print</td>
                        <td>
                            <asp:DropDownList ID="ddlPrint" Width="150px" runat="server"></asp:DropDownList></td>
                        <td Style="width:50px;">Colour</td>
                        <td>
                            <asp:DropDownList ID="ddlColour" Width="150px" runat="server"></asp:DropDownList></td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </div>
            <div>
                <table cellspacing="5" cellpadding="5" style="width: 500px">
                    <tr>
                        <td>
                            <input id="ChkAll" type="checkbox" />
                            Select All
                <asp:Button runat="server" ID="BtnView" Width="80px" Text="View" OnClick="BtnView_Click" OnClientClick="myfunction(); return false;" />
                            <asp:Button runat="server" ID="BtnExcel" Width="80px" Text="Excel" OnClick="BtnExcel_Click" OnClientClick="myfunction(); return false;" Visible="False" />
                            <asp:Label runat="server" ID="lblRowId" Visible="false"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
            <asp:DataList ID="dl_tvolunteer" runat="server" CellPadding="5" ForeColor="#333333"
                RepeatColumns="4" RepeatDirection="Horizontal" Width="375px" OnItemDataBound="dl_tvolunteer_ItemDataBound">
                <ItemTemplate>
                    <table style="border: 1px solid #0489B1; border-collapse: collapse;" width="200px">
                        <tr class="styleCL">
                            <th style="text-align: center; font-weight: bold; font-size: 14px;">
                                <div style="text-align: center; width: 159px; font-weight: bold; float: left">
                                    <asp:CheckBox runat="server" ID="Chk" CssClass="lblChk" />
                                    <span style="padding-left: 30px"><%# Eval("StyleNo") %></span>
                                </div>
                                <div style="text-align: right; width: 35px; font-weight: bold; float: left"><%# Eval("KeyNo") %></div>
                            </th>
                        </tr>
                        <tr>
                            <th style="height: 150px">
                                <asp:ImageButton ID="ImageButton1" runat="server" CommandName="KeyDetail" AlternateText=" " CssClass="MainImage"
                                    Height="140px" Width="160px" ImageUrl='<%# DataBinder.Eval(Container.DataItem, "URL","~/Swatch/{0}") %>' />

                                <%-- ImageUrl='<%# DataBinder.Eval(Container.DataItem, "ImgID","../../Test/ImageHander.ashx?ImgID={0}") %>' --%>

                                <%--                <asp:ImageButton runat="server" ImageUrl='<%# "data:image/jpg;base64," + Convert.ToBase64String((byte[])Eval("Img"))%>' />--%>

                                <asp:HiddenField ID="HFabricId" runat="server" Value='<%# Eval("FABRIC") %>' />
                                <asp:HiddenField ID="HPrintId" runat="server" Value='<%# Eval("print") %>' />
                                <asp:HiddenField ID="HColourId" runat="server" Value='<%# Eval("Colour") %>' />
                                <asp:HiddenField ID="HQualityId" runat="server" Value='<%# Eval("Quality") %>' />
                                <asp:HiddenField ID="HProcess" runat="server" Value='<%# Eval("Process") %>' />
                                <asp:HiddenField ID="HRowId" runat="server" Value='<%# Eval("RowId") %>' />
                                <asp:HiddenField ID="HImport" runat="server" Value='<%# Eval("Import") %>' />
                                <asp:HiddenField ID="HKeyNo" runat="server" Value='<%# Eval("KeyNo") %>' />
                                <asp:HiddenField ID="HImage" runat="server" Value='<%# Eval("ImgID") %>' /> 
                                <asp:HiddenField ID="HAliasImg" runat="server" Value='<%# Eval("AliasImg") %>' />
                                <asp:HiddenField ID="HID" runat="server" Value='<%# Eval("ID") %>' />

                                <asp:FileUpload ID="FileUpload1" runat="server" Width="83px" />
                                <asp:Button ID="BtnSaveImage" runat="server" Text="Save" Style="display: none; width: 70px" OnClick="BtnSaveImage_Click" />

                                <div id="DivShowDetailToolTip" style="position: absolute; background-color: white; z-index: 99999; display: none; top: 200px; left: 350px; width: 700px; border: 1px solid black">
                                </div>

                                <div id="DivBaleDetail" style="display: none; overflow: auto;">
                                    <table id="TblBaleDetail" style="width: 100%">
                                    </table>
                                </div>

                            </th>
                        </tr>
                        <tr>
                            <th class="styleCL" style="height: 65px">
                                <div style="height: 40px; line-height: 12px;">

                                    <asp:Label ID="lbl_Name" runat="server" Text='<%# Eval("Material") %>'></asp:Label>
                                </div>

                                <div style="height: 14px; width: 200px; height: 65px">
                                    Remark :
                                                    <asp:Label ID="Label4" runat="server" Text='<%# Eval("Remark").ToString().Trim() %>' />
                                </div>

                            </th>
                        </tr>
                        <tr>
                            <th class="styleCL">
                                <%-- <div style="text-align: left; width: 200px; font-weight: bold; float: left; font-size: 14px;">
                                    Qty Available : <%# Eval("Act_LeftOver").ToString().Trim() %>
                                    W : <%# Eval("Width").ToString().Trim() %>  GSM : <%# Eval("GSM").ToString().Trim() %>
                                </div>--%>

                            </th>
                        </tr>
                    </table>
                </ItemTemplate>
            </asp:DataList>
        </div>
    </form>
</body>
</html>


