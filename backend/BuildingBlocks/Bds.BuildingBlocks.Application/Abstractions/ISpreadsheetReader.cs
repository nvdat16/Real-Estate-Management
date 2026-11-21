using Bds.BuildingBlocks.Application.Models;

namespace Bds.BuildingBlocks.Application.Abstractions;

public interface ISpreadsheetReader
{
    IReadOnlyList<SpreadsheetRow> Read(Stream content, SpreadsheetFormat format, IReadOnlyList<string> requiredHeaders, int maxRows);
}
