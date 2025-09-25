var viewer = Pivot.init(document.getElementById("theviewer"));
viewer.setTitle("Contratos");

//facets


//template
apiClient
    .get('/pivot/Contratos')
    .then(response => {
        console.log(response.data.facet[0]);  

        viewer.setFacets(response.data.facet);

        /*viewer.setFacets({
            "Price (USD)": {
                type: "Number",
                isFilterVisible: true,
                isWordWheelVisible: true,
                isMetaDataVisible: true
            },
            Features: {
                type: "String",
                isFilterVisible: true,
                isWordWheelVisible: true,
                isMetaDataVisible: true
            },
            "Release Date": {
                type: "DateTime",
                isFilterVisible: true,
                isWordWheelVisible: true,
                isMetaDataVisible: true
            },
            "See also": {
                type: "Link",
                isFilterVisible: false,
                isWordWheelVisible: false,
                isMetaDataVisible: true
            },
            Availability: {
                type: "String",
                isFilterVisible: true,
                isWordWheelVisible: true,
                isMetaDataVisible: true,
                orders: [{
                    name: "Most available",
                    order: [
                        "In stock",
                        "Short supply",
                        "Back ordered",
                        "Discontinued"
                    ]
                }]
            },
            "Image URL": {
                type: "String",
                isFilterVisible: false,
                isWordWheelVisible: false,
                isMetaDataVisible: false
            }
        });*/

        viewer.setTemplates([
            {
                type: "html",
                width: 600,
                height: 400,
                template:
                    '<div style="position:absolute;top:0;bottom:0;left:0;\
                             right:0;border:10px solid black;font-size:5em">\
                        <?name?>\
                    </div>\
                </div>'
            }
        ]);

        //items
        viewer.addItems(response.data.items);
    })
    .catch(error => {      
        console.log(error);
    });