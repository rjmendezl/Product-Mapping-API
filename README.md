# Product Mapping API

Aplicación backend desarrollada con **C# y .NET 10**, que permite administrar las relaciones entre los identificadores de productos de plataformas de delivery y los productos registrados en un sistema POS.

La API permite crear y consultar asociaciones de productos, listar registros mediante filtros y paginación, y resolver identificadores externos para obtener los productos correspondientes del sistema POS.

## Arquitectura

La solución sigue los principios de **Clean Architecture** y está organizada en proyectos independientes, cada uno con responsabilidades específicas.

```text
docs/
├── API Postman Collection
│
TechnicalTest/
│
├── TechnicalTest.Domain/
│   └── Entidades y reglas fundamentales del negocio
│
├── TechnicalTest.Application/
│   └── Casos de uso, interfaces y lógica de aplicación
│
├── TechnicalTest.Infrastructure/
│   └── Acceso a datos e implementaciones de repositorios
│
├── TechnicalTest.API/
│   └── Endpoints HTTP y punto de entrada de la aplicación
│
└── TechnicalTest.Tests/
    └── Pruebas unitarias y de integración
```

### Responsabilidades de cada proyecto

| Capa | Responsabilidad |
|---|---|
| **Domain** | Contiene las entidades principales, reglas de dominio y lógica fundamental del negocio. |
| **Application** | Define los casos de uso, las interfaces y coordina las operaciones de la aplicación. |
| **Infrastructure** | Implementa la persistencia, el acceso a la base de datos y las interfaces de repositorios. |
| **API** | Expone los endpoints HTTP y administra las solicitudes y respuestas. |
| **Tests** | Contiene pruebas unitarias y de integración para verificar las reglas de negocio y el comportamiento de la aplicación. |

### Flujo de dependencias

La arquitectura aplica el principio de inversión de dependencias, manteniendo la lógica de negocio independiente de los detalles de infraestructura.

```mermaid
flowchart TD
    API[API] --> APP[Application]
    API --> INF[Infrastructure]
    INF --> APP
    INF --> DOM[Domain]
    APP --> DOM
    Tests -.-> API
    Tests -.-> DOM
    Tests -.-> APP
    Tests -.-> INF
```

La capa Domain no depende de ningún otro proyecto. Infrastructure implementa las interfaces definidas por Application, mientras que API funciona como punto de entrada y composición de dependencias de la aplicación.

## Tecnologías utilizadas

- **Lenguaje:** C#
- **Framework:** .NET 10 / ASP.NET Core
- **Arquitectura:** Clean Architecture
- **ORM:** Entity Framework Core
- **Base de datos:** SQLite
- **Control de versiones del esquema:** EF Core Migrations
- **Pruebas unitarias:** xUnit
- **Simulación de dependencias (Mocking):** Moq
- **Pruebas de integración:** ASP.NET Core WebApplicationFactory
- **Pruebas de API:** Postman

## Instalación y ejecución

### Requisitos previos

- .NET 10 SDK
- Git

### Clonar el repositorio

```bash
git clone https://github.com/rjmendezl/Product-Mapping-API.git
cd Product-Mapping-API
```

### Restaurar dependencias

```bash
dotnet restore
```

### Compilar la solución

```bash
dotnet build
```

### Ejecutar la API

```bash
dotnet run --project TechnicalTest.API
```

Al iniciar, la aplicación inicializa la base de datos SQLite, aplica las migraciones pendientes y carga los datos iniciales.

La cadena de conexión se encuentra configurada en los archivos de configuración del proyecto API. Por defecto, se utiliza:

```text
Data Source=product-mapping.db
```

### Ejecución con Docker

El proyecto incluye un Dockerfile y un archivo compose.yaml para facilitar la construcción y ejecución de la API en contenedores.

La configuración utiliza un build multi-stage para separar el proceso de compilación del entorno de ejecución. Además, utiliza un volumen nombrado de Docker para mantener los datos de SQLite aunque el contenedor sea detenido o recreado.

1 - Construir y ejecutar

Desde la raíz del repositorio, ejecutar:

```
docker compose up --build
```

Este comando construye la imagen y levanta el contenedor de la API.

La API estará disponible en:

```
http://localhost:5250
```

2 - Ejecutar en segundo plano

Para iniciar los contenedores sin mantener la terminal ocupada:

```
docker compose up -d
```

3 - Consultar el estado de los contenedores

```
docker compose ps
```

4 - Consultar los logs

```
docker compose logs -f
```

5 - Detener los contenedores

```
docker compose down
```

**Persistencia de SQLite**

Docker Compose utiliza un volumen nombrado llamado **product-mapping-data**, montado en /app/data dentro del contenedor.

La base de datos se almacena en:

```
/app/data/product-mapping.db
```

Esto permite conservar los datos al detener y recrear el contenedor.

**Importante**: `docker compose down` no elimina el volumen. Sin embargo, ejecutar `docker compose down -v` sí elimina los volúmenes asociados y, por lo tanto, también los datos persistidos de SQLite.

## Endpoints de la API

Todos los endpoints utilizan la ruta base `/api/v1/product-mappings`.

| Método | Endpoint | Descripción |
|---|---|---|
| POST | `/api/v1/product-mappings` | Crea una asociación entre un producto externo y un producto POS. |
| GET | `/api/v1/product-mappings/{id}` | Obtiene una asociación mediante su identificador. |
| GET | `/api/v1/product-mappings` | Lista asociaciones con filtros opcionales y paginación. |
| POST | `/api/v1/product-mappings/resolve` | Resuelve identificadores externos y obtiene los productos POS correspondientes. |

### Plataformas de delivery soportadas

La API admite los siguientes proveedores:

- `UberEats`
- `DoorDash`
- `Grubhub`

### Ejemplo: Crear una asociación

**POST** `/api/v1/product-mappings`

```json
{
  "storeId": "STORE-1",
  "provider": "UberEats",
  "externalItemId": "UE-100",
  "posProductId": "P-100"
}
```

Una solicitud exitosa devuelve `201 Created`.

### Ejemplo: Resolver identificadores de productos

**POST** `/api/v1/product-mappings/resolve`

```json
{
  "storeId": "STORE-1",
  "provider": "UberEats",
  "externalItemIds": [
    "UE-100",
    "UE-101",
    "UE-102"
  ]
}
```

La respuesta separa los productos que pudieron resolverse de aquellos que no tienen una asociación válida o que no pueden utilizarse.

### Manejo de errores

La API utiliza un formato de respuesta consistente para los errores:

```json
{
  "errorCode": "DUPLICATE_MAPPING",
  "message": "A mapping with the specified store, provider and external item ID already exists."
}
```

Los siguientes códigos HTTP son utilizados:

| Código HTTP | Código de error | Descripción |
|---|---|---|
| 400 | `VALIDATION_ERROR` | Los datos de la solicitud no son válidos. |
| 404 | `MAPPING_NOT_FOUND` | No se encontró la asociación solicitada. |
| 409 | `DUPLICATE_MAPPING` | Ya existe una asociación con la misma clave. |
| 422 | `POS_PRODUCT_NOT_FOUND` | El producto POS especificado no existe. |
| 422 | `POS_PRODUCT_INACTIVE` | El producto POS especificado se encuentra inactivo. |

## Ejecución de pruebas

La solución incluye pruebas unitarias para las entidades del dominio y los casos de uso de la aplicación, además de una prueba de integración de la API.

Para ejecutar todas las pruebas desde la raíz de la solución:

```bash
dotnet test
```

Las pruebas cubren:

- Validaciones y comportamiento de las entidades del dominio.
- Prevención de asociaciones duplicadas.
- Validación de existencia y estado activo de los productos POS.
- Resolución de productos, incluyendo asociaciones inexistentes y productos inactivos.
- Integración de la API mediante `WebApplicationFactory`, verificando una solicitud HTTP exitosa y la persistencia de los datos en la base de datos.

La prueba de integración utiliza una base de datos SQLite en memoria independiente, por lo que no modifica la base de datos utilizada durante el desarrollo.

### Prueba de concurrencia

Se agregó una prueba de integración específica para verificar el comportamiento ante dos solicitudes concurrentes que intentan crear exactamente el mismo mapeo.

La prueba utiliza una base de datos SQLite temporal basada en archivo y envía ambas solicitudes en paralelo.

El resultado esperado es:

- Una solicitud recibe 201 Created.
- La otra recibe 409 Conflict.

Solamente se persiste un registro para esa combinación de tienda, proveedor y código externo.

Esta prueba permite verificar que el mecanismo de transacciones inmediatas de SQLite evita la creación de mapeos duplicados ante solicitudes concurrentes, sin depender de índices únicos en la base de datos.

## Decisiones de diseño y supuestos

### Arquitectura y separación de responsabilidades

La aplicación sigue los principios de Clean Architecture para mantener las reglas de negocio independientes de los detalles de implementación de la base de datos y de HTTP.

Por ejemplo, la entidad de dominio `ProductMapping` no verifica si un producto POS existe o está activo. Esa validación corresponde a la capa Application, ya que requiere consultar otra entidad mediante un repositorio.

### Uso de un enum para los proveedores

Los proveedores de delivery se representan mediante un enum en lugar de utilizar cadenas de texto sin restricciones.

Esto limita los valores aceptados a los proveedores soportados y evita inconsistencias en los datos utilizados por la aplicación.

### Prevención de asociaciones duplicadas y concurrencia

La clave de una asociación está compuesta por:

`StoreId + Provider + ExternalItemId`

No se permite crear más de una asociación con la misma combinación.

El repositorio expone una operación `TryAddAsync` en lugar de realizar una consulta independiente para verificar la existencia de una asociación antes de insertarla.

Una consulta de verificación seguida de una inserción podría generar una condición de carrera cuando varias solicitudes intentan crear la misma asociación simultáneamente.

Para resolver este problema, la implementación con SQLite utiliza una **transacción de escritura inmediata (Immediate Transaction)**. Esta adquiere el bloqueo de escritura de la base de datos antes de verificar si la asociación ya existe y mantiene la verificación y la inserción dentro de la misma transacción.

SQLite permite un solo escritor activo a la vez. Por lo tanto, las operaciones de escritura concurrentes se serializan, permitiendo que una solicitud posterior detecte una asociación que ya fue confirmada por una solicitud anterior.

Este enfoque permite cumplir el requisito de concurrencia sin utilizar índices únicos en la base de datos.

### Excepciones específicas del dominio

La capa Application utiliza excepciones específicas para representar diferentes resultados de negocio, en lugar de lanzar excepciones genéricas.

Por ejemplo:

| Excepción | Código HTTP | Código de error |
|---|---|---|
| `DuplicateProductMappingException` | 409 | `DUPLICATE_MAPPING` |
| `PosProductNotFoundException` | 422 | `POS_PRODUCT_NOT_FOUND` |
| `PosProductInactiveException` | 422 | `POS_PRODUCT_INACTIVE` |

Esto permite que el middleware de la API traduzca los errores de aplicación en respuestas HTTP consistentes.

### Comportamiento al eliminar productos POS

La relación entre las asociaciones y los productos POS utiliza `DeleteBehavior.Restrict`.

Esto impide eliminar un producto POS mientras existan asociaciones que hagan referencia a él, preservando así los registros históricos.

### Longitud máxima de Store ID

El enunciado no especifica una longitud máxima para `StoreId`.

Se estableció un máximo de 100 caracteres como decisión de diseño para definir un límite predecible para los identificadores de tiendas, evitar valores excesivamente largos y mantener consistencia en la aplicación.

Esta restricción se aplica en las capas Domain, API y base de datos.

### Modelos de solicitudes API y Application

Los modelos de solicitud de API y los DTO de Application se mantienen separados intencionalmente.

Los modelos de API definen los datos que los clientes pueden enviar mediante HTTP, mientras que los DTO de Application representan la información que necesitan los casos de uso para ejecutarse.

El controlador se encarga de traducir entre ambos modelos, manteniendo las responsabilidades específicas de HTTP fuera de la capa Application.

### Inyección de dependencias y ciclos de vida

Los casos de uso, repositorios y el contexto de base de datos se registran utilizando el ciclo de vida `Scoped`.

Esto permite que cada solicitud HTTP tenga sus propias instancias de servicios y que los repositorios compartan el mismo `AppDbContext` durante el procesamiento de una solicitud.

### Base de datos y administración de dependencias

Se seleccionó SQLite para este proyecto por ofrecer persistencia relacional sin requerir un servidor de base de datos independiente.

Se utilizan migraciones de Entity Framework Core para administrar los cambios en el esquema de la base de datos.

Los paquetes de EF Core se mantienen en versiones compatibles entre sí. Además, se utiliza la auditoría de paquetes de NuGet para identificar vulnerabilidades en las dependencias, actualizándolas a versiones corregidas cuando están disponibles.

## Integración continua

El repositorio incluye un workflow de GitHub Actions ubicado en:

```
.github/workflows/dotnet.yml
```

El workflow ejecuta automáticamente los siguientes pasos:

1. Checkout del repositorio.
2. Configuración de .NET 10.
3. Restauración de dependencias.
4. Compilación de la solución en configuración Release.
5. Ejecución de las pruebas automatizadas.

Se ejecuta al realizar push o abrir pull requests dirigidos a las ramas main y development. También puede ejecutarse manualmente desde GitHub Actions.

## Mejoras futuras

Con más tiempo de desarrollo, consideraría implementar las siguientes mejoras:

- **Autenticación y autorización:** Proteger los endpoints e incorporar controles de acceso adecuados.
- **Interfaz de usuario:** Desarrollar una interfaz sencilla para administrar asociaciones y revisar productos sin correspondencia.
- **Observabilidad:** Mejorar el registro estructurado de eventos, métricas y diagnósticos operativos.
- **Contenerización:** Incorporar soporte para Docker con el objetivo de simplificar el despliegue y la configuración de entornos.
- **Pruebas adicionales:** Ampliar las pruebas automatizadas para cubrir solicitudes concurrentes y comportamientos específicos de la base de datos.

## Herramientas de IA utilizadas

Se utilizó **ChatGPT** como herramienta de asistencia durante el desarrollo del proyecto.

Su uso incluyó apoyo para comprender conceptos de .NET y Entity Framework Core, analizar decisiones de arquitectura, revisar enfoques de implementación, solucionar problemas técnicos y preparar la documentación.

Las decisiones de implementación y el código fueron revisados y validados durante el desarrollo.