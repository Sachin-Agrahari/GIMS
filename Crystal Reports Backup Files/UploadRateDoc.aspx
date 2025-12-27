<%@ Page Language="C#" AutoEventWireup="true" Inherits="UploadDocument_UploadRateDoc" CodeBehind="UploadRateDoc.aspx.cs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>

    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js" type="text/javascript"></script>
    <script src="../JS/CommnUserControl/Validation.js"></script>
    <link href="../css/UploadDocument/UploadDoc.css" rel="stylesheet" />
    <script src="../JS/UploadDocument/UploadRateDoc-0.1.js"></script>
    <style>
        td, th {
            padding: 2px !important;
        }
    </style>
</head>
<body>
    <form id="form1" method="post" runat="server">
        <input type="hidden" id="Htxtid" />

        <input type="hidden" id="HLoginUser" />
        <input type="hidden" id="HFillter" />

        <input type="hidden" id="HRequestId" />
        <input type="hidden" id="HMatType" />
        <input type="hidden" id="HMID" />
        <input type="hidden" id="HPrintID" />
        <input type="hidden" id="HColorID" />
        <input type="hidden" id="HQualityID" />
        <input type="hidden" id="HAccType" />
        <input type="hidden" id="HSize" />
        <input type="hidden" id="HPrccess" />
        <input type="hidden" id="HDocumentType" />

        <div style="height: 20px;">
        </div>
        <div>
            <div style="height: auto; box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; width: 850px; margin-left: 28px;">
                <div class="Table" style="width: 97%; margin-top: 33px;">
                    <div class="Heading">
                        <div class="HeadCell HeadLeft">
                            <p>Style :</p>
                        </div>
                        <div class="HeadCell HeadLeft help-block">
                            <p>
                                <label id="LblStyle" style="width: 104px"></label>
                                <label id="DllStyle" style="width: 104px; display: none;"></label>
                            </p>
                        </div>

                        <div class="HeadCell HeadRight">
                            <p style="width: 100px">Key Number:</p>
                        </div>
                        <div class="HeadCell HeadLeft help-block">
                            <p>
                                <label id="DllKeynumber"></label>
                            </p>
                        </div>
                        <div style="width: 21px"></div>
                        <div class="HeadCell HeadRight">
                            <p style="width: 100px">Order Qty:</p>
                        </div>
                        <div class="HeadCell HeadLeft help-block">
                            <p>
                                <label id="txtOrderQty"></label>
                            </p>
                        </div>
                    </div>
                </div>
                <hr />
                <div class="Table" style="width: 100%;" id="Appdiv">
                    <div class='Row'>
                        <div class='Cell'>
                            <label style='width: 268px'>
                                <h4 class='box-title' id='lblDoctype'></h4>
                            </label>
                        </div>
                    </div>

                    <table style="width: 87%; margin-top: 10px; margin-left: 35px; margin-bottom: 8px; padding: 2;" border="1" cellspacing="5" cellpadding="5" id="tblData" align="center">
                    </table>
                </div>
                <a id="btnaddmore" class="btnadd" href='javascript:void(0)'>Add more ..</a>
                <table style="width: 87%; margin-top: 10px; margin-left: 35px; margin-bottom: 8px; display: none;" id="InsertTable" align="center">
                    <tr class="Heading">
                         
                        <td>Vendor
                        </td>
                        <td style="width: 50px;">
                            <label id="lblRate">Rate:</label>
                        </td>
                        <td style="width: 50px;">UOM
                        </td>
                        <td>Remark
                        </td>
                        <td>Upload Document
                        </td>

                    </tr>

                    <tr style="vertical-align: top;">
                      <%--  <td>
                            <input type="checkbox" id="chkSpecifc" name="StyleSpecific" />
                        </td>--%>
                        <td>
                            <select id="DllVendor" class="txt Vendor" style="width: 131px">
                            </select>
                        </td>
                        <td>
                            <input type="text" id="txtRate" class="txt" style="width: 60px; text-align: right;" onkeypress="return restrictInput(this, event, integerOnly);" />
                        </td>
                        <td>
                            <label id="lblUOM"></label>
                        </td>
                         <td>
                            <textarea id="txtRemark" class="txt"></textarea>
                        </td>
                        <td>
                            <input type="file" id="txtfileupload" class="txt" style="width: 189px" accept=".png, .jpg, .jpeg,.pdf" />
                        </td>
                       
                    </tr>

                    <tr>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td>
                            <input id="btnupdate" type="button" name="tambah" value="Update" class="btnaddup" style="float: right; margin-top: 6px;" />
                            <input id="btnadd" type="button" name="tambah" value="Save" class="btnaddup" style="float: right; margin-top: 6px;" /></td>
                    </tr>
                </table>

            </div>
        </div>
    </form>
</body>
</html>
