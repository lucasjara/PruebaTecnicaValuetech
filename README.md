# Prueba Técnica — Solución de Regiones y Comunas (.NET 10)

Solución por capas para consultar y actualizar **regiones** y **comunas**, con acceso a datos
100% mediante **procedimientos almacenados** y actualización con **MERGE** en SQL Server.


## Arquitectura

```text
Regions.Mvc  ──HTTP/JSON──▶  Regions.Api  ──▶  Regions.Data  ──▶  SQL Server
   (UI)                        (REST + validación)   (ADO.NET + SP)      (Stored Procedures)
```

| Proyecto | Responsabilidad |
|---|---|
| `Regions.Data` | Modelos, interfaces, repositorios y acceso a SQL Server (ADO.NET). No depende de la API. |
| `Regions.Api` | Endpoints REST, validación y respuestas JSON. Consume `Regions.Data` por DI. |
| `Regions.Mvc` | Interfaz de usuario; consume la API por HTTP. **No** accede directamente a la base de datos. |

## Tecnologías

- C# / .NET 10
- ADO.NET con `Microsoft.Data.SqlClient` (sin Entity Framework ni ORM)
- Repository Pattern + Interfaces + Dependency Injection
- SQL Server 2012+ con procedimientos almacenados

## Estructura

```text
Regions.Data/
├── Database/SqlConnectionFactory.cs, SqlOptions.cs
├── Exceptions/DataAccessException.cs
├── Interfaces/IRegionRepository.cs, IDistrictRepository.cs
├── Models/Region.cs, District.cs
├── Repositories/RegionRepository.cs, DistrictRepository.cs
├── Validation/Guard.cs
└── Docs/TECHNICAL_IMPLEMENTATION.md

Regions.Api/   → Program.cs (DI + Options), Controllers/, appsettings.json
Regions.Mvc/   → Controllers/, Views/, consume la API vía HttpClient
```

## Configuración

Cadena de conexión en `Regions.API/appsettings.json` (no hardcodeada):

```json
"ConnectionStrings": {
  "RegionsDatabase": "Server=.;Database=Regions;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Se enlaza mediante **Options pattern** (`SqlOptions`) con `ValidateOnStart`: si la cadena falta, la API falla al arrancar con un mensaje controlado.

También admite **variable de entorno** (tiene prioridad sobre `appsettings.json`), ideal para CI/CD y contenedores:

```powershell
$env:ConnectionStrings__RegionsDatabase = "Server=.;Database=Regions;Trusted_Connection=True;TrustServerCertificate=True"
```


## Procedimientos almacenados requeridos

| SP | Responsabilidad |
|---|---|
| `usp_Region_GetAll` | Todas las regiones |
| `usp_Region_GetById` | Región por `@RegionId` |
| `usp_District_GetByRegionId` | Comunas de una región |
| `usp_District_GetById` | Comuna por `@RegionId` + `@DistrictId` |
| `usp_District_UpdateAdditionalInformation` | Actualiza XML con `MERGE` (devuelve filas afectadas) |

Estructura XML de `InformacionAdicional`:

```xml
<Info>
  <Superficie>4799.4</Superficie>
  <Poblacion Densidad="51.6">247552</Poblacion>
</Info>
```

## Endpoints (planificados)

| Método | Ruta | Resultado |
|---|---|---|
| GET | `/api/regions` | Listado de regiones |
| GET | `/api/regions/{regionId}` | Región |
| GET | `/api/regions/{regionId}/Districts` | Comunas de la región |
| GET | `/api/regions/{regionId}/Districts/{DistrictId}` | Comuna |
| POST | `/api/regions/{regionId}/Districts` | Actualiza información adicional |

## Puesta en marcha

### 1. Base de datos y semilla

```powershell
.\seed.ps1
```

Un solo comando: crea la base `Regions` y ejecuta `01_Schema` → `02_StoredProcedures` → `03_Seed`
(16 regiones, 346 distritos). Usa `-f 65001` para conservar tildes/ñ.

### 2. Aplicaciones

```powershell
dotnet restore
dotnet build
dotnet run --project Regions.API
dotnet run --project Regions.Mvc
```

- API: `http://localhost:5109` (Swagger: `/swagger`)
- MVC: `http://localhost:5034/Regions`

### 3. Tests

```powershell
# Con la base Regions creada (seed.ps1)
$env:REGIONS_TEST_CONNECTION = "Server=(localdb)\MSSQLLocalDB;Database=Regions;Trusted_Connection=True;TrustServerCertificate=True"

dotnet test Regions.Data.Tests
dotnet test Regions.API.Tests
dotnet test Regions.MVC.Tests
```

## Seguridad y calidad

- **Parámetros tipados** (`SqlDbType.Int`, `SqlDbType.Xml`) para evitar inferencias y conversiones.
- **`DataAccessException`** envuelve `SqlException` con mensaje genérico (sin filtrar SQL al cliente) y expone `StoredProcedure`, `IsTimeout`, `IsConnectionError`.
- **Logging** con `ILogger<T>`: `Information` por operación (sin valores sensibles) y `Error` con la excepción.
- **Validaciones** (`Guard`): IDs positivos, `additionalInformation` no vacío y XML válido (`XDocument.Parse`).
- **`CancellationToken`** en todos los métodos async.
- **Mapeo robusto** por nombre de columna (`GetOrdinal` + `IsDBNull`).
- **Resiliencia**: `ConnectRetryCount=3` por defecto en la cadena (configurable).
- **Cadena de conexión** fuera del código (configuración / entorno / vault).

## Decisiones técnicas

- `AdditionalInformation` se modela como `string?` para preservar el XML tal cual.
- El `MERGE` vive **solo** en el SP; C# únicamente lo invoca.
- La actualización devuelve `bool` según las filas afectadas (>0 ⇒ true).
- Nombres de código en inglés; SP con convención `usp_<Entity>_<Action>`.

## Referencias

- `TECHNICAL_ANALYSIS.md` — análisis y reglas regionales.
