<%@ Page Language="C#" AutoEventWireup="true" Inherits="UnlockGIMSUserN" Codebehind="UnlockGIMSUserN.aspx.cs" %>

<!DOCTYPE html>

<%--  <meta http-equiv="Refresh" content="15" />--%>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="JS/CommnUserControl/jquery-1.7.2.js"></script>

    <link rel="stylesheet" href="/JS/jqwidgets/styles/jqx.base.css" type="text/css" />
    <script type="text/javascript" src="/JS/jqwidgets/jqxcore.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxdata.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxbuttons.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxscrollbar.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxlistbox.js"></script>
    <script type="text/javascript" src="/JS/jqwidgets/jqxcombobox.js"></script>

    <link href="../../css/PurchaseOrder/Purchaseorder.css" rel="stylesheet" />
    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js"></script>
    <script src="../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script type="text/javascript">
        var URL = "UnlockGIMSUserN.aspx";
        $(document).ready(function () {



            setInterval(function () {
                if ($('#ChkReset').prop('checked') == false) {
                    window.location.reload(1);
                }
            }, 500000);

            BindUser();

            //var date = new Date(); // Create Date object for a reference point
            //if (date.getHours() >= 11) { // Check the time like above                
            //    UnlockUser(1);
            //}

            var Auto = GetParameterValues('Auto');
            if (Auto == 1) {
                UnlockUser(1);
                $('#ChkAutounlock').prop('checked', true);
            }
            else {
                var now = new Date();
                var AutoCheck = $('#ChkAutounlock').prop('checked');

                var hours = now.getHours();
                if (hours >= 19) {
                    setTimeout(function () {
                        UnlockUser(1);
                    }, 1500);

                }

            }

            $('#BtnUnlock').click(function () {
                var AllUser = ($('#ChkAllUser').prop('checked') == true ? 1 : 0);
                UnlockUser(AllUser);

            });
            var url = '';

            $('#ChkAutounlock').change(function () {
                var AutoCheck = $('#ChkAutounlock').prop('checked');

                if (AutoCheck == true) {
                    url = window.location + "?Auto=1";
                    window.location = url
                    $('#ChkAutounlock').prop('checked', true);

                }
                else {
                    url = window.location.href;
                    window.location = url.split("?")[0];
                    $('#ChkAutounlock').prop('checked', false);

                }
            });
            $("input[name='LockType']").change(function () {
                BindUser();
            });
        });

        function BindUser() {
            var LockType = $("input[name='LockType']:checked").val();

            $.ajax(
          {
              type: "GET",
              url: URL + "/BindUser",
              contentType: "application/json; charset=utf-8",
              data: { LockType: JSON.stringify(LockType) },
              dataType: "json",
              async: false,
              success: function (response) {
                  var sou = response.d;
                  $('#DvUsers').jqxComboBox({ selectedIndex: -1, source: sou, dropDownWidth: 250, displayMember: "DataValue", valueMember: "DataId", width: 250, height: 25, placeHolder: 'Users ...', searchMode: 'containsignorecase', autoComplete: true });


              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });

        }

        function UnlockUser(AllUser) {

            var UserId = $("#DvUsers").jqxComboBox('val');
            var UserName = $("#DvUsers input").val();

            var LockType = $("input[name='LockType']:checked").val();
            var ResetPwd = $("#TxtResetPwd").val();
            var CheckReset = ($('#ChkReset').prop('checked') == true ? 1 : 0);

            $.ajax(
          {
              type: "GET",
              url: URL + "/Unlocked_User",
              contentType: "application/json; charset=utf-8",
              data: {
                  AllUser: JSON.stringify(AllUser), UserId: JSON.stringify(UserId), LockType: JSON.stringify(LockType)
                  , ResetPwd: JSON.stringify(ResetPwd), CheckReset: JSON.stringify(CheckReset), UserName: JSON.stringify(UserName)
              },
              dataType: "json",
              async: false,
              success: function (response) {
                  if (AllUser == 0) {
                      var sou = response.d;
                      if (sou == 1) {
                          alert('User Successfully unlocked !');
                          // return;
                      }
                      else {
                          alert('Oops something wrong try again !');
                          // return;
                      }
                  }
                  BindUser();

              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });

        }
        function GetParameterValues(param) {
            var url = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
            if (url.length == 0)
                return 0;
            for (var i = 0; i < url.length; i++) {
                var urlparam = url[i].split('=');
                if (urlparam[0] == param) {
                    return urlparam[1];
                }
            }
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:Label id="LblSystemUserName" runat="server"></asp:Label>
        <asp:Label id="LblSystemUserName1" runat="server"></asp:Label>
        <asp:Label id="LblSystemUserName2" runat="server"></asp:Label>
        <asp:Label id="LblSystemUserName3" runat="server"></asp:Label>
        <asp:Label id="LblSystemUserName4" runat="server"></asp:Label>
        
        <div>
            <table>
                <tr><td colspan="3">
                            <h2>Unlocked  USERS</h2>
                    </td></tr>
                <tr>
                    <td colspan="2">
                
                        &nbsp;</td>

                    <td>
                        <label>    <input type="checkbox" id="ChkReset" value="0" />
                           Auto Refresh</td>
                </tr>

                <tr>
                    <td colspan="2">
                
                      <label> <input type="radio" id="RdGIMS" name="LockType" value="0" checked="checked" />
                        GIMS</label> 
                        <label>
                        <input type="radio" id="RdPads" name="LockType" value="1" />
                        Pads</label>

                       
                    </td>

                    <td>
                           <label>  Reset Pwd
                       </label>
                              <label> <input type="text" id="TxtResetPwd" value="" style="font-family:Calibri;font-size:12px;border-radius:5px;border:1px solid gray;height:22px;" />
                        </label>
                    </td>
                </tr>

                <tr>
                    <td style="font-weight: bold; font-size: 12px; font-family: Tahoma">User name:               
              <label>  <input type="checkbox" id="ChkAllUser" value="0" />
                        All</label>
                    </td>

                    <td>
                        <div id="DvUsers"></div>
                    </td>
                    <td>
                        <label>    <input type="checkbox" id="ChkAutounlock" value="0" />
                        Auto<//label>
                <input type="button" id="BtnUnlock" class="btnNew" value="Unlock" style="border-radius: 5px; height: 25px;" />
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
