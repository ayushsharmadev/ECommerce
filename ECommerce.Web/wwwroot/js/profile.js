document
    .getElementById("imageInput")
    .addEventListener("change", function (e) {

        const file = e.target.files[0];

        if (!file) return;

        const reader = new FileReader();

        reader.onload = function (event) {

            document
                .getElementById("profilePreview")
                .src = event.target.result;

        };

        reader.readAsDataURL(file);
    });
