var viewer = Pivot.init(document.getElementById("theviewer"));
viewer.setTitle("Empleados");

//facets

//template
apiClient
    .get('/pivot/EmpleadosDireccionGen')
    .then(response => {
        //console.log(response.data.facet[0]);

        viewer.setFacets(response.data.facet);

        viewer.setTemplates([
            {
                type: "html",
                width: 400,
                height: 400,
                template:
                    '<img style="width:100%;max-width:400px;" src="<?facets["Foto"][0]?>"/>\
                    '
            }
        ]);

        //items
        viewer.addItems(response.data.items);
    })
    .catch(error => {
        //console.log(error);
    });