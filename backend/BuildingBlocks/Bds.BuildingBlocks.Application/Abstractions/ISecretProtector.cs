namespace Bds.BuildingBlocks.Application.Abstractions;

public interface ISecretProtector
{
    string Protect(string value);
    string Unprotect(string value);
    string Hash(string value);
}
