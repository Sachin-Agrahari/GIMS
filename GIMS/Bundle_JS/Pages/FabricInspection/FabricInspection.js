
const { IgCombo } = await import("/Bundle_JS/utils/igcombo/igcombo.js")
import { GetGrnNoBetweenDate } from "/Bundle_JS/GlobalApi/fabricinspection_api/allfabricinspection_api.js" 

export function BindData(compcode) {
     
    $(`#txtFromDate`).datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0
    }).datepicker("setDate", "0");

    $(`#txtToDate`).datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0
    }).datepicker("setDate", "0");

    bindGrnNoDrodown(compcode);

    $(`#btnView`).click(function () {

        tableGeneration();
    })

    $(`.Date`).change(function () {
        bindGrnNoDrodown(compcode);
    })

    $(`#btnPrint`).click(function () {


        var body = $("#DvPrint").html()
        let GroupSub = GetSelectedItemTextfromDropDown("buyerOrderDependentDropDown", "Group_ID", "GroupSub").join(",")
        
        console.log("test" + GroupSub);

        var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
        printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
        printWindow.document.write(' <style> @@page    {   size:  auto;      margin: 0mm;  }');
         

        printWindow.document.write('.table { font: normal 11px Arial, Helvetica, sans-serif;border-collapse: collapse;font-size: 12px;font-family: Calibri;}.table ');
        printWindow.document.write('td {padding-left: 3px;padding-right: 3px;}');
        printWindow.document.write('.btnNew {');
        printWindow.document.write('font: bold 11px Arial, Helvetica, sans-serif;');
        printWindow.document.write('color: #FFFFFF;');
        printWindow.document.write('text-align: center;');
        printWindow.document.write('width: 75px;');
        printWindow.document.write('height: 25px; cursor: pointer;');
        printWindow.document.write(' background: url(/images/btn1.png);');
        printWindow.document.write('}');
        printWindow.document.write('.anchertag {        text-decoration: none;color: black;}');
        printWindow.document.write('@@media print { a[href] {  text-decoration: none;color: black;}    }');
        printWindow.document.write('</style><title>Fabric Status Report</title>');
        printWindow.document.write('</head><body>');
        printWindow.document.write('<h3>' + GroupSub + '</h3>');
        printWindow.document.write(' ' + body);
        printWindow.document.write('</body></html>');
        printWindow.document.close();

        // setTimeout(function () {
        printWindow.print();
        //   }, 1000);
         setTimeout(function () {
         printWindow.close();
        }, 500);




    })
    //var table = arrayToTable(Data, {
    //    thead: true,
    //    attrs: { class: 'table' }
    //}) 

    // addTable(Data, $("#DvReport"));
}


 
function tableGeneration() {

    let arrTbl = $("#DvReport")
    //let headersOnly = data[0]
    //let headerARR = Object.keys(headersOnly)

    $(arrTbl).html(`
            <div  style='border: 2px solid grey;font-size: 16px; text-align: center;width:100%' >FABRIC INSPECTION REPORT</div> 
            <div style='width:100%'>
                <table>
                </table>

            </div>
            `
            //<thead>
            //    <tr style='border: 2px solid grey;font-size: 16px; text-align: center;' >            
            //     <th class='G_FixedTableCol' >FABRIC INSPECTION REPORT</th>        
            //    </tr>
            //</thead>
            //<tbody>  </tbody> `
            //    ${
            //data.map((ele, i) => {
            //    console.log(ele["Exclude_rowID"] == 1 ? 'style="border-top-width: 3px; border-top-color: black;"' : '');
            //    return `<tr ${ele["Exclude_rowID"] == 1 ? 'style="border: 1px solid grey ;border-top-width: 3px; border-top-color: black;"' : 'style="border: 1px solid grey"'} > 
            //        ${

            //        headerARR.map(el => {
            //            if (!el.startsWith('Exclude')) {
            //                let style = checkDifferentValues(data, ele["TranNo"], ele["ExcludeGroup"], el, ele[el])
            //                return `<td ${style}>${ele[el]}</td>`
            //            }
            //        })

            //        } </tr>
            //            `
            //}).join("")
            //}               
            //  ` </tbody>  `
        )
}


 
function bindGrnNoDrodown(compcode) {
    let fromDate = $(`#txtFromDate`).val()
    let toDate = $(`#txtToDate`).val()
     


    GetGrnNoBetweenDate(compcode, fromDate, toDate).then(Data => {
        let options = {
            valueKey: "Grn_no",
            textKey: "Grn_no",
            placeHolder: "... Select ...",
            autoComplete: false,
            SelectedValue: "",
            height: 25,
            width: 300,
            checkboxes: false,
            dropDownWidth: 300,
            dropDownHeight: 700,
            
        }
        IgCombo("ddlGrnNo", Data, options);
 

        //$(document).delegate(`#ddlGrnNo`, "igcomboselectionchanged", function (evt, ui) {

        //    var items = $("#ddlGrnNo").igCombo("selectedItems");

        //    console.log(items[items.length - 1].data["GroupName"]);
        //    var clickedID = items[items.length - 1].data["Group_ID"];
        //    var SelectGroupName = items[items.length - 1].data["GroupName"];
        //    var LastGroup = "";
        //    $.each(items, function (index) {
        //        if (items[index] ?.data["GroupName"] == null || items[index] ?.data["Group_ID"] == clickedID ) {
        //            return
        //        }
        //        //  checkedItems += items[index] ?.data[valueKey] + ",";
        //        LastGroup = items[index] ?.data["GroupName"];
        //        // checkedText += items[index]?.data[textKey].trim() + ",";
        //    });
        //    if (SelectGroupName != LastGroup && LastGroup != "") {
        //        $('#buyerOrderDependentDropDown').igCombo("value", [clickedID]);
        //    }
        //});

     

    })
}


function GetSelectedItemValuesfromDropDown(Dropdown, valueKey, textKey) {
    if ($(`#${Dropdown}`).igCombo() == null) return
    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = [];
    //  var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            if (items[index] ?.data[valueKey] == null ) {
                return
            }
            //  checkedItems += items[index] ?.data[valueKey] + ",";
            checkedItems.push(items[index] ?.data[valueKey])
            // checkedText += items[index]?.data[textKey].trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedItems);
    }
    //  return checkedItems.length > 0 ? checkedItems.split(",") : [];
    return checkedItems
}


function GetSelectedItemTextfromDropDown(Dropdown, valueKey, textKey) {
    if ($(`#${Dropdown}`).igCombo() == null) return
    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = [];
    //  var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            if (items[index] ?.data[valueKey] == null ) {
                return
            }
            //  checkedItems += items[index] ?.data[valueKey] + ",";
            checkedItems.push(items[index] ?.data[textKey])
            // checkedText += items[index]?.data[textKey].trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedItems);
    }
    //  return checkedItems.length > 0 ? checkedItems.split(",") : [];
    return checkedItems
}


 