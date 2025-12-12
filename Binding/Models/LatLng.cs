using System.Runtime.InteropServices;

namespace Binding.Models;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct LatLng(double Lat, double Lng)
{
    public static LatLng FromDegrees(double latDegree, double lngDegree)
    {
        return new LatLng(H3Binding.DegreesToRadians(latDegree), H3Binding.DegreesToRadians(lngDegree));
    }
}