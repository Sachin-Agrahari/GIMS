const { IgCombo } = await import("/Bundle_JS/utils/igcombo/igcombo.js")
import { GetLogGroup, GetLogSubGroup, BuyerOrderLog } from "/Bundle_JS/GlobalApi/Log_API/allLogApi.js"




export function BindData() {
    console.log("binding data")
    $(`#txtFromDate`).datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0
    }).datepicker("setDate", "0");

    $(`#txtToDate`).datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0
    }).datepicker("setDate", "0");

    $(`#btnView`).click(function () {
        var fromdate = $(`#txtFromDate`).val();
        var todate = $(`#txtToDate`).val();
        var BuyerID = $('#ddlBuyer option:selected').val();
        var StyleId = $('#ddlStyle option:selected').val();
        var KeyNumber = $('#ddlKeyNumber option:selected').val();
        let buyerOrderSelectedData = GetSelectedItemValuesfromDropDown("buyerOrderDrpDown", "Group_ID", "GroupName").join("").replaceAll(",", "")
        let GroupSub = GetSelectedItemValuesfromDropDown("buyerOrderDependentDropDown", "Group_ID", "GroupSub").join(",")
        BuyerOrderLog(fromdate, todate, buyerOrderSelectedData, GroupSub, BuyerID, StyleId, KeyNumber).then(data => {

            tableGeneration(data)
        });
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
function tableGeneration(data) {
    if (data.length > 0) {

    
    let arrTbl = $("#DvReport")
    let headersOnly = data[0]

    let headerARR = Object.keys(headersOnly)

    $(arrTbl).html(`
            <thead>
                <tr style='border: 2px solid grey' >
                ${headerARR.map(el => {
            if (!el.startsWith('Exclude'))
                return `<th  class='G_FixedTableCol'  >${el}</th>`
        }).join("")}    
                </tr>
            </thead>
            <tbody>
            ${
        data.map((ele, i) => {
            console.log(ele["Exclude_rowID"] == 1 ? 'style="border-top-width: 3px; border-top-color: black;"' : '');
        return `<tr ${ele["Exclude_rowID"] == 1 ? 'style="border: 1px solid grey ;border-top-width: 3px; border-top-color: black;"' : 'style="border: 1px solid grey"'} > 
                ${

                headerARR.map(el => {
                    if (!el.startsWith('Exclude')) {
                        let style = checkDifferentValues(data, ele["TranNo"], ele["ExcludeGroup"], el, ele[el])
                        return `<td ${style}>${ele[el]}</td>`
                    }
                })

                } </tr>
                    `
        }).join("")
        }               
            </tbody>
            `)
    }
    else {
        alert('Data Not Found !!');
    }
}



function checkDifferentValues(data, trans, ExcludeGroup, colName, colVal) {
    let validColor = 0

    if (colName == "$id" || colName.startsWith("Tran")) {
        return ""
    }

    // let buyerOrderSelectedData = GetSelectedItemValuesfromDropDown("buyerOrderDrpDown", "GroupID", "GroupName").join("").replaceAll(",", "")

    let newArr = data;

    newArr = data.filter(el => {
        if (el["TranNo"] == trans && el["ExcludeGroup"] == ExcludeGroup) {
            return el
        }
    })


    if (newArr.length > 1) {
        newArr = newArr.filter(el => {
            if (el[colName] == colVal) {
                return el
            }
        })

        if (newArr.length == 1) {
            validColor = 1
        }
    }

    if (validColor == 1) {
        return `style="background-color: yellow"`
    } else {
        return ``
    }

}



function bindBuyerOrderDrodown() {

    GetLogGroup().then(Data => {

        let options = {
            valueKey: "GroupID",
            textKey: "GroupName",
            placeHolder: "Group",
            autoComplete: false,

            height: 25,
            width: 130,
            dropDownWidth: 130
        }
        IgCombo("buyerOrderDrpDown", Data, options, () => bindBuyerOrderDependentDrodown())
    }).then(function () {
        $("#buyerOrderDrpDown").igCombo("activeIndex", 0);



    })
}
function bindBuyerOrderDependentDrodown() {
    let buyerOrderSelectedData = "0";// GetSelectedItemValuesfromDropDown("buyerOrderDrpDown", "GroupID", "GroupName").join("").replaceAll(",", "")

    GetLogSubGroup(buyerOrderSelectedData).then(Data => {
        let options = {
            valueKey: "Group_ID",
            textKey: "GroupSub",
            placeHolder: "... Select ...",
            autoComplete: false,
            SelectedValue: "",
            height: 25,
            width: 300,
            checkboxes: true,
            dropDownWidth: 300,
            dropDownHeight: 700,
            groupingKey: "GroupName"
        }
        IgCombo("buyerOrderDependentDropDown", Data, options);

        $('.ui-igcombo-group-header').on('click', function () {
            var clickedGroup = $(this).text();

            var valuesToSelect = Data.filter(function (item) {
                return item.GroupName == clickedGroup;
            }).map(function (item) {
                return item.Group_ID;
            });

            var DependentDropDown = GetSelectedItemValuesfromDropDown("buyerOrderDependentDropDown", "Group_ID", "GroupSub")
            console.log(JSON.stringify(DependentDropDown) == JSON.stringify(valuesToSelect));
            if (JSON.stringify(DependentDropDown) == JSON.stringify(valuesToSelect))
                $('#buyerOrderDependentDropDown').igCombo("value", []);
            else
                $('#buyerOrderDependentDropDown').igCombo("value", valuesToSelect);
        });

        $(document).delegate(`#buyerOrderDependentDropDown`, "igcomboselectionchanged", function (evt, ui) {

            var items = $("#buyerOrderDependentDropDown").igCombo("selectedItems");

            console.log(items[items.length - 1].data["GroupName"]);
            var clickedID = items[items.length - 1].data["Group_ID"];
            var SelectGroupName = items[items.length - 1].data["GroupName"];
            var LastGroup = "";
            $.each(items, function (index) {
                if (items[index] ?.data["GroupName"] == null || items[index] ?.data["Group_ID"] == clickedID ) {
                    return
                }
                //  checkedItems += items[index] ?.data[valueKey] + ",";
                LastGroup = items[index] ?.data["GroupName"];
                // checkedText += items[index]?.data[textKey].trim() + ",";
            });
            if (SelectGroupName != LastGroup && LastGroup != "") {
                $('#buyerOrderDependentDropDown').igCombo("value", [clickedID]);
            }
        });

        //$('.ui-igcombo-checkbox').on('click', function () {
        //    console.log($(this))
        //    var clickedID = $(this).parent().attr("data-value");
        //    var SelectGroupName = Data.filter(function (item) {
        //        return item.Group_ID == clickedID;
        //    }).map(function (item) {
        //        return item.GroupName;
        //    });
        //    debugger
        //    var LastGroup = "";
        //    var items = $("#buyerOrderDependentDropDown").igCombo('selectedItems');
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

        //$('.ui-igcombo-listitemtextwithcheckbox').on('click', function () {
        //    console.log($(this))
        //    var clickedID = $(this).parent().attr("data-value");
        //    var SelectGroupName = Data.filter(function (item) {
        //        return item.Group_ID == clickedID;
        //    }).map(function (item) {
        //        return item.GroupName;
        //    });
        //    debugger
        //      var LastGroup = "";
        //    var items = $("#buyerOrderDependentDropDown").igCombo('selectedItems');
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


bindBuyerOrderDrodown()
bindBuyerOrderDependentDrodown()