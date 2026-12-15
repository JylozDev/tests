namespace Models.Physics.Utils.Terrain;

public static class TerrainInternalEdgeExtensions
{

	private static bool ClampNormal(in float3 edge, in float3 triangleNormal, in float3 worldNormalOnB, float edgeAngle, out float3 clampedWorldNormalOnB) { }

	public static bool ResolveInternalEdgeForContact(in Span<float3>& triangleInWorldSpace, in float3 triangleNormalInWorldSpace, in Span<Single>& triangleEdgeAngles, ref float3 worldPositionOnB, ref float3 worldNormalOnB, ref float distance) { }

}

