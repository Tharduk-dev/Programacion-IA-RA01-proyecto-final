namespace App.Repositorio.Infrastructure;

public class StorageTransitionLock
{
    public object SyncRoot { get; } = new();
}