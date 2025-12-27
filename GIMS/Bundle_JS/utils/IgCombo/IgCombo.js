export function IgCombo(Ctrl, data, args, cb) {

  

    args = args || {};
    args.dropDownWidth = args.dropDownWidth || 400;
    args.dropDownHeight = args.dropDownHeight || 150;
    args.checkboxes = args.checkboxes || false;
    args.width = args.width || "100%";
    args.CreateStyle = args.CreateStyle || false;
    args.disabled = args.disabled || false;
    args.autoSuggestion = args.autoSuggestion || true,
        args.textKey = args.textKey || ""
    args.valueKey = args.valueKey || ""
    args.filteringType = args.filteringType || "local"
    args.SelectedValue = args.SelectedValue || ""
    args.placeHolder = args.placeHolder || "";
    args.searchMode = args.searchMode || "containsignorecase";
    args.autoComplete = args.autoComplete || true;
    args.height = args.height || 30;
    args.SelectedValue = args.SelectedValue || 0;
    args.StyleType = args.StyleType || 0;
    args.groupingKey = args.groupingKey || "";
    args.selectAll = args.selectAll;
    if (args.checkboxes == true) {
        if (args.selectAll == false)
            args.selectAll = false;
        else
            args.selectAll = true;
    }


    var sou = data;
    //if ($(`#${Ctrl} .ui-igcombo-field.ui-corner-all`) != null) {
    //    $("#" + Ctrl).igCombo("destroy")
    //}

    var exists = $("#" + Ctrl).data("igCombo") !== undefined;
    if (exists) {
        $("#" + Ctrl).igCombo("destroy");
    }  

    if (args.filteringType == "local") {

        if (args.groupingKey != "") {
            var options = {
                //autocomplete: args.autoComplete,
                //   filteringType: "local",

                dataSource: sou,
                width: args.width,
                height: args.height,
                dropDownWidth: args.dropDownWidth,
                dropDownHeight: args.dropDownHeight,
                textKey: args.textKey,
                valueKey: args.valueKey,
                closeDropDownOnBlur: true,
                // filteringCondition: "contains",
                //  highlightMatchesMode: "contains",
                // placeHolder: "Please select a Item",
                locale: {
                    placeHolder: args.placeHolder,
                },
                grouping: {
                    key: args.groupingKey,
                    dir: null
                },
                // dropDownOrientation: "auto",
                // headerTemplate: "<label style='font-weight: bold;display:" + (args.checkboxes == true ? 'block' : 'none') + " '> <label style='display:" + (args.selectAll == true ? 'block' : 'none') + " ' > <input type='checkbox' id='ChkDDlCheckAllStyle' onclick ='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All </label> </label>",
                //headerTemplate: "<label style='font-weight: bold;display:" + (args.checkboxes == true ? 'block' : 'none') + " '> <label style='display:" + (args.selectAll == true ? 'block' : 'none') + " ' > <input type='checkbox' id='ChkDDlCheckAllStyle' onclick ='CheckedAllItems(this,\"" + Ctrl + "\");'  /> Select All </label> </label>",


                //footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                //itemTemplate: `{{if ${args.valueKey} == '' }}&nbsp;{{else}}${args.valueKey}{{/if}}`,
                multiSelection: {
                    enabled: args.checkboxes,
                    showCheckboxes: args.checkboxes,
                    itemSeparator: ", "
                },
                preventSubmitOnEnter: true,
                autoSelectFirstMatch: false
            };
            $("#" + Ctrl).igCombo(options);


        }
        else {
            var options = {
                //autocomplete: args.autoComplete,
                filteringType: "local",

                dataSource: sou,
                width: args.width,
                height: args.height,
                dropDownWidth: args.dropDownWidth,
                dropDownHeight: args.dropDownHeight,
                textKey: args.textKey,
                valueKey: args.valueKey,
                filteringCondition: "contains",
               // highlightMatchesMode: "contains",
                // placeHolder: "Please select a Item",
                locale: {
                    placeHolder: args.placeHolder,
                },
                dropDownOrientation: "auto",
                //headerTemplate: "<label style='font-weight: bold;display:" + (args.checkboxes == true ? 'block' : 'none') + " '> <label style='display:" + (args.selectAll == true ? 'block' : 'none') + " ' > <input type='checkbox' id='ChkDDlCheckAllStyle' onclick ='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All </label> </label>",
                //footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                //itemTemplate: `{{if ${args.valueKey} == '' }}&nbsp;{{else}}${args.valueKey}{{/if}}`,
                multiSelection: {
                    enabled: args.checkboxes,
                    showCheckboxes: args.checkboxes,
                    itemSeparator: ", "
                },
                preventSubmitOnEnter: true,
                autoSelectFirstMatch: false
            };
            $("#" + Ctrl).igCombo(options);
        }

        if (args.SelectedValue)
            $("#" + Ctrl).igCombo('value', args.SelectedValue)
    }


    if (args.filteringType == "remote") {

       

        $("#" + Ctrl).igCombo({
            autoComplete: true,
            autoSuggestion: true,
            filteringType: 'remote',
            dataSource: sou,
            responseDataKey: "data", //which key in the JSON response we should look for the drop down data.
            responseTotalRecCountKey: "totalRecordsInServer", //which key we should look for the total record in server side.
            loadOnDemandSettings: {
                enabled: true,
                pageSize: 20
            },
            valueKey: args.valueKey,
            textKey: args.textKey,
            //headerTemplate: '<div id="comboHeaderTemplate" class="comboTemplates">Filtered Names</div>',
            //itemTemplate: '<div class="comboItemContainer"><div class="empImage"> <img src="images/${PIC_NAME}" width="64px" height="64px" alt="${Name}"/></div> <div class="empInfo"><span class"=empName">${Name}</span></div></div>',
            //footerTemplate: '<div id="comboFooterTemplate" class="comboTemplates" class="boxed"> {0} of {3}</div>',
            nullText: 'No Result',
            locale: {
                placeHolder: args.placeHolder,
            },
            width: 200,
            multiSelection: {
                enabled: true,
                showCheckboxes: true,
                itemSeparator: ", "
            },
            preventSubmitOnEnter: true,
            autoSelectFirstMatch: false
        });
        if (args.SelectedValue)
            $("#" + Ctrl).igCombo('value', args.SelectedValue)

    }

    $(document).delegate(`#${Ctrl}`, "igcomboselectionchanged", function (evt, ui) {
        cb && cb()
    });

    //$(document).off("igcombodropdownclosed.comboNS", `#${Ctrl}`);igcombodropdownclosed
    //$(document).on("igcombodropdownclosed.comboNS", `#${Ctrl}`, function (evt, ui) {
    //    cb && cb();
    //});


    $(document).off(`input.${Ctrl} keydown.${Ctrl}`);
    $(document).on(`input.${Ctrl} keydown.${Ctrl}`, function (e) {

        if (
            $(e.target).closest(`#${Ctrl}`).length ||
            $(e.target).is(`#${Ctrl}_input`) ||
            $(e.target).closest(`#${Ctrl}_drop`).length
        ) {
            //  const val = (typeof e.target.value === 'string') ? e.target.value.trim() : getFilterValue(Ctrl);
            let val = e.target.value.trim()
            console.log("Filter__Datae.keyCode", e.keyCode);

            if (e.keyCode == "13" && val) {

                val = val.endsWith(",") ? val.slice(0, -1) : val  ;
                console.log("?? Filter Input Enter Pressed:", val);

                // ?? Match item from `sou` based on args.textKey
                const match = sou.filter(item =>
                    item[args.textKey] ?.toLowerCase().includes(val.toLowerCase())
                                    ).map((item) => item[args.valueKey]);

                $("#" + Ctrl).igCombo('value', match);
                cb && cb()
                //setTimeout(function () {
                //    $("#" + Ctrl).igCombo('value', match);
                //    setTimeout(function () {
                //        cb && cb()
                //    }, 500)
                //}, 1000)

 
            }
        }
    });



    //$(document).ready(function () {
    //    $(`#${CtrlId}`).igCombo({
    //    autoComplete: true,
    //    autoSuggestion: true,
    //        filteringType: args.filterType,
    //        dataSource: args.localData,
    //    responseDataKey: "data", //which key in the JSON response we should look for the drop down data.
    //    responseTotalRecCountKey: "totalRecordsInServer", //which key we should look for the total record in server side.
    //    loadOnDemandSettings: {
    //        enabled: true,
    //        pageSize: 20
    //    },
    //    valueKey: "DataID",
    //    textKey: "DataValue",
    //    //headerTemplate: '<div id="comboHeaderTemplate" class="comboTemplates">Filtered Names</div>',
    //    //itemTemplate: '<div class="comboItemContainer"><div class="empImage"> <img src="images/${PIC_NAME}" width="64px" height="64px" alt="${Name}"/></div> <div class="empInfo"><span class"=empName">${Name}</span></div></div>',
    //    //footerTemplate: '<div id="comboFooterTemplate" class="comboTemplates" class="boxed"> {0} of {3}</div>',
    //    nullText: 'No Result',
    //    width: 200,
    //    multiSelection: {
    //        enabled: true,
    //        showCheckboxes: true,
    //        itemSeparator: ", "
    //    }
    //});

    //$(document).off(`input.${Ctrl} keyup.${Ctrl} keydown.${Ctrl} paste.${Ctrl} change.${Ctrl}`)
    //    .on(`input.${Ctrl} keyup.${Ctrl} keydown.${Ctrl} paste.${Ctrl} change.${Ctrl}`, function (e) {
    //        if (window.comboUpdateFlags[Ctrl]) return;

    //        if ($(e.target).closest(`#${Ctrl}`).length || $(e.target).is(`#${Ctrl}_input`) || $(e.target).closest(`#${Ctrl}_drop`).length) {
    //            const val = (typeof e.target.value === 'string') ? e.target.value : getFilterValue(Ctrl);
    //            setFilterValue(Ctrl, val);
    //        }
    //    });



    //$(document).on("igcombokeydown", `#${Ctrl}`, function (evt, ui) {
    //    if (e.key === "Enter" || e.keyCode === 13) {
    //        e.preventDefault();

    //        var val = e.target.value;

    //        const match = sou.filter(item =>
    //            item[args.textKey] ?.toLowerCase().includes(val.toLowerCase())
    //            ).map((item) => item[args.valueKey]);

    //        if (match) {
    //            console.log("? Match Found:", match);

    //            // ?? Set value in igCombo
    //            $("#" + Ctrl).igCombo('value', match);
    //        }

    //        return false;
    //    }
    //});

  
    //$(document).off(`input.${Ctrl} keyup.${Ctrl} keydown.${Ctrl} paste.${Ctrl} change.${Ctrl}`)
    //    .on(`input.${Ctrl} keyup.${Ctrl} keydown.${Ctrl} paste.${Ctrl} change.${Ctrl}`, function (e) {

    //        if (
    //            $(e.target).closest(`#${Ctrl}`).length ||
    //            $(e.target).is(`#${Ctrl}_input`) ||
    //            $(e.target).closest(`#${Ctrl}_drop`).length
    //        ) {
    //           // const val = (typeof e.target.value === 'string') ? e.target.value.trim() : getFilterValue(Ctrl);
    //            const val = "li"
    //            console.log("Filter__Datae.keyCode", e.keyCode);

    //            if (e.keyCode == "13" && val) {
    //                console.log("?? Filter Input Enter Pressed:", val);

    //                // ?? Match item from `sou` based on args.textKey
    //                const match = sou.filter(item =>
    //                    item[args.textKey] ?.toLowerCase().includes(val.toLowerCase())
    //            ).map((item) => item[args.valueKey]);

    //                if (match) {
    //                    console.log("? Match Found:", match);

    //                    // ?? Set value in igCombo
    //                    $("#" + Ctrl).igCombo('value', match);
    //                } else {
    //                    console.log("? No match found for:", val);
    //                }
    //            }
    //        }
    //    });
  
    //$(document).delegate(`#${Ctrl}`, "igcomboselectionchanged", function (evt, ui) {

    //    cb && cb()

    //});
    //});

}


