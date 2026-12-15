namespace Models.MathUtils;

public static class PlaneExtension
{

	public static void BuildTrianglePlane(in float3 a, in float3 b, in float3 c, out PlaneData plane) { }

	public static float SignedDistance(in PlaneData plane, in float3 point) { }

	public static PlaneData Transform(in PlaneData plane, in float4x4 transformMatrix) { }

	public static void Transform(in PlaneData plane, in float4x4 transformMatrix, out PlaneData result) { }

}

