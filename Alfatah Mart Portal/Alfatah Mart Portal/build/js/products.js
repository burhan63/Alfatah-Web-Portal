var IDx = 0;

function SaveProducts() {
    var Mode = $('#btnsaveinventorydetail').text().trim();
    var form = document.getElementById('InventoryproductformList'); // your <form> ID

    var formData = new FormData(form);

    // Add extra fields manually
    formData.append("Mode", Mode);
    formData.append("Department_Name", $('#Department_Id option:selected').text());
    formData.append("ID", IDx);

    // Add image file manually (make sure input id is correct)
    var fileInput = document.getElementById("ImageFile");
    if (fileInput && fileInput.files.length > 0) {
        formData.append("ImageFile", fileInput.files[0]);
    }

    $.ajax({
        url: "../AlFatahDashboard/SaveProductDetails",
        type: 'POST',
        data: formData,
        processData: false, // don't convert FormData to query string
        contentType: false, // let browser set it including boundary
        success: function (data) {
            var JsonData = JSON.parse(data);
            if (JsonData.Action == true) {
                SucessNotify(JsonData.Message);
            } else {
                ErrorNotify(JsonData.Message || "Something went wrong.");
            }
        },
        error: function (xhr, textStatus, errorThrown) {
            $("html, body").animate({ scrollTop: 0 }, 1000);
            $('#errormsg').html('Some Error Occured').fadeIn().delay(5000).fadeOut();
        },
        beforeSend: function () {
            $('#loading').show();
        },
        complete: function () {
            $('#loading').hide();
        }
    });
}


function GetProductDetails() {
    var ajax_data = {

    };

    $.ajax({
        url: "../AlFatahDashboard/GetLoadProductDetails",

        data: ajax_data,
        type: 'GET',
        ContentLength: '2147483647',
        dataType: 'json',
        success: function (data) {

            LoadProductDetails(JSON.parse(data));

        },
        error: function (request) {


        }, beforeSend: function () {
            $('#loading').show();
        },
        complete: function () {
            $('#loading').hide();
        },
    });

}



function LoadProductDetails(data) {
    var tblInventoryproductformList;
    if ($.fn.dataTable.isDataTable('#tblInventoryproductformList')) {
        tblInventoryproductformList = $('#tblInventoryproductformList').DataTable().clear().destroy();
    }

    tblInventoryproductformList = $('#tblInventoryproductformList').DataTable({
        "language": {
            "info": "_END_ of _TOTAL_"
        },
        data: data,
        responsive: true,
        sortable: true,
        paging: true,
        dom: 'lBfrtip',
        buttons: [
            'excelHtml5',
            'print'
        ],

        columnDefs: [

            { width: "30px", targets: 0 },
            { width: "20px", targets: 1 },
           // { width: "20px", targets: 2 },
           // { width: "20px", targets: 3 },
           // { width: "20px", targets: 4 },
           ///* { width: "15px", targets: 5 },*/
            

        ],
     

        select: true,
        "order": [[0, "desc"]],
        "columns": [

            { "data": "Item_Name", "title": "Product Name" },
            { "data": "DepartmentName", "title": "Product Department" },
            { "data": "RetailPrice", "title": "Product price" },
            { "data": "UnitQty", "title": "Quantity" },
            { "data": "Active", "title": "Product Status" },
            { "data": "Description", "title": "Product Description" },

            {
                "data": "ID",
                "title": "Action",
                "render": function (data, type, row, meta) {

                    var a = '<button type="button" onclick="return EditProductsDetails(\'' + row["ID"] + '\' , \'' + row["IMAGE_ONE"] + '\')" class="btn btn-sm btn-primary" title="Edit"><i class="fa fa-edit"></i></button>';
                    var b = '<button type="button" onclick="return DeleteProductDetails(\'' + row["ID"] + '\', \'' + row["IMAGE_ONE"] + '\')" class="btn btn-sm btn-danger" title="Delete"><i class="fa fa-trash"></i></button>';
                    return a + b;
                }
            },
            {
                "data": "ID",
                "title": "Image",
                "render": function (data, type, row, meta) {
                    var imageUrl = 'https://testapi.salaamtakaful.com/api/App/GetProductImage?filename=' + row["item_image"];
                    return `<img src="${imageUrl}" width="60" height="60" style="object-fit:cover; border-radius:6px;" />`;
                }
            },

        ],
    });
}

function EditProductsDetails(ID) {
   

    var ajax_Data = {
        ID: ID,
    };

    $.ajax({
        url: "../AlFatahDashboard/EditPrduct",
        data: ajax_Data,
        type: 'GET',
        dataType: 'json',
        async: false,
        
        success: function (data) {
            var JsonData = JSON.parse(data);
            if (JsonData.length > 0) {
                $('#Product_Name').val(JsonData[0].Item_Name);
                $("select[name='Department_Id']").val(JsonData[0].DepartmentCode).change();
                $('#Product_Price').val(JsonData[0].RetailPrice);
                $('#Quantity').val(JsonData[0].UnitQty);
                $("input[name='Product_Status'][value='" + JsonData[0].Active + "']").prop('checked', true);
                $('#Product_Description').val(JsonData[0].Description);
                $('#btnsaveinventorydetail').text('Update');
                IDx = ID;
            }
         
        },
        error: function (request) {
            $('#loading').hide();
        }, beforeSend: function () {
            $('#loading').show();
        },
        complete: function () {
            $('#loading').hide();
            $('html, body').animate({ scrollTop: 0 }, 'slow');
        },

    });
}


function DeleteProductDetails(ID) {
    Swal.fire({
        title: 'Are you sure?',
        text: "You want to Delete Data",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes, Delete it!'
    }).then(function (result) {
        if (result.value) {
            var ajax_data = {
                ID: ID
            };

            $.ajax({
                url: "../AlFatahDashboard/DeleteProducts",
                data: ajax_data,
                type: 'POST',
                dataType: 'json',
                /*async: false,*/

                success: function (data) {
                    var JsonData = JSON.parse(data);

                    if (JsonData.Action == true) {
                        SucessNotify(JsonData.Message);
                    }
                },
                error: function () {
                    alert("An error occurred while deleting the record.");
                }
            });
        } else {
            swal.fire('Cancelled", "Your data is safe"');
        }
    });
}


$(document).on('click', '#btncancelinventorydetail', function (e) {
    $('#Product_Name').val('');
    $('#Department_Id').append("<option disabled selected value='0'>Select Department</option>");
    $('#Product_Price').val('');
    $('#Product_Status').val('');
    $('#Quantity').val('');
    $('#Product_Description').val('');
});





        

