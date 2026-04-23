# HabitFlow API

API REST para gestión de hábitos diarios y semanales con seguimiento de cumplimiento. Proyecto de portfolio desarrollado con ASP.NET Core y .NET 10.

## Tecnologías

- .NET 10 · ASP.NET Core Web API
- Entity Framework Core 10 + PostgreSQL
- Docker para base de datos
- JWT Authentication + BCrypt
- FluentValidation
- Serilog (logging en consola y fichero)
- Memory Cache
- Swagger / OpenAPI
- xUnit + Moq + FluentAssertions

## Flujo de Peticiones

Swagger → Controller → Service → Repository → PostgreSQL
                     ↑
              Validator (antes de llegar al service)
                     ↑
              Middleware (envuelve todo, captura errores)

## Caso de uso

Aplicación para que los usuarios registren sus hábitos (meditar, ejercitarse, leer...) y marquen su cumplimiento diario. Permite llevar un historial de rachas y estadísticas de cumplimiento.

## Estructura del proyecto

```
HabitFlow/
├── HabitFlow.API/
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Middleware/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   └── Validators/
└── HabitFlow.Tests/
```

## Cómo ejecutar

### Requisitos
- .NET 10 SDK
- Docker Desktop

### Pasos

1. Clona el repositorio:
```bash
   git clone https://github.com/tu-usuario/habitflow-api.git
   cd habitflow-api
```

2. Levanta PostgreSQL con Docker:
```bash
   docker run --name habitflow-postgres -e POSTGRES_PASSWORD=habitflow123 -e POSTGRES_DB=HabitFlowDb -p 5432:5432 -v habitflow-data:/var/lib/postgresql/data -d postgres:16
```

3. Aplica las migraciones:
```bash
   cd HabitFlow.API
   dotnet ef database update
```

4. Arranca la API:
```bash
   dotnet run
```

5. Abre Swagger en `http://localhost:5241/swagger`

## Endpoints principales

| Método | Endpoint | Auth | Descripción |
|--------|----------|------|-------------|
| POST | `/api/auth/register` | ❌ | Registrar usuario |
| POST | `/api/auth/login` | ❌ | Login, devuelve JWT |
| GET | `/api/habits` | ✅ | Listar hábitos con filtros y paginación |
| POST | `/api/habits` | ✅ | Crear hábito |
| PUT | `/api/habits/{id}` | ✅ | Editar hábito |
| DELETE | `/api/habits/{id}` | ✅ | Eliminar hábito |
| POST | `/api/habits/{id}/logs` | ✅ | Registrar cumplimiento |
| GET | `/api/habits/{id}/logs` | ✅ | Ver historial de cumplimiento |

## Ejemplos de uso

### Registro
```json
POST /api/auth/register
{
  "username": "juandev",
  "email": "juan@habitflow.com",
  "password": "Password123!"
}
```

### Login
```json
POST /api/auth/login
{
  "email": "juan@habitflow.com",
  "password": "Password123!"
}
```

### Crear hábito
```json
POST /api/habits
Authorization: Bearer {token}
{
  "name": "Meditar",
  "description": "10 minutos al día",
  "frequency": "Daily"
}
```

### Listar hábitos con filtros
```
GET /api/habits?frequency=Daily&isActive=true&page=1&pageSize=10&sortBy=name&ascending=true
Authorization: Bearer {token}
```

### Registrar cumplimiento
```json
POST /api/habits/1/logs
Authorization: Bearer {token}
{
  "notes": "Me he sentido muy bien hoy"
}
```

## Decisiones de diseño

- **Arquitectura en capas** Controllers → Services → Repositories, sin sobreingeniería pero con separación clara de responsabilidades
- **PostgreSQL con Docker** para facilitar la configuración en cualquier máquina sin instalaciones complejas
- **Memory Cache** en listados de hábitos para reducir consultas repetidas a base de datos 
- **JWT con roles** preparado para extender permisos de Admin sin cambiar la arquitectura
- **FluentValidation** mantiene las validaciones separadas de los DTOs para mayor limpieza
- **Serilog** con escritura en consola y fichero rotativo diario

## Tests

```bash
cd HabitFlow.Tests
dotnet test
```

4 tests unitarios sobre `HabitService` cubriendo creación, obtención, eliminación y paginación.