$(".chkMascota").change(function () {
    var checked = $("#" + this.id).prop("checked");

    if (checked) {
        $(".chkMascota").not("#" + this.id).prop("checked", false);
        $("#selectItem").val(this.id);

        $("#btnEditar").show();
        $("#btnEliminar").show();
        $("#btnAgregar").hide();
    } else {
        $("#btnEditar").hide();
        $("#btnEliminar").hide();
        $("#btnAgregar").show();
    }
});
$("#btnEditar").click(function () {
    $("#btnAgregar").hide();
});
