<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Popup_AccessorySketchPopUp" Codebehind="AccessorySketchPopUp_View.aspx.cs" %>



<!DOCTYPE html>


<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint="">
<head runat="server">
    <title>Accessory Sketch</title>

    <script src="../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <%--    <script src="../../JS/FabricSketch/FabricSketch_1.0.js" type="text/javascript"></script>--%>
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
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:DataList ID="dl_tvolunteer" runat="server" CellPadding="15" ForeColor="#333333"
                RepeatColumns="3" RepeatDirection="Horizontal" Width="375px">
                <ItemTemplate>
                    <table style="border: 1px solid #0489B1; border-collapse: collapse; margin-top: 30px" width="250px">
                        <tr class="styleCL">
                            <th style="text-align: center; font-weight: bold; font-size: 14px;">
                                <div style="text-align: center; width: 200px; font-weight: bold; float: left"><span style="padding-left: 50px"><%# Eval("Process") %></span></div>
                                <div style="text-align: right; width: 35px; font-weight: bold; float: left"><%# Eval("FileIndex") %></div>
                            </th>
                        </tr>
                        <tr>
                            <th style="height: 170px">
                                <asp:ImageButton ID="img1" runat="server" CommandName="KeyDetail" AlternateText="Image Not Found" CssClass="MainImage"
                                    Height="160px" Width="180px" ImageUrl='<%# DataBinder.Eval(Container.DataItem, "ImgID","../../Test/ImageHanderView.ashx?ImgID={0}") %>' />


                                <asp:HiddenField ID="HAccessoryId" runat="server" Value='<%# Eval("Accessory") %>' />
                                <asp:HiddenField ID="HTypeId" runat="server" Value='<%# Eval("Type") %>' />
                                <asp:HiddenField ID="HSizeId" runat="server" Value='<%# Eval("Size") %>' />
                                <asp:HiddenField ID="HiddenField1" runat="server" Value='<%# Eval("Colour") %>' />
                                <asp:HiddenField ID="HiddenField2" runat="server" Value='<%# Eval("Process") %>' />
                                <asp:HiddenField ID="HiddenField3" runat="server" Value='<%# Eval("RowId") %>' />



                            </th>
                        </tr>
                        <tr>
                            <th class="styleCL" style="height: 65px">
                                <div style="height: 40px; line-height: 12px;">

                                    <asp:Label ID="lbl_Name" runat="server" Text='<%# Eval("Material") %>'></asp:Label>
                                </div>

                                <div style="height: 14px; width: 200px;">
                                    Last shipped Date :
                                                    <asp:Label ID="Label4" runat="server" Text='<%# Eval("LastShippedDt").ToString().Trim() %>' />
                                </div>

                            </th>
                        </tr>
                        <tr>
                            <th class="styleCL">
                                <div style="text-align: center; width: 150px; font-weight: bold; float: left; font-size: 14px;">Qty : <%# Eval("Act_LeftOver").ToString().Trim() %></div>

                            </th>
                        </tr>
                    </table>


                </ItemTemplate>
            </asp:DataList>
        </div>
    </form>
</body>
</html>



