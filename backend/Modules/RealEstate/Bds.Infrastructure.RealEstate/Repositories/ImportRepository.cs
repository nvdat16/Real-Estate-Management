using System.Data;
using System.Text.Json;
using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Infrastructure.RealEstate.Results;
using Dapper;

namespace Bds.Infrastructure.RealEstate.Repositories;

public sealed class ImportRepository(IRealEstateConnectionFactory factory) : IImportRepository
{
    // Keys must match the column list of jsonb_to_recordset in the import procedures.
    private static readonly JsonSerializerOptions SnakeCase = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    public Task<(ImportWriteResult Result, IReadOnlyList<ImportErrorReadModel> Errors)> ImportProjectsAsync(IReadOnlyList<ProjectImportItem> items, CancellationToken ct) =>
        CallAsync("realestate.sp_project_import", JsonSerializer.Serialize(items.Select(x => new
        {
            x.Project.Id,
            x.Row,
            x.Project.Code,
            x.Project.Name,
            x.ProvinceCode,
            x.DistrictCode,
            x.Project.AddressLine,
            x.Project.Developer,
        }), SnakeCase), ct);

    public Task<(ImportWriteResult Result, IReadOnlyList<ImportErrorReadModel> Errors)> ImportPropertiesAsync(IReadOnlyList<PropertyImportItem> items, CancellationToken ct) =>
        CallAsync("realestate.sp_property_import", JsonSerializer.Serialize(items.Select(x => new
        {
            x.Property.Id,
            x.Row,
            x.ProjectCode,
            x.Property.Code,
            x.Property.Area,
            x.Property.Floor,
            x.Property.Position,
            x.Property.Bedrooms,
            Direction = x.Property.Direction.ToString(),
        }), SnakeCase), ct);

    private async Task<(ImportWriteResult, IReadOnlyList<ImportErrorReadModel>)> CallAsync(string procedure, string rows, CancellationToken ct)
    {
        var parameters = new DynamicParameters(new { p_rows = rows });
        parameters.Add("p_errors", dbType: DbType.String, direction: ParameterDirection.InputOutput);
        parameters.Add("p_result", dbType: DbType.Int32, direction: ParameterDirection.InputOutput);

        await using var connection = await factory.OpenAsync(ct);
        await connection.ExecuteAsync(new CommandDefinition(procedure, parameters,
            commandType: CommandType.StoredProcedure, cancellationToken: ct));

        var errors = parameters.Get<string?>("p_errors");
        return ((ImportWriteResult)parameters.Get<int>("p_result"),
            string.IsNullOrEmpty(errors) ? [] : JsonSerializer.Deserialize<List<ImportErrorReadModel>>(errors, Web) ?? []);
    }
}
