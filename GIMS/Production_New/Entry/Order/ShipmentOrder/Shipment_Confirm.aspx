<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.Master" AutoEventWireup="true" Inherits="Production_New_Entry_Order_ShipmentOrdersada_Shipment_Confirm" Codebehind="Shipment_Confirm.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript" src="/JS/scripts/jquery-1.11.1.min.js"></script>
    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <link href="../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <style type="text/css">
        .Pnl {
            border: 3px #becbcb solid;
            -webkit-border-radius: 10px;
            -moz-border-radius: 10px;
            border-radius: 10px;
            -moz-box-shadow: 0px -6px 11px 2px #888888;
            -webkit-box-shadow: 0px -6px 11px 2px #888888;
            box-shadow: 0px -6px 11px 2px #c2a0e4;
            width: 450px;
            min-height: 500px;
            padding-bottom: 50px;
        }

        .CaptionTD {
            font-family: Calibri;
            font-size: 15px;
            font-weight: bold;
            width: 120px;
            padding-left: 25px;
        }

        .MainDv {
            /*height: 500px;
            min-height: 500px;*/
            padding-bottom: 200px;
            padding-top: 50px;
        }
    </style>
    <script type="text/javascript">
        var URL = "Shipment_Confirm.aspx";

        $(document).ready(function () {
            $('#btnConfirm').click(function () {
                var Username = $('#txtUserName').val();
                var CompCode = $('#HCompCode').val();
                var ChallanDate = $('#txtChallanDate').val();
                var Status = $('#txtStatus').val();
                var ShipId = $('#HShipId').val();
                if (Username == '') {
                    alert('You are not Authorised to Confirm Shipment of this Premises !');
                    return;
                }

                $("#DVConfirm").dialog({
                    title: "Warning !",
                    width: 'auto',
                    maxWidth: 600,
                    height: 'auto',
                    resizable: false,
                    modal: true,
                    autoOpen: true,
                    buttons: {
                        "Ok": function () {
                            ConfirmShipment();
                            $(this).dialog("close");
                        },

                        "Close": function () {
                            $(this).dialog("close");
                        },

                    }, position: ['center', 'center']

                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


            });
        });
        function OnLoadCallMethod(Company, Factory, Username, Compname, CompCode, UserId) {
            $('#HCompany').val(Company);
            $('#HFactory').val(Factory);
            $('#HUsername').val(Username);
            $('#HCompname').val(Compname);
            $('#HCompCode').val(CompCode);
            $('#HUserId').val(UserId);
            BindFormFIelds(0);

        }
        function BindFormFIelds(Type) {
            var Username = $('#HUsername').val();
            var CompCode = $('#HCompCode').val();


            $.ajax(
          {
              type: "GET",
              url: URL + "/BindFIelds",
              contentType: "application/json; charset=utf-8",
              data: { Username: JSON.stringify(Username), CompCode: JSON.stringify(CompCode) },
              dataType: "json",
              async: false,
              success: function (response) {
                  var sou = response.d;

                  if (Type == 0) {
                      if (sou[0].LOGIN == '') {
                          alert('You are not Authorised to Confirm Shipment of this Premises !');
                          $('#btnConfirm').hide();
                          return;
                      }                    
                  }

                  if (sou[0].Status == 'CONFIRM' || sou[0].Status == '') {
                      $('#btnConfirm').hide();                 
                  }             

                  $('#txtUserName').val(sou[0].LOGIN);
                  $('#txtPremises').val(sou[0].PREMISES);
                  $('#txtChallanDate').val(sou[0].Challan_Date);
                  $('#txtStatus').val(sou[0].Status);
                  $('#HShipId').val(sou[0].ID);

                  

              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });

        }
        function ConfirmShipment() {
            var Username = $('#txtUserName').val();
            var CompCode = $('#HCompCode').val();
            var ChallanDate = $('#txtChallanDate').val();
            var Status = $('#txtStatus').val();
            var ShipId = $('#HShipId').val();

            $.ajax(
          {
              type: "GET",
              url: URL + "/ConfirmShipment",
              contentType: "application/json; charset=utf-8",
              data: {
                  Username: JSON.stringify(Username), CompCode: JSON.stringify(CompCode)
                  , ChallanDate: JSON.stringify(ChallanDate), Status: JSON.stringify(Status), ShipId: JSON.stringify(ShipId)
              },
              dataType: "json",
              async: false,
              success: function (response) {
                  var sou = response.d;
                  alert("Confirmation has been done for Shipment Mail.");

                  $('#txtUserName').val('');
                  $('#txtPremises').val('');
                  $('#txtChallanDate').val('');
                  $('#txtStatus').val('');
                  $('#HShipId').val('');

                  BindFormFIelds(1);
              },
              failure: function (errMsg) {
                  $('#errorMessage').text(errMsg);
              }
          });

        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="HCompany" />
    <input type="hidden" id="HFactory" />
    <input type="hidden" id="HUsername" />
    <input type="hidden" id="HCompname" />
    <input type="hidden" id="HCompCode" />
    <input type="hidden" id="HUserId" />
    <input type="hidden" id="HShipId" />
    <div class="MainDv">
        <table class="Pnl">
            <tr>
                <td colspan="8" style="padding-left: 5px;text-align:center;">
                    <h2 class="MainHeading">Shipment Mail Confirmation </h2>
                </td>
            </tr>
            <tr>
                <td colspan="8" style="padding-left: 10%">
                    <table style="width: 100%">
                        <tr>
                            <td class="CaptionTD">User Name </td>
                            <td style="font-weight: bold">:</td>
                            <td>
                                <input type="text" id="txtUserName" class="textNormal" readonly="readonly" />
                            </td>

                        </tr>
                        <tr>
                            <td class="CaptionTD">Premises</td>
                            <td style="font-weight: bold">:</td>
                            <td>
                                <input type="text" id="txtPremises" class="textNormal" readonly="readonly" />
                            </td>

                        </tr>

                        <tr>
                            <td class="CaptionTD">Challan Date</td>
                            <td style="font-weight: bold">:</td>
                            <td>
                                <input type="text" id="txtChallanDate" class="textNormal" readonly="readonly" />
                            </td>

                        </tr>

                        <tr>
                            <td class="CaptionTD">Status</td>
                            <td style="font-weight: bold">:</td>
                            <td>
                                <input type="text" id="txtStatus" class="textNormal" readonly="readonly" />
                            </td>
                        </tr>

                        <tr>
                            <td colspan="3">
                                <br />
                            </td>
                        </tr>

                        <tr>
                            <td class="CaptionTD"></td>
                            <td style="font-weight: bold"></td>

                            <td>
                                <input type="button" id="btnConfirm" class="btnNew" value="Confirm" />
                                <%--  <input type="button" id="btnQuit" class="btnNew" value="Quit" />--%>
                            </td>
                        </tr>

                    </table>

                </td>
            </tr>
        </table>
    </div>

    <div id="DVConfirm" style="display: none">
        <div id="LblMsg">Are you sure to confirm Shipment ?</div>

    </div>


</asp:Content>

