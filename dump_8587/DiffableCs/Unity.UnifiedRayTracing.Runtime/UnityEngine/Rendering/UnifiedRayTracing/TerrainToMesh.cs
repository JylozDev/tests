namespace UnityEngine.Rendering.UnifiedRayTracing;

internal static class TerrainToMesh
{

	public static Mesh Convert(Terrain terrain) { }

	public static Mesh Convert(int heightmapWidth, int heightmapHeight, Int16[] heightmapData, Vector3 heightmapScale, int holeWidth, int holeHeight, Byte[] holedata) { }

	public static AsyncTerrainToMeshRequest ConvertAsync(Terrain terrain) { }

	public static AsyncTerrainToMeshRequest ConvertAsync(int heightmapWidth, int heightmapHeight, Int16[] heightmapData, Vector3 heightmapScale, int holeWidth, int holeHeight, Byte[] holedata) { }

	private static AsyncTerrainToMeshRequest MakeAsyncTerrainToMeshRequest(int width, int height, Vector3 heightmapScale, Single[2] heightmap, Boolean[2] holes) { }

}

