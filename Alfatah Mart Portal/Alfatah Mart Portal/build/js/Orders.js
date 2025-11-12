var OrderIDx = 0;

function GetOrdersDetails() {
    var ajax_data = {
        from_date: $('#txtFromDate').val(),
        todate: $('#txtToDate').val()
    };

    $.ajax({
        url: "../Orders/LoadPendingOrdersDetails",

        data: ajax_data,
        type: 'GET',
        //ContentLength: '2147483647',
        dataType: 'json',
        success: function (data) {

            LoadPendingOrdersDetails(JSON.parse(data));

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

function LoadPendingOrdersDetails(data) {
    var tblpendingordersdetails;
    if ($.fn.dataTable.isDataTable('#tblpendingordersdetails')) {
        tblpendingordersdetails = $('#tblpendingordersdetails').DataTable().clear().destroy();
    }

    tblpendingordersdetails = $('#tblpendingordersdetails').DataTable({
        language: {
            info: "_END_ of _TOTAL_"
        },
        data: data,
        responsive: true,
        paging: true,
        dom: 'lBfrtip',
        buttons: ['excelHtml5', 'print'],
        select: true,
        order: [[0, "desc"]],
        columns: [
            {
                data: "order_no",
                title: "Modify",
                render: function (data, type, row, meta) {
                    return '<button type="button" onclick="return EditProductsDetails(\'' + row["order_no"] + '\' )" class="btn btn-sm btn-primary" title="Edit"><i class="fa fa-edit"></i></button>';
                }
            },
            { "data": "order_no", "title": "Order No" },
            { "data": "ProductNames", "title": "Product Name" },
            { "data": "ProductPrices", "title": " Price" },
            {
                "data": "ent_date",
                "title": "Ent Date",
                "render": function (data, type, row) {
                    if (!data) return '';

                    var date = new Date(data); // Parse date string
                    var day = String(date.getDate()).padStart(2, '0');
                    var month = String(date.getMonth() + 1).padStart(2, '0'); // Months are zero-based
                    var year = date.getFullYear();

                    // Format as dd/mm/yyyy
                    return day + '/' + month + '/' + year;

                    // OR for dd-MMM-yyyy (e.g. 16-May-2025), use this instead:
                    // var months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
                    // return day + '-' + months[date.getMonth()] + '-' + year;
                }
            },
            { "data": "user_name", "title": "User Name" },
            { "data": "location", "title": " Address" },
            { "data": "status", "title": "Status" },
            {
                data: "ProductImages",
                title: "Images",
                render: function (data, type, row, meta) {
                    if (!data) return '';
                    var images = data.split(',');
                    var html = '';
                    for (var i = 0; i < images.length; i++) {
                        html += '<img src="' + images[i].trim() + '" width="40" style="margin-right:5px; border-radius:4px;" />';
                    }
                    return html;
                }
            },
            {
                data: null,
                title: "Action",
                render: function () {
                    return '<input type="checkbox" class="myCheckbox" />';
                }
            }
        ]
    });
}
var ORDER_NO = 0;

//function EditProductsDetails(ORDER_NO) {
//    var ajax_Data = {
//        ORDER_NO: ORDER_NO,
//    };

//    $.ajax({
//        url: "../Orders/EditOrderDetails",
//        data: ajax_Data,
//        type: 'GET',
//        dataType: 'json',
//        async: false,

//        success: function (data) {
//            var JsonData = JSON.parse(data);
//            if (JsonData.length > 0) {
//                let $productTable = $('#productTable tbody');
//                $productTable.empty();
//                let total = 0;

//                // ✅ Use Set to avoid duplicates in dropdown
//                let uniqueProducts = new Set();

//                JsonData.forEach(item => {
//                    const name = item.product_name;
//                    const price = parseFloat(item.product_price) || 0;
//                    const status = item.status;

//                    total += price;

//                    // ✅ Add row to table
//                    $productTable.append(`
//                        <tr>
//                            <td>${name}</td>
//                            <td>${price.toFixed(2)}</td>
//                            <td><button type="button" class="btn btn-danger btn-sm remove-row">Remove</button></td>
//                        </tr>
//                    `);

//                    uniqueProducts.add(name);
//                    $('#Status').val(status); // set latest status
//                });

//                // ✅ Populate dropdown with unique products
//                uniqueProducts.forEach(product => {
//                    if ($("#ProductNameDropdown option[value='" + product + "']").length === 0) {
//                        $('#ProductNameDropdown').append(
//                            $('<option>', {
//                                value: product,
//                                text: product
//                            })
//                        );
//                    }
//                });

//                // ✅ Select all the unique products in the dropdown
//                $('#ProductNameDropdown').val(Array.from(uniqueProducts)).trigger('change');

//                // ✅ Set total price
//                $('#TotalPrice').val(total.toFixed(2));

//                OrderIDx = ORDER_NO;
//                $('#orderdetails-tab').click();
//            }
//        },

//        error: function (request) {
//            $('#loading').hide();
//        },
//        beforeSend: function () {
//            $('#loading').show();
//        },
//        complete: function () {
//            $('#loading').hide();
//        }
//    });
//}


function EditProductsDetails(ORDER_NO) {
    var ajax_Data = {
        ORDER_NO: ORDER_NO,
    };

    $.ajax({
        url: "../Orders/EditOrderDetails",
        data: ajax_Data,
        type: 'GET',
        dataType: 'json',
        async: false,

        success: function (data) {
            var JsonData = JSON.parse(data);
            if (JsonData.length > 0) {
                // ====== Product Names Setup ======
                var productNames = [];
                JsonData.forEach(function (item) {
                    if (productNames.indexOf(item.product_name) === -1) {
                        productNames.push(item.product_name);

                        // Add option if not exists
                        if ($("#ProductNameDropdown option[value='" + item.product_name + "']").length === 0) {
                            $('#ProductNameDropdown').append(
                                $('<option>', {
                                    value: item.product_name,
                                    text: item.product_name
                                })
                            );
                        }
                    }
                });

                $('#ProductNameDropdown').val(productNames).trigger('change');

                // ====== Total Price Calculation ======
                var totalPrice = 0;
                JsonData.forEach(function (item) {
                    totalPrice += parseFloat(item.product_price || 0);
                });
                $('#TotalPrice').val(totalPrice.toFixed(2));

                // ====== Status ======
                $('#Status').val(JsonData[0].status);

                // ====== Product Images from URL ======
                var imageNames = [];
                JsonData.forEach(item => {
                    const imageUrl = item.product_image;
                    if (imageUrl) {
                        const fileName = decodeURIComponent(imageUrl.split("filename=")[1]);
                        imageNames.push(fileName);

                        if ($("#Product_Image option[value='" + fileName + "']").length === 0) {
                            $('#Product_Image').append(
                                $('<option>', {
                                    value: fileName,
                                    text: fileName
                                })
                            );
                        }
                    }
                });

                $('#Product_Image').val(imageNames).trigger('change');

                // Set Order ID if needed
                OrderIDx = ORDER_NO;
            }

            $('#orderdetails-tab').click();
        },

        error: function (request) {
            $('#loading').hide();
        },
        beforeSend: function () {
            $('#loading').show();
        },
        complete: function () {
            $('#loading').hide();
        }
    });
}




$(document).on('click', '#btnSearchList', function (e) {

    GetOrdersDetails();
    GetDeleiveredOrdersDetails();

});



var from_date;

var todate 

function GetDeleiveredOrdersDetails() {
    var ajax_data = {
        from_date: $('#txtFromDate').val(),
        todate: $('#txtToDate').val()
    };

    $.ajax({
        url: "../Orders/LoadDelievedOrdersDetails",

        data: ajax_data,
        type: 'GET',
        //ContentLength: '2147483647',
        dataType: 'json',
        success: function (data) {

            LoadDeleiveredOrdersDetails(JSON.parse(data));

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

var productPriceMap = {};

function loadProductPrices() {
    var selectedProducts = $('#ProductNameDropdown').val();

    if (!selectedProducts || selectedProducts.length === 0) {
        $('#productTable tbody').empty();
        $('#TotalPrice').val('');
        return;
    }

    $.ajax({
        type: "GET",
        url: '/Orders/GetProductPricesByName',
        traditional: true,
        data: { productNames: selectedProducts },

        success: function (data) {
            var $productTable = $('#productTable tbody');
            var totalPrice = 0;

            $.each(selectedProducts, function (index, productName) {
                var priceItem = data[index];
                var price = priceItem ? parseFloat(priceItem.Text) : 0;

                totalPrice += price;

                // ✅ Check if product already exists in table
                var exists = false;
                $productTable.find('tr').each(function () {
                    if ($(this).find('td:first').text() === productName) {
                        exists = true;
                        return false;
                    }
                });

                if (!exists) {
                    $productTable.append(`
                        <tr>
                            <td>${productName}</td>
                            <td>${price.toFixed(2)}</td>
                            <td><button type="button" class="btn btn-danger btn-sm remove-row">Remove</button></td>
                        </tr>
                    `);
                }
            });

            // ✅ Show total price in textbox
            $('#TotalPrice').val(totalPrice.toFixed(2));
        },
        error: function (err) {
            alert("Error getting prices.");
            console.log(err);
        }
    });
}

$(document).on('click', '.remove-row', function () {
    $(this).closest('tr').remove();

    // Recalculate total after removal
    var newTotal = 0;
    $('#productTable tbody tr').each(function () {
        var price = parseFloat($(this).find('td:nth-child(2)').text());
        newTotal += price;
    });

    $('#TotalPrice').val(newTotal.toFixed(2));
});



function loadProductImages() {
    var selectedProducts = $('#ProductNameDropdown').val();

    if (!selectedProducts || selectedProducts.length === 0) {
        $('#ProductImageDropdown').empty();
        return;
    }

    $.ajax({
        type: "GET",
        url: '/Orders/GetProductImagesByName',
        traditional: true,
        data: { productNames: selectedProducts },

        success: function (data) {
            var $imageDropdown = $('#ProductImageDropdown');
            $imageDropdown.empty();

            $.each(data, function (index, imageItem) {
                var fileName = imageItem.Text;

                if ($imageDropdown.find("option[value='" + fileName + "']").length === 0) {
                    console.log("Appending image:", fileName);

                    $imageDropdown.append(
                        $('<option>', {
                            value: fileName,
                            text: fileName
                        }),
                    

                    );
                    $imageDropdown.trigger('change');
                }
            });
        },
        error: function (err) {
            alert("Error getting images.");
            console.log(err);
        }
    });
}




// 🛑 Table row delete handler
$(document).on('click', '.remove-row', function () {
    $(this).closest('tr').remove();
});



function LoadDeleiveredOrdersDetails(data) {
    var tbldeleiverdordersdetails;
    if ($.fn.dataTable.isDataTable('#tbldeleiverdordersdetails')) {
        tbldeleiverdordersdetails = $('#tbldeleiverdordersdetails').DataTable().clear().destroy();
    }

    tbldeleiverdordersdetails = $('#tbldeleiverdordersdetails').DataTable({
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

        //columnDefs: [

        //    { width: "30px", targets: 0 },
        //    { width: "20px", targets: 1 },
        //    // { width: "20px", targets: 2 },
        //    // { width: "20px", targets: 3 },
        //    // { width: "20px", targets: 4 },
        //    ///* { width: "15px", targets: 5 },*/


        //],


        select: true,
        "order": [[0, "desc"]],
        columns: [
            { "data": "order_no", "title": "Order No" },
            { "data": "ProductNames", "title": "Product Name" },
           
            {
                "data": "ent_date",
                "title": "Ent Date",
                "render": function (data, type, row) {
                    if (!data) return '';

                    var date = new Date(data); // Parse date string
                    var day = String(date.getDate()).padStart(2, '0');
                    var month = String(date.getMonth() + 1).padStart(2, '0'); // Months are zero-based
                    var year = date.getFullYear();

                    // Format as dd/mm/yyyy
                    return day + '/' + month + '/' + year;

                    // OR for dd-MMM-yyyy (e.g. 16-May-2025), use this instead:
                    // var months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
                    // return day + '-' + months[date.getMonth()] + '-' + year;
                }
            },
            { "data": "user_name", "title": "User Name" },
            { "data": "location", "title": " Address" },
            { "data": "status", "title": "Status" },
            {
                data: "ProductImages",
                title: "Images",
                render: function (data, type, row, meta) {
                    if (!data) return '';
                    var images = data.split(',');
                    var html = '';
                    for (var i = 0; i < images.length; i++) {
                        html += '<img src="' + images[i].trim() + '" width="40" style="margin-right:5px; border-radius:4px;" />';
                    }
                    return html;
                }
            },
           
        ]
    });
}


function ImageDelieveredOrders(ID) {
    window.open(ID, '_blank');
}


function ImagePendingdOrders(ID) {
    window.open(ID, '_blank');
}

//status marked code
//$(document).on('click', '#assignButton', function (e) {

//    StatusMarked();

//});

//function StatusMarked() {
//    var ajax_data = {

//    };

//    $.ajax({
//        url: "../Orders/UpdateOrderStatus",
//        data: ajax_data,
//        type: 'POST',
//        dataType: 'json',

//        success: function (data) {
//            SucessNotify(JsonData.Message);
//        },

//        error: function (request) {
//            ErrorNotify(data.ErrorMessage);
//        },

//    });
//}



$('#assignButton').click(function () {
    var selectedIds = [];
    var Id;

    // Correct selector to get checked checkboxes with class 'myCheckbox'
    var checkboxes = $('#tblpendingordersdetails tbody input.myCheckbox:checked');
    if (checkboxes.length === 0) {
        ErrorNotify("Please select at least one order.");
        return; // Stop further execution
    }

    var tblVListDetail = $('#tblpendingordersdetails').DataTable();
    checkboxes.each(function () {
        var row = $(this).closest('tr');
        var rowData = tblVListDetail.row(row).data();
        Id = rowData.order_no;  // Use order_no as unique ID
        selectedIds.push({ 'G_id': Id });
    });

    var JsonData = JSON.stringify({
        "assignlist": selectedIds,
    });

    if (selectedIds.length > 0) {
        $.ajax({
            url: "../Orders/UpdateOrderStatus",
            type: 'POST',
            dataType: 'json',
            data: JsonData,
            contentType: 'application/json; charset=utf-8',
            success: function (data) {
                var JsonData = JSON.parse(data);
                if (JsonData.Action == true) {
                    SucessNotify(JsonData.Message);
                    setTimeout(function () {
                        location.reload();
                    }, 2000);
                } else {
                    ErrorNotify(JsonData.ErrorMessage);
                }
            },
            error: function (xhr, textStatus, errorThrown) {
                if (textStatus == 'error') {
                    $("html, body").animate({ scrollTop: 0 }, 1000);
                    $('#errormsg').html('Some Error Occured').fadeIn().delay(5000).fadeOut();
                }
            },
            beforeSend: function () {
                $('#loading').show();
            },
            complete: function () {
                $('#loading').hide();
            },
        });
    }
});


function GetUpateOrders(ORDER_NO) {
    var ajax_Data = {
        ORDER_NO: ORDER_NO,
    };

    $.ajax({
        url: "../Orders/UpdateOrder",

        data: ajax_data,
        type: 'POST',
        dataType: 'json',
        success: function (data) {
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


