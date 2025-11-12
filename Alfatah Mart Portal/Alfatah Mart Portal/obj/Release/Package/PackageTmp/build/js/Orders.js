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
