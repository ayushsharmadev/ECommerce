using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class Translation : BaseEntity
{
    public long LanguageId { get; set; }

    public Language Language { get; set; }
        = null!;

    public long LanguageKeyId { get; set; }

    public LanguageKey LanguageKey { get; set; }
        = null!;

    public string Value { get; set; }
        = string.Empty;
}