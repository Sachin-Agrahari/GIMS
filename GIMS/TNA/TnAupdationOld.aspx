<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Search_TimeAction" Codebehind="TnAupdationOld.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
      <link href="Jq_CssTN/bootstrap.min.css" rel="stylesheet" />
    <!-- jQuery -->
        <link rel="stylesheet" href="http://fonts.googleapis.com/css?family=Titillium+Web:400,700,400italic,700italic|Open+Sans"/>
    <link rel="stylesheet" href="http://cdn.jsdelivr.net/fontawesome/4.3.0/css/font-awesome.min.css"/>
    <link type="text/css" href="Jq_CssTN/JqGridCostom.css" rel="stylesheet" />
    <link href="Jq_CssTN/jqgrid.css" rel="stylesheet" />
    <link href="Jq_CssTN/check-radio.css" rel="stylesheet" />
    <script src="Jq_CssTN/jquery-1.7.2.min.js" type="text/javascript"></script>
    <script src="Jq_CssTN/jquery-ui-1.8.19.custom.min.js"  type="text/javascript"></script>
    <script src="Jq_CssTN/jqGrid/js/i18n/grid.locale-en.js"  type="text/javascript"></script>
    <script src="Jq_CssTN/jqGrid/js/jquery.jqGrid.min.js"  type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
  
    <script  type="text/javascript">
        $(document).ready(function () {
            //Activebutton
            $('#btnall').click(function () {
                $('#btnall').removeClass();
                $('#btncomp').removeClass();
                $('#btndue').removeClass();
                $('#btndelayed').removeClass();

                $('#btnall').addClass('active');
                $('#btncomp').addClass('Dactive');
                $('#btndue').addClass('Dactive');
                $('#btndelayed').addClass('Dactive');
            });
            $('#btncomp').click(function () {
                $('#btnall').removeClass();
                $('#btncomp').removeClass();
                $('#btndue').removeClass();
                $('#btndelayed').removeClass();

                $('#btncomp').addClass('active');
                $('#btnall').addClass('Dactive');
                $('#btndue').addClass('Dactive');
                $('#btndelayed').addClass('Dactive');
            });
            $('#btndue').click(function () {
                $('#btnall').removeClass();
                $('#btncomp').removeClass();
                $('#btndue').removeClass();
                $('#btndelayed').removeClass();

                $('#btndue').addClass('active');
                $('#btnall').addClass('Dactive');
                $('#btncomp').addClass('Dactive');
                $('#btndelayed').addClass('Dactive');
            });
            $('#btndelayed').click(function () {
                $('#btnall').removeClass();
                $('#btncomp').removeClass();
                $('#btndue').removeClass();
                $('#btndelayed').removeClass();

                $('#btndelayed').addClass('active');
                $('#btnall').addClass('Dactive');
                $('#btndue').addClass('Dactive');
                $('#btncomp').addClass('Dactive');
            });
            $("#btndue").click(function () {
                $('#calender').hide();
                BindTNAGrid(0);
            })
            $("#btncomp").click(function () {
                $('#calender').hide();
                BindTNAGrid(2);
               
            })
            $("#btnall").click(function () {
                $('#calender').hide();
                BindTNAGrid(3);
            })
            $("#btndelayed").click(function () {
                $('#calender').hide();
                BindTNAGrid(1);
            })
            $("#btnSave").click(function () {
                UpdateRecord();
            })
            $("#btnCloseDt").click(function () {
                DeleteRecord();
            })
            $("#btnclComp").click(function () {
                DeleteRecordCompl();
            })
            $('#btndue').on('click', function (event) {
                $('#calender').toggle('show');                
                $("#calender").datepicker({ dateFormat: "dd-M-yy" }).datepicker("setDate", "0");
            });


            $('#calid').hide();
            $('input[name=ActivityType]:radio').change(function () {              
               BindTNAGrid();              
            });
            $('#SelOrderType').change(function () {
                BindTNAGrid();             
            });
            $('#SelType').change(function () {
                BindTNAGrid();             
            });
            BindTNAGrid();
        });
        // Setup grid     
        function BindTNAGrid() {

               var Datastatus = $("input[name='ActivityType']:checked").val() ;
                 if (Datastatus == "1")
                     {
                        $('#calid').toggle('show');                
                        $("#calender").datepicker({ dateFormat: "dd-M-yy" }).datepicker("setDate", "0");
                     }
                 else
                     {
                          $('#calid').hide();                       
                     }

            var OrderTypeSelected = $('#SelOrderType').find("option:selected");
            var TypeSelected = $('#SelType').find("option:selected");

            $('#jqGrid01').jqGrid('GridUnload')
            jQuery("#jqGrid01").jqGrid({
                url: 'TnAupdation.aspx/Bindtimeaction',
                mtype: 'POST',
                datatype: 'json',
                postData: { Status: Datastatus, OrderTypeSelected: OrderTypeSelected.val(), TypeSelected: TypeSelected.val() },
                loadonce: true,
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                colNames: ['', 'Log', '','', '', 'Responsible', 'Buyer', 'Style No','Key <br/> Number', 'Qty', 'Activity', 'Print/Color', '<span style="" >Target<br/> Closure Dt</span>', 'Expected<br/> Closure Dt', 'Current<br/>  Status', 'Status<br/>  Remark', 'Completion<br/>  Date', 'PCD', 'Days<br/> Delayed', 'Closure<br/>  Remark'],
                colModel: [
                    {
                        name: 'Select', index: 'Select', editable: false, width: 30, height: 50, search: false, align: "center", formatter: function (cellValue, option) {
                            return '<input type="checkbox" id="chk" />';
                        }
                    },
                    {
                        name: 'Log', index: 'id', editable: false, width: 70, fixed: true, search: false, sorttype: "int", formatter: "select", formatter: function () {
                            return "<a href='#'>Log<img  src='../../TandAapproval/images/write_icon.gif'  alt='my image' width='25'  height='25'/></a></br>";
                        }
                        , editrules: { edithidden: true }, hidden: true
                    },
                    { name: 'id', index: 'id', editable: false, search: true, hidden: true, editable: true, editrules: { edithidden: true } },
                    { name: 'ActivityID', index: 'ActivityID', editable: false, search: true, hidden: true, editable: true, editrules: { edithidden: true } },                
                    { name: 'Fit_Lock', index: 'Fit_Lock', editable: false, search: true, hidden: true, editable: true, editrules: { edithidden: true } },                    
                    { name: 'login', index: 'login', editable: false, width: 100, search: true },
                    { name: 'name', index: 'name', editable: false, width: 90, search: true },
                    {
                        name: 'STYLENO', index: 'STYLENO', width: 80, align: "left", cellattr: function (rowId, cellValue, rowData) { return 'title="' + rowData.KeyNo + '"'; },
                        sortable: false,
                        formatter: function (cellValue, rowId, rowData) {
                            return '<a  onclick=window.open("../Entry/Main/BuyerOrder_consolidate.aspx?=' + rowData.KeyNo + '","popUpWindow","height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no"); return false;" >' + cellValue + '</a>';
                        }
                    },
                    { name: 'KeyNo', index: 'KeyNo', editable: false, search: true,width:70},
                    {
                        name: 'QUANTITY', index: 'QUANTITY', editable: false, width: 65, align: "right", search: false, formatter: function (cellValue, option) {
                            return '<p id="DaysDelayed">' + cellValue + '</p>';
                        }
                    },

                    {
                        name: 'act_name', index: 'act_name', editable: false, width: 130, align: "left", edittype: 'select',
                        cellattr: function (rowId, cellValue, rowObject, options) { return 'title="TNA Entry Date:    ' + cellValue + '"'; }, search: true,
                        formatter: function (cellValue, option) {
                            return '<u>' + cellValue + '</u>';
                        }
                    },

                    { name: 'Color', index: 'Color', editable: false, width: 80, sortable: false, search: true, },
                    { name: 'TARGETDATE', index: 'TARGETDATE', editable: false, width: 95, align: "center", formatter: "date", formatoptions: { srcformat: 'd-M-Y', newformat: 'd-M-Y' },},
                    {name: 'Ex_Closure_dt', index: 'Ex_Closure_dt', search: false, editable: true, width: 90, align: "center", sorttype: "date", formatter: "date",formatoptions: { srcformat: 'd-m-Y', newformat: 'd-M-Y' }
                        , cellattr: function (rowId, tv, rawObject, cm, rdata, cellValue) {
                            if (rawObject.status == '<p>Complete</p>' || $("input[name='ActivityType']:checked").val() == 3 || $("input[name='ActivityType']:checked").val() == 2 || rawObject.ActivityID == 824)
                                return ' class="not-editable-cell"';
                        }, 
                        editoptions: {
                            dataInit: function (el) {
                                $(el).datepicker({
                                    dateFormat: 'dd-M-yy',
                                    onSelect: function (dateText, inst) {
                                        var date = $(this).val();
                                        $("#jqGrid01").jqGrid("saveCell", saverow, savecol);
                                    }
                                });
                            },
                            defaultValue: function () {
                                var currentTime = new Date();
                                var month = parseInt(currentTime.getMonth() + 1);
                                month = month <= 9 ? "0" + month : month;
                                var day = currentTime.getDate();
                                day = day <= 9 ? "0" + day : day;
                                var year = currentTime.getFullYear();
                                return year + "-" + month + "-" + day;
                            },
                        }
                    },
                     {
                         name: 'status', index: 'status', editable: true, width: 100, align: "left", edittype: "select",
                         cellattr: function (rowId, tv, rawObject, cm, rdata, cellValue) {
                             if (rawObject.status == '<p>Complete</p>' || $("input[name='ActivityType']:checked").val() == 3 || $("input[name='ActivityType']:checked").val() == 2 || rawObject.ActivityID == 480 || rawObject.ActivityID == 824)
                                 return ' class="not-editable-cell"';
                         },
                         editoptions: {
                             value: { 'Not Started': 'Not Started', 'Complete': 'Complete', 'N/A': 'N/A' },
                             "dataEvents": [{
                                 "type": "change",
                                 "fn": function (e) {
                                     if ($(e.target).val() == 'Complete') {
                                         alert("Please Select Completion Date")
                                         $(e.target).val('Not Started');
                                     }
                                 }
                             }]
                         }
                         ,
                         formatter: function (cellValue) {
                            return '' + (cellValue == "" ? "Not started" : cellValue) + '';
                         }
                     },
                    {
                        name: 'REMARK', index: 'REMARK', editable: true, width: 100, align: "left", search: false, cellattr: function (rowId, tv, rawObject, cm, rdata, cellValue) {
                            if (rawObject.status == 'Complete' || $("input[name='ActivityType']:checked").val() == 3 || $("input[name='ActivityType']:checked").val() == 2 || rawObject.ActivityID == 824)
                                return ' class="not-editable-cell"';
                        },
                    },
                    {
                        name: 'completionDt', index: 'completionDt', editable: true, search: false, width: 90, align: "center", sorttype: "date", formatter: "date",
                        cellattr: function (rowId, tv, rawObject, cm, rdata, cellValue) {
                            if (rawObject.status == '<p>Complete</p>' || $("input[name='ActivityType']:checked").val() == 3 || $("input[name='ActivityType']:checked").val() == 2 || rawObject.ActivityID == 480 || rawObject.ActivityID == 824)
                                return ' class="not-editable-cell"';

                        }, formatoptions: { srcformat: 'd-m-Y', newformat: 'd-M-Y' },
                        editoptions: {

                            dataInit: function (el) {
                                $(el).datepicker({
                                    dateFormat: 'dd-M-yy',
                                    onSelect: function (dateText, inst) {
                                        var date = $(this).val();
                                        var row = $(this).closest('tr');
                                        $(this).closest('tr').find('input').prop('checked', true);
                                        var rowId = $('#jqGrid01').jqGrid('getGridParam', 'selrow');
                                        $("#jqGrid01").jqGrid('setCell', rowId, 'status', "Complete", "not-editable-cell");


                                        var VKeyNo = $('#jqGrid01').jqGrid("getCell", rowId, 'KeyNo');
                                        var Fit_Lock = $('#jqGrid01').jqGrid("getCell", rowId, 'Fit_Lock');
                                        var VactivId = $('#jqGrid01').jqGrid("getCell", rowId, 'ActivityID');

                                       
                                        $("#jqGrid01").jqGrid('editCell', rowId, 'completionDt', true);
                                
                                        if (Fit_Lock != 'Y') {
                                            if (VactivId == 1124) {//'PD FILE TRANSFER'
                                                window.open('../ExportOrder/UpDation/FabricCPLAvgUpdation/Default.aspx?keyNo=' + VKeyNo, 'popup_windowPro', 'width=1125,height=670,left=150,top=50,resizable=0,fullscreen=yes,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                                            }
                                        }
                                        if (VactivId == 1137) {//'FIT CLOSURE AVG.'
                                            window.open('../ExportOrder/UpDation/FabricCPLAvgUpdation/Default.aspx?keyNo=' + VKeyNo, 'popup_windowPro', 'width=1125,height=670,left=150,top=50,resizable=0,fullscreen=yes,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                                        }
                                        return 
                                        //window.open(url, "popupWindow", "width=1111,height=600,scrollbars=yes")
                                    }

                                })
                            },
                            defaultValue: function () {
                                var currentTime = new Date();
                                var month = parseInt(currentTime.getMonth() + 1);
                                month = month <= 9 ? "0" + month : month;
                                var day = currentTime.getDate();
                                day = day <= 9 ? "0" + day : day;
                                var year = currentTime.getFullYear();
                                return year + "-" + month + "-" + day;
                            },
                        }
                    },
                    { name: 'PCD', index: 'PCD', editable: false, width: 80, formatter: "date", align: "center", sorttype: "date", search: false, formatoptions: { srcformat: 'd-m-Y', newformat: 'd-M-Y' } },
                    {
                        name: 'DaysDelayed', index: 'DaysDelayed', editable: false, width: 60, sortable: false, align: "right", search: false,
                        formatter: function (cellValue, option) {
                            if (parseInt(cellValue) < 0)
                                return '<p style="color:Orange" id="DaysDelayed">' + cellValue + '</p>';
                            else if (parseInt(cellValue) > 0)
                                return '<p style="color:red" id="DaysDelayed">' + cellValue + '</p>';
                            else if (parseInt(cellValue) >= 0)
                                return '<p style="color:Green" id="DaysDelayed">' + cellValue + '</p>';
                        }
                    },
                    {
                        name: 'ClosureRemark', index: 'ClosureRemark', editable: true, width: 80, search: false,
                        cellattr: function (rowId, tv, rawObject, cm, rdata, cellValue) {
                            if (rawObject.status == '<p>Complete</p>' || $("input[name='ActivityType']:checked").val() == 3 || $("input[name='ActivityType']:checked").val() == 2 || rawObject.ActivityID == 824)
                                return ' class="not-editable-cell"';
                        }
                    },
                ],
                pager: "#jqGridPager01",
                viewrecords: true,
                add: true,
                height: 420,
                rowNum: 50,
                rowList: [50, 150, 200, 250, 500, 1000],
                edit: true,
                addtext: 'Add',
                //allrow check datepicker
                cellEdit: true,
                cellsubmit: 'clientArray',
                editurl: 'clientArray',
                edittext: 'Edit',
                sortorder: 'desc',
                viewrecords: true,
                multiSearch: true,
                gridview: true,
                prmNames: { npage: 'npage' },
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                    id: "0",
                },
                afterEditCell: function (id, name, val, IRow, ICol) {
                    saverow = IRow;
                    savecol = ICol;
                }
                //ondblClickRow: function (rowid) {
                //    jQuery(this).jqGrid('editGridRow', rowid,
                //                        {
                //                            recreateForm: true, closeAfterEdit: true,
                //                            closeOnEscape: true, reloadAfterSubmit: false
                //                        });
                //}
            //    afterInsertRow: function(id,data) {   
            //        jQuery('#jqGrid01').jqGrid('editRow', id);
            //    },
            //    ondblClickRow: function (rowid, iRow, iCol) {
            //    var $this = $(this);
            //    $this.jqGrid('setGridParam', {cellEdit: true});
            //    $this.jqGrid('editCell', iRow, iCol, true);
            //    $this.jqGrid('setGridParam', {cellEdit: false});
            //    lastRowId=rowid;
            //},

            //afterEditCell: function (rowid, cellName, cellValue, iRow) {
            //   // if(lastRowId!=-1)
                   
            //}
            });
            // Setup filters
            jQuery("#jqGrid01").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
            $('#jqGrid01').setGridParam({ rowNum: 10000 }).trigger("reloadGrid");
            $("#jqGrid01").jqGrid('setGridWidth', $("#content").width(), true, { height: 20, });
          
        }

        var lastRowId = -1;
        
        function UpdateRecord() {
            var rowcount
            rowcount = jQuery("#jqGrid01").jqGrid('getGridParam', 'records');
            var row = 1;
          //  var updatedrow = 0;
            $("#jqGrid01").find('input[type=checkbox]').each(function () {
                var colid = $(this).parents('tr:last').attr('id');
                if ($(this).is(':checked')) {
                    $("#jqGrid01").jqGrid('setSelection', colid);
                    $(this).prop('checked', true);
                   
                    var row1 = $(this).closest('tr');
                  //  var VClosureRemarkt = $("#jqGrid01").jqGrid("editCell", row, 'ClosureRemark', false);
                    var VKeyNo = $('#jqGrid01').jqGrid("getCell", row, 'KeyNo');
                    var VStyleNo = $('#jqGrid01').jqGrid("getCell", row, 'STYLENO');
                    var VExpDate = $('#jqGrid01').jqGrid("getCell", row, 'Ex_Closure_dt');
                    var VCurrentStatus = $('#jqGrid01').jqGrid("getCell", row, 'status');
                    var Vstatusremark = $('#jqGrid01').jqGrid("getCell", row, 'REMARK');
                    var VcompletionDt = $('#jqGrid01').jqGrid("getCell", row, 'completionDt');
                    alert(VcompletionDt);
                    var VactivId = $('#jqGrid01').jqGrid("getCell", row, 'ActivityID');
                    var vid = $('#jqGrid01').jqGrid("getCell", row, 'id');
                    var VClosureRemarkt = $('#jqGrid01').jqGrid("getCell", row, 'ClosureRemark');
                    var jsonText = JSON.stringify({ KeyNo: VKeyNo, ExpDate: VExpDate, CurrentStatus: VCurrentStatus, Statusremark: Vstatusremark, completionDt: VcompletionDt, ClosureRemark: VClosureRemarkt, activId: VactivId, RID: vid });
                    $.ajax({
                        type: "POST",
                        url: "TnAupdation.aspx/Updaterecord",
                        contentType: "application/json; charset=utf-8",
                        data: jsonText,
                        dataType: "json",
                        success: function (result) {
                            alert("Sucess");
                            //updatedrow = updatedrow + 1;
                        },
                        error: function () {
                            alert("Failed");
                        }
                    });
                  
                }
                row = row + 1;
            });
        }
        function DeleteRecord() {
            var rowcount
            rowcount = jQuery("#jqGrid01").jqGrid('getGridParam', 'records');
            var row = 1;
            //  var updatedrow = 0;
            $("#jqGrid01").find('input[type=checkbox]').each(function () {
                var colid = $(this).parents('tr:last').attr('id');
                if ($(this).is(':checked')) {
                    $("#jqGrid01").jqGrid('setSelection', colid);
                    $(this).prop('checked', true); 
                    var row1 = $(this).closest('tr');
                    var VtargetDate = $('#jqGrid01').jqGrid("getCell", row, 'TARGETDATE');
                    var VExpDate = $('#jqGrid01').jqGrid("getCell", row, 'Ex_Closure_dt');
                    var VCurrentStatus = $('#jqGrid01').jqGrid("getCell", row, 'status');
                    var Vstatusremark = $('#jqGrid01').jqGrid("getCell", row, 'REMARK');
                    var vid = $('#jqGrid01').jqGrid("getCell", row, 'id');
                    var VClosureRemarkt = $('#jqGrid01').jqGrid("getCell", row, 'ClosureRemark');
                    var jsonText = JSON.stringify({targetDate:VtargetDate, ExpDate: VExpDate, CurrentStatus: VCurrentStatus, Statusremark: Vstatusremark, ClosureRemark: VClosureRemarkt,RID: vid });
                    $.ajax({
                        type: "POST",
                        url: "TnAupdation.aspx/DeleteExCloseDate",
                        contentType: "application/json; charset=utf-8",
                        data: jsonText,
                        dataType: "json",
                        success: function (result) {
                            alert("Sucess");
                            //updatedrow = updatedrow + 1;
                        },
                        error: function () {
                            alert("Failed");
                        }

                    });
                   
                }
                row = row + 1;
            });
            // BindTNAGrid(0);
          //  $('#jqGrid01').jqGrid('GridUnload')
            jQuery("#jqGrid01").trigger("reloadGrid")
        }
        function DeleteRecordCompl() {
            var rowcount
            rowcount = jQuery("#jqGrid01").jqGrid('getGridParam', 'records');
            var row = 1;
            //  var updatedrow = 0;
            $("#jqGrid01").find('input[type=checkbox]').each(function () {
                var colid = $(this).parents('tr:last').attr('id');
                if ($(this).is(':checked')) {
                    $("#jqGrid01").jqGrid('setSelection', colid);
                    $(this).prop('checked', true);
                    var row1 = $(this).closest('tr');
                    var VtargetDate = $('#jqGrid01').jqGrid("getCell", row, 'TARGETDATE');
                    var VExpDate = $('#jqGrid01').jqGrid("getCell", row, 'Ex_Closure_dt');
                    var VCurrentStatus = $('#jqGrid01').jqGrid("getCell", row, 'status');
                    var Vstatusremark = $('#jqGrid01').jqGrid("getCell", row, 'REMARK');
                    var vid = $('#jqGrid01').jqGrid("getCell", row, 'id');
                    var VClosureRemarkt = $('#jqGrid01').jqGrid("getCell", row, 'ClosureRemark');
                    var jsonText = JSON.stringify({ targetDate: VtargetDate, ExpDate: VExpDate, CurrentStatus: VCurrentStatus, Statusremark: Vstatusremark, ClosureRemark: VClosureRemarkt, RID: vid });
                    $.ajax({
                        type: "POST",
                        url: "TnAupdation.aspx/DeleteCompltionDate",
                        contentType: "application/json; charset=utf-8",
                        data: jsonText,
                        dataType: "json",
                        success: function (result) {
                            alert("Sucess");
                            //updatedrow = updatedrow + 1;
                        },
                        error: function () {
                            alert("Failed");
                        }
                    });

                }
                row = row + 1;
            });
        }
    </script>
    <style type="text/css">

         .inputGroup {
             padding-left:500px;
            
        }

        .inpSize{
                    width:80px;
                  font: bold 12px Arial, Helvetica, sans-serif;
        }
        Select{
              font: bold 12px Arial, Helvetica, sans-serif;
        }
         .ui-jqgrid tr.jqgrow td {
         /* IE 5.5+ and CSS3 */
        white-space: pre-wrap; /* CSS3 */
 
        overflow: hidden;
        height:30px;
        vertical-align: middle;
        padding-Left: 5px
    }

            .bullet_toggle_minus { background: url('../../images/bullet_toggle_minus.png') no-repeat scroll 0px 0px transparent !important; }

            /* bullet_toggle_plus icon image for trigger */
            .bullet_toggle_plus { background: url('../../images/bullet_toggle_plus.png') no-repeat scroll 0px 0px transparent !important; }

        #DaysDelayed {
            padding-right: 9px;
        }

        .state_inactive {
            background-color: #FF9999 !important;
            border: 1px solid #A6C9E2;
            color: #222222;
        }

        .ui-datepicker {
            font-size: 8pt !important;
        }

        #content {
            width: 1333px;
            height: 100%;
        }

        .btndiv {
            width: 1322px;
        }

        .tdleft {
            float: right;
        }

        .tn {
            text-align: left;
        }

        .btn_primary {
            font: bold 9px Arial, Helvetica, sans-serif;
            color: #222222;
            text-align: center;
            width: 110px;
            height: 25px;
            cursor: pointer;
            background-color: #cbe6fa;
            /*background: url(../../images/btn1.png);*/
        }

        .btn_primary7 {
            font: bold 12px Arial, Helvetica, sans-serif;
            color: #222222;
            text-align: center;
            width: 110px;
            height: 25px;
            background-color: #cbe6fa;
            cursor: pointer;
           /* background: url(../../images/btn1.png);*/
        }

        .active {
            font: bold 12px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 90px;
            height: 30px;
            cursor: pointer;
            background-color: #F0AD4E;
            border-color: #EEA236;
        }

        .Dactive {
            font: bold 12px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 90px;
            height: 30px;
            cursor: pointer;
            background: url(../../images/btn1.png);
        }

        .Activedelayed {
            font: bold 12px Arial, Helvetica, sans-serif;
            width: 90px;
            height: 30px;
            border-color: #EEA236;
            background-color: #F0AD4E;
            pointer-events: none;
            box-shadow: none;
            cursor: pointer;
            opacity: 0.65;
            color:#FFFFFF;
        }
        .auto-style1 {
            font-size: large;
        }
    </style>
    <!-- custom CCS override -->
    <div id="btntblediv">
        <table class="btndiv">
            <tr>
                <td  style="font-family: Arial, Helvetica, sans-serif;font-size:16px"><strong>Time Action Updation</strong></td>
                <td class="tdleft" >
                     <select id="SelOrderType" style="Height:30px"  >
                        <option value="2">Buyer Order</option>
                        <option value="1">Sample Order</option>
                    </select>
                    <select id="SelType" style="Height:30px"  >
                        <option value="0">Un Shipped</option>
                        <option value="1">Shipped</option>
                    </select>
                   
                   <!-- <input type="button" id="btnBuyr_order" value="Buyer Order" class="btn_primary7"  />
                    <input type="button" class="btn_primary7" id="btnsimple_order" value="Simple Order" /> -->
                </td>
            </tr>
            <tr>
                <td>
                    <input type="button" class="btn_primary7" id="btnSave" value="Save" />
                    <input type="button" class="btn_primary" id="btnCloseDt" value="Clear Ex.Closer Dt." />
                    <input type="button" class="btn_primary" id="btnclComp" value="Clear Completion Dt" />
                </td>
                <td class="tdleft" style="padding-top:10px">
                     <div class="Form-section">
        
        <label class="Form-label--tick">         
            <input type="radio" name="ActivityType" value="3" class="Form-label-radio" />   
            <span class="Form-label-text">All</span>
        </label>
        <label class="Form-label--tick">
          <input type="radio" name="ActivityType" value="2" class="Form-label-radio" />  
            <span class="Form-label-text">Completed</span>
        </label>
        <label class="Form-label--tick">
             <input type="radio" name="ActivityType" value="1" class="Form-label-radio"/>  
            <span class="Form-label-text">Due</span>
            <span id="calid"> as on <input type="text" id="calender" class="inpSize" /></span>  
        </label>

        <label class="Form-label--tick">
             <input type="radio" name="ActivityType" value="0" checked="checked" class="Form-label-radio"  />   
            <span class="Form-label-text">Delayed</span>
        </label>
    </div> 
                    
                  <!--  <input type="button" value="All" id="btnall" class="btn_primary7" />
                    <input type="button" value="Completed" id="btncomp" class="btn_primary7" />
                    <input type="button" value="Due" id="btndue" class="btn_primary7" />
               
                    <input type="button" value="Delayed" id="btndelayed" class="Activedelayed" /> -->
                </td>
            </tr>
        </table>
        <table>
        </table>
    </div>
    <p></p>
    <div id="content">
        <table id="jqGrid01"></table>
        <div id="jqGridPager01"></div>
    </div>
    <div id="popup">
    </div>
</asp:Content>
