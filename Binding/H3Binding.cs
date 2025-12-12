using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using Binding.Models;

namespace Binding;

using H3Index = ulong;
using H3Error = uint;

public static partial class H3Binding
{
    private const string LibName = "h3";

    [LibraryImport(LibName, EntryPoint = "latLngToCell")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial H3Error LatLngToCell(in LatLng latLng, int res, out H3Index h3Index);

    [LibraryImport(LibName, EntryPoint = "degsToRads")]
    public static partial double DegreesToRadians(double degrees);


    //int getResolution(H3Index h);
    [LibraryImport(LibName, EntryPoint = "getResolution")]
    public static partial int GetResolution(H3Index index);


    // // H3Error gridDisk(H3Index origin, int k, H3Index* out);
    [LibraryImport(LibName, EntryPoint = "gridDisk")]
    public static partial H3Error GridDisk(H3Index origin, int k,
        [MarshalUsing(CountElementName = nameof(count))]
        Span<H3Index> outIndices, int count);

    // H3Error maxGridDiskSize(int k, int64_t *out);
    [LibraryImport(LibName, EntryPoint = "maxGridDiskSize")]
    public static partial H3Error MaxGridDiskSize(int k, out long size);

    //
    // // H3Error maxGridRingSize(int k, int64_t* out);
    [LibraryImport(LibName, EntryPoint = "maxGridRingSize")]
    public static partial H3Error MaxGridRingSize(int k, out long size);

    // // H3Error gridRing(H3Index origin, int k, H3Index* out);
    [LibraryImport(LibName, EntryPoint = "gridRing")]
    public static partial H3Error GridRing(H3Index origin, int k,
        [MarshalUsing(CountElementName = nameof(count))]
        Span<H3Index> outIndices, int count);

    // H3Error cellToChildrenSize(H3Index cell, int childRes, int64_t *out);
    [LibraryImport(LibName, EntryPoint = "cellToChildrenSize")]
    public static partial H3Error CellToChildrenSize(H3Index index, int res, out long size);


    // H3Error cellToChildren(H3Index cell, int childRes, H3Index *children);

    [LibraryImport(LibName, EntryPoint = "cellToChildren")]
    public static partial H3Error CellToChildren(H3Index index, int res,
        [MarshalUsing(CountElementName = nameof(count))]
        Span<H3Index> outIndices, int count);
}