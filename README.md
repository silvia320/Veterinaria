# Veterinaria

Sistema  API .NET 10 por capas con autenticacion Bearer (JWT) y
front Angular con Angular Material. 
## 1. Requisitos
.NET 10 SDK, Node 18.19+ o 20, PostgreSQL instalado y en ejecucion. La base de datos se crea sola al arrancar la API.

## 2. Configuracion (variables de entorno)
Cambia `DB_PASSWORD` por la clave de tu PostgreSQL.

| Variable | Uso |
|---|---|
| DB_HOST, DB_PORT, DB_NAME, DB_USER, DB_PASSWORD | conexion a PostgreSQL |
| ASPNETCORE_URLS | URL de la API (http://localhost:5080) |
| JWT_KEY, JWT_ISSUER, JWT_AUDIENCE, JWT_MINUTES | firma y vigencia del token |
| AUTH_USER, AUTH_PASSWORD | usuario del login |
| CORS_ORIGINS | origenes del front permitidos (http://localhost:4200) |

La URL de la API que usa el front esta en `Frontend/src/environments/environment.ts`.

## 3. Ejecucion

    cd src\Veterinaria
    dotnet run

API y Swagger: http://localhost:5080/swagger

    cd Frontend
    npm install
    npm start

Front: http://localhost:4200

## 4. Seguridad

1. El front envia usuario y clave a `POST api/auth/login`.
2. `AuthService` valida con `ICredentialValidator` (`EnvCredentialValidator` compara con AUTH_USER y AUTH_PASSWORD).
3. `ITokenService` (`JwtTokenService`) firma un JWT con JWT_KEY y lo devuelve junto con su vencimiento.
4. El front guarda el token (`TokenStorageService`); `AuthInterceptor` lo agrega como `Authorization: Bearer <token>` a cada llamada a la API.
5. Los controladores de cada tabla tienen `[Authorize]`: sin token valido responden 401 y el interceptor lleva al login.
6. En Swagger: ejecuta `login`, copia el token y pegalo en el boton Authorize.

Para usuarios en base de datos se crea otra implementacion de `ICredentialValidator` y se cambia su registro en `Infrastructure/DependencyInjection.cs`.

