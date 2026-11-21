using System.Text;
using Bds.BuildingBlocks.Application.Exceptions;
using Bds.BuildingBlocks.Application.Models;
using Bds.BuildingBlocks.Infrastructure.Documents;
using Bds.Infrastructure.RealEstate.Interfaces;
using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Infrastructure.RealEstate.Results;
using Bds.Service.RealEstate.Services;
using Bds.Service.RealEstate.UseCases.Imports;
using Bds.Service.RealEstate.UseCases.Imports.Commands;

namespace Bds.Tests.Unit.Reports;

public sealed class ImportServiceTests
{
    private const string Header = "Mã dự án,Tên dự án,Mã tỉnh/thành,Mã quận/huyện,Địa chỉ,Chủ đầu tư\r\n";
    private readonly FakeImportRepository _repository = new();
    private ImportService CreateService() => new(_repository, new SpreadsheetReader(), new SpreadsheetWriter());

    private static ImportProjectsCommand Csv(string body)
    {
        var bytes = Encoding.UTF8.GetBytes(Header + body);
        return new(new MemoryStream(bytes), "du-an.csv", bytes.Length);
    }

    [Fact]
    public async Task Invalid_rows_are_rejected_before_reaching_the_database()
    {
        var result = await CreateService().ImportProjectsAsync(Csv("DA-01,Dự án A,01,005,Cầu Giấy,\r\n"), default);

        Assert.Equal(0, result.Imported);
        Assert.Equal(1, result.TotalRows);
        Assert.Equal(ImportColumns.Developer, Assert.Single(result.Errors).Field);
        Assert.Equal(0, _repository.Calls);
    }

    [Fact]
    public async Task Valid_file_is_sent_as_one_batch()
    {
        var result = await CreateService().ImportProjectsAsync(Csv("DA-01,Dự án A,1,5,Cầu Giấy,CĐT A\r\nDA-02,Dự án B,79,760,Quận 1,CĐT B\r\n"), default);

        Assert.Equal(2, result.Imported);
        Assert.Empty(result.Errors);
        Assert.Equal(1, _repository.Calls);
        Assert.Equal(["01", "79"], _repository.Projects.Select(x => x.ProvinceCode));
    }

    [Fact]
    public async Task Database_rejections_and_conflicts_are_reported()
    {
        _repository.Result = ImportWriteResult.InvalidRows;
        _repository.Errors = [new() { Row = 2, Field = "provinceCode", Code = "province_not_found" }];
        var rejected = await CreateService().ImportProjectsAsync(Csv("DA-01,Dự án A,99,005,Cầu Giấy,CĐT\r\n"), default);
        Assert.Equal(0, rejected.Imported);
        Assert.Equal(ImportColumns.ProvinceCode, Assert.Single(rejected.Errors).Field);

        _repository.Result = ImportWriteResult.Conflict;
        var conflict = await Assert.ThrowsAsync<AppException>(() =>
            CreateService().ImportProjectsAsync(Csv("DA-01,Dự án A,01,005,Cầu Giấy,CĐT\r\n"), default));
        Assert.Equal(ErrorType.Conflict, conflict.Type);
    }

    [Theory]
    [InlineData("projects", "xlsx")]
    [InlineData("properties", "csv")]
    public void Template_contains_only_the_expected_headers(string kind, string format)
    {
        var document = CreateService().GetTemplate(kind, format);
        var headers = kind == "projects" ? ImportColumns.Projects : ImportColumns.Properties;

        var error = Assert.Throws<AppException>(() => new SpreadsheetReader().Read(
            document.Content, ImportRules.FormatOf(format)!.Value, headers, ImportRules.MaxRows));

        Assert.Equal("Tệp không có dòng dữ liệu.", error.Message);
        Assert.Equal($"mau-nhap-{kind}.{format}", document.FileName);
    }

    private sealed class FakeImportRepository : IImportRepository
    {
        public int Calls { get; private set; }
        public ImportWriteResult Result { get; set; }
        public IReadOnlyList<ImportErrorReadModel> Errors { get; set; } = [];
        public IReadOnlyList<ProjectImportItem> Projects { get; private set; } = [];

        public Task<(ImportWriteResult Result, IReadOnlyList<ImportErrorReadModel> Errors)> ImportProjectsAsync(IReadOnlyList<ProjectImportItem> items, CancellationToken ct)
        {
            Calls++;
            Projects = items;
            return Task.FromResult((Result, Errors));
        }

        public Task<(ImportWriteResult Result, IReadOnlyList<ImportErrorReadModel> Errors)> ImportPropertiesAsync(IReadOnlyList<PropertyImportItem> items, CancellationToken ct)
        {
            Calls++;
            return Task.FromResult((Result, Errors));
        }
    }
}
