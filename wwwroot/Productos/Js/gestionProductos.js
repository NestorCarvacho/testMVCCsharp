var intercapit = {
    CosumirRestPost: function (url, data, funcion) {
        jQuery.ajax({
            type: "POST",
            url: url,
            data: JSON.stringify(data),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (info) {
                window[funcion](info);
            },
            error: function (xhr) {
                var info = {
                    registros: {
                        resultado: false,
                        mensaje: "Problemas al consumir servicio - url: " + url + "; opcion: " + (data ? data.opcion : "")
                    }
                };
                try {
                    var parsed = JSON.parse(xhr.responseText);
                    if (parsed && parsed.registros) {
                        info = parsed;
                    }
                } catch (e) { }
                window[funcion](info);
            }
        });
    }
};

var listadoActual = "listar";

jQuery(document).ready(function () {
    jQuery("#btnListar").click(function () {
        fncListar();
    });
    jQuery("#btnListarEliminados").click(function () {
        fncListarEliminados();
    });
    jQuery("#btnCrear").click(function () {
        fncCrear();
    });
    jQuery("#btnGuardarProducto").click(function () {
        fncGuardarProducto();
    });
    jQuery("#btnConfirmarEliminar").click(function () {
        fncEliminar();
    });

    jQuery("#tblProductos").on("click", "button[id^='btnObtener_']", function () {
        fncObtener(idDesdeBoton(this.id));
    });
    jQuery("#tblProductos").on("click", "button[id^='btnEditar_']", function () {
        fncEditar(idDesdeBoton(this.id));
    });
    jQuery("#tblProductos").on("click", "button[id^='btnEliminar_']", function () {
        fncConfirmarEliminar(idDesdeBoton(this.id), jQuery(this).data("nombre"));
    });

    fncListar();
});

function fncListar() {
    var data = {
        opcion: "listar"
    };
    var url = "Mid/MidProductos.cs";
    var funcion = "fncListarRespuesta";
    intercapit.CosumirRestPost(url, data, funcion);
}

function fncListarRespuesta(info) {
    if (!respuestaOk(info)) {
        return;
    }
    listadoActual = "listar";
    pintarTabla(info.registros, "Activos", "No hay productos activos.");
}

function fncListarEliminados() {
    var data = {
        opcion: "listareliminados"
    };
    var url = "Mid/MidProductos.cs";
    var funcion = "fncListarEliminadosRespuesta";
    intercapit.CosumirRestPost(url, data, funcion);
}

function fncListarEliminadosRespuesta(info) {
    if (!respuestaOk(info)) {
        return;
    }
    listadoActual = "listareliminados";
    pintarTabla(info.registros, "Eliminados", "No hay productos eliminados.");
}

function fncCrear() {
    jQuery("#hdnOpcion").val("crear");
    jQuery("#hdnIdProducto").val("");
    jQuery("#txtNombre,#txtDescripcion").val("");
    jQuery("#txtPrecio,#txtStock").val("0");
    jQuery("#divProductoLabel").text("Crear");
    habilitarCampos(true);
    jQuery("#btnGuardarProducto").show();
    mostrarModal("#divProducto");
}

function fncObtener(id) {
    var data = {
        opcion: "obtener",
        id: id
    };
    var url = "Mid/MidProductos.cs";
    var funcion = "fncObtenerRespuesta";
    intercapit.CosumirRestPost(url, data, funcion);
}

function fncObtenerRespuesta(info) {
    if (!respuestaOk(info)) {
        return;
    }
    cargarProducto(info.registros);
    jQuery("#divProductoLabel").text("Ver");
    habilitarCampos(false);
    jQuery("#btnGuardarProducto").hide();
    mostrarModal("#divProducto");
}

function fncEditar(id) {
    var data = {
        opcion: "obtener",
        id: id
    };
    var url = "Mid/MidProductos.cs";
    var funcion = "fncEditarRespuesta";
    intercapit.CosumirRestPost(url, data, funcion);
}

function fncEditarRespuesta(info) {
    if (!respuestaOk(info)) {
        return;
    }
    cargarProducto(info.registros);
    jQuery("#hdnOpcion").val("editar");
    jQuery("#divProductoLabel").text("Editar");
    habilitarCampos(true);
    jQuery("#btnGuardarProducto").show();
    mostrarModal("#divProducto");
}

function fncGuardarProducto() {
    var data = {
        opcion: jQuery("#hdnOpcion").val(),
        id: Number(jQuery("#hdnIdProducto").val() || 0),
        producto: {
            nombre: jQuery("#txtNombre").val(),
            descripcion: jQuery("#txtDescripcion").val(),
            precio: Number(jQuery("#txtPrecio").val()),
            stock: Number(jQuery("#txtStock").val())
        }
    };
    var url = "Mid/MidProductos.cs";
    var funcion = "fncGuardarProductoRespuesta";
    intercapit.CosumirRestPost(url, data, funcion);
}

function fncGuardarProductoRespuesta(info) {
    if (!respuestaOk(info)) {
        return;
    }
    bootstrap.Modal.getOrCreateInstance(document.querySelector("#divProducto")).hide();
    mostrarMensaje("Registro guardado.", true);
    refrescarListado();
}

function fncConfirmarEliminar(id, nombre) {
    jQuery("#hdnIdProducto").val(id);
    jQuery("#lblEliminar").text('Se va a marcar "' + nombre + '" como eliminado. La fila sigue en la base.');
    mostrarModal("#divEliminar");
}

function fncEliminar() {
    var data = {
        opcion: "eliminar",
        id: Number(jQuery("#hdnIdProducto").val())
    };
    var url = "Mid/MidProductos.cs";
    var funcion = "fncEliminarRespuesta";
    intercapit.CosumirRestPost(url, data, funcion);
}

function fncEliminarRespuesta(info) {
    if (!respuestaOk(info)) {
        return;
    }
    bootstrap.Modal.getOrCreateInstance(document.querySelector("#divEliminar")).hide();
    mostrarMensaje(info.registros.mensaje || "Producto marcado como eliminado.", true);
    refrescarListado();
}

function refrescarListado() {
    if (listadoActual === "listareliminados") {
        fncListarEliminados();
        return;
    }
    fncListar();
}

function pintarTabla(registros, titulo, vacio) {
    var filas = Array.isArray(registros) ? registros : [];
    jQuery("#tituloListado").text(titulo);
    jQuery("#cantidad").text(filas.length);
    var tbody = jQuery("#tblProductos tbody");
    tbody.empty();

    if (filas.length === 0) {
        jQuery("#lblVacio").text(vacio).removeClass("d-none");
        jQuery("#tblProductos").addClass("d-none");
        return;
    }

    jQuery("#lblVacio").addClass("d-none");
    jQuery("#tblProductos").removeClass("d-none");
    for (var i = 0; i < filas.length; i++) {
        tbody.append(filaProducto(filas[i]));
    }
}

function filaProducto(producto) {
    var fila = jQuery("<tr>");
    if (!producto.activo) {
        fila.addClass("table-secondary");
    }
    fila.append(jQuery("<td>").text(producto.id));
    fila.append(jQuery("<td>").text(producto.nombre));
    fila.append(jQuery("<td>").addClass("col-desc").text(producto.descripcion || "—"));
    fila.append(jQuery("<td>").addClass("text-end").text(formatearPrecio(producto.precio)));
    fila.append(jQuery("<td>").addClass("text-end").text(producto.stock));
    fila.append(jQuery("<td>").text(producto.activo ? "Activo" : "Eliminado"));

    var acciones = jQuery("<div>").addClass("d-flex flex-wrap gap-1 justify-content-end");
    acciones.append(botonFila("btnObtener_" + producto.id, "Ver", "btn-outline-secondary", false, producto.nombre));
    acciones.append(botonFila("btnEditar_" + producto.id, "Editar", "btn-outline-primary", !producto.activo, producto.nombre));
    acciones.append(botonFila("btnEliminar_" + producto.id, "Eliminar", "btn-outline-danger", !producto.activo, producto.nombre));
    fila.append(jQuery("<td>").append(acciones));
    return fila;
}

function botonFila(id, texto, clase, deshabilitado, nombre) {
    return jQuery("<button>", {
        type: "button",
        id: id,
        "class": "btn btn-sm " + clase,
        text: texto,
        disabled: deshabilitado,
        title: deshabilitado ? "El producto ya está eliminado." : ""
    }).data("nombre", nombre);
}

function cargarProducto(producto) {
    jQuery("#hdnIdProducto").val(producto.id);
    jQuery("#txtNombre").val(producto.nombre);
    jQuery("#txtDescripcion").val(producto.descripcion || "");
    jQuery("#txtPrecio").val(producto.precio);
    jQuery("#txtStock").val(producto.stock);
}

function habilitarCampos(habilitar) {
    jQuery("#txtNombre,#txtDescripcion,#txtPrecio,#txtStock").prop("disabled", !habilitar);
}

function mostrarModal(selector) {
    bootstrap.Modal.getOrCreateInstance(document.querySelector(selector)).show();
}

function respuestaOk(info) {
    if (!info || !info.registros || info.registros.resultado === false) {
        var mensaje = info && info.registros ? info.registros.mensaje : "El Mid no devolvió registros.";
        mostrarMensaje(mensaje, false);
        return false;
    }
    return true;
}

function mostrarMensaje(mensaje, ok) {
    jQuery("#divMensaje")
        .removeClass("d-none alert-danger alert-success")
        .addClass(ok ? "alert-success" : "alert-danger")
        .text(mensaje);
}

function idDesdeBoton(idBoton) {
    return Number(idBoton.split("_")[1]);
}

function formatearPrecio(valor) {
    return new Intl.NumberFormat("es-AR", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    }).format(valor);
}
