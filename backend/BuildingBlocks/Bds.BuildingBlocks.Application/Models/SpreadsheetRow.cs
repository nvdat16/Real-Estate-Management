namespace Bds.BuildingBlocks.Application.Models;

public sealed record SpreadsheetRow(int Number, IReadOnlyDictionary<string, string> Values)
{
    public string Get(string header) => Values.TryGetValue(header, out var value) ? value : "";
}
