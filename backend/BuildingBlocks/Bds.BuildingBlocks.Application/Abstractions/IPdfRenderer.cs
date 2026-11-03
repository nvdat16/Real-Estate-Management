namespace Bds.BuildingBlocks.Application.Abstractions;

public interface IPdfRenderer
{
    byte[] Render(string title, IReadOnlyList<(string Heading, string Content)> sections);
}
