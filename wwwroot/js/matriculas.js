document.addEventListener("DOMContentLoaded", function () {

    const estudiante = document.getElementById("IdEstudiante");
    const curso = document.getElementById("IdCurso");
    const mensaje = document.getElementById("mensajeCursos");

    if (!estudiante || !curso || !mensaje) {
        return;
    }

    let consultaActual = 0;

    estudiante.addEventListener("change", async function () {

        const idEstudiante = estudiante.value;
        const consulta = ++consultaActual;

        curso.innerHTML = "";

        curso.add(new Option(
            "Seleccione un curso", "0"));

        if (idEstudiante === "0" || idEstudiante === "") {

            mensaje.textContent =
                "Seleccione primero un estudiante.";

            return;
        }

        mensaje.textContent = "Cargando cursos...";

        try {

            const url = curso.dataset.url;

            const respuesta = await fetch(
                `${url}?idEstudiante=${encodeURIComponent(idEstudiante)}`
            );

            if (!respuesta.ok) {
                throw new Error("Error al consultar cursos.");
            }

            const cursos = await respuesta.json();

            if (consulta !== consultaActual) {
                return;
            }

            cursos.forEach(function (item) {

                curso.add(new Option(
                    item.nombreCurso,
                    item.idCurso
                ));

            });

            if (cursos.length === 0) {

                mensaje.textContent =
                    "No hay cursos disponibles para este grado y sección.";

            } else {

                mensaje.textContent =
                    "Seleccione un curso correspondiente al estudiante.";

            }

        } catch (error) {

            if (consulta !== consultaActual) {
                return;
            }

            mensaje.textContent =
                "No fue posible cargar los cursos.";

        }

    });

});