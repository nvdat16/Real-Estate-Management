using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Models;
using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Infrastructure.RealEstate.Results;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Interfaces;
using Bds.Service.RealEstate.UseCases.Exports;
using Bds.Service.RealEstate.UseCases.Imports;
using Bds.Service.RealEstate.UseCases.Imports.Commands;

namespace Bds.Service.RealEstate.Services;

public sealed class ImportService(IImportRepository repository, ISpreadsheetReader reader, ISpreadsheetWriter writer) : IImportService
{
    public async Task<ImportResultResponse> ImportProjectsAsync(ImportProjectsCommand command, CancellationToken ct)
    {
        var rows = reader.Read(command.Content, ImportRules.FormatOf(Path.GetExtension(command.FileName))!.Value, ImportColumns.Projects, ImportRules.MaxRows);
        var (items, errors) = ImportRules.ParseProjects(rows);
        if (errors.Count > 0) return ImportRules.Result(rows.Count, 0, errors);

        var (result, rejected) = await repository.ImportProjectsAsync(items, ct);
        ImportRules.EnsureNoConflict(result);
        return result == ImportWriteResult.Success
            ? ImportRules.Result(rows.Count, items.Count, [])
            : ImportRules.Result(rows.Count, 0, ImportRules.ToErrors("projects", rejected));
    }

    public async Task<ImportResultResponse> ImportPropertiesAsync(ImportPropertiesCommand command, CancellationToken ct)
    {
        var rows = reader.Read(command.Content, ImportRules.FormatOf(Path.GetExtension(command.FileName))!.Value, ImportColumns.Properties, ImportRules.MaxRows);
        var (items, errors) = ImportRules.ParseProperties(rows);
        if (errors.Count > 0) return ImportRules.Result(rows.Count, 0, errors);

        var (result, rejected) = await repository.ImportPropertiesAsync(items, ct);
        ImportRules.EnsureNoConflict(result);
        return result == ImportWriteResult.Success
            ? ImportRules.Result(rows.Count, items.Count, [])
            : ImportRules.Result(rows.Count, 0, ImportRules.ToErrors("properties", rejected));
    }

    public PrivateDocument GetTemplate(string kind, string format)
    {
        var spreadsheet = ImportRules.FormatOf(format)!.Value;
        var extension = spreadsheet == SpreadsheetFormat.Xlsx ? "xlsx" : "csv";
        var (sheet, headers) = kind == "projects" ? ("Dự án", ImportColumns.Projects) : ("Căn hộ", ImportColumns.Properties);
        var content = writer.Write(spreadsheet, sheet, headers, []);
        return new(new MemoryStream(content), ExportRules.ContentType(extension), $"mau-nhap-{kind}.{extension}", null);
    }
}
