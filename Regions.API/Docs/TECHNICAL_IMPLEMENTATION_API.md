# Plan de Implementación por Pasos — Regions.Api

> Basado en `TECHNICAL_ANALYSIS.md`. Complementa a `Regions.Data` (ya implementado).
> Estado: plan. Cada proceso debe validarse antes de pasar al siguiente.

## 1. Objetivo

Exponer una **API REST** que consulte y actualice regiones y comunas, consumiendo
`Regions.Data` por **Dependency Injection**, recibiendo y entregando **JSON**, con
validaciones, manejo centralizado de errores y logging.

## 2. Decisiones tomadas (heredadas del análisis)

- **Endpoints** (plural, bajo `/api`):
  | Método | Ruta | Resultado |
  |---|---|---|
  | GET | `/api/regions` | Listado de regiones |
  | GET | `/api/regions/{regionId}` | Región |
  | GET | `/api/regions/{regionId}/communes` | Comunas de una región |
  | GET | `/api/regions/{regionId}/communes/{communeId}` | Comuna |
  | POST | `/api/regions/{regionId}/communes` | Actualiza información adicional |
- **Actualización**: `POST` con `idComuna` en el cuerpo; **reemplazo total** de los tres valores.
- **Contrato JSON** camelCase:
  ```json
  { "idComuna": 101, "superficie": 4799.4, "poblacion": 247552, "densidad": 51.6 }
  ```
- **Códigos HTTP**: 200 OK, 400 Bad Request, 404 Not Found, 500/503 errores.
- **Sin CORS** (MVC consume la API server-side vía `HttpClient`); se añade solo si se requiere.
- **HTTPS**: se mantiene `UseHttpsRedirection`.

## 3. Dependencias

- `Regions.Api` ya referencia `Regions.Data` y tiene DI configurado
  (`SqlOptions`, `SqlConnectionFactory`, `IRegionRepository`, `ICommuneRepository`).
- Se usará `Microsoft.AspNetCore.OpenApi` (ya instalado) para Swagger/OpenAPI.
- Validaciones con **DataAnnotations** (sin dependencias extra).

## 4. Estructura objetivo

```text
Regions.Api/
├── Controllers/
│   └── RegionsController.cs
├── DTOs/
│   ├── RegionDto.cs
│   ├── CommuneDto.cs
│   ├── AdditionalInformationDto.cs
│   └── UpdateCommuneRequest.cs
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs
├── Validators/
│   └── XmlAdditionalInformation.cs   (mapeo DTO <-> XML)
├── Program.cs
└── appsettings.json
```

---

## Process 0 — Verificar el proyecto API

**Objetivo:** confirmar que la API compila y arranca.

- [ ] `Regions.Api` compila.
- [ ] `dotnet run --project Regions.Api` levanta sin errores.
- [ ] Swagger/OpenAPI disponible en Development.

**Nota:** con `SqlOptions.ValidateOnStart`, si falta la cadena de conexión la API falla al arrancar (esperado).

---

## Process 1 — Limpiar plantilla y crear DTOs

**Objetivo:** quitar el ejemplo y definir contratos JSON.

### Archivos
- Eliminar `WeatherForecast.cs` y `Controllers/WeatherForecastController.cs`.
- Crear `DTOs/`:
  - `RegionDto` → `int RegionId`, `string Name`.
  - `CommuneDto` → `int CommuneId`, `int RegionId`, `string Name`, `AdditionalInformationDto? AdditionalInformation`.
  - `AdditionalInformationDto` → `decimal Superficie`, `int Poblacion`, `decimal Densidad`.
  - `UpdateCommuneRequest` → `int IdComuna`, `decimal Superficie`, `int Poblacion`, `decimal Densidad`.

### Criterios
- Nombres en inglés, PascalCase.
- DTOs sin dependencias de `Regions.Data`.

### Checklist
- [ ] Plantilla eliminada.
- [ ] DTOs creados.
- [ ] Compila.

---

## Process 2 — Mapeo DTO ↔ Modelo ↔ XML

**Objetivo:** convertir entre el contrato JSON y los modelos/XML de `Regions.Data`.

### Archivo
- `Validators/XmlAdditionalInformation.cs`:
  - `ToXml(AdditionalInformationDto)` → string XML con `InvariantCulture`.
  - `FromXml(string?)` → `AdditionalInformationDto?` (parse `Superficie`, `Poblacion`, atributo `Densidad`).

### Criterios
- Usar `System.Globalization.CultureInfo.InvariantCulture` para decimales.
- XML malformado → `ArgumentException` (lo captura el middleware → 400).

### Checklist
- [ ] `ToXml`/`FromXml` correctos.
- [ ] Compila.

---

## Process 3 — Controlador de regiones

**Objetivo:** exponer consultas.

### Archivo
- `Controllers/RegionsController.cs` con `ApiController` y `[Route("api/[controller]")]`.

### Endpoints
- `GET /api/regions` → `200` con `IReadOnlyList<RegionDto>`.
- `GET /api/regions/{regionId:int}` → `200` o `404` si no existe.
- `GET /api/regions/{regionId:int}/communes` → `200` con lista de `CommuneDto`.
- `GET /api/regions/{regionId:int}/communes/{communeId:int}` → `200` o `404`.

### Criterios
- Inyectar `IRegionRepository` e `ICommuneRepository`.
- Mapear modelo → DTO.
- `null` del repo → `404`.

### Checklist
- [ ] 4 endpoints de consulta.
- [ ] 404 cuando no existe.
- [ ] Compila.

---

## Process 4 — Actualización (POST con MERGE)

**Objetivo:** actualizar la información adicional de una comuna.

### Endpoint
- `POST /api/regions/{regionId:int}/communes` con cuerpo `UpdateCommuneRequest`.

### Flujo
1. Validar `ModelState` (DataAnnotations).
2. Construir XML con `XmlAdditionalInformation.ToXml`.
3. `await _communeRepository.UpdateAdditionalInformationAsync(regionId, request.IdComuna, xml)`.
4. `true` → `200 OK`; `false` → `404` (comuna inexistente o no pertenece a la región).

### Criterios
- El `MERGE` sigue en el SP; la API solo invoca el repo.
- No exponer detalles de SQL.

### Checklist
- [ ] Actualización correcta.
- [ ] 404 si no aplica.
- [ ] Compila.

---

## Process 5 — Validaciones

**Objetivo:** rechazar entradas inválidas antes de tocar datos.

### Criterios (DataAnnotations)
- `UpdateCommuneRequest`: `[Range(1, int.MaxValue)] IdComuna`, `[Range(0, ...)] Superficie`, `[Range(0, ...)] Poblacion`, `[Range(0, ...)] Densidad`.
- `regionId`/`communeId` de ruta: `[Range(1, int.MaxValue)]`.
- `ModelState` inválido → `400 Bad Request` con `ValidationProblemDetails`.

### Checklist
- [ ] Validaciones activas.
- [ ] 400 con detalles.

---

## Process 6 — Manejo centralizado de excepciones

**Objetivo:** respuestas controladas y logging.

### Archivo
- `Middleware/ExceptionHandlingMiddleware.cs`:
  - `ArgumentException`/`ArgumentOutOfRangeException` → `400`.
  - `DataAccessException` → `503` si `IsTimeout`/`IsConnectionError`, si no `500`.
  - Cualquier otra → `500`.
  - Mensaje genérico al cliente; detalle real en `ILogger`.

### Registro
- `app.UseMiddleware<ExceptionHandlingMiddleware>()` en `Program.cs`.

### Checklist
- [ ] Errores mapeados.
- [ ] No se filtran detalles internos.
- [ ] Compila.

---

## Process 7 — Logging

**Objetivo:** trazabilidad.

- Inyectar `ILogger<T>` en controladores/middleware.
- `Information` por request relevante; `Warning` para 404; `Error` para 500/503.

### Checklist
- [ ] Logs por operación.
- [ ] Sin datos sensibles.

---

## Process 8 — Revisión final

- [ ] Solo JSON (request/response).
- [ ] Consume `Regions.Data` por DI (no SQL directo).
- [ ] Endpoints y códigos HTTP correctos.
- [ ] Validaciones y middleware activos.
- [ ] Logging presente.
- [ ] Swagger/OpenAPI disponible.
- [ ] Compila y arranca.

---

## 5. Decisiones confirmadas

1. **Controlador**: `RegionsController` único con todas las rutas `/api/regions...`.
2. **Validación**: DataAnnotations (`[Range]`, `[Required]`).
3. **Swagger/OpenAPI**: solo en Development.
4. **CORS**: no se habilita (MVC consume la API server-side).

## 6. Referencias

- `TECHNICAL_ANALYSIS.md` — análisis y reglas.
- `Regions.Data/Docs/TECHNICAL_IMPLEMENTATION.md` — plan de la capa de datos.