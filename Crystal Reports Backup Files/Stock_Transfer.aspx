<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Master_Eo_issue_Stack_Transfer" Codebehind="Stock_Transfer.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script src="../../JS/CommnUserControl/jquery-1.7.2.js"></script>
  <script src="../../JS/Master/Eo_Issue/Stock_Transfer-1.0.js"></script>
    <link href="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <style>
        .select-editable {
            position: relative;
            background-color: white;
            border: 1px solid #D1C7AC;
            width: 120px;
            height: 18px;
            height: 20px;
        }

            .select-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 12px;
                border: none;
                width: 120px;
                font-family: Calibri;
                margin: 0;
                height: 20px;
            }

        .tdheader {
            font: 11px Arial,Helvetica,sans-serif;
            font-weight: bold;
        }

        #BindGrid tr Th  {
            border: 1px solid black;     
            background-color: #eee;
              border-collapse: collapse;
              font: bold 12px Arial,Helvetica,sans-serif;
        }
        #BindGrid tr td{
           border: 1px solid black;    
           font: 11px Arial,Helvetica,sa-serif; 
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <div style="width: 614px; box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC;" >
            <table style="width: 587px;">
                <tr><td colspan="2" style="font:  bold 14px Arial,Helvetica,sa-serif; "> Stock Transfer</td> </tr>
                <tr>
                    <td>From</td>
                </tr>
                <tr>
                    <td class="tdheader">Buyer:</td>
                    <td>
                        <div class="select-editable" style="width: 135px; float: left">
                            <select id="FDDLBuyer" style="width: 135px;">
                            </select>
                        </div>
                    </td>
                    <td class="tdheader">Style:</td>
                    <td>
                        <div class="select-editable" style="width: 135px; float: left">
                            <select id="FDDLStyle" style="width: 135px;">
                            </select>
                        </div>
                    </td>
                    <td class="tdheader" style="width: 72px;">Key Number</td>
                    <td style="width: 137px;">
                        <div class="select-editable" id="Key1" style="width: 135px; float: left">
                            <select id="FDDLKeyNumber" style="width: 135px;">
                            </select>
                        </div>
                        <label id="FlblKeynu" class="txtkye" style="display: none"></label>
                    </td>
                </tr>
                <tr>
                    <td>To
                    </td>
                </tr>
                <tr>
                    <td class="tdheader">Buyer:</td>
                    <td>
                        <div class="select-editable" style="width: 135px; float: left">
                            <select id="TDDLBuyer" style="width: 135px;">
                            </select>
                        </div>
                    </td>
                    <td class="tdheader">Style:</td>
                    <td>
                        <div class="select-editable" style="width: 135px; float: left">
                            <select id="TDDLStyle" style="width: 135px;">
                            </select>
                        </div>
                    </td>
                    <td class="tdheader" style="width: 72px;">Key Number</td>
                    <td style="width: 137px;">
                        <div class="select-editable" id="Key2" style="width: 135px; float: left">
                            <select id="TDDLKeyNumber" style="width: 135px;">
                            </select>
                        </div>
                        <label id="TlblKeynu" class="txtkye" style="display: none"></label>
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <input type="button" id="btnSave" value="Save" style="float: right" />
                        <table id="BindGrid" style="width: 587px; display: none; margin-top: 29px;" cellspacing="0" cellpadding="0">
                            <tr class="toptr">
                                <Th style="width:140px">From Style</Th>
                                <Th style="width:140px">From Key Number</Th>
                                <Th style="width:140px">To Style </Th>
                                <Th style="width:140px">To Key Number</Th>
                                <Th></Th>
                            </tr>
                        </table>
                    </td>                    
                </tr>
                <tr>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                </tr>
            </table>
        </div>
    <div style="height:25px;"></div>
        <div id="dialog" title="Confirmation" style="display:none">
           Are you sure to delete?
        </div>
</asp:Content>

