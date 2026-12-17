// İlan fotoğrafları: seçilenleri küçültüp listede tutuyorum, form gönderilince hepsi birden gidiyor
(function () {
    var input = document.getElementById("PhotoFiles");
    var MAX = 40, selected = [];

    // Uzun kenarı en fazla 1600px olan JPEG'e çeviriyorum (canvas ile)
    async function shrink(file) {
        try {
            var image = await createImageBitmap(file);
            var scale = Math.min(1, 1600 / Math.max(image.width, image.height));
            var canvas = document.createElement("canvas");
            canvas.width = Math.round(image.width * scale);
            canvas.height = Math.round(image.height * scale);
            var ctx = canvas.getContext("2d");
            ctx.fillStyle = "#fff";   // saydam PNG'ler siyah olmasın
            ctx.fillRect(0, 0, canvas.width, canvas.height);
            ctx.drawImage(image, 0, 0, canvas.width, canvas.height);
            var blob = await new Promise(function (done) { canvas.toBlob(done, "image/jpeg", 0.85); });
            return new File([blob], file.name.replace(/\.\w+$/, "") + ".jpg", { type: "image/jpeg" });
        } catch (e) {
            return file;   // okunamayan dosyayı olduğu gibi bırakıyorum, sunucu kontrol ediyor
        }
    }

    // input.files elle değiştirilemediği için DataTransfer ile yeniden oluşturuyorum
    function render() {
        var transfer = new DataTransfer();
        selected.forEach(function (f) { transfer.items.add(f); });
        input.files = transfer.files;

        var preview = $("#preview").empty();
        selected.forEach(function (file, i) {
            var tile = $('<div class="photo-tile mr-2 mb-2 text-center"><img class="rounded border" alt=""><div><button type="button" class="btn btn-link btn-sm p-0 text-danger">Kaldır</button></div></div>');
            tile.find("img").attr("src", URL.createObjectURL(file));
            tile.find("button").click(function () { selected.splice(i, 1); render(); });
            preview.append(tile);
        });
        var total = selected.length + $("#savedPhotos .photo-tile").length;
        $("#photoInfo").text(total + " / " + MAX + " fotoğraf");
    }

    input.addEventListener("change", async function () {
        var files = Array.from(input.files);
        var free = MAX - $("#savedPhotos .photo-tile").length - selected.length;
        if (files.length > free) alert("En fazla " + MAX + " fotoğraf eklenebilir, fazlası alınmadı.");
        var submit = $(input.form).find("[type=submit]").prop("disabled", true);
        $("#photoInfo").text("Fotoğraflar hazırlanıyor...");
        for (var file of files.slice(0, Math.max(0, free))) selected.push(await shrink(file));
        submit.prop("disabled", false);
        render();
    });

    // Kayıtlı fotoğrafı silme (AJAX)
    $(document).on("click", ".btnRemovePhoto", function () {
        if (!confirm("Fotoğraf silinsin mi?")) return;
        var tile = $(this).closest(".photo-tile");
        $.post("/Listing/DeletePhoto/" + $(this).data("id"), function (r) {
            tile.remove();
            markCover(r.cover);
            render();
        });
    });

    // Kapak fotoğrafını değiştirme (AJAX)
    $(document).on("click", ".btnCover", function () {
        $.post("/Listing/SetCover/" + $(this).data("id"), function (r) { markCover(r.cover); });
    });

    function markCover(cover) {
        $("#savedPhotos .photo-tile").each(function () {
            $(this).find(".cover-badge").toggleClass("d-none", $(this).find("img").data("file") !== cover);
        });
    }
})();
