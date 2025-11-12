


function LoginUser() {
    var username = $('#User_Name').val().trim();
    var password = $('#Password').val().trim();

    if (username === "" || password === "") {
        $('#errormsg').text("Username and password are required").fadeIn().delay(3000).fadeOut();
        return;
    }

    $.ajax({
        url: '/Login/LoginAjax',
        type: 'POST',
        data: {
            User_Name: username,
            Password: password
        },
        success: function (response) {
            if (response.success) {
                window.location.href = response.redirectUrl;
            } else {
                $('#errormsg').text(response.message).fadeIn().delay(3000).fadeOut();
            }
        },
        error: function () {
            $('#errormsg').text("Something went wrong").fadeIn().delay(3000).fadeOut();
        }
    });
}