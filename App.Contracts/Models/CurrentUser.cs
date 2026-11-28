namespace App.Models.Models;

public class CurrentUser
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string StorageType { get; set; } = string.Empty;
}