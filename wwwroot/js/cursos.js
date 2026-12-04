document.addEventListener("DOMContentLoaded", function () {

    const materia = document.getElementById("IdMateria");
    const profesor = document.getElementById("IdProfesor");
    const mensaje = document.getElementById("mensajeProfesores");

    if (!materia || !profesor || !mensaje) {
        return;
    }

    let consultaActual = 0;

    materia.addEventListener("change", async function () {

        const idMateria = materia.value;
        const consulta = ++consultaActual;

        profesor.innerHTML = "";

        profesor.add(
            new Option("Seleccione un profesor", "0")
        );

        if (idMateria === "0" || idMateria === "") {

            mensaje.textContent =
                "Seleccione primero una materia.";

            return;
        }

        mensaje.textContent = "Cargando profesores...";

        try {

            const url = profesor.dataset.url;

            const respuesta = await fetch(
                `${url}?idMateria=${encodeURIComponent(idMateria)}`
            );

            if (!respuesta.ok) {
                throw new Error("Error al consultar profesores.");
            }

            const profesores = await respuesta.json();

            if (consulta !== consultaActual) {
                return;
            }

            profesores.forEach(function (item) {

                profesor.add(
                    new Option(
                        item.nombreCompleto,
                        item.idProfesor
                    )
                );

            });

            if (profesores.length === 0) {

                mensaje.textContent =
                    "No hay profesores registrados para esta materia.";

            } else {

                mensaje.textContent =
                    "Seleccione un profesor de la materia indicada.";
            }

        } catch (error) {

            if (consulta !== consultaActual) {
                return;
            }

            mensaje.textContent =
                "No fue posible cargar los profesores. Intente nuevamente.";

        }

    });

});