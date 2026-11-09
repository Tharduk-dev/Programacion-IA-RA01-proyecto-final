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

En Program.cs de App.api incluimos el código que rescata y valida las variables del JWT
- Invocamos ```var jwtConfig = builder.Configuration.GetSection("Jwt");```
  - Todas las variables se instancian y se validan
  - Incluimos el secret aunque no esté en el appsettings.json
  - Validamos y lanzamos excepciones en caso de errores _(Fail Fast)_
  - Creamos ``SymmetricSecurityKey``
- Decidimos usar HMAC-SHA256 (HS256)
  >Este algoritmo utiliza una misma clave secreta para firmar y verificar la firma. Es adecuado para nuestro ejercicio, donde la API emitirá y validará sus propios tokens.
  
