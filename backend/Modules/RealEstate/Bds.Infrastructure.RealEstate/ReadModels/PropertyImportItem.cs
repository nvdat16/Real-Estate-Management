using Bds.Domain.RealEstate.Entities;

namespace Bds.Infrastructure.RealEstate.ReadModels;

public sealed record PropertyImportItem(int Row, Property Property, string ProjectCode);
