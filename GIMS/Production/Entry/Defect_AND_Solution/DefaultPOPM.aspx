<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Entry_Defect_AND_Solution_DefaultPOPM" CodeFile="DefaultPOPM.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../../../Bundle_JS/Bootstrap/jquery/jquery-3.7.1.min.js"></script>
    <script src="/JS/Defect_And_Solution_js/Defect_And_SolutionMain-3.7.js" type="text/javascript"></script>
    <link href="/Bundle_JS/Bootstrap/bootstrap-5.3.2-dist/css/bootstrap.css" rel="stylesheet" />
    <link href="../../../Bundle_JS/Font%20awesome/fontawesome-free-6.4.2-web/css/all.css" rel="stylesheet" />
    <link href="/Content/theme/bootstrap/chatbox.css" rel="stylesheet" />
    <link href="/Content/theme/bootstrap/ionic.css" rel="stylesheet" />
    <script src="../../../Bundle_JS/Bootstrap/bootstrap-5.3.2-dist/js/bootstrap.js"></script>

    <script src="/JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript">  </script>

    <style type="text/css">
        .InHead {
            padding-left: 3px;
        }

        .textArea_M:focus {
            transition: all.5s ease-in-out;
            height: 300px;
            position: absolute;
        }

        .textArea_M:not(:focus) {
            transition: all.5s ease-in-out;
            position: relative;
        }

        .InHeadright {
            text-align: right;
            padding-right: 3px;
        }

        @media screen {
            .myButtons {
                visibility: visible;
            }
        }

        @media print {
            .myButtons {
                visibility: hidden;
            }
        }


        table {
            text-align: left;
            position: relative;
            border-collapse: collapse;
        }

        th, td {
            padding: 0.25rem;
        }

        tr.red th {
        }

        tr.green th {
        }

        tr.purple th {
            background: purple;
            color: white;
        }

        thead {
            /*background: #c0c0c0;*/
            background: #acc5d5;
            position: sticky;
            top: 0;
            box-shadow: 0 2px 2px -1px rgba(0, 0, 0, 0.4);
        }

        th {
            /*background: #c0c0c0;*/
            background: #acc5d5;
            box-shadow: 0 2px 2px -1px rgba(0, 0, 0, 0.4);
        }

        .TblClass td {
            padding-left: 5px;
            padding-right: 5px;
        }
    </style>
    <style>
        .preview-Img-box {
            position: relative;
            height: 100px;
            width: 100px;
            /*border: 2px solid black;*/
            position: relative;
            z-index: 20;
            background-image: url("/images/DropHere.jpg");
            background-size: contain;
            background-repeat: no-repeat;
            background-position: center;
        }


            .preview-Img-box > .preview-img {
                left: 0;
                top: 0;
                height: 0px;
                width: 0px;
                object-fit: fill;
                position: absolute;
                z-index: -30;
            }

        .drag-inp {
            position: absolute;
            bottom: 0%;
            opacity: 0;
            height: 0%;
        }

        .newDrag {
            height: 100%;
        }

        .delete-img {
            position: absolute;
            height: 15px;
            width: 15px;
            right: -5%;
            top: -5%;
            background-color: rgb(252, 252, 252);
            border-radius: 50%;
            display: none;
        }

        .choose-img {
            background-color: rgb(23, 131, 255);
            border: none;
            outline: none;
            margin: 0.1rem 0rem;
            padding: 0.2rem;
            border-radius: 5px;
            color: white;
            font-weight: 700;
        }

        #chatbox {
            position: absolute;
            top: 0;
            left: 0;
            height: 100%;
            width: 100dvw;
            display: none;
            flex-direction: column;
            justify-content: center;
            align-items: center;
            max-width: 99.4%;
            background-color: rgba(226, 226, 226, 0.233);
        }

        .msgDelete {
            position: absolute;
            right: 0;
            color: white;
            top: 0;
            display: inline-block;
            justify-content: center;
            align-items: center;
            cursor: pointer;
            font-size: 12px;
            padding: 1px 4px;
        }
    </style>


</head>
<body>
    <form id="form1" runat="server">
        <div>
            <input type="hidden" id="HSelRow" value="0" />
            <input type="hidden" id="HUserName" value="" />
            <input type="hidden" id="Hid" value="" />
            <input type="hidden" id="HAdmin" value="0" />
            <input type="hidden" id="HProb_ID" value="0" />

            <table>
                <tr>
                    <td style="width: 100px; font-weight: bold;" colspan="3">
                        <h4>PROBLEM AND RESOLUTION</h4>
                    </td>
                    <td></td>

                    <td align="right">&nbsp;</td>

                    <td align="right">&nbsp;</td>
                </tr>
                <tr>
                    <td style="width: 100px; font-weight: bold;">Date
                    </td>
                    <td>
                        <input id="txtFromDate" type="text" style="width: 85px;" class="textDate" />
                        <input id="txtToDate" type="text" style="width: 85px;" class="textDate" />
                    </td>
                    <td style="width: 100px; font-weight: bold;">Status                
                    </td>
                    <td style="width: 100px;">
                        <select id="ddlFilterStatus">
                            <option value="" selected="selected">All</option>
                            <option value="pending" selected="selected">Pending</option>
                            <option value="Later">Later</option>
                            <%-- <option value="inprogress">InProgress</option> --%>
                            <option value="closed">Closed</option>
                        </select>
                    </td>
                    <td style="width: 80px; font-weight: bold;">Premises                
                    </td>
                    <td>
                        <select id="ddlPremises" title="select unit" style="width: 150px; top: 0px; left: 0px;" class="DropDown">
                        </select>
                    </td>
                    <td style="width: 80px; font-weight: bold;">User                
                    </td>
                    <td>
                        <select id="ddlUser" title="select unit" style="width: 150px; top: 0px; left: 0px;" class="DropDown">
                        </select>
                    </td>
                    <td align="right">
                        <label style="font-weight: bold;">Call Type</label>
                        <input type="radio" name="calltype" value="ERP" />
                        ERP
                        <input type="radio" name="calltype" checked value="IT" />
                        IT
                    </td>
                    <td align="right">
                        <input id="btnView" type="button" class="btnNew" value="Preview" />
                        <%--<input type="button" id="BtnExcel" class="btnNew myButtons" value="Export" />--%>
                        <%--  <input id="btnSave" type="button" class="btnNew" value="Save"  />--%>
                    </td>
                </tr>


                <tr>
                    <td colspan="10">
                        <div style="max-height: 600px; overflow-y: scroll;">
                            <table id="tblDefect_and_Solution" class="table-bordered" style="width: 100%; font-size: 14px; border-collapse: collapse" cellspacing="5" cellpadding="5" border="1">
                                <thead>

                                    <tr style="border-bottom: solid 1px #000000; height: 25px; font-weight: bold;" class="red">
                                        <th class="InHead" style="width: 40px;">SL.NO</th>
                                        <th class="InHead" style="width: 120px;"></th>
                                        <th class="InHead" style="width: 150px;">PROBLEM
                                        <input id="txtDDate" type="text" style="width: 85px; width: 144px;" class="textDate" /></th>
                                        <%--<th class="InHead" colspan="3">SKETCH</th>--%>
                                        <%--      <th rowspan="3" style="vertical-align: top;" class="imgpaste">                                                                                    
                                              <button type="button" id="choose-img">Browse..</button> background-color: #638da6;
                                              <div class="preview-Img-box"> background-color: #c0c0c0;
                                                    <img src="/images/TblBg.jpg" alt="" id="img1"  class="preview-img" />
                                                    <input type="file" id="txtfileupload1" class="drag-inp"/>
                                              </div>
                                        </th>
                                        <th rowspan="3" style="vertical-align: top;">
                                            <img id="img2" src="#" alt="" style='max-height: 150px; max-width: 150px;' />
                                            <input type="file" id="txtfileupload2" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg" />
                                        </th>
                                        <th rowspan="3" style="vertical-align: top;">
                                            <img id="img3" src="#" alt="" style='max-height: 150px; max-width: 150px;' />
                                            <input type="file" id="txtfileupload3" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg" />
                                        </th>--%>

                                        <th rowspan="3" style="vertical-align: top" class="imgpaste">
                                            <div style="display: flex; flex-direction: column; align-items: center;">
                                                <button type="button" class="choose-img">Browse..</button>
                                                <div class="preview-Img-box" id="1" onpaste="ImagePaster(event)" ondragover="dragOver(event)" ondrop="dropped(event)">
                                                    <img src="/images/Delete.png" alt="" onclick="deleteImg(event)" class="delete-img" />
                                                    <img src="/images/DropHere.jpg" alt="" id="img1" class="preview-img" />
                                                    <input type="file" id="txtfileupload1" name="txtfileupload1" accept=".png, .jpg, .jpeg" class="drag-inp" onchange="dragNdrop(event)" />
                                                </div>
                                            </div>
                                        </th>
                                        <th rowspan="3" style="vertical-align: top">
                                            <div style="display: flex; flex-direction: column; align-items: center;">
                                                <button type="button" class="choose-img">Browse..</button>
                                                <div class="preview-Img-box" id="2" onpaste="ImagePaster(event)" ondragover="dragOver(event)" ondrop="dropped(event)">
                                                    <img src="/images/Delete.png" alt="" onclick="deleteImg(event)" class="delete-img" />
                                                    <img src="/images/DropHere.jpg" alt="" id="img2" class="preview-img" />
                                                    <input type="file" id="txtfileupload2" class="drag-inp" accept=".png, .jpg, .jpeg" onchange="dragNdrop(event)" />
                                                </div>
                                            </div>
                                            <!-- <img
                                              id="img2"
                                              src="#"
                                              alt=""
                                              style="max-height: 150px; max-width: 150px"
                                            />
                                            <input
                                              type="file"
                                              id="txtfileupload2"
                                              class="txt"
                                              style="width: 80px"
                                              accept=".png, .jpg, .jpeg"
                                            /> -->
                                        </th>
                                        <th rowspan="3" style="vertical-align: top">
                                            <div style="display: flex; flex-direction: column; align-items: center;">

                                                <button type="button" class="choose-img">Browse..</button>
                                                <div class="preview-Img-box" id="3" onpaste="ImagePaster(event)" ondragover="dragOver(event)" ondrop="dropped(event)">
                                                    <img src="/images/Delete.png" alt="" onclick="deleteImg(event)" class="delete-img" />
                                                    <img src="/images/DropHere.jpg" alt="" class="preview-img" id="img3" />
                                                    <input type="file" id="txtfileupload3" class="drag-inp" accept=".png, .jpg, .jpeg" onchange="dragNdrop(event)" />
                                                </div>
                                            </div>
                                            <!-- <img
                                                  id="img3"
                                                  src="#"
                                                  alt=""
                                                  style="max-height: 150px; max-width: 150px"
                                                />
                                                <input
                                                  type="file"
                                                  id="txtfileupload3"
                                                  class="txt"
                                                  style="width: 80px"
                                                  accept=".png, .jpg, .jpeg"
                                                /> -->
                                        </th>

                                        <th class="InHead" style="width: 150px;">SOLUTION</th>
                                        <th class="InHead" style="width: 150px;">Priority/ Status / Assign </th>
                                        <th style="width: 100px;"></th>
                                    </tr>

                                    <tr style="border-bottom: solid 3px #000000; height: 25px; font-weight: bold;" class="red">
                                        <th></th>
                                        <th style="vertical-align: top;">
                                            <select id="ddlType" title="select Line" style="width: 127px !important;" class="DropDownNoBorder">
                                                <%--    <option value="GIMS">GIMS</option>
                                                <option value="PADS">PADS</option>
                                                <option value="VFM">VFM</option>--%>

                                                <option value="Computer">Computer</option>
                                                <option value="Network">Network</option>

                                            </select>

                                        </th>
                                        <th rowspan="2" style="vertical-align: top;">
                                            <textarea id="TxtProblem" name="message" class="textArea_M" rows="3" cols="30"> </textarea>
                                        </th>
                                        <%--<img id="img1" src="#" alt="" style='max-height: 150px; max-width: 150px;' />
                                            <input type="file" id="txtfileupload1" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg" />--%>
                                        <%--  <th rowspan="2" style="vertical-align: top;" class="imgpaste">
                                                                                    
                                          <button type="button" id="choose-img">Choose Img</button>
                                          <div class="preview-Img-box"> 
                                                <img src="/images/TblBg.jpg" alt="" id="img1"  class="preview-img" />
                                                <input type="file" id="txtfileupload1" class="drag-inp"/>
                                          </div>

                                        </th>
                                        <th rowspan="2" style="vertical-align: top;">
                                            <img id="img2" src="#" alt="" style='max-height: 150px; max-width: 150px;' />
                                            <input type="file" id="txtfileupload2" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg" />
                                        </th>
                                        <th rowspan="2" style="vertical-align: top;">
                                            <img id="img3" src="#" alt="" style='max-height: 150px; max-width: 150px;' />
                                            <input type="file" id="txtfileupload3" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg" />
                                        </th>--%>
                                        <th rowspan="2" style="vertical-align: top;">
                                            <textarea id="TxtSolution" name="message" class="textArea_M" rows="3" cols="28"> </textarea>
                                            <div style="width: 100%">
                                                Target Date
                                                <input id="txtTargetDate" type="text" style="width: 96px; margin-bottom: 10px;" />
                                            </div>
                                            <%--<input type="text" id="TxtSolution" style="width: 95% !important; text-transform: uppercase;height:50px;" class="textNormal" />--%>
                                        </th>
                                        <%--     <td style="display:none;" rowspan="2"  >
                                        <input type="file" id="txtfileupload4" class="txt" style="width: 80px" accept=".png, .jpg, .jpeg,.pdf" />
                                    </td>--%>
                                        <th rowspan="2" style="vertical-align: top;">

                                            <select id="ddlPriority" style="width: 100px; top: 0px; left: 0px;">
                                                <option value="Low">Low</option>
                                                <option value="Medium">Medium</option>
                                                <option value="High">High</option>
                                            </select>

                                            <select id="ddlStatus" disabled="disabled">
                                                <option value="Pending">Pending</option>
                                                <option value="InProgress">InProgress</option>
                                                <option value="Later">Later</option>
                                                <option value="Closed">Closed</option>

                                            </select>
                                            <select id="ddlDepartment" style="width: 100px; top: 0px; left: 0px; display: none;">
                                                <option value=""></option>
                                                <option value="Production">Production</option>
                                                <option value="Costing">Costing</option>
                                                <option value="BuyerOrder">BuyerOrder</option>
                                            </select>

                                            <select id="ddlShowAssign" style="width: 100px; top: 0px; left: 0px; display: none;">
                                                <option value=""></option>

                                                <option value="Pawan">PAWAN</option>
                                                <option value="Deepak">DEEPAK</option>
                                                <option value="KUMAR ANIL">ANIL</option>
                                                <option value="AMANARORA">AMANARORA</option>
                                                <option value="SHYAM">SHYAM</option>
                                                <option value="I2K2">OTHER</option>
                                            </select>
                                            <select id="ddlTaskPriority" style="width: 100px; top: 0px; left: 0px;">
                                                <option value="">Department</option>
                                                <%-- <option value="SUPPORT">SUPPORT</option>--%>
                                                <option value="BuyerOrder">BuyerOrder</option>
                                                <option value="Production">Production</option>
                                                <option value="Costing">Costing</option>
                                                <option value="Account">Account</option>
                                                <option value="Other">Other</option>
                                            </select>

                                            <%-- <select id="ddldepartment" title="select unit" style="width: 100px; top: 0px; left: 0px;" class="DropDown">
                                                 <option ""></option>
                                                 <option "PPC">PPC</option>
                                                 <option "Production">Production</option>
                                                 <option "Costing">Costing</option> 
                                            </select>--%>
            
                                        </th>

                                        <th style="width: 151px; vertical-align: top;" rowspan="2">
                                            <input id="btnAdd" type="button" class="btnNew" value="Add" style="width: 75px" />
                                            <input id="btnCancel" type="button" class="btnNew" value="Cancel" style="width: 50px; display: none" />
                                            <br />
                                            Last FollowUp
                                        </th>
                                    </tr>
                                    <tr class="red">
                                        <th></th>
                                        <th style="vertical-align: top;">
                                            <input type="text" id="TxtStyle" style="width: 127px !important; text-align: left; text-transform: uppercase" class="textNormal" placeholder="Style" />
                                            <br />
                                            <select id="ddlCategory" style="width: 127px;">
                                                <option value=""></option>
                                                <option value="Rate Change">Rate Change</option>
                                                <option value="BO. Qty Change">Bo. Qty Change</option>
                                                <option value="BO Delete">BO Delete</option>
                                                <option value="Po Qty Change">Po Qty Change</option>
                                                <option value="Grn Qty Change">Grn Qty Change</option>
                                                <option value="Other">Other</option>
                                            </select>
                                        </th>


                                    </tr>
                                </thead>
                            </table>
                        </div>
                        <div id="DvBuyerSelPopup" style="display: none;">
                            <table>
                                <tr>
                                    <td>Buyer:
                                    </td>
                                    <td>
                                        <select id="DDLBuyers" class="DropDown">
                                            <option value="0">-Select-</option>
                                        </select>
                                    </td>
                                    <td>
                                        <input type="button" id="BtnDone" class="btnNew" value="Show" />
                                    </td>
                                    <td>
                                        <%--<input type="button" id="BtnExcel" class="btnNew myButtons" value="Export" />--%>
                                    </td>
                                </tr>
                            </table>
                        </div>

                        <div id="dvPrint_Table" style="display: none">
                            <div style="width: 100%" align="right">
                                <input type="button" id="BtnPrint" class="btnNew myButtons" value="Print" />

                            </div>
                            <div id="DvExcel">
                                <table id="tblPrintInspectData" class="TblClass" style="width: 1000px; font-size: 14px; border-collapse: collapse" cellspacing="5" cellpadding="5" border="1">
                                    <thead>
                                        <tr style="background-color: #c0c0c0; border-bottom: solid 1px #000000; height: 25px; font-weight: bold;">

                                            <td class="InHead" style="width: 40px;">SL.NO</td>
                                            <td class="InHead" style="width: 120px;">PREMISES</td>
                                            <td class="InHead" style="width: 350px;">PROBLEM</td>

                                            <td class="InHead" style="width: 400px;" colspan="2">SKETCH</td>
                                            <%--                     <td class="InHead" style="width: 350px;">SOLUTION</td>
                                            <td class="InHead" style="width: 350px;"></td>
                                            <td class="InHead" style="width: 350px;">ASSIGN</td>--%>
                                        </tr>
                                    </thead>

                                </table>
                            </div>
                        </div>



                        <div id="DvConfirm" style="display: none">
                            <label id="Lblmsg">Are sure to Delete ?</label>
                        </div>

                       <%-- <div id="DvMail"  style="display: none; position: fixed; top: 30%; left: 35%; width: 300px; background-color: white; padding: 20px; border: 2px solid #000; box-shadow: 0 0 10px #000;">
                            <table>
                                <tr>
                                    <td>E-Mail 
                                    </td>
                                    <td>
                                        <input id="txtEmail" type="text" />
                                    </td>
                                </tr>
                            </table>
                        </div>--%>
                        <div id="modalOverlay" style="display: none; position: fixed; top: 0; left: 0; 
                             width: 100vw; height: 100vh; background-color: rgba(0, 0, 0, 0.5); 
                             z-index: 999;"></div>
                            <div  id="DvMail" class="container" style="display: none; position: fixed; top: 50%; left: 50%; 
                                 transform: translate(-50%, -50%); width: 400px; 
                                 padding: 25px 30px; 
                                  font-family: Arial, sans-serif; 
                                 z-index: 1000;">
                            <div class="card shadow-lg">
                                <div class="card-header bg-light text-black" style="height:50px;">
                                    <div class="row col-sm-12">
                                        <div class="col-sm-10">
                                            <h4 >Update Data</h4>
                                        </div>
                                        <div class="col-sm-2" >
                                            <input type="button" onclick="hidePopup()" value="Close" class="btn btn-danger m-0 p-1" />
                                        </div>
                                    </div>
                                </div>
                                <div class="card-body col-sm-12 row">
                                    <label class="form-label" >Email</label>
                                    <input id="txtEmail" type="text" placeholder="example@mail.com" style="width: 250PX; padding: 8px 10px; border: 1px solid #ccc; 
                                               border-radius: 5px; font-size: 14px;" />
                                </div>
                                <input id="brnEmailSave" onclick="SubmitUpdateEmail()" type="button" class=" mb-2" value="Save" style="width: 75px; margin-left: 250px;" />
                           </div>
                        </div>


                      <%--  <div id="DvMail" style="display: none; position: fixed; top: 50%; left: 50%; 
                             transform: translate(-50%, -50%); width: 350px; background-color: #f9f9f9; 
                             padding: 25px 30px; border: 1px solid #ccc; border-radius: 10px; 
                             box-shadow: 0 10px 25px rgba(0, 0, 0, 0.2); font-family: Arial, sans-serif; 
                             z-index: 1000;">

    
                            <table style="width: 100%; margin-bottom: 20px;">
                                <tr>
                                    <td style="padding-right: 10px;">E-Mail:</td>
                                    <td>
                                        <input id="txtEmail" type="text" placeholder="example@mail.com"
                                               style="width: 100%; padding: 8px 10px; border: 1px solid #ccc; 
                                               border-radius: 5px; font-size: 14px;" />
                                    </td>
                                </tr>
                            </table>
    
                            <input id="btnSave" type="button" class="btnNew" value="Save" style="width: 75px; margin-left: 209px;" />
                        </div>--%>



                    </td>
                </tr>
            </table>

        </div>
    </form>
    <div id="chatbox">
        <div class="col-md-3">
            <!-- DIRECT CHAT PRIMARY -->
            <div
                class="card card-primary card-outline direct-chat direct-chat-primary">
                <div
                    class="card-header d-flex align-items-center justify-content-between py-1 px-3">
                    <h3 class="card-title fs-5 flex-grow-1" id="chartCardTitle">Direct Chat
                    </h3>

                    <div class="card-tools d-flex justify-content-end align-items-end">
                        <!-- <span title="3 New Messages" class="badge bg-primary">3</span> -->
                        <!-- <button type="button" class="btn btn-tool" data-card-widget="collapse">
                    <i class="fas fa-minus"></i>
                </button>
                <button type="button" class="btn btn-tool" title="Contacts" data-widget="chat-pane-toggle">
                  <i class="fas fa-comments"></i>
                </button> -->
                        <button
                            type="button"
                            class="btn btn-tool"
                            data-card-widget="remove"
                            id="closeChatBtn">
                            <i class="fas fa-times"></i>
                        </button>
                    </div>
                </div>
                <!-- /.card-header -->
                <div class="card-body">
                    <!-- Conversations are loaded here -->
                    <div class="direct-chat-messages" id="chartBoxMessageBody">
                        <!-- Message. Default to the left -->

                        <!-- /.direct-chat-msg -->

                        <!-- Message to the right -->

                        <!-- /.direct-chat-msg -->
                    </div>
                    <!--/.direct-chat-messages-->

                    <!-- Contacts are loaded here -->
                    <div class="direct-chat-contacts">
                    </div>
                    <!-- /.direct-chat-pane -->
                </div>
                <!-- /.card-body -->
                <div class="card-footer">

                    <div class="input-group">
                        <textarea
                            name="message"
                            placeholder="Type Message ..."
                            class="form-control"
                            id="txtFollowUpMessage"></textarea>
                        <span class="input-group-append">
                            <input type="button" class="btn btn-primary" id="btnSaveFollowUp" value="Send" />
                        </span>
                    </div>

                </div>
                <!-- /.card-footer-->
            </div>
            <!--/.direct-chat -->
        </div>
    </div>

</body>
<script src="../../Bootstrap/bootstrap-5.3.2-dist/js/bootstrap.bundle.js"></script>

<script>
    let userName = "Nikhil";
    let chatData;

    chatData = [
        {
            user: "Rohit",
            comment: "Hey Nikhil",
        },
        {
            user: "Mayank",
            comment: "Hey Rohit",
        },
        {
            user: "Nikhil",
            comment: "Hey All Hey All Hey Al Hey AllHey AllHey AllHey AllHey AllHey AllHey AllHey AllHey AllHey AllHey AllHey AllHey Alll",
        },
        {
            user: "test",
            comment: "test",
        },
        {
            user: "Nikhil",
            comment: "Hey All",
        },
    ];

    let chartCardTitle = document.getElementById("chartCardTitle");
    let chartCloseBtn = document.getElementById("closeChatBtn");
    let chatBox = document.getElementById("chatbox");

    let messgaeBox = document.getElementById("messageBox");
    // let sendMessageBtn = document.getElementById("sendBtn");
    //let messageForm = document.getElementById("messageForm");



    chartCloseBtn.addEventListener("click", function () {
        chatBox.style.display = "none";
    });

    function handleDeleteMessage(i) {
        chatData.splice(i, 1);
        generationMessageHtml(chatData);
    }

    function generationMessageHtml(data) {
        let lastIndex = chatData
            .map((el) => {
                return el.user;
            })
            .lastIndexOf(userName);

        //  let html = "";
        //data.forEach((users, i) => {
        //  if (users.user.toLowerCase() !== userName.toLowerCase()) {
        //    html += ` <div class="direct-chat-msg">
        //          <div class="direct-chat-infos clearfix">
        //            <span class="direct-chat-name float-left">${users.user}</span>
        //            <span class="direct-chat-timestamp float-right">23 Jan 2:00 pm</span>
        //          </div>

        //          <img class="direct-chat-img" src="/images/avatar-659651_640.png" alt="Message User Image">

        //          <div class="direct-chat-text">
        //           ${users.comment}
        //          </div>
        //        </div>`;
        //  }  

        //  if(users.user.toLowerCase() === userName.toLowerCase()){
        //    html += `<div class="direct-chat-msg right">
        //          <div class="direct-chat-infos clearfix">
        //            <span class="direct-chat-name float-right" id="userName">${
        //              users.user
        //            }</span>
        //            <span class="direct-chat-timestamp float-left">23 Jan 2:05 pm</span>

        //          </div>

        //          <img class="direct-chat-img"src="/images/avatar-659651_640.png" alt="Message User Image">

        //          <div class="direct-chat-text">
        //            ${users.comment}
        //          ${
        //            lastIndex === i
        //              ? `<button class="border-0 bg-transparent msgDelete" onClick={handleDeleteMessage(${i})}><i class="fa-solid fa-trash"></i></button>`
        //              : ""
        //          }
        //          </div>

        //        </div>`;
        //  }

        //});
        //chatBoxMessageBody.innerHTML = html;
    }



    //messageForm.addEventListener("submit", (e) => {
    //  e.preventDefault();
    //  handleMessgae();
    //  messgaeBox.value = "";
    //});

    function handleMessgae() {
        chatData.push({
            user: userName,
            comment: messgaeBox.value,
        });
        generationMessageHtml(chatData);
    }

     // window.addEventListener("load", ()=> generationMessageHtml(chatData))
      //sendMessageBtn.addEventListener("submit", handleMessgae);
</script>


</html>

