$(function () {
    window.root = window.root || {};
    window.root.Users = window.root.Users || {};

    window.root.Users = function (e) {
        let utils = root.Utils,
            txtSearchFilter = $("#txtSearchFilter"),
            addNewUserModal = $("#addNewUserModal"),
            tblUsers = $("#tblUsers"),
            selPageSize = $("#selPageSize"),
            paginationNumberPanel = $("#paginationNumberPanel"),
            txtName = $("#txtName"),
            txtLastName = $("#txtLastName"),
            txtEmail = $("#txtEmail"),
            txtPassword = $("#txtPassword"),
            txtRepeatPassword = $("#txtRepeatPassword"),
            btnSaveUserChanges = $("#btnSaveUserChanges"),
            btnUpdateUserChanges = $("#btnUpdateUserChanges"),
            btnGenerateReport = $("#btnGenerateReport"),
            btnSearch = $("#btnSearch"),
            btnAddUser = $("#btnAddUser"),
            usersList = {},
            currentUserId = 0;

        function init() {
            btnSaveUserChanges.show();
            btnUpdateUserChanges.hide();
            clearUserForm();
            //getAllUsers();
            getPagedUsers(1, selPageSize.val());
        }

        function getAllUsers() {
            try {
                utils.asyncRequest("GET", "User", "GetAll", null, function (request) {
                    if (request.Status == utils.requestStatus.Success) {
                        usersList = {};
                        usersList = request.Data;
                        addItemToUsersTable(usersList);
                    } else if (request.Status == utils.requestStatus.Error) {
                        console.log(request.Message);
                    }
                });
            }
            catch (err) {
                console.log(err);
            }
        }

        function getPagedUsers(page, pageSize) {
            try {

                utils.asyncRequest("GET", "User", "GetPaged", { page, pageSize }, function (request) {
                    if (request) {
                        usersList = {};
                        usersList = request.Data.Items;
                        addItemToUsersTable(usersList);
                        setPaginationNumbers(page, pageSize, request.Data.TotalPages);
                    } else if (request.Status == utils.requestStatus.Error) {
                        console.log(request.Message);
                    }
                });
            }
            catch (err) {
                console.log(err);
            }
        }

        function setPaginationNumbers(currentPage, pageSize, totalPages) {
            try {
                let htmlItems = ``;
                paginationNumberPanel.empty();
                htmlItems += `<li class="page-item"><a class="page-link" href="#">Previous</a></li>`;
                for (let i = 0; i<totalPages; i++) {
                    htmlItems += `<li class="page-item"><a class="page-link" href="javascript:root.Users.getPagedUsers(${i + 1},${selPageSize.val()})">${i+1}</a></li>`;
                }
                htmlItems += `<li class="page-item"><a class="page-link" href="#">Next</a></li>`;

                paginationNumberPanel.append(htmlItems);
            }
            catch (err) {

            }
        }

        function getUsersByFilter(filters) {
            try {
                let parameters = {
                    "Filter": filters
                };

                utils.asyncRequest("GET", "User", "GetUsersByFilter", parameters, function (request) {
                    if (request.Status == utils.requestStatus.Success) {
                        usersList = {};
                        usersList = request.Data;
                        addItemToUsersTable(usersList);
                    } else if (request.Status == utils.requestStatus.Error) {
                        console.log(request.Message);
                    }
                });
            }
            catch (err) {
                console.log(err);
            }
        }

        function addItemToUsersTable(items) {
            try {
                tblUsers.empty();
                for (let i = 0; i < items.length; i++) {
                    let editButton = `<input type="button" class="btn btn-warning" value="Edit" onclick="javascript: root.Users.editUserFunctionality(${items[i].Id})" />`;
                    let disableButton = `<input type="button" class="btn btn-danger" value="Disable" onclick="root.Users.disableUser(${items[i].Id}, ${items[i].IsActive})" />`;
                    let htmlRow = `<tr><th scope="row">${items[i].Id}</th><td>${items[i].Name}</td><td>${items[i].LastName}</td><td>${items[i].Email}</td><td>${items[i].IsActive}</td><td>${editButton} | ${disableButton}</td></tr>`;
                    tblUsers.append(htmlRow);
                }
            }
            catch (err) {
                console.log(err);
            }
        }

        function addNewUser(user) {
            try {
                utils.asyncRequest("POST", "User", "AddNewUser", user, function (request) {
                    if (request.Status == utils.requestStatus.Success) {
                        alert("User added successfully");
                        clearUserForm();
                        getAllUsers();
                        addNewUserModal.modal("hide");
                    } else if (request.Status == utils.requestStatus.Error) {
                        console.log(request.Message);
                    }
                });
            }
            catch (err) {

            }
        }

        function editUserFunctionality(id) {
            try {
                let user = usersList.find(u => u.Id == id);

                if (user != null && user != undefined) {
                    currentUserId = id;
                    txtName.val(user.Name);
                    txtLastName.val(user.LastName);
                    txtEmail.val(user.Email);
                    btnSaveUserChanges.hide();
                    btnUpdateUserChanges.show();
                    addNewUserModal.modal("show");
                }
                else {
                    currentUserId = 0;
                }

            }
            catch (err) {
                console.log(err);
            }
        }

        function editUser(user) {
            try {
                if (user.Id > 0 || user.Id != undefined) {
                    utils.asyncRequest("POST", "User", "UpdateUser", user, function (request) {
                        if (request.Status == utils.requestStatus.Success) {
                            alert("User updated successfully");
                            clearUserForm();
                            getAllUsers();
                            currentUserId = 0;
                            addNewUserModal.modal("hide");
                        } else if (request.Status == utils.requestStatus.Error) {
                            console.log(request.Message);
                        }
                    });
                }
                else {
                    alert("User Id id required.");
                }
            }
            catch (err) {
                console.log(err);
            }
        }

        function disableUser(id, isActive) {
            try {

                let userEnableDisableRequest = {
                    Id: id,
                    IsActive: !isActive
                };

                utils.asyncRequest("POST", "User", "DisableEnableUser", userEnableDisableRequest, function (request) {
                    if (request.Status == utils.requestStatus.Success) {
                        alert("User updated");
                        getAllUsers();
                        currentUserId = 0;
                    } else if (request.Status == utils.requestStatus.Error) {
                        console.log(request.Message);
                    }
                });
            }
            catch (err) {
            }
        }

        function clearUserForm() {
            txtName.val("");
            txtLastName.val("");
            txtEmail.val("");
            txtPassword.val("");
            txtRepeatPassword.val("");
            currentUserId = 0;
        }

        function validateUser() {
            if (txtName.val() == "") {
                alert("Name is required.");
                return false;
            }
            if (txtLastName.val() == "") {
                alert("Last Name is required.");
                return false;
            }
            if (txtEmail.val() == "") {
                alert("Email is required.");
                return false;
            }

            if (currentUserId <= 0) {
                if (txtPassword.val() == "") {
                    alert("Password is required.");
                    return false;
                }
                if (txtRepeatPassword.val() == "") {
                    alert("Repeat Password is required.");
                    return false;
                }
            }

            return true;
        }

        function generateReport(filter) {
            try {
                utils.downLoadXLSXFile("User", "GenerateReport", "usersReport.xlsx");
            }
            catch (err) {
                console.log(err);
            }
        }

        txtSearchFilter.on("keyup", function (e) {
            try {
                if (txtSearchFilter.val() == "") {
                    getAllUsers();
                }
            }
            catch (err) {
                console.log(err);
            }
        });

        selPageSize.change(function () {
            try {
                let value = $(this).val();
                getPagedUsers(1, value);
            }
            catch (err) {

            }
        });

        btnSearch.click(function () {
            try {
                if (txtSearchFilter.val() != "") {
                    getUsersByFilter(txtSearchFilter.val());
                }
                else {
                    getAllUsers();
                }
            }
            catch (err) {
                console.log(err);
            }
        });

        btnAddUser.click(function () {
            clearUserForm();
        });

        btnSaveUserChanges.click(function (e) {
            try {
                if (validateUser()) {
                    let addUserRequest = {
                        Name: txtName.val(),
                        LastName: txtLastName.val(),
                        Email: txtEmail.val(),
                        Password: txtPassword.val()
                    };

                    addNewUser(addUserRequest);
                }
            }
            catch (err) {

            }
        });

        btnUpdateUserChanges.click(function () {
            try {

                if (validateUser()) {
                    let userRequest = {
                        Id: currentUserId,
                        Name: txtName.val(),
                        LastName: txtLastName.val(),
                        Email: txtEmail.val(),
                        Password: txtPassword.val() != "" && txtPassword.val() != undefined ? txtPassword.val() : ""
                    };

                    editUser(userRequest);
                }                
            }
            catch (err) {

            }
        });

        btnGenerateReport.click(function () {
            try {

                let filter = "";
                if (txtSearchFilter.val() != "") {
                    filter.val(txtSearchFilter.val());
                }

                generateReport(filter);
            }
            catch (err) {

            }
        });

        init();

        return {
            editUserFunctionality: editUserFunctionality,
            disableUser: disableUser,
            getPagedUsers: getPagedUsers
        };

    }();
});