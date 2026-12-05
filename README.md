# Gestión de Universidades — ASP.NET Core con Arquitectura Hexagonal

Backend web del **Ejercicio 2 (Universidad)** de la asignatura **Desarrollo Web — Unidad 4**,
Universidad de Cartagena.

API REST en **ASP.NET Core 10 (C#)** con arquitectura hexagonal, gestión de usuarios, autenticación
con **JWT**, autorización por roles y CRUD de universidades con persistencia en **PostgreSQL**
(Supabase), desplegada en **Render** con Docker.

| Recurso | Enlace |
|---|---|
| Backend desplegado | https://universities-management-aspnet-hexagonal.onrender.com |
| Swagger / OpenAPI | https://universities-management-aspnet-hexagonal.onrender.com/swagger |
| Especificación OpenAPI (JSON) | https://universities-management-aspnet-hexagonal.onrender.com/swagger/v1/swagger.json |
| Colección Postman | [`postman/universities-management-aspnet.postman_collection.json`](postman/universities-management-aspnet.postman_collection.json) |

> El plan gratuito de Render "duerme" el servicio tras un rato sin uso: la primera petición puede
> tardar cerca de un minuto. Si no responde, espera y vuelve a intentar.

---

## 1. Entidad del caso: Universidad

| Atributo (JSON) | Regla del dominio | Value object |
|---|---|---|
| `nombre` | Obligatorio, 3 a 100 caracteres, **único** (sin distinguir mayúsculas) | `UniversityName` |
| `categoria` | `PUBLICA` o `PRIVADA` (acepta "Pública", "privada") | `UniversityCategory` |
| `web` | URL absoluta `http`/`https` con dominio | `WebsiteUrl` |
| `rector` | Obligatorio, 3 a 100 caracteres | `RectorName` |
| `email` | Formato `usuario@dominio.tld`, se guarda en minúsculas | `EmailAddress` |
| `acceso` | `EXAMEN_ADMISION`, `ICFES` o `INGRESO_DIRECTO` (acepta "examen de admisión", "Saber 11") | `UniversityAccess` |
| `telefono` | 10 dígitos (acepta espacios y guiones al escribirlo) | `PhoneNumber` |
| `ciudad` | Obligatoria, 3 a 100 caracteres | `CityName` |
| `numeroCarreras` | Entero entre 0 y 1000 | `CareersCount` |
| `numSedes` | Entero entre 0 y 200 | `CampusesCount` |

Regla entre campos: **una universidad que ofrece carreras debe tener al menos una sede**.

**Relación:** cada universidad guarda `creadoPor`, el id del usuario ADMIN que la registró
(llave foránea a `users`, `ON DELETE SET NULL`).

El **Usuario** (id, clave, nombre, rol) se completa con `email` (para iniciar sesión) y `estado`
(`ACTIVE`, `INACTIVE`, `BLOCKED`). La clave exige 8 a 72 caracteres con al menos una letra y un
número, se guarda como **hash BCrypt** y nunca aparece en las respuestas.

## 2. Roles y permisos

| Operación | ADMIN | REVIEWER | MEMBER | Sin token |
|---|:-:|:-:|:-:|:-:|
| `POST /auth/login`, `POST /auth/register` | ✅ | ✅ | ✅ | ✅ |
| Listar y consultar universidades | ✅ | ✅ | ✅ | ❌ 401 |
| Crear, modificar, eliminar universidades | ✅ | ❌ 403 | ❌ 403 | ❌ 401 |
| Listar usuarios | ✅ | ✅ | ❌ 403 | ❌ 401 |
| Consultar un usuario | ✅ | ✅ | solo a sí mismo | ❌ 401 |
| Crear usuarios con rol | ✅ | ❌ 403 | ❌ 403 | ❌ 401 |
| Editar nombre, correo y clave | ✅ | solo a sí mismo | solo a sí mismo | ❌ 401 |
| Cambiar rol o estado | ✅ (no el propio) | ❌ 403 | ❌ 403 | ❌ 401 |
| Eliminar usuarios | ✅ (no a sí mismo) | ❌ 403 | ❌ 403 | ❌ 401 |

El registro público siempre crea cuentas **MEMBER**: nadie puede asignarse ADMIN por su cuenta.
Solo las cuentas `ACTIVE` pueden iniciar sesión.

Los permisos se aplican en dos lugares:

1. **Punto de entrada:** atributos `[Authorize]`, `[Authorize(Roles = "ADMIN")]` y la política
   `AdminOrReviewer` en los controladores. El JWT se valida en
   [`JwtAuthenticationSetup`](src/UniversitiesManagement.Api/EntryPoints/Rest/Security/JwtAuthenticationSetup.cs).
2. **Dominio:** [`AccessPolicy`](src/UniversitiesManagement.Domain/Policies/AccessPolicy.cs) revisa
   las reglas que dependen de a quién afecta la operación (un MEMBER solo edita su cuenta, un ADMIN
   no se elimina a sí mismo). Los servicios la llaman antes de tocar la base de datos.

## 3. Endpoints (v1)

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| POST | `/api/v1/auth/login` | Inicia sesión y devuelve el JWT | 200, 401 |
| POST | `/api/v1/auth/register` | Registro público (MEMBER) | 201, 400, 409 |
| GET | `/api/v1/auth/me` | Usuario dueño del token | 200, 401 |
| GET | `/api/v1/users` | Listar usuarios | 200, 401, 403 |
| GET | `/api/v1/users/{id}` | Consultar usuario | 200, 401, 403, 404 |
| POST | `/api/v1/users` | Crear usuario con rol | 201, 400, 401, 403, 409 |
| PUT | `/api/v1/users/{id}` | Actualizar usuario | 200, 400, 401, 403, 404, 409 |
| DELETE | `/api/v1/users/{id}` | Eliminar usuario | 204, 401, 403, 404 |
| GET | `/api/v1/universities?ciudad=&categoria=` | Listar universidades con filtros opcionales | 200, 400, 401 |
| GET | `/api/v1/universities/{id}` | Consultar universidad | 200, 401, 404 |
| POST | `/api/v1/universities` | Crear universidad | 201, 400, 401, 403, 409 |
| PUT | `/api/v1/universities/{id}` | Actualizar universidad | 200, 400, 401, 403, 404, 409 |
| DELETE | `/api/v1/universities/{id}` | Eliminar universidad | 204, 401, 403, 404 |

Ejemplo de cuerpo para crear o actualizar una universidad:

```json
{
  "nombre": "Universidad Tecnologica de Bolivar",
  "categoria": "PRIVADA",
  "web": "https://www.utb.edu.co",
  "rector": "Alberto Roa Varelo",
  "email": "rectoria@utb.edu.co",
  "acceso": "EXAMEN_ADMISION",
  "telefono": "6056535200",
  "ciudad": "Cartagena",
  "numeroCarreras": 30,
  "numSedes": 2
}
```

Todos los errores tienen el mismo formato:

```json
{ "status": 400, "error": "INVALID_VALUE", "mensaje": "El campo 'telefono' no tiene un formato válido: 10 dígitos numéricos.",
  "campo": "telefono", "ruta": "/api/v1/universities", "fecha": "2026-12-05T00:04:36Z" }
```

### Cómo enviar el JWT

1. `POST /api/v1/auth/login` con `{ "email": "...", "clave": "..." }`.
2. Copia `accessToken` de la respuesta (dura 60 minutos).
3. Envía en cada petición protegida el header `Authorization: Bearer <accessToken>`.
   En Swagger: botón **Authorize** → pega solo el token. En Postman: el login lo guarda solo en
   la variable `token`.

## 4. Arquitectura hexagonal

Un controlador llama a un **caso de uso** (puerto de entrada). El servicio que lo implementa trabaja
con el **dominio** y usa **puertos de salida** para guardar y consultar. Los **adaptadores**
implementan esos puertos con la tecnología elegida. Cada capa es un proyecto, así el compilador
impide que el dominio dependa del framework o de la base de datos.

```
Api (EntryPoints) ──► Application ──► Domain ◄── Infrastructure (adaptadores de salida)
        │                                ▲                 │
        └──────────── Common ◄───────────┴─────────────────┘
```

```
src/
├── UniversitiesManagement.Common/            # Helpers compartidos (TextNormalizer)
├── UniversitiesManagement.Domain/            # Reglas del caso, sin frameworks
│   ├── Constants/      UniversityConstants, UserConstants
│   ├── Enums/          UniversityCategory, UniversityAccess, UserRole, UserStatus, EnumParser
│   ├── Exceptions/     DomainException, InvalidValueException, *NotFound, *AlreadyExists, Forbidden...
│   ├── ValueObjects/   UniversityName, WebsiteUrl, PhoneNumber, EmailAddress, PlainPassword, ...
│   ├── Models/         University, UniversityData, User, Actor
│   ├── Policies/       AccessPolicy
│   └── Ports/Out/      IUniversityRepositoryPort, IUserRepositoryPort, IPasswordHasherPort,
│                       ITokenGeneratorPort, IClockPort
├── UniversitiesManagement.Application/
│   ├── Dtos/           Commands, Queries, Request, Response
│   ├── Mappers/        UniversityApplicationMapper, UserApplicationMapper
│   ├── Ports/In/       ICreateUniversityUseCase, IListUniversitiesUseCase, ILoginUseCase, ...
│   └── Services/       CreateUniversityService, UpdateUserService, LoginService, ...
├── UniversitiesManagement.Infrastructure/    # Adaptadores de salida
│   └── Adapters/Out/
│       ├── Persistence/PostgreSql/  Config (DbContext, opciones), Dtos (filas), Mappers,
│       │                            Adapters (UniversityPostgreSqlAdapter, UserPostgreSqlAdapter),
│       │                            Schema (schema.sql), Seed (DatabaseInitializer)
│       ├── Security/                BCryptPasswordHasherAdapter, Jwt/JwtTokenGeneratorAdapter
│       └── Clock/                   SystemClockAdapter
└── UniversitiesManagement.Api/               # Puntos de entrada
    ├── Config/SwaggerSetup.cs
    ├── EntryPoints/Rest/Errors/     GlobalExceptionHandler, ApiErrorResponse
    ├── EntryPoints/Rest/Security/   JwtAuthenticationSetup, AuthPolicies, ClaimsPrincipalExtensions
    └── EntryPoints/Rest/V1/         Controllers, Dtos/Request, Dtos/Response, Mappers
tests/UniversitiesManagement.Tests/   # Pruebas unitarias y de integración HTTP
```

### Recorrido de una operación: crear universidad

1. `UniversitiesController.Create` recibe `UniversityRequest`; `[Authorize(Roles = "ADMIN")]` ya
   validó el JWT y el rol.
2. `UniversityRestMapper` lo convierte en `CreateUniversityCommand`; `User.ToActor()` toma id y rol
   del token.
3. `CreateUniversityService` (implementa `ICreateUniversityUseCase`) llama a
   `AccessPolicy.EnsureCanManageUniversities`, crea los value objects (que validan cada campo),
   verifica el nombre único con `IUniversityRepositoryPort.FindByNameAsync` y construye
   `University.Create`.
4. `UniversityPostgreSqlAdapter.SaveAsync` mapea a `UniversityEntity` y guarda con EF Core.
5. Si algo falla, `GlobalExceptionHandler` traduce la excepción del dominio a 400/403/404/409.

## 5. Ejecutar en local

Requisitos: .NET SDK 10 y Docker.

```powershell
docker compose up --build
```

Abre http://localhost:8080/swagger. Administrador local: `admin.local@example.com` / `LocalAdmin123`
(solo para el equipo local; se cambian con `ADMIN_EMAIL` y `ADMIN_PASSWORD`).

Sin Docker para la API (con un PostgreSQL propio):

```powershell
$env:DB_HOST="localhost"; $env:DB_PORT="5432"; $env:DB_NAME="postgres"; $env:DB_USERNAME="postgres"; $env:DB_PASSWORD="<clave>"; $env:DB_SSL_MODE="Disable"
$env:JWT_SECRET="<minimo 32 caracteres>"; $env:ADMIN_EMAIL="<correo>"; $env:ADMIN_PASSWORD="<clave>"
dotnet run --project src/UniversitiesManagement.Api
```

### Variables de entorno

| Variable | Uso | Ejemplo |
|---|---|---|
| `DB_HOST`, `DB_PORT`, `DB_NAME` | Servidor PostgreSQL | `aws-1-us-east-1.pooler.supabase.com`, `5432`, `postgres` |
| `DB_USERNAME`, `DB_PASSWORD` | Credenciales de la base | — |
| `DB_SSL_MODE` | `Require` en Supabase, `Disable` en local | `Require` |
| `DB_SCHEMA` | Esquema propio de esta API | `universidades_aspnet` |
| `JWT_SECRET` | Clave HMAC del JWT (mínimo 32 caracteres) | — |
| `JWT_EXPIRATION_MINUTES` | Vigencia del token | `60` |
| `ADMIN_NAME`, `ADMIN_EMAIL`, `ADMIN_PASSWORD` | Administrador de prueba que se crea al arrancar si no existe | — |
| `SEED_SAMPLE_UNIVERSITIES` | `false` para no cargar las 3 universidades de ejemplo | `true` |

Al arrancar, la API ejecuta [`schema.sql`](src/UniversitiesManagement.Infrastructure/Adapters/Out/Persistence/PostgreSql/Schema/schema.sql)
(idempotente), crea el administrador de prueba y carga tres universidades de ejemplo. **Ninguna
credencial real está en el repositorio.**

## 6. Despliegue (Render + Supabase)

1. En Supabase, copia los datos del **Session pooler** (host, usuario `postgres.<id>`, clave).
2. En Render: **New → Blueprint**, elige este repositorio. Render lee [`render.yaml`](render.yaml),
   construye el [`Dockerfile`](Dockerfile) y pide los valores marcados como `sync: false`
   (`DB_HOST`, `DB_USERNAME`, `DB_PASSWORD`, `ADMIN_NAME`, `ADMIN_EMAIL`, `ADMIN_PASSWORD`).
   `JWT_SECRET` lo genera Render.
3. Cuando el despliegue termine, abre `/health` (`{"status":"UP"}`) y `/swagger`.

GitHub Actions ([`ci.yml`](.github/workflows/ci.yml)) compila, ejecuta las pruebas y construye la
imagen Docker en cada push a `main` y en cada pull request.

## 7. Pruebas

```powershell
dotnet test
```

Resultado esperado: **58 de 58 aprobadas**.

- **Dominio:** value objects, `EnumParser` y `AccessPolicy`.
- **Aplicación:** servicios con repositorios en memoria (nombre único, carreras sin sedes,
  permisos, login, cuentas bloqueadas, cambio de clave).
- **Infraestructura:** hash BCrypt.
- **Integración HTTP:** `WebApplicationFactory` levanta la API completa con JWT real y cambia solo el
  adaptador de persistencia por uno en memoria: 401 sin token, 403 por rol, CRUD completo, formato
  de errores y especificación Swagger.

### Postman

1. Importa [`postman/universities-management-aspnet.postman_collection.json`](postman/universities-management-aspnet.postman_collection.json)
   y, si quieres, el entorno [`render`](postman/render.postman_environment.json) o
   [`local`](postman/local.postman_environment.json).
2. En **Variables** (de la colección o del entorno) define `baseUrl`, `adminEmail` y `adminPassword`.
3. Ejecuta las carpetas en orden: **1. Autenticación** guarda el token en `token`; la carpeta
   **4. Permisos (MEMBER)** muestra las operaciones rechazadas con 403.

## 8. Historial de desarrollo

Cada avance se hizo en una rama y entró a `main` por pull request con merge commit:

| Rama | Contenido |
|---|---|
| `chore/estructura-solucion` | Solución .NET con un proyecto por capa |
| `feat/dominio-universidad` | Common, constantes, excepciones, enums, value objects, modelos, política de acceso y puertos de salida |
| `feat/aplicacion-casos-uso` | Commands, queries, request, response, mappers, puertos de entrada y servicios |
| `feat/seguridad-jwt` | Hash BCrypt y emisión de JWT |
| `feat/persistencia-postgresql` | Esquema, EF Core, adaptadores PostgreSQL y carga inicial |
| `feat/api-rest-v1` | Controladores v1, DTO REST, validación de JWT, errores y Swagger |
| `test/pruebas` | Pruebas unitarias y de integración |
| `chore/despliegue-render` | Docker, Render, GitHub Actions y Postman |
| `docs/readme` | Esta documentación |

---

**Estudiante:** José Luis Arteta Buelvas — **Código:** 7502523005 — Desarrollo de Software Web, cuarto semestre.
