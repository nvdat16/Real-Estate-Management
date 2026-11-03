namespace Bds.BuildingBlocks.Infrastructure.Storage;

public sealed class StorageOptions
{
    public string RootPath { get; set; } = "App_Data/files";
    public string KeyPath { get; set; } = "App_Data/keys";
}
