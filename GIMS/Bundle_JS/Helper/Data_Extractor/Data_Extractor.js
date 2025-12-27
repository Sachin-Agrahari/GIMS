export function dataExtractor(data, dataKey) {
    if (!data.length) return []
    let onlyData = data.reduce((acc, curr) => {
        if (acc[curr ?.[dataKey]]) {
            acc[curr ?.[dataKey]] = acc[curr ?.[dataKey]]++
        } else {
            acc[curr ?.[dataKey]] = 0
        }
        return acc
    }, {})
    let allData = Object.keys(onlyData).map((el => {
        return {
            value: el,
            label: el
        }
    }))
   
    return allData
}