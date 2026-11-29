
namespace App.Models.Models;

public class NobelsPagedResult
{
    public List<Nobels> Items { get; set; } = [];
    public int TotalRecords { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
