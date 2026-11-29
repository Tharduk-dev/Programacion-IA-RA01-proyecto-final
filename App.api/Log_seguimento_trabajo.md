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

En Program.cs de App.consola hemos implementado el conector con la autenticación de la API:
- Hemos creado un AuthService que implementa un async Login que devuelve un componente session
  - AuthService se construye recibiendo un HttpClient inyectado desde el builder 
  - La autenticación hace a través del método LoginAsync(nombre,password)
  - Controla las excepciones Http
  - Devuelve nulo o el objeto session que se comprueba a través del pattern matching en el return
- Hemos creado la clase Session para recibir el token, su fecha de expiración y una propiedad calculada que devuelve si la autenticación ha caducado o no

Se ha creado una clase libreria Contracts para almacenar los DTOs y los Endpoints de forma que todas las aplicaciones puedan consumir sus datos sin dependencias cruzadas
- Se han movido los records LoginRequest y LoginResponse actualizando las llamadas y el namespace de ambos
- Se ha creado un ApiRoutes con las constantes de los contratos API
- Se ha actualizado el controlador AuthController y HealthController para que usen las nuevas constantes

Se procede a gestionar el JWT mediante ``DelegatingHandler`` y un almacén de sesión integrado con DI
- Se ha creado el Singleton SessionStore
  - Implementa Volatile que ayuda a garantizar que las lecturas y escrituras de la referencia se observen correctamente entre hilos. 
  - Implementa pattern matching que comprueba simultaneamente que exista y que no haya caducado
- Se registra el Singleton y se usa para guardar la session tras la autenticación correcta
- Se implementa ProtectedApiClient como otra configuración de HttpClient al que se le inyecta en el DelegatingHandler JwtAuthHandler Para usar la autenticación en las llamadas a la API



## 2.Creacion de repositorios para uso de memoria y para uso de base de datos por parte de la API y el MCP Server
- Vamos a crear un repositorio para que sea compartido por la API y el MCP Server.
- El rpositorio va a poder usar memoria o base de datos, según la configuración que se le indique.
- Podrá cambiar el uso en caliente, ademas el uso quedará guardado en como variable de configuración.
### Repositorio
- Nuestro Dataset van a ser los galardonados al premio nobel, que vamos a modelar en la clase Nobels.cs
- Hemos añadido la clase usuario para el control de usuarios, esta no ira a memoria, será gestionada siempre desde la BBDD, tendrá su propio controlador.
- Hemos creado la interfaz ``INobelsRepository`` Con el propósito de definir los métdos una sola vez, Usando ``OPEN/CLOSE`` así podemos implementar las metodologías para cada uno de los sistemas que usamos BBDD o Memoria.
- Hemos creado los repositorios ``NobelsMemoryRepository`` y ``NobelsDataBaseRepository`` para implementar las llamadas a la memoria y a la base de datos respectivamente.
- Para la creación de ``NobelsMemoryRepository`` hemos usado la propiedad reflection que nos permite obtener las propiedades de un objeto propio en ejecución, De esta forma acompañamos a code first haciendo NobelsMemoryRepository no trabaje con propiedades fijas.
- Se han creado con metodologia ``DAO`` métodos para el guardado y recuperación de datos entre la BBDD y MEMORIA, De todas formas también se han generado los métodos usando EF core, Dejando en evidencia la facilidad que aporta el método DAO.
- Unicamente se ha usado ``using`` definiendo el abito de uso en las funciones DAO como ejemplo, en el resto se ha usado solo declarando ``using`` que usa el ámbito de la estructura donde se invoca.
- Hemos usado el método ``CODE FIRST`` por el cual sincronizamos las tablas de una BBDD con un modelo especifico. De esta manera hemos generado la tabla Nobels a partir del modelo, u una segunda actualización que genera la tabla usuario a partir del modelo Usuario.
- Para su funcionamiento se ha creado ``DataController`` que hace uso de la interfaz ``INobelsRepository`` para el manejo de datos. La interfaz se encarga de trabajar con un modo u otro.
- Hemos añadido StorageChangeHandler que ereda IHostedService para controlar el cambio de tipo de alamcenamiento cuando se escriba en la configuración.
- Hemos añadido StorageTransitionLock para crear un singleton que controle que ningun DataController pueda acceder a los datos mientras se esta cambiando de alamcenamiento.
- 

## 3. MCP Cliente y Servidor
