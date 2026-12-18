$(function () {
    $("form.confirm-delete").on("submit", function () {
        return window.confirm("Bu kaydı silmek istediğinizden emin misiniz?");
    });
});
