namespace Utils.MeshTransformationTool;

[BurstCompile]
internal struct SimplifyJob : IJob
{
	private const int UVChannelCount = 8; //Field offset: 0x0
	private const int TriangleEdgeCount = 3; //Field offset: 0x0
	private const int TriangleVertexCount = 3; //Field offset: 0x0
	private const double DenomEpilson = 1E-08; //Field offset: 0x0
	public MeshData Source; //Field offset: 0x0
	public MeshData Destination; //Field offset: 0x8
	public NativeArray<VertexAttributeDescriptor> Attributes; //Field offset: 0x10
	public SimplificationOptions SimplificationOptions; //Field offset: 0x20
	public int UvMask; //Field offset: 0x48
	public float Quality; //Field offset: 0x4C

	private void AddSubMeshTriangles(ref Container container, NativeArray<NativeArray`1<Int32>> triangles) { }

	private bool AreUVsTheSame(in Container container, int channel, int indexA, int indexB) { }

	private static void CalculateBarycentricCoords(ref Vector3d point, ref Vector3d a, ref Vector3d b, ref Vector3d c, out Vector3 result) { }

	private double CalculateError(ref Container container, ref Vertex vert0, ref Vertex vert1, out Vector3d result) { }

	private void CalculateSubMeshOffsets(ref Container container) { }

	private void CompactMesh(ref Container container) { }

	private Container CreateContainers() { }

	private double CurvatureError(ref Container container, in Vertex vert0, in Vertex vert1) { }

	public override void Execute() { }

	private void FinishMesh(ref Container container) { }

	private bool Flipped(ref Container container, ref Vector3d p, int i0, int i1, ref Vertex v0, NativeList<Boolean> deleted) { }

	private MeshIndices GetAllTriangleIndices(ref Container container, IndexFormat indexFormat, NativeArray<Submesh> submeshDescriptions, out int indexCount) { }

	private static void GetIndexMinMax(in Container container, int startOffset, int length, out int minIndex, out int maxIndex) { }

	private static NativeArray<Submesh> GetSubMeshIndices(ref Container container, out IndexFormat indexFormat) { }

	private void GetTrianglesContainingBothVertices(ref Container container, in Vertex vert0, in Vertex vert1, NativeHashSet<Triangle> tris) { }

	private void GetTrianglesContainingVertex(in Container container, in Vertex vert, NativeHashSet<Triangle> tris) { }

	private void InterpolateVertexAttributes(ref Container container, int dst, int i0, int i1, int i2, ref Vector3 barycentricCoord) { }

	[IsReadOnly]
	private bool IsUsedUv(int channel) { }

	private static Vector4 NormalizeTangent(Vector4 tangent) { }

	private void RemoveVertexPass(ref Container container, int startTrisCount, int targetTrisCount, double threshold, NativeList<Boolean> deleted0, NativeList<Boolean> deleted1, ref int deletedTris) { }

	private void SimplifyMesh(ref Container container) { }

	private void UpdateMesh(ref Container container, int iteration) { }

	private void UpdateReferences(ref Container container) { }

	private void UpdateTriangles(ref Container container, int i0, int ia0, ref Vertex v, NativeList<Boolean> deleted, ref int deletedTriangles) { }

	private static double VertexError(in SymmetricMatrix q, double x, double y, double z) { }

}

