$(document).ready(function () {
    const $apiUrlInput = $("#apiUrlInput");
    const $fetchBtn = $("#fetchBtn");
    const $errorBox = $("#errorBox");
    const $productCard = $("#productCard");

    $fetchBtn.on("click", function () {
        const url = $apiUrlInput.val().trim();

        $errorBox.addClass("hidden");
        $productCard.addClass("hidden");

        if (!url) {
            showError("Please enter a valid API URL.");
            return;
        }

        $.ajax({
            url: url,
            type: "GET",
            success: function (product) {
                $("#prodId").text(product.id);
                $("#prodName").text(product.name);
                $("#prodPrice").text(product.price);
                $("#prodQuantity").text(product.quantity);
                $("#prodCategory").text(product.categoryId ?? "None (Uncategorized)");
                $("#prodDesc").text(product.description || "No description");

                $productCard.removeClass("hidden");
            },
            error: function (xhr, status, error) {
                const details = xhr.status
                    ? `Request failed with status ${xhr.status} (${xhr.statusText || error})`
                    : "Network error or CORS blocked the request";

                showError(`Error fetching product: ${details}`);
            }
        });
    });

    function showError(message) {
        $errorBox.text(message).removeClass("hidden");
    }
});