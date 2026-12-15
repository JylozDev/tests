namespace Models.MathUtils;

public static class PlaneQueriesExtension
{

	public static bool Raycast(in PlaneData plane, in float3 rayFromInPlaneSpace, in float3 rayDirectionInPlaneSpace, float rayLength, out float3 intersectionPointInPlaneSpace, out float3 intersectionNormalInPlaneSpace, out float intersectionDistance) { }

	public static bool SphereCast(in PlaneData plane, in float3 castFromInPlaneSpace, in float3 castDirectionInPlaneSpace, float castLength, float castRadius, out float3 contactPositionInPlaneSpace, out float3 contactNormalInPlaneSpace, out float contactDistance) { }

}

