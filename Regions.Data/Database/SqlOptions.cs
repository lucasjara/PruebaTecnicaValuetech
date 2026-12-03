namespace Regions.Data.Database;

public sealed class SqlOptions
{
    public const string SectionName = "ConnectionStrings";

    public string RegionsDatabase { get; set; } = string.Empty;
}