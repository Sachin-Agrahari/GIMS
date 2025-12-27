<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" CodeBehind="ChallanStatusUpdation.aspx.cs" Inherits="GIMS.ExportOrder.Entry.IssueChallanUpdation.ChallanStatusUpdation" %>

<%@ Import Namespace="System.Web.Optimization" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%: Scripts.Render("~/bundles/bootstrap") %>
    <%: Styles.Render("~/bundles/theme") %>
    <script src="/JS/CommnUserControl/jquery-1.12.4.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        var URL = "ChallanStatusUpdation.aspx";

        $(document).ready(function () {
            $("#btnSearch").click(function () {
                GetChallanDetails();
            });
            $("#btnSave").click(function () {
                SaveChallan();
            });
            $("#ddlChallanType").change(function () {
                $("#btnSave").hide();
            });
        });

        function SaveChallan() {

            var ChallanNo = $("#txtChallanNo").val();
            var ChallanType = $("#ddlChallanType").find("option:selected").val();
            var Status = $("#ddlStatus").find("option:selected").val();
            if (ChallanNo == "") {
                alert("Search Challan No.");
                return;
            }


            $.ajax({
                type: 'POST',
                url: URL + "/UpdateChallan",
                data: "{ChallanType:" + JSON.stringify(ChallanType) + ",ChallanNo:" + JSON.stringify(ChallanNo) + ",Status:" + JSON.stringify(Status) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {

                    alert(response.d);

                }
            });
        };

        function GetChallanDetails() {
            var SearchChallanNo = $("#txtSearchChallanNo").val();
            var ChallanType = $("#ddlChallanType").find("option:selected").val();
            $.ajax(
                {
                    type: "GET",
                    url: URL + "/GetChallanDetails",
                    contentType: "application/json; charset=utf-8",
                    data: { ChallanType: JSON.stringify(ChallanType), ChallanNo: JSON.stringify(SearchChallanNo) },
                    dataType: "json",
                    async: false,
                    success: function (response) {

                        $.each(response.d, function () {
                            $("#txtChallanNo").val(this.Challanno);
                            $("#txtChallanFrom").val(this.N_CompCode);
                            $("#txtChallanTo").val(this.Alias);
                            $("#ddlStatus").val(this.Status).find("option:selected");

                            $("#btnSave").show();

                            //if (this.GST_BillNo != "") {
                            //    $("#btnSave").hide();
                            //    alert("E-WayBill Already Generated");
                            //}
                           if (this.IRN != "") {
                                $("#btnSave").hide();
                                alert("IRN Already Generated");
                            }
                        });

                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
        }

    </script>

    <div style="width: 500px; text-align: left;">
        <div class="box-header">
            <h3 class="box-title">Challan Updation</h3>
        </div>
        <div class="box-body">
            <div class="form-group">
                <label>Challan Type</label>
                <select class="form-control" id="ddlChallanType">
                    <option id="Fabric">Fabric</option>
                    <option id="Accessory">Accessory</option>
                </select>
            </div>
            <div class="input-group">
                <input id="txtSearchChallanNo" type="text" class="form-control" placeholder="Search Challan No." />
                <span class="input-group-btn">
                    <button id="btnSearch" class="btn btn-info btn-flat" type="button">Go!</button>
                </span>
            </div>
            <div class="form-group">
                <label>Challan No.</label>
                <input class="form-control input-lg" type="text" id="txtChallanNo" disabled="disabled" placeholder="Enter Challan No." />
            </div>
            <div class="form-group">
                <label>From </label>
                <input class="form-control input-lg" type="text" id="txtChallanFrom" disabled="disabled" placeholder="From Unit" />
            </div>
            <div class="form-group">
                <label>To Party</label>
                <input class="form-control input-lg" type="text" id="txtChallanTo" disabled="disabled" placeholder="To Party" />
            </div>
            <div class="form-group">
                <label>Status </label>
                <select id="ddlStatus" class="form-control">
                    <option value="Fresh">Fresh</option>
                    <option value="Inter Transfer">Inter Transfer</option>

                </select>
            </div>
        </div>
        <div class="box-footer">
            <button type="button" id="btnSave" class="btn btn-primary">Submit</button>
        </div>
    </div>
</asp:Content>
