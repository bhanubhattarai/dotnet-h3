using System.Runtime.InteropServices;
using Binding.Models;

namespace Binding;

using H3Index = ulong;
using H3Error = uint;

public static class H3Binding
{
    private const string LibName = "h3";

    [DllImport(LibName, EntryPoint = "latLngToCell")]
    public static extern H3Error LatLngToCell(in LatLng latLng, int res, out H3Index h3Index);

    [DllImport(LibName, EntryPoint = "degsToRads")]
    public static extern double DegreesToRadians(double degrees);


    // //int getResolution(H3Index h);
    // [LibraryImport(LibName, EntryPoint = "getResolution")]
    // public static expartial int GetResolution(ulong h3Index);
    //
    //
    // [LibraryImport("libm.so.6", EntryPoint = "sin")]
    // public static partial double Sin(double x);
    //
    //
    // // H3Error gridDisk(H3Index origin, int k, H3Index* out);
    // [LibraryImport(LibName, EntryPoint = "gridDisk")]
    // public static partial int GridDisk(ulong origin, int k, [Out] ulong[] h3Indexes);
    //
    //
    // // H3Error maxGridDiskSize(int k, int64_t *out);
    // [LibraryImport(LibName, EntryPoint = "maxGridDiskSize")]
    // public static partial int MaxGridDiskSize(int k, out long size);
    //
    // // H3Error maxGridRingSize(int k, int64_t* out);
    // [LibraryImport(LibName, EntryPoint = "maxGridRingSize")]
    // public static partial int MaxGridRingSize(int k, out long size);
    //
    //
    // // H3Error gridRing(H3Index origin, int k, H3Index* out);
    // [LibraryImport(LibName, EntryPoint = "gridRing")]
    // public static partial H3Error GridRing(ulong origin, int k, [Out] ulong[] h3Indexes);
    //
    //
    // // H3Error cellToChildrenSize(H3Index cell, int childRes, int64_t *out);
    //
    // [LibraryImport(LibName, EntryPoint = "cellToChildrenSize")]
    // public static partial H3Error CellToChildrenSize(ulong index, int res, out long size);
    //
    //
    // // H3Error cellToChildren(H3Index cell, int childRes, H3Index *children);
    //
    // [LibraryImport(LibName, EntryPoint = "cellToChildren")]
    // public static partial H3Error CellToChildren(ulong index, int res, [Out] ulong[] h3Indexes);
}