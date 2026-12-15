namespace UMX3rdParty.UnityMeshSimplifier;

public static class MeshUtils
{
	public static readonly int UVChannelCount; //Field offset: 0x0

	private static MeshUtils() { }

	public static void ApplyMeshBlendShapes(Mesh mesh, BlendShape[] blendShapes) { }

	public static Vector2[] ConvertUVsTo2D(IList<Vector4> uvs) { }

	public static Vector3[] ConvertUVsTo3D(IList<Vector4> uvs) { }

	public static Mesh CreateMesh(Vector3[] vertices, Int32[][] indices, Vector3[] normals, Vector4[] tangents, Color[] colors, BoneWeight[] boneWeights, List<Vector2>[] uvs, Matrix4x4[] bindposes, BlendShape[] blendShapes) { }

	public static Mesh CreateMesh(Vector3[] vertices, Int32[][] indices, Vector3[] normals, Vector4[] tangents, Color[] colors, BoneWeight[] boneWeights, List<Vector4>[] uvs, Matrix4x4[] bindposes, BlendShape[] blendShapes) { }

	public static Mesh CreateMesh(Vector3[] vertices, Int32[][] indices, Vector3[] normals, Vector4[] tangents, Color[] colors, BoneWeight[] boneWeights, List<Vector2>[] uvs2D, List<Vector3>[] uvs3D, List<Vector4>[] uvs4D, Matrix4x4[] bindposes, BlendShape[] blendShapes) { }

	private static void GetIndexMinMax(Int32[] indices, out int minIndex, out int maxIndex) { }

	public static BlendShape[] GetMeshBlendShapes(Mesh mesh) { }

	public static IList<Vector4>[] GetMeshUVs(Mesh mesh) { }

	public static IList<Vector4> GetMeshUVs(Mesh mesh, int channel) { }

	public static IList<Vector2> GetMeshUVs2D(Mesh mesh, int channel) { }

	public static IList<Vector3> GetMeshUVs3D(Mesh mesh, int channel) { }

	public static Vector2Int[] GetSubMeshIndexMinMax(Int32[][] indices, out IndexFormat indexFormat) { }

	public static int GetUsedUVComponents(IList<Vector4> uvs) { }

}

