function GetImagesDetails() {
    var ajax_data = {

    };

    $.ajax({
        url: "../PromotionImages/GetLoadProductDetails",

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
    var tblpromotionalimageList;
    if ($.fn.dataTable.isDataTable('#tblpromotionalimageList')) {
        tblpromotionalimageList = $('#tblpromotionalimageList').DataTable().clear().destroy();
    }

    tblpromotionalimageList = $('#tblpromotionalimageList').DataTable({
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
            {
                "data": "ID",
                "title": "Image",
                "render": function (data, type, row, meta) {
                    var imageUrl = 'https://testapi.salaamtakaful.com/api/App/GetProductImage?filename=' + row["product_image"];
                    return `<img src="${imageUrl}" width="60" height="60" style="object-fit:cover; border-radius:6px;" />`;
                }
            },
           
            { "data": "is_active", "title": "Product Status" },
    

            {
                "data": "ID",
                "title": "Action",
                "render": function (data, type, row, meta) {

                 //   var a = '<button type="button" onclick="return EditProductsDetails(\'' + row["id"] + '\' , \'' + row["product_image"] + '\')" class="btn btn-sm btn-primary" title="Edit"><i class="fa fa-edit"></i></button>';
                    var b = '<button type="button" onclick="return DeleteProductDetails(\'' + row["id"] + '\', \'' + row["product_image"] + '\')" class="btn btn-sm btn-danger" title="Delete"><i class="fa fa-trash"></i></button>';
                    return  b;
                }
            },
           

        ],
    });
}
var IDx = 0;

$('#promotionalimageList').submit(function (e) {
    e.preventDefault();  // Prevent default submit
    SaveProducts();      // Call your AJAX save function
});


function SaveProducts() {
    var Mode = $('#btnsavepromotionalimage').text().trim();
    var form = document.getElementById('promotionalimageList');

    var formData = new FormData(form);

    // Add extra fields manually
    formData.append("Mode", Mode);
   
    formData.append("ID", IDx);

    // Add image file manually (make sure input id is correct)
    var fileInput = document.getElementById("ImageFile");
    if (fileInput && fileInput.files.length > 0) {
        formData.append("ImageFile", fileInput.files[0]);
    }

    $.ajax({
        url: "../PromotionImages/SaveProductDetails",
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




function EditProductsDetails(ID) {


    var ajax_Data = {
        ID: ID,
    };

    $.ajax({
        url: "../PromotionImages/EditPrduct",
        data: ajax_Data,
        type: 'GET',
        dataType: 'json',
        async: false,

        success: function (data) {
            var JsonData = JSON.parse(data);
            if (JsonData.length > 0) {
                // Product status radio
                $("input[name='Product_Status'][value='" + JsonData[0].Active + "']").prop('checked', true);

                // Get image name from DB
                var imageName = JsonData[0].product_image;

                if (imageName && imageName.trim() !== '') {
                    // Set label text (file name)
                    $('.custom-file-label[for="ImageFile"]').text(imageName);

                    // Set image preview using folder + name
                    $('#ImagePreview').attr('src', '/Images/' + imageName);

                    // Remove required if existing image available
                    $('#ImageFile').prop('required', false);
                } else {
                    $('.custom-file-label[for="ImageFile"]').text('Choose file');
                    $('#ImagePreview').attr('src', '');
                    $('#ImageFile').prop('required', true);
                }

                // Change button text
                $('#btnsavepromotionalimage').text('Update');

                IDx = JsonData[0].ID;
            }
        },

        error: function (request) {
            $('#loading').hide();
        }, beforeSend: function () {
            $('#loading').show();
        },
        complete: function () {
            $('#loading').hide();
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
                url: "../PromotionImages/DeleteProducts",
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