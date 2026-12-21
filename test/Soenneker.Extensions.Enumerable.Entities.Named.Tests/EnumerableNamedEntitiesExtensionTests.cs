using System.Collections.Generic;
using Soenneker.Entities.Named;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Enumerable.Entities.Named.Tests;

public sealed class EnumerableNamedEntitiesExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task SetProjectionPreservesNamesAndIds()
    {
        var items = new HashSet<NamedEntity> { new() { Id = "a", Name = "Alpha" } };
        var pairs = items.ToIdNamePairs();
        await Assert.That(pairs.Count).IsEqualTo(1);
        await Assert.That(pairs[0].Id).IsEqualTo("a");
        await Assert.That(pairs[0].Name).IsEqualTo("Alpha");
    }
}
