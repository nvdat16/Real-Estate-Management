using System.Globalization;
using System.Text.RegularExpressions;
using Bds.BuildingBlocks.Application.Exceptions;
using Bds.BuildingBlocks.Application.Models;
using Bds.Domain.RealEstate.Entities;
using Bds.Domain.RealEstate.Enums;
using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Infrastructure.RealEstate.Results;
using Bds.Model.Dto.RealEstate.Responses;
using Bds.Service.RealEstate.Helpers;

namespace Bds.Service.RealEstate.UseCases.Imports;

public static partial class ImportRules
{
    public const int MaxRows = 1000;
    public const long MaxFileBytes = 5 * 1024 * 1024;
    public static readonly string[] Kinds = ["projects", "properties"];

    public static SpreadsheetFormat? FormatOf(string? extensionOrFormat) =>
        (extensionOrFormat ?? "").Trim().TrimStart('.').ToLowerInvariant() switch
        {
            "xlsx" => SpreadsheetFormat.Xlsx,
            "csv" => SpreadsheetFormat.Csv,
            _ => null,
        };

    public static (List<ProjectImportItem> Items, List<ImportErrorResponse> Errors) ParseProjects(IReadOnlyList<SpreadsheetRow> rows)
    {
        var items = new List<ProjectImportItem>();
        var errors = new List<ImportErrorResponse>();
        var seen = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in rows)
        {
            var rowErrors = new List<ImportErrorResponse>();
            var code = Code(row, ImportColumns.ProjectCode, rowErrors);
            var name = Text(row, ImportColumns.ProjectName, 200, rowErrors);
            var province = Location(row, ImportColumns.ProvinceCode, 2, rowErrors);
            var district = Location(row, ImportColumns.DistrictCode, 3, rowErrors);
            var address = Text(row, ImportColumns.AddressLine, 300, rowErrors);
            var developer = Text(row, ImportColumns.Developer, 200, rowErrors);
            if (code is not null && !seen.TryAdd(code, row.Number))
                rowErrors.Add(Error(row, ImportColumns.ProjectCode, $"Mã dự án bị trùng với dòng {seen[code]} trong tệp."));

            if (rowErrors.Count == 0)
                items.Add(new(row.Number, Project.Create(code!, name!, Guid.Empty, Guid.Empty, address!, developer!), province!, district!));
            errors.AddRange(rowErrors);
        }
        return (items, errors);
    }

    public static (List<PropertyImportItem> Items, List<ImportErrorResponse> Errors) ParseProperties(IReadOnlyList<SpreadsheetRow> rows)
    {
        var items = new List<PropertyImportItem>();
        var errors = new List<ImportErrorResponse>();
        var seen = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in rows)
        {
            var rowErrors = new List<ImportErrorResponse>();
            var project = Code(row, ImportColumns.ProjectCode, rowErrors);
            var code = Code(row, ImportColumns.PropertyCode, rowErrors);
            var area = Area(row, rowErrors);
            var floor = Integer(row, ImportColumns.Floor, -10, 200, rowErrors);
            var position = Text(row, ImportColumns.Position, 100, rowErrors);
            var bedrooms = Integer(row, ImportColumns.Bedrooms, 0, 20, rowErrors);
            var direction = Direction(row, rowErrors);
            if (project is not null && code is not null && !seen.TryAdd($"{project}/{code}", row.Number))
                rowErrors.Add(Error(row, ImportColumns.PropertyCode, $"Mã căn bị trùng với dòng {seen[$"{project}/{code}"]} trong cùng dự án."));

            if (rowErrors.Count == 0)
                items.Add(new(row.Number, Property.Create(Guid.Empty, code!, area!.Value, floor!.Value, position!, bedrooms!.Value, direction!.Value),
                    project!.ToUpperInvariant()));
            errors.AddRange(rowErrors);
        }
        return (items, errors);
    }

    public static List<ImportErrorResponse> ToErrors(string kind, IEnumerable<ImportErrorReadModel> errors) =>
        errors.Select(e => e.Code switch
        {
            "province_not_found" => new ImportErrorResponse { Row = e.Row, Field = ImportColumns.ProvinceCode, Message = "Không tìm thấy tỉnh/thành với mã này." },
            "district_not_found" => new ImportErrorResponse { Row = e.Row, Field = ImportColumns.DistrictCode, Message = "Quận/huyện không tồn tại hoặc không thuộc tỉnh/thành đã nhập." },
            "project_not_found" => new ImportErrorResponse { Row = e.Row, Field = ImportColumns.ProjectCode, Message = "Không tìm thấy dự án với mã này." },
            "project_inactive" => new ImportErrorResponse { Row = e.Row, Field = ImportColumns.ProjectCode, Message = "Dự án đang ngừng hoạt động, không thể thêm căn hộ." },
            "code_exists" when kind == "projects" => new ImportErrorResponse { Row = e.Row, Field = ImportColumns.ProjectCode, Message = "Mã dự án đã tồn tại." },
            "code_exists" => new ImportErrorResponse { Row = e.Row, Field = ImportColumns.PropertyCode, Message = "Mã căn đã tồn tại trong dự án." },
            _ => new ImportErrorResponse { Row = e.Row, Field = e.Field, Message = "Dữ liệu không hợp lệ." },
        }).ToList();

    public static ImportResultResponse Result(int total, int imported, IReadOnlyList<ImportErrorResponse> errors) =>
        new() { TotalRows = total, Imported = imported, Errors = errors };

    public static void EnsureNoConflict(ImportWriteResult result)
    {
        if (result == ImportWriteResult.Conflict)
            throw AppException.Conflict("Mã dự án hoặc mã căn vừa được tạo bởi thao tác khác. Vui lòng kiểm tra và nhập lại.");
    }

    private static string? Text(SpreadsheetRow row, string column, int maxLength, List<ImportErrorResponse> errors)
    {
        var value = row.Get(column);
        if (value.Length == 0) errors.Add(Error(row, column, $"{column} không được để trống."));
        else if (value.Length > maxLength) errors.Add(Error(row, column, $"{column} tối đa {maxLength} ký tự."));
        else return value;
        return null;
    }

    private static string? Code(SpreadsheetRow row, string column, List<ImportErrorResponse> errors)
    {
        var value = Text(row, column, 50, errors);
        if (value is null) return null;
        if (CodePattern().IsMatch(value)) return value.ToUpperInvariant();
        errors.Add(Error(row, column, $"{column} chỉ gồm chữ, số và dấu gạch ngang."));
        return null;
    }

    // Excel turns "01" into the number 1, so numeric administrative codes are padded back.
    private static string? Location(SpreadsheetRow row, string column, int digits, List<ImportErrorResponse> errors)
    {
        var value = Text(row, column, 10, errors);
        return value is not null && value.All(char.IsAsciiDigit) ? value.PadLeft(digits, '0') : value;
    }

    private static decimal? Area(SpreadsheetRow row, List<ImportErrorResponse> errors)
    {
        var value = Number(row, ImportColumns.Area, errors);
        if (value is null) return null;
        if (value <= 0 || value > 100_000) errors.Add(Error(row, ImportColumns.Area, "Diện tích phải lớn hơn 0 và tối đa 100.000 m²."));
        else if (decimal.Round(value.Value, 2) != value) errors.Add(Error(row, ImportColumns.Area, "Diện tích tối đa 2 chữ số thập phân."));
        else return value;
        return null;
    }

    private static int? Integer(SpreadsheetRow row, string column, int min, int max, List<ImportErrorResponse> errors)
    {
        var value = Number(row, column, errors);
        if (value is null) return null;
        if (value != decimal.Truncate(value.Value) || value < min || value > max)
        {
            errors.Add(Error(row, column, $"{column} phải là số nguyên từ {min} đến {max}."));
            return null;
        }
        return (int)value.Value;
    }

    private static decimal? Number(SpreadsheetRow row, string column, List<ImportErrorResponse> errors)
    {
        var value = row.Get(column);
        if (value.Length == 0)
        {
            errors.Add(Error(row, column, $"{column} không được để trống."));
            return null;
        }
        // A lone comma is treated as the Vietnamese decimal separator ("75,5").
        if (value.Contains(',') && !value.Contains('.')) value = value.Replace(',', '.');
        if (decimal.TryParse(value, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number))
            return number;
        errors.Add(Error(row, column, $"{column} phải là số."));
        return null;
    }

    private static Direction? Direction(SpreadsheetRow row, List<ImportErrorResponse> errors)
    {
        var value = row.Get(ImportColumns.Direction);
        if (EnumNames.IsDefinedName<Direction>(value)) return Enum.Parse<Direction>(value, ignoreCase: true);
        errors.Add(Error(row, ImportColumns.Direction,
            "Hướng phải là một trong: North, South, East, West, NorthEast, NorthWest, SouthEast, SouthWest."));
        return null;
    }

    private static ImportErrorResponse Error(SpreadsheetRow row, string column, string message) =>
        new() { Row = row.Number, Field = column, Message = message };

    [GeneratedRegex("^[A-Za-z0-9-]+$", RegexOptions.CultureInvariant)]
    private static partial Regex CodePattern();
}
