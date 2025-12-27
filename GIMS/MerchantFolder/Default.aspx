<%@ Page Language="C#" AutoEventWireup="true" Inherits="MerchantFolder_Default" Codebehind="Default.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <link href="/css/MerchantSheet.css" rel="stylesheet" />

    <script src="/JS/jquery-1.7.2.js"></script>
    <script>
        function Upload(id) {

            var fileUpload = $("#fileupload" + id).get(0);
            var files = fileUpload.files;
            var test = new FormData();
            test.append(files[0].name, files[0]);

            //var Accessory = $("#HAccess" + id).val();
            //var AccType = $("#HTYpe" + id).val();
            //var AccSize = $("#HSize" + id).val();
            //var AccColour = $("#HAColour" + id).val();
            //var AccRowId = $("#HARowId" + id).val();
            //var AccProcess = $("#lblProcess" + id).text();
            //var Import = $("#HAimport" + id).val();
            //var HLoginName = $("#HLoginName").text();

            $.ajax({
                url: "ImageSaveHandler.ashx",//?Accessory=" + Accessory + "&AccType=" + AccType + "&AccSize=" + AccSize + "&AccColour=" + AccColour + "&AccRowId=" + AccRowId + "&HLoginName=" + HLoginName + "&AccProcess=" + AccProcess + "&Import=" + Import + "",
                type: "POST",
                contentType: false,
                processData: false,
                data: test,
                success: function (result) {
                    if (result == "1") {
                        $("#lblupload1").hide();
                        $("#IMGRight1").show();
                    }
                },
                error: function (err) {
                    alert(err.statusText);
                }
            });

        }

        function Zoomer(e) {
            var path = $(e).attr("src");
            window.open(path);
        }

        function Hit(e) {
            var id = "#L" + $(e).attr("id");
            //alert($(id).text());
        }

    </script>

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
            height:220px !important;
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
        <div>


            <asp:Literal ID="ltr" runat="server" />

       <%--     <label id="lblupload1" class="custom-file-upload">
                <img src="Images/searchicon.png" style="height: 55px; width: 70px" />UNIT-236</label>
           --%>

           <%--  <asp:GridView ID="gvDetails" CellPadding="5" runat="server">
                <HeaderStyle BackColor="#df5015" Font-Bold="true" ForeColor="White" />
            </asp:GridView>--%>
    </form>
</body>
</html>
