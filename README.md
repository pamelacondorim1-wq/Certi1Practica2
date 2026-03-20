# **Práctica 2 - Citizen Registry API**



Este proyecto consiste en una API REST desarrollada en ASP.NET Core para gestionar el registro de ciudadanos. A través de esta aplicación, es posible crear, consultar, actualizar y eliminar ciudadanos utilizando endpoints HTTP bien definidos, siguiendo el estilo arquitectónico REST.



Además del CRUD básico, la aplicación incorpora reglas de negocio que enriquecen su comportamiento. En primer lugar, al momento de crear un ciudadano, se le asigna automáticamente un grupo sanguíneo de forma aleatoria. En segundo lugar, también se le asigna un activo personal, el cual es obtenido desde una API externa y seleccionado de manera aleatoria.



Por otro lado, la persistencia de datos no se realiza en memoria, sino en un archivo CSV, lo cual permite que la información se mantenga incluso si la aplicación se detiene. Asimismo, se utiliza Swagger para probar los endpoints de manera interactiva y Serilog para registrar logs tanto en consola como en archivos.



**Objetivo del proyecto**



El objetivo de esta práctica fue aplicar de manera integral los conceptos vistos en clase, no solo desde el punto de vista funcional, sino también estructural y arquitectónico.



Entre los principales aspectos trabajados se encuentran:



\- diseño de APIs REST,

\- separación de responsabilidades,

\- uso de DTOs,

\- persistencia en archivos,

\- consumo de APIs externas,

\- configuración mediante appsettings,

\- uso de logging,

\- documentación con Markdown,

\- control de versiones con Git,

\- y análisis de los 12 Factors.



**Funcionalidades implementadas**



La API permite realizar las siguientes operaciones:



\- Crear un ciudadano

\- Obtener todos los ciudadanos

\- Obtener un ciudadano por CI

\- Actualizar un ciudadano

\- Eliminar un ciudadano



Adicionalmente, durante la creación:



\- Se asigna automáticamente un grupo sanguíneo

\- Se consulta una API externa

\- Se selecciona un activo personal aleatorio



**Estructura del proyecto**



El proyecto está organizado de la siguiente manera:



Controllers

Contiene el controlador principal (`CitizenController`), donde se definen todos los endpoints de la API.

Models

Contiene la clase `Citizen`, que representa la entidad principal del sistema.

Dtos

Contiene los objetos utilizados para recibir datos desde el cliente:

\- `CreateCitizenDto`

\- `UpdateCitizenDto`

Services

Contiene la lógica para consumir la API externa y obtener los activos personales.

Utils

Contiene utilidades auxiliares como:

\- generación de grupos sanguíneos

\- manejo del archivo CSV

Data

Contiene el archivo `citizens.csv`, donde se almacenan los datos.

Logs

Contiene los archivos generados por Serilog.

appsettings.json

Contiene la configuración del proyecto, como rutas y URLs.



**Modelo de datos**



Citizen



El modelo principal contiene los siguientes campos:



\- FirstName

\- LastName

\- CI

\- BloodGroup

\- PersonalAsset



El campo CI funciona como identificador único.



DTOs



CreateCitizenDto



Se utiliza para crear ciudadanos y contiene:



\- FirstName

\- LastName

\- CI



UpdateCitizenDto



Se utiliza para actualizar ciudadanos y contiene:

\- FirstName

\- LastName



Esto significa que el usuario no puede modificar directamente el grupo sanguíneo ni el activo personal.



**Persistencia en CSV**



Cada línea del archivo representa un ciudadano con el siguiente formato:

FirstName,LastName,CI,BloodGroup,PersonalAsset

La aplicación lee el archivo completo, realiza la operación en memoria y luego vuelve a escribir el archivo. Aunque este mecanismo no reemplaza una base de datos relacional, cumple correctamente con el objetivo de la práctica y permite que el sistema no dependa solo del estado en memoria.



**Consumo de API externa**



Para asignar el campo PersonalAsset, la aplicación realiza lo siguiente:

Lee la URL desde appsettings.json

Realiza una petición HTTP

Recibe datos en formato JSON

Deserializa la respuesta

Selecciona un elemento aleatorio

Lo asigna al ciudadano

Este proceso se implementa usando async/await, ya que se trata de una llamada remota y es importante esperar correctamente la respuesta del servicio externo antes de continuar con la creación del ciudadano.



**Lógica de negocio**



Las reglas principales implementadas en el sistema son las siguientes:

No se permite CI duplicado

El grupo sanguíneo se asigna automáticamente

El activo personal se obtiene de una API externa

Solo se puede actualizar nombre y apellido

Si no existe el ciudadano, se devuelve error

Estas reglas reflejan que la aplicación no solo guarda datos, sino que también aplica lógica propia del negocio.



**Endpoints**



GET /api/Citizen

Obtiene todos los ciudadanos.

GET /api/Citizen/{ci}

Obtiene un ciudadano por CI.

POST /api/Citizen

Crea un ciudadano.

Ejemplo:

{

&#x20; "firstName": "Juan",

&#x20; "lastName": "Perez",

&#x20; "ci": "123456"

}

PUT /api/Citizen/{ci}

Actualiza un ciudadano.

Ejemplo:

{

&#x20; "firstName": "Juan Carlos",

&#x20; "lastName": "Perez"

}

DELETE /api/Citizen/{ci}

Elimina un ciudadano.



**Manejo de errores**



Se implementa manejo de errores mediante try-catch.

Se utilizan códigos HTTP adecuados:

* 400 BadRequest
* 404 NotFound
* 500 Internal Server Error

Esto evita que la aplicación falle de forma inesperada y permite responder al cliente con mensajes más claros.



**Logging con Serilog**



Se implementó Serilog para registrar eventos importantes del sistema.

Se generan logs en:

consola

archivo

Se registran eventos como:

creación de ciudadanos

consultas

actualizaciones

eliminaciones

errores

consumo de API externa

Esto permite seguir el comportamiento de la aplicación, depurar mejor y dejar trazabilidad de lo que ocurre durante la ejecución.



**Swagger**



Swagger permite probar la API desde el navegador y verificar el funcionamiento de los endpoints de manera visual.

Ejemplo:

http://localhost:5070/swagger

Dependiendo del puerto de ejecución, la dirección puede variar.

Cómo ejecutar el proyecto

1\. Clonar repositorio

git clone <url>

2\. Entrar al proyecto

cd 2daPracticaCerti

cd CitizenRegistryApi

3\. Restaurar dependencias

dotnet restore

4\. Compilar

dotnet build

5\. Ejecutar

dotnet run

Si se desea ejecutar sin perfil de lanzamiento, se puede usar:

dotnet run --no-launch-profile --urls http://localhost:5070

Y si además se requiere habilitar Swagger en ese modo:

$env:ASPNETCORE\_ENVIRONMENT="Development"

dotnet run --no-launch-profile --urls http://localhost:5070



**Pruebas realizadas**



Durante la validación del proyecto se comprobó lo siguiente:

creación de ciudadano

persistencia en CSV

consulta de datos

actualización

eliminación

logs generados correctamente

Además, se verificó que la API externa devolviera objetos y que uno de ellos fuera asignado correctamente al campo PersonalAsset.



**Aplicación de los 12 Factors**



Codebase

Se trabajó con una sola base de código versionada con Git. Para organizar el desarrollo se utilizaron las ramas main, develop y P2-001.

Dependencies

Las dependencias se encuentran declaradas explícitamente en el archivo del proyecto .csproj, por ejemplo Swagger, Newtonsoft.Json y Serilog.

Config

La configuración que puede cambiar según el entorno, como la ruta del CSV y la URL de la API externa, se encuentra en appsettings.json.

Backing Services

El archivo CSV y la API externa se tratan como recursos conectados a la aplicación. Ambos pueden cambiar sin necesidad de modificar la lógica principal.

Build, Release, Run

El flujo de trabajo se puede separar en:

dotnet restore

dotnet build

dotnet run

Processes

La aplicación ejecuta su lógica como un proceso de API web. Además, la llamada al servicio externo se realiza con async/await para manejar correctamente la espera de la respuesta.

Port Binding

La aplicación se expone mediante un puerto HTTP local, lo que permite consumirla directamente desde el navegador o Swagger.

Concurrency

No se implementó concurrencia avanzada sobre el archivo CSV, ya que la práctica se desarrolló en un contexto académico y controlado. Sin embargo, el sistema puede atender solicitudes HTTP dentro de ese alcance.

Disposability

La aplicación puede detenerse y volver a ejecutarse sin perder la información, ya que los datos no quedan en memoria sino en el archivo CSV.

Dev/Prod Parity

El proyecto mantiene una estructura similar entre desarrollo y ejecución, utilizando la misma base de código, configuración centralizada y dependencias declaradas.

Logs

Se implementó Serilog para registrar eventos importantes de la aplicación tanto en consola como en archivo, por ejemplo consultas, creación, actualización, eliminación y errores.

Admin Processes

El README funciona como apoyo para ejecutar, mantener y entender el proyecto. Aquí se documentan los pasos de restauración, compilación, ejecución y prueba de la API.



**Conclusión**



Se logró desarrollar una API funcional que no solo cumple con el CRUD, sino que también integra lógica de negocio, persistencia, consumo de servicios externos, logging y buenas prácticas de desarrollo. Además, se aplicaron conceptos clave vistos en clase, logrando un proyecto completo, ordenado y coherente con los objetivos de la práctica

