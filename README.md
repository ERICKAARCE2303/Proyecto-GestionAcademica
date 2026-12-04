# -- Sistema de Gestión Académica --

## Descripción del proyecto

El Sistema de Gestión Académica es una aplicación web desarrollada para facilitar la administración de estudiantes, profesores, materias, cursos, matrículas y calificaciones de una institución educativa de primaria.

El sistema permite organizar la información académica y brindar acceso a diferentes funcionalidades según el rol de cada usuario.

## Información del proyecto

- Universidad Católica de Costa Rica.
- Curso: Lenguajes Avanzados.
- Trabajo del Curso: Proyecto Final.
- Grupo #4: Integrantes - Ericka Arce Rodríguez y Scarlett Jiménez Corella.
- Año: 2026.

## Tecnologías utilizadas

- Visual Studio.
- C#.
- ASP.NET Core MVC.
- .NET 10.
- Entity Framework Core.
- SQL Server Express.
- SQL Server Management Studio.
- HTML.
- CSS.
- JavaScript.
- Bootstrap.
- Git y GitHub.

## Funcionalidades del sistema

### Administrador

- Gestión de usuarios.
- Consulta y asignación de roles.
- Gestión de estudiantes.
- Gestión de profesores.
- Gestión de materias.
- Gestión de cursos.
- Gestión de matrículas.
- Consulta y filtrado de estudiantes por grado y sección.

### Profesor

- Consulta de cursos asignados.
- Consulta de estudiantes matriculados.
- Configuración de porcentajes de evaluación.
- Registro y modificación de calificaciones.
- Gestión de anotaciones académicas.
- Consulta de porcentajes ganados y notas acumuladas.

### Estudiante

- Consulta de materias matriculadas.
- Consulta de calificaciones.
- Consulta de porcentajes ganados.
- Consulta de anotaciones académicas.
- Consulta de nota acumulada y final.

## Base de datos

La base de datos se encuentra desarrollada en SQL Server y está conformada por las siguientes ocho tablas:

- Roles.
- Usuarios.
- Estudiantes.
- Profesores.
- Materias.
- Cursos.
- Matriculas.
- Calificaciones.

El script de creación se encuentra en la carpeta BaseDeDatos del proyecto.

## Requisitos de instalación

- Visual Studio con soporte para ASP.NET y desarrollo web.
- SDK de .NET 10.
- SQL Server Express.
- SQL Server Management Studio.

## Instalación y configuración

### 1. Clonar el repositorio

Clonar el repositorio mediante Visual Studio o ejecutar el siguiente comando:

```bash
git clone https://github.com/ERICKAARCE2303/Proyecto-GestionAcademica.git
```

### 2. Crear la base de datos

1. Abrir SQL Server Management Studio.
2. Conectarse a la instancia de SQL Server.
3. Abrir el archivo BaseDeDatos/SistemaGestionAcademica_Final.sql.
4. Ejecutar el script para crear la base de datos, las tablas, las relaciones y los roles iniciales.

El script está preparado para una instalación nueva de la base de datos.

### 3. Configurar la conexión

Abrir el archivo appsettings.json y modificar la cadena de conexión según el nombre de la instancia de SQL Server instalada en el equipo.

{
  "ConnectionStrings": {
    "ConexionSQL": "Server=localhost\\SQLEXPRESS;Database=SistemaGestionAcademica;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}

Se debe conservar el resto de la configuración del archivo.

### 4. Restaurar los paquetes NuGet

Abrir la solución en Visual Studio y restaurar los paquetes NuGet necesarios.

También se puede realizar mediante el siguiente comando: dotnet restore


### 5. Configurar el administrador inicial

Desde una terminal ubicada en la carpeta que contiene el Proyecto SistemaGestionAcademica, ejecutar:

dotnet user-secrets set "AdministradorInicial:Contrasena" "SU_CONTRASENA_SEGURA"

Reemplazar SU_CONTRASENA_SEGURA por la contraseña que se desea utilizar.

Al ejecutar el sistema por primera vez, se creará automáticamente la cuenta del administrador inicial, siempre que esta no exista.

El nombre de usuario inicial es admin y la contraseña corresponde a la configurada mediante User Secrets.

### 6. Ejecutar el sistema

1. Abrir la solución en Visual Studio.
2. Compilar el proyecto.
3. Ejecutar la aplicación mediante HTTPS.
4. Iniciar sesión con la cuenta del administrador.
5. Registrar los usuarios y la información académica necesaria.

## Evaluación académica

El sistema cuenta con siete actividades evaluativas:

- Tarea 1.
- Tarea 2.
- Examen 1.
- Examen 2.
- Exposición 1.
- Exposición 2.
- Proyecto.

Los porcentajes predeterminados son:
 -- Categoría - Porcentaje --
 Tareas - 20% 
 Exámenes - 20% 
 Exposiciones - 20% 
 Proyecto - 40% 
 Total - 100% 

El profesor puede modificar estos porcentajes antes de registrar calificaciones. La suma debe ser igual al 100%.

Las actividades con un valor porcentual de cero quedan deshabilitadas. El porcentaje ganado y la nota acumulada se calculan automáticamente.

## Seguridad

El sistema utiliza autenticación mediante cookies y control de acceso según el rol asignado a cada usuario.

Las contraseñas se almacenan mediante hash y no como texto plano. Cada usuario únicamente puede acceder a las funcionalidades correspondientes a su rol.

Además, las sesiones se invalidan cuando se modifica la contraseña, el nombre de usuario o el rol de una cuenta, o cuando esta se elimina.

## Repositorio

El código fuente del proyecto se encuentra disponible en:

https://github.com/ERICKAARCE2303/Proyecto-GestionAcademica

El repositorio utiliza una rama principal y ramas de trabajo individuales para organizar los aportes de las integrantes.

Proyecto desarrollado con fines académicos para el curso de Lenguajes Avanzados.