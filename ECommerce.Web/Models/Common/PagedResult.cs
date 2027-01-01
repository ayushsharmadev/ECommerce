using System.Text.Json.Serialization;

namespace ECommerce.Web.Models.Common;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = [];

    public int TotalCount { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    [JsonPropertyName("page")]
    public int Page
    {
        get => PageNumber;
        set => PageNumber = value;
    }

    [JsonIgnore]
    public int TotalPages =>
        PageSize > 0
            ? (int)Math.Ceiling((double)TotalCount / PageSize)
            : 0;

    [JsonIgnore]
    public bool HasPreviousPage => PageNumber > 1;

    [JsonIgnore]
    public bool HasNextPage => PageNumber < TotalPages;
}