using System;
using System.IO;
using FluentAssertions;
using VirtoCommerce.Platform.Core.Modularity;
using Xunit;

namespace VirtoCommerce.ElasticSearch9.Tests.Unit;

[Trait("Category", "Unit")]
public class ModuleManifestTests
{
    [Fact]
    public void Incompatibilities_ShouldContainElasticSearch8()
    {
        // Arrange
        var manifestPath = Path.Combine(AppContext.BaseDirectory, "ElasticSearch9.module.manifest");

        // Act
        var manifest = ManifestReader.Read(manifestPath);

        // Assert
        manifest.Incompatibilities.Should().Contain(x => x.Id == "VirtoCommerce.ElasticSearch8");
    }
}
