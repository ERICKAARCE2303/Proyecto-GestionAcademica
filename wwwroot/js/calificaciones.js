document.addEventListener("DOMContentLoaded", function () {

    const filas = document.querySelectorAll(
        ".tabla-calificaciones tbody tr"
    );

    const porcentajeAcumulado =
        document.getElementById("porcentajeAcumulado");

    const notaFinal =
        document.getElementById("notaFinal");

    const totalGanado =
        document.getElementById("totalGanado");

    const mensaje =
        document.getElementById("mensajeNotas");

    const btnGuardar =
        document.getElementById("btnGuardarCalificaciones");

    const formulario =
        document.getElementById("formCalificaciones");

    function calcularCalificaciones() {

        let acumulado = 0;
        let notasValidas = true;

        filas.forEach(fila => {

            const porcentaje =
                Number(fila.dataset.porcentaje);

            const campoNota =
                fila.querySelector(".nota-actividad");

            const campoGanado =
                fila.querySelector(".porcentaje-ganado");

            if (campoNota.disabled) {

                campoGanado.textContent = "0.00%";

                return;

            }

            const nota = Number(campoNota.value);

            const notaValida =
                !campoNota.validity.badInput &&
                Number.isFinite(nota) &&
                nota >= 0 &&
                nota <= 100 &&
                Math.abs(
                    nota * 100 -
                    Math.round(nota * 100)
                ) < 0.000001;

            campoNota.classList.toggle(
                "is-invalid",
                !notaValida
            );

            if (!notaValida) {

                notasValidas = false;

                campoGanado.textContent = "—";

                return;

            }

            const ganado =
                nota * porcentaje / 100;

            acumulado += ganado;

            campoGanado.textContent =
                ganado.toFixed(2) + "%";

        });

        if (notasValidas) {

            porcentajeAcumulado.textContent =
                acumulado.toFixed(2) + "%";

            notaFinal.textContent =
                acumulado.toFixed(2);

            totalGanado.textContent =
                acumulado.toFixed(2) + "%";

            mensaje.textContent = "";

        } else {

            porcentajeAcumulado.textContent = "—";
            notaFinal.textContent = "—";
            totalGanado.textContent = "—";

            mensaje.textContent =
                "Las notas deben estar entre 0 y 100 " +
                "y tener un máximo de dos decimales.";

        }

        btnGuardar.disabled = !notasValidas;

        return notasValidas;

    }

    document.querySelectorAll(".nota-actividad")
        .forEach(campo => {

            campo.addEventListener(
                "input",
                calcularCalificaciones
            );

        });

    formulario.addEventListener("submit", function (evento) {

        if (!calcularCalificaciones()) {

            evento.preventDefault();

        }

    });

    calcularCalificaciones();

});