using Bds.BuildingBlocks.Application.Models;
using Bds.Domain.RealEstate.Enums;
using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Service.RealEstate.UseCases.Imports;

namespace Bds.Tests.Unit.Reports;

public sealed class ImportRulesTests
{
    private static SpreadsheetRow Row(int number, params (string Column, string Value)[] values) =>
        new(number, values.ToDictionary(v => v.Column, v => v.Value, StringComparer.OrdinalIgnoreCase));

    private static SpreadsheetRow ProjectRow(int number, string code = "da-01", string province = "1", string district = "5") => Row(number,
        (ImportColumns.ProjectCode, code), (ImportColumns.ProjectName, "Dự án A"), (ImportColumns.ProvinceCode, province),
        (ImportColumns.DistrictCode, district), (ImportColumns.AddressLine, "Cầu Giấy"), (ImportColumns.Developer, "CĐT"));

    private static SpreadsheetRow PropertyRow(int number, string project = "DA-01", string code = "A101", string area = "75,5",
        string floor = "12", string bedrooms = "2", string direction = "southeast") => Row(number,
        (ImportColumns.ProjectCode, project), (ImportColumns.PropertyCode, code), (ImportColumns.Area, area),
        (ImportColumns.Floor, floor), (ImportColumns.Position, "Góc"), (ImportColumns.Bedrooms, bedrooms), (ImportColumns.Direction, direction));

    [Fact]
    public void Valid_project_rows_are_normalized_like_the_create_api()
    {
        var (items, errors) = ImportRules.ParseProjects([ProjectRow(2)]);

        Assert.Empty(errors);
        var item = Assert.Single(items);
        Assert.Equal(2, item.Row);
        Assert.Equal("DA-01", item.Project.Code);
        Assert.Equal("01", item.ProvinceCode);
        Assert.Equal("005", item.DistrictCode);
    }

    [Fact]
    public void Project_rows_report_every_invalid_cell_and_duplicates_in_the_file()
    {
        var (items, errors) = ImportRules.ParseProjects(
        [
            ProjectRow(2),
            ProjectRow(3, code: "DA-01"),
            Row(4, (ImportColumns.ProjectCode, "mã sai"), (ImportColumns.ProjectName, new string('x', 201))),
        ]);

        Assert.Single(items);
        Assert.Contains(errors, e => e.Row == 3 && e.Field == ImportColumns.ProjectCode && e.Message.Contains("dòng 2"));
        Assert.Contains(errors, e => e.Row == 4 && e.Field == ImportColumns.ProjectCode && e.Message.Contains("chữ, số"));
        Assert.Contains(errors, e => e.Row == 4 && e.Field == ImportColumns.ProjectName && e.Message.Contains("200"));
        Assert.Contains(errors, e => e.Row == 4 && e.Field == ImportColumns.Developer && e.Message.Contains("để trống"));
    }

    [Fact]
    public void Property_rows_accept_comma_decimals_and_case_insensitive_direction()
    {
        var (items, errors) = ImportRules.ParseProperties([PropertyRow(2, project: "da-01")]);

        Assert.Empty(errors);
        var item = Assert.Single(items);
        Assert.Equal("DA-01", item.ProjectCode);
        Assert.Equal(75.5m, item.Property.Area);
        Assert.Equal(Direction.SouthEast, item.Property.Direction);
    }

    [Theory]
    [InlineData("0", "1", "1", "North", ImportColumns.Area)]
    [InlineData("70.123", "1", "1", "North", ImportColumns.Area)]
    [InlineData("70", "1.5", "1", "North", ImportColumns.Floor)]
    [InlineData("70", "201", "1", "North", ImportColumns.Floor)]
    [InlineData("70", "1", "abc", "North", ImportColumns.Bedrooms)]
    [InlineData("70", "1", "1", "Up", ImportColumns.Direction)]
    public void Invalid_property_values_are_reported_on_their_column(string area, string floor, string bedrooms, string direction, string column)
    {
        var (items, errors) = ImportRules.ParseProperties([PropertyRow(5, area: area, floor: floor, bedrooms: bedrooms, direction: direction)]);

        Assert.Empty(items);
        var error = Assert.Single(errors);
        Assert.Equal(5, error.Row);
        Assert.Equal(column, error.Field);
    }

    [Fact]
    public void Same_property_code_is_allowed_in_different_projects_only()
    {
        var (items, errors) = ImportRules.ParseProperties(
            [PropertyRow(2), PropertyRow(3, project: "DA-02"), PropertyRow(4, code: "a101")]);

        Assert.Equal(2, items.Count);
        var error = Assert.Single(errors);
        Assert.Equal(4, error.Row);
    }

    [Fact]
    public void Database_error_codes_are_translated_per_import_kind()
    {
        ImportErrorReadModel[] rejected =
        [
            new() { Row = 2, Field = "code", Code = "code_exists" },
            new() { Row = 3, Field = "districtCode", Code = "district_not_found" },
        ];

        var projects = ImportRules.ToErrors("projects", rejected);
        var properties = ImportRules.ToErrors("properties", rejected);

        Assert.Equal((ImportColumns.ProjectCode, "Mã dự án đã tồn tại."), (projects[0].Field, projects[0].Message));
        Assert.Equal(ImportColumns.PropertyCode, properties[0].Field);
        Assert.Equal(ImportColumns.DistrictCode, projects[1].Field);
    }
}
