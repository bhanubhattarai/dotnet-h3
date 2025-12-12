using Binding;
using Binding.Models;

namespace BindingTest;

using H3Index = ulong;
using H3Error = uint;

public class IndexingTest
{
    private static readonly LatLng Home = LatLng.FromDegrees(24.96822638990403, 93.88742709362558);

    [Fact]
    public void TestLatLngToCell()
    {
        H3Binding.LatLngToCell(Home, 10, out var h3Index);
        Assert.NotEqual(0UL, h3Index);
    }
}