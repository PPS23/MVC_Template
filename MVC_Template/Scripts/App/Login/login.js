$(function () {
    window.root = window.root || {};
    window.root.Login = window.root.Login || {};

    window.root.Login = function () {

        let btnSignIn = $("#btnSignIn"),
            txtEmail = $("#txtEmail"),
            txtPassword = $("#txtPassword");

        function init() {
            try {
                txtEmail.val("");
                txtPassword.val("");
                txtEmail.focus();
            }
            catch (err) {
                alert(err);
            }
        }

        function SignIn(loginRequest) {
            try {
                if ((loginRequest.Email != "" && loginRequest.Email != undefined) && (loginRequest.Password != "" && loginRequest.Password != undefined)) {
                    $.ajax({
                        url: "https://localhost:44305/Auth/SignIn",
                        type: "POST",
                        data: loginRequest,
                        success: function (data) {
                          //  console.log(data);
                            window.location = "/Home/Index";
                        },
                        error: function (err) {
                            console.log(err);
                        }
                    });
                }
            }
            catch (err) {
                console.log(err);
            }
        }

        btnSignIn.click(function (e) {
            try {
                let loginRequest = {
                    Email: txtEmail.val(),
                    Password: txtPassword.val()
                };

                SignIn(loginRequest);
            }
            catch (err) {
                console.log("An error has occurs at SignIn button " + err);
            }
        });

        init();

        return {

        };
    }();
});