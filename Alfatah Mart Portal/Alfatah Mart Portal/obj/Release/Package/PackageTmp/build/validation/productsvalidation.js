$("#InventoryproductformList").validate({
    // define validation rules
    rules: {

        Product_Name: {
            required: true,
        },
        Department_Name: {
            required: true,
        },
        Product_Price: {
            required: true,
        },
        Product_Description: {
            required: true,
        },
        Product_Status: {
            required: true,
        },
        
        

    }, invalidHandler: function (event, validator) {

    },
    submitHandler: function (form) {
        SaveProducts();
    }
});


