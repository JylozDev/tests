namespace Models.Physics.Shapes.Terrain;

public static class TerrainAdditionalDataBuilder
{

	public static Single[] BuildEdgeAngles(float terrainSizeX, float terrainSizeZ, int terrainVerticesCountX, int terrainVerticesCountZ, Single[] terrainHeightData, Byte[] terrainSurfaceTypeData) { }

	private static float CalculateEdgeAngle(in Span<Vector3>& triangle1, in Vector3 normal1, in Span<Vector3>& triangle2, in Vector3 normal2, in Span<Int32>& sharedVerticesA, in Span<Int32>& sharedVerticesB) { }

}

