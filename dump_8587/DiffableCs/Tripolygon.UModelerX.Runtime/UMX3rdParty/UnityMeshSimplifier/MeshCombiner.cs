namespace UMX3rdParty.UnityMeshSimplifier;

public static class MeshCombiner
{
	private static MethodInfo meshCanAccessMethodInfo; //Field offset: 0x0

	private static bool CanReadMesh(Mesh mesh) { }

	private static bool CanReadMeshInEditor(Mesh mesh) { }

	public static Mesh CombineMeshes(Transform rootTransform, MeshRenderer[] renderers, out Material[] resultMaterials) { }

	public static Mesh CombineMeshes(Transform rootTransform, SkinnedMeshRenderer[] renderers, out Material[] resultMaterials, out Transform[] resultBones) { }

	public static Mesh CombineMeshes(Mesh[] meshes, Matrix4x4[] transforms, Material[][] materials, out Material[] resultMaterials) { }

	public static Mesh CombineMeshes(Mesh[] meshes, Matrix4x4[] transforms, Material[][] materials, Transform[][] bones, out Material[] resultMaterials, out Transform[] resultBones) { }

	private static void CopyVertexAttributes(ref List<T>& dest, IEnumerable<T> src, int previousVertexCount, int meshVertexCount, int totalVertexCount, T defaultValue) { }

	private static void CopyVertexPositions(ICollection<Vector3> list, Vector3[] arr) { }

	private static T[] MergeArrays(T[] arr1, T[] arr2) { }

	private static void RemapBones(BoneWeight[] boneWeights, Int32[] boneIndices) { }

	private static void TransformNormals(Vector3[] normals, ref Matrix4x4 transform) { }

	private static void TransformTangents(Vector4[] tangents, ref Matrix4x4 transform) { }

	private static void TransformVertices(Vector3[] vertices, ref Matrix4x4 transform) { }

}

