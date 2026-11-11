# Seguimiento

## 1. Creación de App y API
Hemos creado en el proyecto dos aplicaciones independientes, una para consola y otra para la API.
### API
En la api hemos añadido:
- la carpeta Controllers
- la carpeta Models
- en Models hemos generado LoginRequest.cs para gestionar username y password
- en Controllers hemos creado AuthController (HealthController ha sido para verificar que la API es accesible y va ok)
- Dentro de AuthController hemos añadido el using de nuestro modelo LoginRequest para que lo identificara
- Hemos añadido dos **Atributos de clase** [ApiController] y [Route("auth")]
- Hemos añadido un **Atributo de método** [HttpPost] al método Login
- El método Login recibe una variable tipo LoginRequest y le hemos indicado el atributo [FromBody]
- Instalamos JWT con ```Microsoft.AspNetCore.Authentication.JwtBearer``` en versión 10.0.14 por estar usando .NET 10
- Iniciamos la configuración siguiendo el patrón OPTIONS con appsettings.json
  - Issuer	Identifica al emisor del JWT, en nuestro caso nuestro servicio de autenticación. 
  - Audience	Identifica a qué servicio va destinado el token: nuestra API. 
  - ExpirationMinutes	Establece una duración de 30 minutos para la sesión.
- Utilizamos **User Secrets**
    - ```dotnet user-secrets init --project App.api```
    - ```dotnet user-secrets set "Jwt:SigningKey" "$(openssl rand -base64 32)" --project App.api```
- Revisamos que el *.csproj contienen la nueva propiedad <UserSecretsId>

En Program.cs de App.api Implementamos el patron OPTIONS para la configuración de JWT:
Esto lo vamos a hacer utilizando las interfaces IOptions<T> y IValidateOptions<T> que incluye ASP.NET Core.
- Creamos la clase validador JwtConfigurationValidator que implementa IValidateOptions<T> y que incluye, de forma obligatoria el método ValidateOptionsResult Validate(...)
- Lo registramos en el contenedor como Singleton
- Creamos JwtConfiguration con nuestras variables de configuración
- Incluimos en el contenedor de dependencias la clase JwtConfiguration indicando que es Options con AddOptions
- Por último cerramos la invocación con .ValidateOnStart() para obligar al arranque a revisar nuestras options
- Implementamos JwtServices
  - Su constructor admite las options que acabamos de validar
  - Su función GenerateToken devuelve un **record** JwtTokenResult con el datetime de la expiración y el token cifrado
- Registramos el servicio en el contenedor de dependencias 
  - ``builder.Services.AddScoped<JwtTokenService>();``
- Actualizamos el AuthController añadiendo el constructor que inyecte el servicio JwtTokenService
- Implementamos la respuesta con el Token en el Login



