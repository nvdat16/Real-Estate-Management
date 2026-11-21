namespace Bds.Service.RealEstate.UseCases.Imports;

public static class ImportColumns
{
    public const string ProjectCode = "Mã dự án";
    public const string ProjectName = "Tên dự án";
    public const string ProvinceCode = "Mã tỉnh/thành";
    public const string DistrictCode = "Mã quận/huyện";
    public const string AddressLine = "Địa chỉ";
    public const string Developer = "Chủ đầu tư";
    public const string PropertyCode = "Mã căn";
    public const string Area = "Diện tích (m2)";
    public const string Floor = "Tầng";
    public const string Position = "Vị trí";
    public const string Bedrooms = "Số phòng ngủ";
    public const string Direction = "Hướng";

    public static readonly string[] Projects = [ProjectCode, ProjectName, ProvinceCode, DistrictCode, AddressLine, Developer];
    public static readonly string[] Properties = [ProjectCode, PropertyCode, Area, Floor, Position, Bedrooms, Direction];
}
