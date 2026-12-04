document.addEventListener("DOMContentLoaded", function () {

    const tareas = document.getElementById("PorcentajeTareas");
    const examenes = document.getElementById("PorcentajeExamenes");
    const exposiciones = document.getElementById("PorcentajeExposiciones");
    const proyecto = document.getElementById("PorcentajeProyecto");

    const total = document.getElementById("totalPorcentajes");
    const mensaje = document.getElementById("mensajePorcentajes");
    const btnGuardar = document.getElementById("btnGuardar");
    const formulario = document.getElementById("formPorcentajes");

    const campos = [tareas, examenes, exposiciones, proyecto];

    function obtenerValor(campo) {

        return Number(campo.value) || 0;

    }

    function formato(valor) {

        return Number(valor.toFixed(3)) + "%";

    }

    function actualizarActividad(id, valor) {

    const celda = document.getElementById(id);

    celda.textContent = formato(valor);

    const fila = celda.closest("tr");

    fila.classList.toggle(
        "actividad-deshabilitada",
        valor === 0
    );

}

    function calcularPorcentajes() {

        const valorTareas = obtenerValor(tareas);
        const valorExamenes = obtenerValor(examenes);
        const valorExposiciones = obtenerValor(exposiciones);
        const valorProyecto = obtenerValor(proyecto);

        const suma =
            valorTareas +
            valorExamenes +
            valorExposiciones +
            valorProyecto;

        total.textContent = formato(suma);

        actualizarActividad("valorTarea1", valorTareas / 2);

        actualizarActividad("valorTarea2", valorTareas / 2);

        actualizarActividad("valorExamen1", valorExamenes / 2);

        actualizarActividad("valorExamen2", valorExamenes / 2);

        actualizarActividad("valorExposicion1", valorExposiciones / 2);

        actualizarActividad("valorExposicion2", valorExposiciones / 2);

        actualizarActividad("valorProyecto", valorProyecto);

        const valoresValidos = campos.every(campo =>
            campo.value.trim() !== "" &&
            Number.isFinite(Number(campo.value)) &&
            Number(campo.value) >= 0 &&
            Number(campo.value) <= 100 &&
            Math.abs(
                Number(campo.value) * 100 -
                Math.round(Number(campo.value) * 100)
            ) < 0.000001
        );

        const esValido =
            valoresValidos &&
            Math.abs(suma - 100) < 0.000001;

        total.classList.toggle("text-success", esValido);
        total.classList.toggle("text-danger", !esValido);

        if (esValido) {

            mensaje.textContent = "";

        } else {

            mensaje.textContent =
                "Los porcentajes deben estar entre 0 y 100, " +
                "tener un máximo de dos decimales y sumar 100%.";

        }

        if (btnGuardar) {

            btnGuardar.disabled = !esValido;

        }

        return esValido;

    }

    campos.forEach(campo => {

        campo.addEventListener("input", calcularPorcentajes);

    });

    formulario.addEventListener("submit", function (evento) {

        if (!btnGuardar || !calcularPorcentajes()) {

            evento.preventDefault();

        }

    });

    calcularPorcentajes();

});