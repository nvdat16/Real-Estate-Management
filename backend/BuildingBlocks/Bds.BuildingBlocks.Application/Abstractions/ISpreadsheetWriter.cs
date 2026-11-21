using Bds.BuildingBlocks.Application.Models;

namespace Bds.BuildingBlocks.Application.Abstractions;

public interface ISpreadsheetWriter
{
    byte[] Write(SpreadsheetFormat format, string sheetName, IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<object?>> rows);
}
