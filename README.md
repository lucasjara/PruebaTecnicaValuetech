# Prueba Técnica — Solución de Regiones y Comunas (.NET 10)

Solución por capas para consultar y actualizar **regiones** y **comunas**, con acceso a datos
100% mediante **procedimientos almacenados** y actualización con **MERGE** en SQL Server.

> Estado actual: `Regions.Data` completo (modelos, interfaces, repositorios, fábrica de
> conexiones). `Regions.API` con DI configurado. Endpoints y MVC pendientes de implementar.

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
├── Database/SqlConnectionFactory.cs
├── Interfaces/IRegionRepository.cs, ICommuneRepository.cs
├── Models/Region.cs, Commune.cs
├── Repositories/RegionRepository.cs, CommuneRepository.cs
└── Docs/TECHNICAL_IMPLEMENTATION.md

Regions.Api/   → Program.cs (DI), Controllers/, appsettings.json
Regions.Mvc/   → Controllers/, Views/, consume la API vía HttpClient
```

## Configuración

Cadena de conexión en `Regions.API/appsettings.json` (no hardcodeada):

```json
"ConnectionStrings": {
  "RegionsDatabase": "Server=.;Database=Regions;Trusted_Connection=True;TrustServerCertificate=True"
}
```

## Procedimientos almacenados requeridos

| SP | Responsabilidad |
|---|---|
| `usp_Region_GetAll` | Todas las regiones |
| `usp_Region_GetById` | Región por `@RegionId` |
| `usp_Commune_GetByRegionId` | Comunas de una región |
| `usp_Commune_GetById` | Comuna por `@RegionId` + `@CommuneId` |
| `usp_Commune_UpdateAdditionalInformation` | Actualiza XML con `MERGE` (devuelve filas afectadas) |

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
| GET | `/api/regions/{regionId}/communes` | Comunas de la región |
| GET | `/api/regions/{regionId}/communes/{communeId}` | Comuna |
| POST | `/api/regions/{regionId}/communes` | Actualiza información adicional |

## Puesta en marcha

```powershell
dotnet restore
dotnet build
dotnet run --project Regions.API
dotnet run --project Regions.Mvc
```

## Decisiones técnicas

- `AdditionalInformation` se modela como `string?` para preservar el XML tal cual.
- El `MERGE` vive **solo** en el SP; C# únicamente lo invoca.
- La actualización devuelve `bool` según las filas afectadas (>0 ⇒ true).
- Nombres de código en inglés; SP con convención `usp_<Entity>_<Action>`.

## Referencias

- `Regions.Data/Docs/TECHNICAL_IMPLEMENTATION.md` — plan incremental.
- `TECHNICAL_ANALYSIS.md` — análisis y reglas regionales.