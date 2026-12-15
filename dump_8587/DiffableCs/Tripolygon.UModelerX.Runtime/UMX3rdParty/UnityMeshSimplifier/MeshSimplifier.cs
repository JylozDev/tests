namespace UMX3rdParty.UnityMeshSimplifier;

public sealed class MeshSimplifier
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass114_0
	{
		public Triangle[] triangles; //Field offset: 0x10

		public <>c__DisplayClass114_0() { }

		internal int <RemoveVertexPass>b__0(int a, int b) { }

	}

	private const int TriangleEdgeCount = 3; //Field offset: 0x0
	private const int TriangleVertexCount = 3; //Field offset: 0x0
	private const double DoubleEpsilon = 0,001; //Field offset: 0x0
	private const double DenomEpilson = 1E-08; //Field offset: 0x0
	private static readonly int UVChannelCount; //Field offset: 0x0
	private SimplificationOptions simplificationOptions; //Field offset: 0x10
	private bool verbose; //Field offset: 0x40
	private int subMeshCount; //Field offset: 0x44
	private Int32[] subMeshOffsets; //Field offset: 0x48
	private ResizableArray<Triangle> triangles; //Field offset: 0x50
	private ResizableArray<Vertex> vertices; //Field offset: 0x58
	private ResizableArray<Ref> refs; //Field offset: 0x60
	private ResizableArray<Vector3> vertNormals; //Field offset: 0x68
	private ResizableArray<Vector4> vertTangents; //Field offset: 0x70
	private UVChannels<Vector2> vertUV2D; //Field offset: 0x78
	private UVChannels<Vector3> vertUV3D; //Field offset: 0x80
	private UVChannels<Vector4> vertUV4D; //Field offset: 0x88
	private ResizableArray<Color> vertColors; //Field offset: 0x90
	private ResizableArray<BoneWeight> vertBoneWeights; //Field offset: 0x98
	private ResizableArray<BlendShapeContainer> blendShapes; //Field offset: 0xA0
	private Matrix4x4[] bindposes; //Field offset: 0xA8
	private readonly Double[] errArr; //Field offset: 0xB0
	private readonly Int32[] attributeIndexArr; //Field offset: 0xB8
	private readonly HashSet<Triangle> triangleHashSet1; //Field offset: 0xC0
	private readonly HashSet<Triangle> triangleHashSet2; //Field offset: 0xC8
	private readonly List<Int32> sortedTriangleIndices; //Field offset: 0xD0

	[Obsolete("Use MeshSimplifier.SimplificationOptions instead.", False)]
	public double Agressiveness
	{
		 get { } //Length: 6
		 set { } //Length: 172
	}

	public int BlendShapeCount
	{
		 get { } //Length: 71
	}

	public BoneWeight[] BoneWeights
	{
		 get { } //Length: 72
		 set { } //Length: 104
	}

	public Color[] Colors
	{
		 get { } //Length: 72
		 set { } //Length: 104
	}

	[Obsolete("Use MeshSimplifier.SimplificationOptions instead.", False)]
	public bool EnableSmartLink
	{
		 get { } //Length: 5
		 set { } //Length: 170
	}

	[Obsolete("Use MeshSimplifier.SimplificationOptions instead.", False)]
	public int MaxIterationCount
	{
		 get { } //Length: 4
		 set { } //Length: 175
	}

	public Vector3[] Normals
	{
		 get { } //Length: 66
		 set { } //Length: 101
	}

	[Obsolete("Use MeshSimplifier.SimplificationOptions instead.", False)]
	public bool PreserveBorderEdges
	{
		 get { } //Length: 5
		 set { } //Length: 170
	}

	[Obsolete("Use MeshSimplifier.SimplificationOptions instead.", False)]
	public bool PreserveSurfaceCurvature
	{
		 get { } //Length: 5
		 set { } //Length: 170
	}

	[Obsolete("Use MeshSimplifier.SimplificationOptions instead.", False)]
	public bool PreserveUVFoldoverEdges
	{
		 get { } //Length: 5
		 set { } //Length: 170
	}

	[Obsolete("Use MeshSimplifier.SimplificationOptions instead.", False)]
	public bool PreserveUVSeamEdges
	{
		 get { } //Length: 5
		 set { } //Length: 170
	}

	public SimplificationOptions SimplificationOptions
	{
		 get { } //Length: 27
		 set { } //Length: 137
	}

	public int SubMeshCount
	{
		 get { } //Length: 4
	}

	public Vector4[] Tangents
	{
		 get { } //Length: 66
		 set { } //Length: 101
	}

	public Vector2[] UV1
	{
		 get { } //Length: 10
		 set { } //Length: 13
	}

	public Vector2[] UV2
	{
		 get { } //Length: 13
		 set { } //Length: 16
	}

	public Vector2[] UV3
	{
		 get { } //Length: 13
		 set { } //Length: 16
	}

	public Vector2[] UV4
	{
		 get { } //Length: 13
		 set { } //Length: 16
	}

	public Vector2[] UV5
	{
		 get { } //Length: 13
		 set { } //Length: 16
	}

	public Vector2[] UV6
	{
		 get { } //Length: 13
		 set { } //Length: 16
	}

	public Vector2[] UV7
	{
		 get { } //Length: 13
		 set { } //Length: 16
	}

	public Vector2[] UV8
	{
		 get { } //Length: 13
		 set { } //Length: 16
	}

	public bool Verbose
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[Obsolete("Use MeshSimplifier.SimplificationOptions instead.", False)]
	public double VertexLinkDistance
	{
		 get { } //Length: 6
		 set { } //Length: 189
	}

	[Obsolete("Use MeshSimplifier.SimplificationOptions instead.", False)]
	public double VertexLinkDistanceSqr
	{
		 get { } //Length: 10
		 set { } //Length: 250
	}

	public Vector3[] Vertices
	{
		 get { } //Length: 372
		 set { } //Length: 611
	}

	private static MeshSimplifier() { }

	public MeshSimplifier(Mesh mesh) { }

	public MeshSimplifier() { }

	public void AddBlendShape(BlendShape blendShape) { }

	public void AddBlendShapes(BlendShape[] blendShapes) { }

	public void AddSubMeshTriangles(Int32[] triangles) { }

	public void AddSubMeshTriangles(Int32[][] triangles) { }

	private bool AreUVsTheSame(int channel, int indexA, int indexB) { }

	private static void CalculateBarycentricCoords(ref Vector3d point, ref Vector3d a, ref Vector3d b, ref Vector3d c, out Vector3 result) { }

	private double CalculateError(ref Vertex vert0, ref Vertex vert1, out Vector3d result, out bool clamped, out double clampT) { }

	private void CalculateSubMeshOffsets() { }

	public void ClearBlendShapes() { }

	public void ClearSubMeshes() { }

	private void CompactMesh() { }

	private int CountSharedTriangles(int v0, int v1) { }

	private double CurvatureError(ref Vertex vert0, ref Vertex vert1) { }

	private List<Int32> FindBorderNeighbors(int vertexIndex) { }

	private bool Flipped(ref Vector3d p, int i0, int i1, ref Vertex v0, Boolean[] deleted) { }

	public double get_Agressiveness() { }

	public int get_BlendShapeCount() { }

	public BoneWeight[] get_BoneWeights() { }

	public Color[] get_Colors() { }

	public bool get_EnableSmartLink() { }

	public int get_MaxIterationCount() { }

	public Vector3[] get_Normals() { }

	public bool get_PreserveBorderEdges() { }

	public bool get_PreserveSurfaceCurvature() { }

	public bool get_PreserveUVFoldoverEdges() { }

	public bool get_PreserveUVSeamEdges() { }

	public SimplificationOptions get_SimplificationOptions() { }

	public int get_SubMeshCount() { }

	public Vector4[] get_Tangents() { }

	public Vector2[] get_UV1() { }

	public Vector2[] get_UV2() { }

	public Vector2[] get_UV3() { }

	public Vector2[] get_UV4() { }

	public Vector2[] get_UV5() { }

	public Vector2[] get_UV6() { }

	public Vector2[] get_UV7() { }

	public Vector2[] get_UV8() { }

	public bool get_Verbose() { }

	public double get_VertexLinkDistance() { }

	public double get_VertexLinkDistanceSqr() { }

	public Vector3[] get_Vertices() { }

	public BlendShape[] GetAllBlendShapes() { }

	public Int32[][] GetAllSubMeshTriangles() { }

	public BlendShape GetBlendShape(int blendShapeIndex) { }

	public Int32[] GetSubMeshTriangles(int subMeshIndex) { }

	private void GetTrianglesContainingBothVertices(ref Vertex vert0, ref Vertex vert1, HashSet<Triangle> tris) { }

	private void GetTrianglesContainingVertex(ref Vertex vert, HashSet<Triangle> tris) { }

	public void GetUVs(int channel, List<Vector2> uvs) { }

	public void GetUVs(int channel, List<Vector3> uvs) { }

	public void GetUVs(int channel, List<Vector4> uvs) { }

	public Vector2[] GetUVs2D(int channel) { }

	public Vector3[] GetUVs3D(int channel) { }

	public Vector4[] GetUVs4D(int channel) { }

	public void Initialize(Mesh mesh) { }

	private void InitializeVertexAttribute(T[] attributeValues, ref ResizableArray<T>& attributeArray, string attributeName) { }

	private void InterpolateVertexAttributes(int dst, int i0, int i1, int i2, ref Vector3 barycentricCoord) { }

	private bool IsStillStraightBorderVertex(int vertexIndex, float angleThreshold) { }

	private void MarkEssentialBorderVertices() { }

	private static Vector4 NormalizeTangent(Vector4 tangent) { }

	private void RecalculateBorderCollapsible(int vertexIndex) { }

	private void RemoveVertexPass(int startTrisCount, int targetTrisCount, double threshold, ResizableArray<Boolean> deleted0, ResizableArray<Boolean> deleted1, ref int deletedTris) { }

	public void set_Agressiveness(double value) { }

	public void set_BoneWeights(BoneWeight[] value) { }

	public void set_Colors(Color[] value) { }

	public void set_EnableSmartLink(bool value) { }

	public void set_MaxIterationCount(int value) { }

	public void set_Normals(Vector3[] value) { }

	public void set_PreserveBorderEdges(bool value) { }

	public void set_PreserveSurfaceCurvature(bool value) { }

	public void set_PreserveUVFoldoverEdges(bool value) { }

	public void set_PreserveUVSeamEdges(bool value) { }

	public void set_SimplificationOptions(SimplificationOptions value) { }

	public void set_Tangents(Vector4[] value) { }

	public void set_UV1(Vector2[] value) { }

	public void set_UV2(Vector2[] value) { }

	public void set_UV3(Vector2[] value) { }

	public void set_UV4(Vector2[] value) { }

	public void set_UV5(Vector2[] value) { }

	public void set_UV6(Vector2[] value) { }

	public void set_UV7(Vector2[] value) { }

	public void set_UV8(Vector2[] value) { }

	public void set_Verbose(bool value) { }

	public void set_VertexLinkDistance(double value) { }

	public void set_VertexLinkDistanceSqr(double value) { }

	public void set_Vertices(Vector3[] value) { }

	public void SetUVs(int channel, IList<Vector2> uvs) { }

	public void SetUVs(int channel, IList<Vector4> uvs) { }

	public void SetUVs(int channel, IList<Vector3> uvs) { }

	public void SetUVs(int channel, IList<Vector4> uvs, int uvComponentCount) { }

	public void SetUVsAuto(int channel, IList<Vector4> uvs) { }

	public void SimplifyMesh(float quality) { }

	public void SimplifyMeshLossless() { }

	public Mesh ToMesh() { }

	private void UpdateMesh(int iteration) { }

	private void UpdateReferences() { }

	private void UpdateTriangles(int i0, int ia0, ref Vertex v, ResizableArray<Boolean> deleted, ref int deletedTriangles) { }

	public static void ValidateOptions(SimplificationOptions options) { }

	private static double VertexError(ref SymmetricMatrix q, double x, double y, double z) { }

}

