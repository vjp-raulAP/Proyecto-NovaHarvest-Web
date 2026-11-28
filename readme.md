# NovaHarvest

## 1. Arranque

### Ejecutar con Docker

Para iniciar NovaHarvest, abrimos una terminal en la carpeta principal del proyecto y ejecutamos:

```bash
docker compose up -d --build
```

Para comprobar que los contenedores están funcionando:

```bash
docker compose ps
```

Accedemos a la aplicación desde el navegador:

- **Inicio:** [http://localhost:8080/](http://localhost:8080/)
- **Acerca de:** [http://localhost:8080/about](http://localhost:8080/about)
- **Estado del servidor:** [http://localhost:8080/status](http://localhost:8080/status)
- **Hoja de estilos:** [http://localhost:8080/css/site.css](http://localhost:8080/css/site.css)
- **Logotipo:** [http://localhost:8080/img/logo.png](http://localhost:8080/img/logo.png)

Para detener los contenedores:

```bash
docker compose down
```

### Ejecutar sin Docker

Entramos en la carpeta del backend:

```bash
cd backend/NovaHarvest.Web
```

Ejecutamos la aplicación:

```bash
dotnet run
```

La aplicación se ejecuta directamente mediante Kestrel. Para acceder a ella, utilizamos la dirección que aparece en la terminal al iniciar el servidor.

Para detenerla, pulsamos `Ctrl + C`.

## 2. Arquitectura

NovaHarvest utiliza Nginx como proxy inverso y ASP.NET Core como backend.

El navegador envía las peticiones a Nginx, que las recibe por el puerto 80 del contenedor web, publicado en el puerto 8080 del equipo. Después, Nginx reenvía las peticiones al backend mediante el puerto 8080 de la red interna de Docker.

El backend utiliza ASP.NET Core y Kestrel para procesar las peticiones y generar las páginas HTML.

### Diagrama de arquitectura

![Arquitectura de NovaHarvest](docs/Esquema_Arquitectura.png)

### Recorrido de una petición

1. El usuario introduce una dirección en el navegador.
2. Nginx recibe la petición a través del puerto 8080 del equipo.
3. Nginx reenvía la petición al backend por la red interna de Docker.
4. Kestrel procesa la petición y ejecuta el código C# correspondiente.
5. El backend devuelve la respuesta a Nginx.
6. Nginx entrega la respuesta al navegador.

## 3. Páginas

Para estructurar `NovaHarvest` he utilizado Razor Pages, que me permite dividir la aplicación en diferentes páginas según su funcionalidad. En los archivos `.cshtml`  defino lo que se muestra al usuario, mientras que los archivos `.cshtml.cs`asociados contienen las clases que preparan la información y ejecutan la lógica necesaria.

| URL        | Archivo Razor                      | PageModel      | Descripción                                                                         |
| ---------- | ---------------------------------- | -------------- | ----------------------------------------------------------------------------------- |
| `/`        | `Pages/Index.cshtml`               | —              | Página principal de NovaHarvest.                                                    |
| `/about`   | `Pages/About.cshtml`               | —              | Presenta información sobre el proyecto.                                              |
| `/status`  | `Pages/Status.cshtml`              | `StatusModel`  | Permite consultar el estado del servidor, la hora y las visitas registradas.        |
| `/surplus` | `Pages/Surplus.cshtml`             | `SurplusModel` | Permite consultar los excedentes y conocer sus cantidades, precios y disponibilidad. |
| `/ticket`  | `Pages/Reservations/Ticket.cshtml` | `TicketModel`  | Presenta los datos de una reserva mediante un justificante.                         |

#### 3.1. Página de excedentes (Surplus)


La página `Surplus`está dirigida a consultar los productos que se quedan disponibles como excedentes dentro de NovaHarvest. En ella recogen  datos como el nombre de producto , quién lo produce, dónde se ha cosechado, la fecha de recolección, la cantidad disponible y su precio.

Para incorporar esta funcionalidad he trabajado con dos archivos:

- **`Pages/Surplus.cshtml`**: se ocupa de construir la página y representar los valores que recibe del modelo mediante `Razor`.
- **`Pages/Surplus.cshtml.cs`**: incluye la clase `SurplusModel`, que contiene los datos del producto y la lógica que permite obtener los resultados que se muestran.

Dentro de esta clase he programado varios cálculos. Primero obtengo la cantidad real de kilos restando lo que ya están reservados. También calculo el precio con una reducción del 30 % y determino cuántas cajas de 5 kg se pueden preparar, teniendo en cuenta los kilos que sobran.

Además, añado comprobaciones relacionadas con la fecha límite de consumo y las existencias. Según los resultados obrtenidos, la página puede indicar si el producto está disponible, si quedan pocas cantidades o si ya no hay unidades para reservar.

#### 3.2. Página de justificante de reserva (Ticket)

La página `Ticket` la he creado para representar la información correspondiente a una reserva. Su contenido me permite identificar la operación y consultar sus datos principales, como el código asignado, el producto, los kilos reservados y la cooperativa.

Para construir esta página he creado dos archivos:

- **`Pages/Reservations/Ticket.cshtml`**: describo cómo se distribuye y presenta la información del justificante.
- **`Pages/Reservations/Ticket.cshtml.cs`**: donde contiene la clase `TicketModel`, desde la que se establecen los datos que posteriormente aparecen en la página.

En su configuración uso `Layout = null`. Con esto evito que se aplique automáticamente el diseño general de NovaHarvest y consigo que el justificante tenga una presentación propia, sin depender de los elementos comunes del resto de páginas.


#### 3.3. Otros archivos relacionados

Aparte de las páginas principales, también incorporo algunos archivos que ayudan a organizar los datos y mantener una estructura común en la aplicación:

- **`Models/Surplus.cs`**: son datos de un excedente mediante sus propiedades, como el producto, la cantidad, el precio y la fecha de cosecha.
- **`Models/SiteStats.cs`**: proporciona un contador compartido que permite conservar el número de visitas registrado en la página de estado.
- **`Pages/_ViewImports.cshtml`**: reúne las importaciones y configuraciones de espacios de nombres que pueden utilizar las páginas Razor.
- **`Pages/_ViewStart.cshtml`**: indica qué plantilla se aplica por defecto al cargar las páginas.
- **`Pages/Shared/_Layout.cshtml`**: reúne los elementos visuales comunes de la aplicación, como la cabecera, el menú y el pie de página.(/ticket no lleva _layout)

Cuando una página tiene asociado un PageModel, el método `OnGet()` se encarga de preparar los valores que necesita durante una petición GET. Una vez disponibles, esos datos se utilizan en el archivo `.cshtml` para generar el HTML que recibe el navegador.