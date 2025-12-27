<%@ Page Language="C#" AutoEventWireup="True" CodeFile="LoginNew.aspx.cs" Inherits="LoginNew_Form_T" %>

<!DOCTYPE html>
<html lang="en" class="no-js">
<!--<![endif]-->
<head>
    <meta charset="UTF-8" />
    <!-- <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1">  -->
    <title>Richa Group</title>
    <link href="css/Login/CssLogin/style.css" rel="stylesheet" />
    <link href="css/Login/CssLogin/demo.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/Login/NewLogin-2.6.js"  ></script>

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <script src="JS/CommnUserControl/jquery.blockUI.js"></script>

    <style type="text/css">
        .ui-dialog ui-widget ui-widget-content ui-corner-all ui-draggable {
            outline: 0px none !important;
            z-index: 1002 !important;
            position: relative !important;
            height: auto !important;
            width: 500px !important;
            top: -430.5px !important;
            left: 186.5px !important;
            display: block !important;
        }

        .HeadClass {
            text-align: left;
            font-family: Calibri;
            font-size: 13px;
            width: 140px;
        }

        .Cvalidate {
            color: black;
        }

        .CvalidateError {
            color: red;
        }
    </style>

    <style type="text/css">
        .hero-bkg-animated {
            /*background: gray url(https://subtlepatterns.com/patterns/geometry2.png) repeat 0 0;*/
            /*background: gray url(images/Diwali3.jpeg) repeat 0 0;*/
            width: 100%;
            margin: 0;
            text-align: center;
            /*height: 300px;
            padding-top: 120px;*/
            box-sizing: border-box;
            /*-webkit-animation: slide 20s linear infinite;*/
        }

            .hero-bkg-animated h1 {
                font-family: sans-serif;
            }

        @-webkit-keyframes slide {
            from {
                background-position: 0 0;
            }

            to {
                background-position: 1000px 0;
            }
        }

        /*@-webkit-keyframes slide {
            from {
                background-position: 0 0;
            }

            to {
                background-position: -400px 0;
            }
        }*/
    </style>


    <%-- <script language="javascript">
            var obj;
                    obj= new ActiveXObject("wscript.network");
                    alert(obj.ComputerName);
            </script> --%>

     <SCRIPT type="text/javascript" lang="JavaScript">
         function executeCommands() {
             // Instantiate the Shell object and invoke
             //its execute method.

             var oShell = new ActiveXObject("Shell.Application");

             var commandtoRun = "‪D:\My\Ledger(1).xlsx";

             // Invoke the execute method.
             oShell.ShellExecute(commandtoRun, "", "", "open", "1");
         }
        </SCRIPT>

    <script>
 
       

        $(document).ready(function () {
            executeCommands();

            //function PageReSize() {
            //    if (window.screenY == 0 && window.screenX == 0) {
            //        var window_dimensions = "toolbars=no,menubar=no,location=no,scrollbars=yes,resizable=yes,status=yes";
            //        window.opener = self;
            //        window.open(window.location.href, "null", window_dimensions);
            //        window.resizeTo(640, 480);
            //    }
            //}
            //window.onload = PageReSize;

            //$.getJSON("https://api.ipify.org/?format=json", function (e) {
            //    console.log(e.ip);
            //});

            //var hostname = Request.UserHostName;
            //alert(hostname);
            //GetComputerName();
        });
        <%--  function GetComputerName() {
            //try {
                var network = new ActiveXObject('WScript.Network');
                // Show a pop up if it works
                alert(network.computerName);
          //  }
           // catch (e) { }
        } --%>
    </script>

</head>

<body class="hero-bkg-animated">

    <div class="container" style="padding-top: 50px">
        <section>
            <div id="container_demo" class="container_demo" algin="Center">
                <%--     <img title="Richa Group" alt="DISQUS" src="DF.jpg" style="padding-left:20%"  />--%>
                <div id="wrapper">
                   
                    <div id="login" class="animate form">

                        <form action="mysuperscript.php" autocomplete="on">


                             <asp:Label ID="lblMsg" runat="server" ></asp:Label>
                            <p style="height: 73px" align="center">
                                <img style="width: 197px; height: 39px;" title="Richa Group" alt="DISQUS" src="images/richa-group-logo.png" />
                                <br />

                                <label class="lblcname" id="lblCompanyname"></label>
                            </p>

                            <p>
                                <label class="uname">User Name/ E-MAIL : </label>
                                <input id="txtusername" type="text" placeholder="USER NAME / E-MAIL" />
                            </p>

                            <p>
                                <label class="youpasswd">Password :</label>
                                <input id="txtpassword" name="password" required="required" type="password" placeholder="eg. X8df!90EO" />
                            </p>
                            <p class="login button" style="height: 50px">
                                <input id="btnlogin" type="button" value="Login" />

                            </p>
                            <p class="change_link" style="display: none">
                                <a href="javascript:void(0);" onclick="OpenChangePdwd('',0);">Change Password</a>
                            </p>
                        </form>

                    </div>

                    <div id="DVProfile" style="width: 150px; display: none" class="animate form">
                        <p>
                            <label class="uname">Enter Your Mobile No.  </label>
                            <input id="txtMobileNo" type="text" placeholder="Mobile No." maxlength="12"  onkeypress="return restrictInput(this, event);" style="margin-top: 4px;padding: 10px 5px 10px 10px;border: 1px solid rgb(178, 178, 178);" />
                        </p>
                        <input id="btnSave" type="button" value="Save" class="btnNew" style="width: 62px; margin-top: 10px;" />
                    </div>

                </div>

            </div>

        </section>

    </div>


    <div id="DVPremises" style="width: 150px; display: none">
        <span style="font-size: 15px; color: black;">Premises    </span>
        <p>

            <select id="DllPremises" class="Premises" name="Premises">
                <option value="Select">-Select-</option>
            </select>
            <center>
            <input id="btnOK" type="button" value="Login" class="btnNew" style=" width: 62px;margin-top: 10px;" />
                </center>
        </p>
    </div>

    <div id="Confirmdialog" title="Confirmation Required">
        Do you want to make default premises ?
    </div>
    <div id="DvDialogChngPwd" style="display: none">
        <table style="width: 100%; height: 90px;">
            <tr>
                <td colspan="2" style="text-align: left; font-size: 11px;">
                    <label id="lblValidatemsg" class="CvalidateError"></label>
                </td>
            </tr>
            <tr>
                <td class="HeadClass">User Id
                </td>
                <td>
                    <input id="TxtUserId" class="textNormal" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td class="HeadClass">New password
                </td>
                <td>
                    <input id="TxtNewPasswd" class="textNormal" type="password" />
                </td>
            </tr>
            <tr>
                <td class="HeadClass">Re type password
                </td>
                <td>
                    <input id="TxtReNewPasswd" class="textNormal" type="password" />
                </td>
            </tr>


        </table>
    </div>
</body>
</html>
