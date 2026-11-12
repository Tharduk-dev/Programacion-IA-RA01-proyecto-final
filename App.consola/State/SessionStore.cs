using App.consola.Services;

namespace App.consola.State;

public class SessionStore
{
    private Session? _session;

    // Utilizamos Volatile.Write para publicar la nueva referencia
    // de sesión con garantías de visibilidad entre hilos.
    // Así evitamos depender de una lectura/escritura ordinaria
    // cuando varios hilos acceden al almacén simultáneamente.
    public void SetSession(Session newSession)
    {
        Volatile.Write(ref _session, newSession);
    }

    // Volatile.Read permite obtener la referencia de sesión
    // con garantías de visibilidad y orden de memoria.
    // Guardamos el resultado en una variable local para comprobar
    // y devolver la misma sesión, aunque otro hilo la sustituya.
    public Session? GetSession()
    {
        var session = Volatile.Read(ref _session);
        return session is { IsAuthenticated: true } ? session : null;
    }

    // Publicamos null mediante Volatile.Write para que los demás
    // hilos puedan observar la eliminación de la sesión.
    public void ClearSession()
    {
        Volatile.Write(ref _session, null);
    }
}

/*
Una precisión: 
Volatile no equivale a un lock ni convierte una secuencia de operaciones en una transacción atómica. 
En nuestro caso es suficiente porque publicamos una referencia a una sesión que tratamos como inmutable.
*/