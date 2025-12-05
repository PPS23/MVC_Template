$(function () {
    window.root = window.root || {};
    window.root.Utils = window.root.Utils || {};

    window.root.Utils = function () {
        var HOST_PATH = "https://localhost:44305/",
        requestStatus = {
            Success: 1,
            Error: 2,
            SessionTimeOut: 3
            };

        function asyncRequest(type, controller, action, params, okCallback, errorCallback) {
            type = (!type) ? "GET" : type;

            $.ajax({
                cache: false,
                type: type,
                url: HOST_PATH + controller + "/" + action,
                data: (type === "POST") ? JSON.stringify(params) : params,
                dataType: "json",
                contentType: "application/json;charset=utf-8",
                success: function (data) {
                    if (okCallback) {
                        okCallback(data);
                    }
                },
                error: function (err) {
                    if (errorCallback) {
                        errorCallback();
                    }
                }
            });
        }

        function downLoadXLSXFile(controller, action, fileName) {
            $.ajax({
                url: HOST_PATH + controller + "/" + action,
                type: "POST",
                xhrFields: {
                    responseType: "blob"  // <-- Receive the file as binary
                },
                success: function (data, status, xhr) {

                    // get the file name of the header
                    let disposition = xhr.getResponseHeader("Content-Disposition");

                    if (disposition && disposition.includes("filename=")) {
                        fileName = disposition.split("filename=")[1].replace(/"/g, "");
                    }

                    // convert the binary in blob
                    let blob = new Blob([data], { type: xhr.getResponseHeader("Content-Type") });

                    // create a temporal link to automatic download
                    let link = document.createElement("a");
                    link.href = window.URL.createObjectURL(blob);
                    link.download = fileName;
                    document.body.appendChild(link);

                    // automatic download
                    link.click();

                    // clean
                    document.body.removeChild(link);
                    window.URL.revokeObjectURL(link.href);
                }
            });
        }

        function syncRequest(type, controller, action, params, okCallback, errorCallback) {
            type = (!type) ? "GET" : type;
            $.ajax({
                cache: false,
                async: false,
                type: type,
                url: HOST_PATH + controller + "/" + action,
                data: (type === "POST") ? JSON.stringify(params) : params,
                dataType: "json",
                contentType: "application/json;charset=utf-8",
                success: function (data, status, jqXHR) {
                    if (okCallback) {
                        okCallback(data);
                    }
                },
                error: function (jqXHR, status, errorThrown) {
                    evaluarErrorPeticion(jqXHR, status, errorThrown);
                    if (errorCallback) {
                        errorCallback();
                    }
                }
            });
        }

        return {
            asyncRequest: asyncRequest,
            syncRequest: syncRequest,
            requestStatus: requestStatus,
            downLoadXLSXFile: downLoadXLSXFile
        };
    }();
});