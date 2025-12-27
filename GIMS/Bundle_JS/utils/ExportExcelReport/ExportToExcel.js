export function exportToExcel(e,mappedData, data, fileName) {
    
    let headers = Object.keys(data[0])

    let tableHtml = `
                <table class="table table-bordered">
                    <thead>
                        <tr>
                            ${headers.map(el => {
                                return `<th>${el}</th>`
                            }).join("")}
                        </tr>
                    </thead>
                    <tbody>
    
                        ${data.map(el => {
                            return `<tr>
                        ${headers.map(ele => {
                                     return `<td>${el[ele] || "-"}</td>`
                                 }).join("")}
                                    </tr>`
                                }).join("")}
                    </tbody>
                    </table>
                `

    //window.open('data:application/vnd.ms-excel,' + encodeURIComponent(tableHtml));


    var data_type = 'data:application/vnd.ms-excel';
    e.target.href = data_type + ', ' + encodeURIComponent(tableHtml);
    e.target.download = fileName + '.xls';
}