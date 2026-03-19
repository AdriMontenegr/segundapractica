# CitizenRegistryApi

## Descripción

CitizenRegistryApi es una Web API desarrollada en ASP.NET Core que permite gestionar ciudadanos mediante operaciones CRUD.  
El sistema incluye persistencia en archivo CSV, integración con una API externa, asignación automática de datos y documentación mediante Swagger.


## Funcionalidades

- Crear ciudadanos
- Actualizar ciudadanos
- Eliminar ciudadanos
- Obtener todos los ciudadanos
- Obtener ciudadano por CI
- Asignación aleatoria de grupo sanguíneo
- Asignación de un objeto aleatorio desde API externa como "PersonalAsset"
- Persistencia de datos en archivo CSV
- Documentación y pruebas mediante Swagger
- Logging de operaciones y errores


## Tecnologías utilizadas

- .NET 8 / .NET 9
- ASP.NET Core Web API
- Swagger (Swashbuckle)
- C#
- Archivo CSV como almacenamiento
- API externa: https://api.restful-api.dev/objects


## Estructura del proyecto

```
CitizenRegistryApi
│
├── Controllers
├── DTOs
├── Models
├── Services
├── Repositories
├── Program.cs
├── appsettings.json
└── citizens.csv
```


## Endpoints

### Obtener todos los ciudadanos
GET `/api/Citizen`


### Obtener ciudadano por CI
GET `/api/Citizen/{ci}`


### Crear ciudadano
POST `/api/Citizen`

Ejemplo:
```json
{
  "firstName": "Alba",
  "lastName": "Montenegro",
  "ci": "123456"
}
```


### Actualizar ciudadano
PUT `/api/Citizen/{ci}`

```json
{
  "firstName": "Alba Maria",
  "lastName": "Montenegro Angulo"
}
```


### Eliminar ciudadano
DELETE `/api/Citizen/{ci}`


## Ejecución del proyecto

### Compilar
```bash
dotnet build
```

### Ejecutar
```bash
dotnet run
```

### Acceder a Swagger
```
http://localhost:5189/swagger
```


## Persistencia de datos

Los datos se almacenan en un archivo CSV llamado:

```
citizens.csv
```

Cada registro contiene:

```
FirstName,LastName,CI,BloodGroup,PersonalAsset
```


## Reglas de negocio

- El campo `CI` es único
- El `BloodGroup` se asigna automáticamente de forma aleatoria
- El `PersonalAsset` se obtiene desde una API externa
- En la actualización (PUT) solo se modifican:
  - FirstName
  - LastName
- No se permite modificar:
  - CI
  - BloodGroup
  - PersonalAsset


## Logging

El sistema registra:

- Creación de ciudadanos
- Actualización de ciudadanos
- Eliminación de ciudadanos
- Llamadas a la API externa
- Errores de lectura/escritura del archivo CSV


## Configuración

La configuración se maneja en `appsettings.json`:

```json
{
  "ExternalApi": {
    "Url": "https://api.restful-api.dev/objects"
  },
  "CitizenFilePath": "citizens.csv"
}
```


## Git Flow

Se utilizaron las siguientes ramas:

- main
- develop
- P2-001

Flujo:

1. Desarrollo en `P2-001`
2. Merge a `develop`
3. Merge a `main`

Commits con prefijo:
```
P2-001
```

## 12 Factor App

### 1. Codebase
El proyecto está gestionado en un único repositorio Git.

### 2. Dependencies
Las dependencias se gestionan mediante NuGet y el archivo `.csproj`.

### 3. Config
La configuración está separada del código usando `appsettings.json`.

### 4. Backing Services
La API externa se trata como un recurso independiente.

### 5. Build, Release, Run
Se utilizan comandos estándar:
- dotnet build
- dotnet run

### 6. Processes
La aplicación es stateless y usa archivo CSV para persistencia.

### 7. Port Binding
La API se expone mediante HTTP.

### 8. Concurrency
Puede escalar ejecutando múltiples instancias.

### 9. Disposability
La aplicación inicia y se detiene rápidamente.

### 10. Dev/Prod Parity
Mismo entorno base para desarrollo y producción.

### 11. Logs
Los logs se manejan mediante ILogger como flujo de eventos.

### 12. Admin Processes
Procesos administrativos pueden ejecutarse de forma independiente.

---

## Autor

Adriana Isaura Montenegro Angulo