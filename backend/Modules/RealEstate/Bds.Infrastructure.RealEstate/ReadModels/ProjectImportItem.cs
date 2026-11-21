using Bds.Domain.RealEstate.Entities;

namespace Bds.Infrastructure.RealEstate.ReadModels;

public sealed record ProjectImportItem(int Row, Project Project, string ProvinceCode, string DistrictCode);
