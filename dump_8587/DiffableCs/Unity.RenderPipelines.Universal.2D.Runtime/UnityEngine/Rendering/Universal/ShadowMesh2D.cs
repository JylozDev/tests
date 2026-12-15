namespace UnityEngine.Rendering.Universal;

internal class ShadowMesh2D : ShadowShape2D
{
	internal enum EdgeProcessing : int
	{
		None = 0,
		Clipping = 1,
	}

	internal const int k_CapsuleCapSegments = 8; //Field offset: 0x0
	internal const float k_TrimEdgeUninitialized = -1; //Field offset: 0x0
	[SerializeField]
	private Mesh m_Mesh; //Field offset: 0x10
	[SerializeField]
	private Bounds m_LocalBounds; //Field offset: 0x18
	[SerializeField]
	private EdgeProcessing m_EdgeProcessing; //Field offset: 0x30
	[SerializeField]
	private float m_TrimEdge; //Field offset: 0x34
	[SerializeField]
	private bool m_FlipX; //Field offset: 0x38
	[SerializeField]
	private bool m_FlipY; //Field offset: 0x39
	[SerializeField]
	private float m_InitialTrim; //Field offset: 0x3C
	internal BoundingSphere m_BoundingSphere; //Field offset: 0x40

	public BoundingSphere boundingSphere
	{
		 get { } //Length: 11
	}

	public EdgeProcessing edgeProcessing
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public Mesh mesh
	{
		 get { } //Length: 5
	}

	public float trimEdge
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public ShadowMesh2D() { }

	internal void AddCapsule(Vector3 pt0, Vector3 pt1, float r0, float r1, NativeArray<Vector3> generatedVertices, NativeArray<Int32> generatedIndices, bool reverseWindingOrder, ref int vertexWritePos, ref int indexWritePos) { }

	internal void AddCapsuleCap(Vector3 center, float r, Vector3 otherCenter, NativeArray<Vector3> generatedVertices, NativeArray<Int32> generatedIndices, bool reverseWindingOrder, ref int vertexWritePos, ref int indexWritePos) { }

	internal void AddCircle(Vector3 center, float r, NativeArray<Vector3> generatedVertices, NativeArray<Int32> generatedIndices, bool reverseWindingOrder, ref int vertexWritePos, ref int indexWritePos) { }

	internal int AddShape(NativeArray<Vector3> vertices, NativeArray<Int32> indices, int indicesProcessed, NativeArray<Vector3> generatedVertices, NativeArray<Int32> generatedIndices, ref int vertexWritePos, ref int indexWritePos) { }

	private bool AreDegenerateVertices(NativeArray<Vector3> vertices) { }

	internal void CopyFrom(ShadowMesh2D source) { }

	internal static void DuplicateShadowMesh(Mesh source, out Mesh dest) { }

	public BoundingSphere get_boundingSphere() { }

	public EdgeProcessing get_edgeProcessing() { }

	public Mesh get_mesh() { }

	public float get_trimEdge() { }

	public virtual void GetFlip(out bool flipX, out bool flipY) { }

	public void set_edgeProcessing(EdgeProcessing value) { }

	public void set_trimEdge(float value) { }

	public virtual void SetDefaultTrim(float trim) { }

	public virtual void SetFlip(bool flipX, bool flipY) { }

	public virtual void SetShape(NativeArray<Vector3> vertices, NativeArray<Int32> indices, NativeArray<Single> radii, Matrix4x4 transform, WindingOrder windingOrder = 0, bool allowTriming = true, bool createInteriorGeometry = false) { }

	public virtual void SetShape(NativeArray<Vector3> vertices, NativeArray<Int32> indices, OutlineTopology outlineTopology, WindingOrder windingOrder = 0, bool allowTrimming = true, bool createInteriorGeometry = false) { }

	public void SetShapeWithLines(NativeArray<Vector3> vertices, NativeArray<Int32> indices, bool allowTrimming) { }

	public void UpdateBoundingSphere(Transform transform) { }

}

