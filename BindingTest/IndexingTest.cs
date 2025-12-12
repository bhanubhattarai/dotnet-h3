using System.Text;
using Binding;
using Binding.Models;
using Xunit.Abstractions;

namespace BindingTest;

using H3Index = ulong;
using H3Error = uint;

public class IndexingTest(ITestOutputHelper outputHelper)
{
    private static readonly LatLng Home = LatLng.FromDegrees(24.96822638990403, 93.88742709362558);
    private static readonly LatLng Tower = LatLng.FromDegrees(48.858733823407, 2.294430510068641);

    [Fact]
    public void TestLatLngToCell()
    {
        H3Binding.LatLngToCell(Home, 10, out var h3Index);
        H3Binding.LatLngToCell(in Tower, 12, out var towerIndex);
        outputHelper.WriteLine($"H3Index: {h3Index:x}");
        outputHelper.WriteLine($"Tower: {towerIndex:x}");
        Assert.NotEqual(0UL, h3Index);
        Assert.Equal(12, H3Binding.GetResolution(towerIndex));
        Assert.Equal(10, H3Binding.GetResolution(h3Index));
    }

    [Fact]
    public unsafe void TestGridDisk()
    {
        const int k = 2;
        H3Binding.LatLngToCell(Home, 10, out var h3Index);
        H3Binding.MaxGridDiskSize(k, out var diskCount);
        Span<H3Index> indices = stackalloc H3Index[(int)diskCount];
        H3Binding.GridDisk(h3Index, k, indices, (int)diskCount);
        var sb = new StringBuilder();
        foreach (var i in indices)
        {
            sb.Append($"{i:x},");
        }

        outputHelper.WriteLine(sb.ToString());
    }

    [Fact]
    public unsafe void TestGridRing()
    {
        const int k = 2;
        H3Binding.LatLngToCell(Home, 10, out var h3Index);
        H3Binding.MaxGridRingSize(k, out var ringCount);
        Span<H3Index> indices = stackalloc H3Index[(int)ringCount];
        H3Binding.GridRing(h3Index, k, indices, (int)ringCount);
        var sb = new StringBuilder();
        foreach (var i in indices)
        {
            sb.Append($"{i:x},");
        }

        outputHelper.WriteLine(sb.ToString());
    }

    [Fact]
    public unsafe void TestCellToChildren()
    {
        const int res = 12;
        H3Binding.LatLngToCell(Home, 10, out var h3Index);
        outputHelper.WriteLine($"Parent: {h3Index:x}");
        H3Binding.CellToChildrenSize(h3Index, res, out var count);
        Span<H3Index> indices = stackalloc H3Index[(int)count];
        H3Binding.CellToChildren(h3Index, res, indices, (int)count);
        var sb = new StringBuilder();
        foreach (var i in indices)
        {
            sb.Append($"{i:x},");
        }

        outputHelper.WriteLine(sb.ToString());
    }
}