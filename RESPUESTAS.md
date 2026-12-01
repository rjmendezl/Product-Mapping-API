# Parte 2 - Mantenimiento

## Parte 1: Revisión de código

### 1. Problemas identificados y cómo los corregiría

Los problemas están enumerados desde los de mayor gravedad hasta los de menor gravedad.

#### 1. SQL Injection en la consulta del producto

**Problema:**

Se utiliza `FromSqlRaw` concatenando directamente el valor de `request.PosProductId` dentro de la consulta SQL:

```csharp
.FromSqlRaw("SELECT * FROM PosProducts WHERE Id = '" +
    request.PosProductId + "'")
```

**Riesgo en producción:**

Un usuario podría enviar un valor manipulado para modificar el comportamiento de la consulta SQL. Esto podría permitir acceder a información no autorizada o ejecutar operaciones no deseadas sobre la base de datos.

**Corrección:**

Utilizar consultas parametrizadas o directamente las capacidades de LINQ de Entity Framework Core. En este caso, una consulta LINQ es suficiente:

```csharp
var product = await db.PosProducts
    .FirstOrDefaultAsync(p => p.Id == request.PosProductId);
```

Entity Framework Core se encarga de generar una consulta parametrizada, evitando que el valor recibido se interprete como parte del código SQL.

#### 2. Validación incorrecta de duplicados

**Problema:**

La consulta de duplicados solamente considera `ExternalItemId`:

```csharp
db.ProductMappings.Any(m =>
    m.ExternalItemId == request.ExternalItemId)
```

Sin embargo, la identificación de un mapeo depende de tres valores: `StoreId`, `Provider` y `ExternalItemId`.

**Riesgo en producción:**

Dos tiendas diferentes podrían utilizar el mismo código de producto externo, o dos proveedores podrían utilizar códigos iguales. El endpoint rechazaría incorrectamente estos mapeos como duplicados.

También existe el riesgo de que dos solicitudes simultáneas intenten crear el mismo mapeo y ambas superen la validación inicial.

**Corrección:**

Verificar la existencia del mapeo utilizando los tres campos:

```csharp
var exists = await db.ProductMappings.AnyAsync(m =>
    m.StoreId == request.StoreId &&
    m.Provider == request.Provider &&
    m.ExternalItemId == request.ExternalItemId);
```

Además, la operación de creación debe manejar solicitudes concurrentes para evitar duplicados. No es suficiente depender únicamente de una consulta previa, porque dos solicitudes podrían ejecutarla al mismo tiempo.

**En mi implementación** utilicé una transacción de escritura inmediata de SQLite para serializar las operaciones de escritura y comprobar el duplicado antes de insertar el registro.

#### 3. Manejo incorrecto de errores y códigos HTTP

**Problema:**

Cuando el producto no existe, el endpoint responde con `200 OK`:

```csharp
return Results.Ok(new { error = "El producto no existe" });
```

También captura cualquier excepción y devuelve una respuesta exitosa:

```csharp
catch (Exception)
{
    return Results.Ok();
}
```

**Riesgo en producción:**

El cliente podría interpretar una operación fallida como exitosa. Además, al ignorar las excepciones, se pierde información importante para diagnosticar errores de base de datos, problemas de configuración u otros fallos inesperados.

**Corrección:**

Utilizar códigos HTTP apropiados:

- `201 Created`: mapeo creado correctamente.
- `400 Bad Request`: solicitud inválida.
- `404 Not Found`: mapeo solicitado inexistente.
- `409 Conflict`: mapeo duplicado.
- `422 Unprocessable Entity`: producto POS inexistente o inactivo.

#### 4. Falta de validación del producto POS activo

**Problema:**

El endpoint solamente verifica si el producto existe, pero no comprueba si está activo.

**Riesgo en producción:**

Se podrían crear nuevos mapeos hacia productos que ya no están disponibles en el POS. Esto podría provocar problemas al procesar órdenes.

**Corrección:**

Comprobar también el estado del producto:

```csharp
if (!product.IsActive)
{
    // Devolver 422 Unprocessable Entity
}
```

#### 5. Uso de operaciones síncronas en un endpoint asíncrono

**Problema:**

Se utilizan operaciones síncronas de Entity Framework Core:

```csharp
.FirstOrDefault();
.Any();
db.SaveChanges();
```

Aunque el endpoint está declarado como `async`, las consultas y la persistencia siguen siendo síncronas.

**Riesgo en producción:**

Las operaciones de base de datos pueden bloquear los hilos que atienden las solicitudes mientras esperan una respuesta. Bajo una carga elevada, esto puede reducir la capacidad de respuesta de la API.

**Corrección:**

Utilizar las operaciones asíncronas proporcionadas por Entity Framework Core:

- `FirstOrDefaultAsync()`
- `AnyAsync()`
- `SaveChangesAsync()`

#### 6. Uso de DateTime.Now en lugar de UTC

**Problema:**

Se utiliza:

```csharp
CreatedAt = DateTime.Now
```

**Riesgo en producción:**

El valor depende de la zona horaria configurada en el servidor. Si la aplicación se ejecuta en diferentes servidores o regiones, comparar fechas puede resultar inconsistente.

**Corrección:**

Utilizar `DateTime.UtcNow` para mantener una convención uniforme para almacenar fechas.

#### 7. Falta de validación de los datos de entrada

**Problema:**

No se comprueba que los campos obligatorios tengan valores válidos ni que el proveedor pertenezca a los proveedores permitidos.

**Riesgo en producción:**

Se podrían almacenar registros incompletos, valores demasiado largos o proveedores no soportados. Esto también podría provocar errores en otros procesos que consumen los mapeos.

**Corrección:**

Agregar validaciones para:

- `StoreId`: obligatorio y con una longitud máxima definida.
- `Provider`: obligatorio y limitado a UberEats, DoorDash y Grubhub.
- `ExternalItemId`: obligatorio y máximo 100 caracteres.
- `PosProductId`: obligatorio y con formato o longitud válidos.

Las validaciones deben ejecutarse antes de procesar la operación de creación.

---

### 2. ¿Cómo quedaría corregido?

La corrección no consiste solamente en modificar algunas líneas del endpoint. Considero que es mejor separar las responsabilidades para facilitar el mantenimiento, las pruebas y el manejo de errores.

En mi solución implementé esta lógica utilizando Clean Architecture, Entity Framework Core y SQLite.

Los principales archivos donde se pueden revisar las correcciones son:

| Responsabilidad | Archivo o ubicación |
|---|---|
| Validación de la solicitud HTTP | `TechnicalTest.API/Contracts/CreateProductMappingRequest.cs` |
| Endpoint de creación | `TechnicalTest.API/Controllers/ProductMappingsController.cs` |
| Manejo centralizado de excepciones | `TechnicalTest.API/Middleware/GlobalExceptionHandlingMiddleware.cs` |
| Lógica de creación y validación del mapeo | `TechnicalTest.Application/UseCases/CreateProductMapping/CreateProductMappingUseCase.cs` |
| Contrato del repositorio de mapeos | `TechnicalTest.Application/Interfaces/IProductMappingRepository.cs` |
| Consulta y persistencia de mapeos | `TechnicalTest.Infrastructure/Persistence/Repositories/ProductMappingRepository.cs` |
| Validación de entidades | `TechnicalTest.Domain/Entities/ProductMapping.cs` y `TechnicalTest.Domain/Entities/PosProduct.cs` |
| Configuración de persistencia | `TechnicalTest.Infrastructure/Persistence/Configurations/` |

La implementación incluye consultas parametrizadas mediante LINQ, operaciones asíncronas, validaciones de dominio, comprobación del estado del producto POS, manejo centralizado de errores y control de concurrencia durante la creación de mapeos.

También se utilizan códigos HTTP adecuados para comunicar al consumidor el resultado de cada operación.

---

## Parte 2: Reporte de bug

**Reporte de soporte:**

> Desde el lunes, algunas órdenes de Uber Eats de la tienda STORE-7 llegan al POS sin algunos productos. El log de resolve marca esos códigos como NOT_MAPPED, pero en el portal los mapeos aparecen creados.

El hecho de que los mapeos aparezcan en el portal, pero el proceso de resolución indique `NOT_MAPPED`, sugiere que existe una diferencia entre los datos que se consultan al crear o visualizar los mapeos y los que se utilizan durante el proceso de resolución.

No asumiría inmediatamente que los registros no existen. Primero intentaría identificar por qué ambos procesos están obteniendo resultados diferentes.

### 1. ¿Qué revisaría primero y en qué orden?

**1. Revisar los datos de la solicitud de resolución.**

Primero revisaría los logs del endpoint o proceso de `resolve`, prestando especial atención a:

- `StoreId` enviado.
- `Provider` recibido.
- `ExternalItemIds` solicitados.
- Fecha y hora de la solicitud.
- Resultado de la consulta.

Confirmaría que la solicitud realmente utiliza `STORE-7` y `UberEats`, y que los códigos externos coinciden exactamente con los que aparecen en el portal.

También revisaría posibles espacios adicionales, diferencias entre mayúsculas y minúsculas o cambios en el formato de los códigos.

**2. Consultar directamente los registros en la base de datos.**

Utilizaría una consulta SQL para comprobar si los mapeos existen y si sus valores coinciden con los utilizados por `resolve`.

Por ejemplo:

```sql
SELECT
    Id,
    StoreId,
    Provider,
    ExternalItemId,
    PosProductId,
    CreatedAtUtc
FROM product_mappings
WHERE StoreId = 'STORE-7'
  AND Provider = 'UberEats';
```

Esto permitiría confirmar si los registros realmente están almacenados y revisar sus valores.

**3. Revisar la implementación de resolve.**

Revisaría cómo se construye la consulta que obtiene los mapeos y confirmaría que utiliza los mismos criterios de identificación que el proceso de creación:

- `StoreId`
- `Provider`
- `ExternalItemId`

También comprobaría si existe algún filtro adicional que pueda excluir registros válidos.

**4. Comparar el comportamiento del portal y la API.**

Confirmaría que el portal y el proceso de resolución están consultando la misma base de datos y el mismo ambiente.

Por ejemplo, podría ocurrir que el portal esté mostrando registros de una base de datos, mientras que el proceso de resolución esté consultando otra instancia o una réplica que todavía no tiene los cambios.

**5. Revisar cambios recientes.**

Como el problema comenzó el lunes, revisaría los despliegues, cambios de configuración y modificaciones relacionadas con la creación y resolución de mapeos realizados alrededor de esa fecha.

Esto ayudaría a reducir el área de investigación y encontrar posibles cambios que hayan introducido el problema.

### 2. Tres causas posibles y cómo confirmaría o descartaría cada una

#### Causa 1: Diferencias en los criterios de búsqueda

**Posible problema:**

El portal podría mostrar los mapeos correctamente, pero el proceso de `resolve` podría estar utilizando un `StoreId`, `Provider` o `ExternalItemId` diferente.

Por ejemplo, un mapeo podría estar almacenado con:

```text
StoreId: STORE-7
Provider: UberEats
ExternalItemId: UE-100
```

Pero la solicitud de resolución podría estar enviando un código diferente, tener espacios adicionales o utilizar otro identificador de tienda.

**Cómo lo confirmaría:**

Compararía los valores almacenados en la base de datos con los valores exactos recibidos por `resolve`.

También revisaría la consulta SQL generada por Entity Framework Core para verificar los filtros aplicados.

**Cómo lo descartaría:**

Si los tres valores coinciden exactamente y la consulta se ejecuta sobre la base de datos correcta, investigaría otras causas.

#### Causa 2: El portal y el proceso de resolución consultan bases de datos diferentes o tienen datos desactualizados

**Posible problema:**

El portal podría estar conectado a una base de datos principal, mientras que el proceso de resolución podría estar consultando una réplica, otra instancia o un ambiente diferente.

También podría existir algún mecanismo de caché que esté utilizando información desactualizada.

**Cómo lo confirmaría:**

Compararía las cadenas de conexión y la configuración de ambos procesos.

Consultaría directamente los registros en las bases de datos utilizadas por cada componente y verificaría si los mapeos aparecen en ambas.

Si existe caché, revisaría su tiempo de expiración y el proceso de actualización o invalidación.

**Cómo lo descartaría:**

Si ambos componentes utilizan la misma fuente de datos y los registros están disponibles en ella, continuaría investigando la lógica de resolución.

#### Causa 3: Problemas de normalización o transformación de los códigos externos

**Posible problema:**

Los códigos externos podrían estar siendo modificados o transformados en algún punto del flujo entre Uber Eats y el proceso de resolución.

Por ejemplo, el mapeo podría almacenarse como `UE-100`, pero el proceso de resolución podría recibir `ue-100` o un valor con espacios adicionales.

Si la comparación se realiza de manera exacta, esos valores podrían considerarse diferentes.

**Cómo lo confirmaría:**

Compararía los códigos recibidos desde Uber Eats, los almacenados en la base de datos y los enviados a la consulta de resolución.

También revisaría cualquier transformación que ocurra antes de consultar los mapeos.

**Cómo lo descartaría:**

Si los valores son idénticos en todas las etapas, descartaría esta hipótesis y continuaría investigando otros componentes.

### 3. ¿Cómo lo corregiría y cómo evitaría que vuelva a pasar?

Primero corregiría la causa raíz identificada, evitando realizar cambios generales sin conocer el origen del problema.

Para evitar que vuelva a ocurrir, implementaría las siguientes mejoras:

**1. Agregar logs más detallados en el proceso de resolución.**

Registraría el `StoreId`, `Provider`, los códigos externos consultados y el resultado de la búsqueda. Esto permitiría identificar más fácilmente por qué un código no fue encontrado.

Evitaría registrar información sensible o datos innecesarios.

**2. Agregar pruebas automatizadas.**

Incluiría pruebas para verificar que:

- Un mapeo creado pueda recuperarse mediante `resolve`.
- El mismo código externo pueda existir en diferentes tiendas.
- El mismo código pueda existir para diferentes proveedores.
- Un código inexistente sea identificado como `NOT_MAPPED`.
- Los filtros por tienda y proveedor funcionen correctamente.

**3. Mantener una única lógica de identificación.**

Utilizaría los mismos criterios para crear, consultar y resolver mapeos: `StoreId`, `Provider` y `ExternalItemId`.

Esto reduce el riesgo de que diferentes partes del sistema interpreten de manera distinta la identidad de un mapeo.

# Parte 3 - Preguntas cortas

### 1. En tu solución, ¿qué proyecto referencia a cuál y por qué? ¿Qué problema tendrías si Domain referenciara EF Core?

`Application` referencia a `Domain`; `Infrastructure` referencia a `Application` y `Domain`; y `API` referencia a `Application` e `Infrastructure`. `Tests` referencia los proyectos necesarios para probar sus componentes. Esta estructura mantiene las reglas de negocio independientes de los detalles técnicos. Si `Domain` referenciara EF Core, quedaría acoplado a una tecnología de persistencia, dificultando su reutilización, mantenimiento y pruebas independientes.

### 2. ¿Dónde validas que el producto POS exista y esté activo, y por qué ahí? ¿En qué se diferencia de validar que externalItemId no venga vacío?

Valido que el producto POS exista y esté activo en `CreateProductMappingUseCase`, porque es una regla de negocio que requiere consultar información del repositorio. En cambio, validar que `externalItemId` no esté vacío es una validación de entrada, que puede realizarse desde el contrato de la API y también protegerse en el dominio. La diferencia es que una valida el contenido de la solicitud y la otra verifica que la operación sea válida según el estado actual del negocio.

### 3. Da un ejemplo de tu API para 400, 404, 409 y 422. ¿Por qué un duplicado es 409 y no 400?

- **400:** enviar un proveedor no permitido, como `Rappi`.
- **404:** consultar un mapeo utilizando un ID que no existe.
- **409:** intentar crear un mapeo que ya existe para la misma tienda, proveedor y código externo.
- **422:** intentar crear un mapeo hacia un producto POS inexistente o inactivo.

Un duplicado es `409 Conflict` porque la solicitud tiene un formato válido, pero entra en conflicto con un recurso existente. No es un error en la estructura o los datos básicos de la solicitud, que sería un `400 Bad Request`.

### 4. Hay que agregar el campo obligatorio externalItemName a los mapeos que ya existen en producción. ¿Cómo harías el cambio (código, migración y datos existentes) sin detener la API ni romper a quien ya la usa?

Lo haría mediante una estrategia de migración gradual (*expand and contract*). Primero agregaría `externalItemName` como nullable en la base de datos y desplegaría una versión compatible con registros antiguos y nuevos. Después actualizaría los registros existentes obteniendo el nombre desde una fuente confiable, y haría que la API lo solicite para nuevos mapeos. Cuando todos los registros tengan un valor, aplicaría una segunda migración para establecer `NOT NULL`. Así evito exigir el nuevo campo antes de que los datos existentes estén preparados y mantengo la compatibilidad durante el despliegue.

### 5. Una plataforma reenvía el mismo webhook de una orden tres veces porque tardamos en responder. ¿Cómo evitas crear tres órdenes?

Implementaría un mecanismo de idempotencia utilizando un identificador único del evento o de la orden proporcionado por la plataforma. Antes de procesarlo, verificaría si ese identificador ya fue registrado y procesado. Guardaría el identificador y la creación de la orden dentro de una misma transacción, respaldándolo con una restricción de unicidad en la base de datos. Así, aunque lleguen varias solicitudes, solamente una podrá crear la orden y las demás se reconocerán como duplicadas.

### 6. ¿Cómo manejas la cadena de conexión y las llaves de las plataformas entre desarrollo, pruebas y producción? ¿Qué nunca debe llegar al repositorio?

Mantendría configuraciones diferentes para cada ambiente, utilizando variables de entorno y mecanismos seguros de almacenamiento de secretos. En desarrollo podría utilizar User Secrets y, en producción, un servicio de gestión de secretos o variables protegidas del entorno de despliegue. Los archivos de configuración versionados solamente deberían contener valores no sensibles o referencias a variables. Nunca subiría al repositorio contraseñas, cadenas de conexión con credenciales reales, API keys, tokens ni certificados privados.