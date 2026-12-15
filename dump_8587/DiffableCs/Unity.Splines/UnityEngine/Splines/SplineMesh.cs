namespace UnityEngine.Splines;

public static class SplineMesh
{
	[CompilerGenerated]
	private struct <>c__DisplayClass21_0
	{
		public ExtrudeSettings<K> settings; //Field offset: 0x0
		public float segmentsPerUnit; //Field offset: 0x0

	}

	internal interface ISplineVertexData
	{

		public Vector3 normal
		{
			 get { } //Length: 0
			 set { } //Length: 0
		}

		public Vector3 position
		{
			 get { } //Length: 0
			 set { } //Length: 0
		}

		public Vector2 texture
		{
			 get { } //Length: 0
			 set { } //Length: 0
		}

		public Vector3 get_normal() { }

		public Vector3 get_position() { }

		public Vector2 get_texture() { }

		public void set_normal(Vector3 value) { }

		public void set_position(Vector3 value) { }

		public void set_texture(Vector2 value) { }

	}

	private struct VertexData : ISplineVertexData
	{
		[CompilerGenerated]
		private Vector3 <position>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private Vector3 <normal>k__BackingField; //Field offset: 0xC
		[CompilerGenerated]
		private Vector2 <texture>k__BackingField; //Field offset: 0x18

		public override Vector3 normal
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 19
			[CompilerGenerated]
			 set { } //Length: 16
		}

		public override Vector3 position
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 18
			[CompilerGenerated]
			 set { } //Length: 9314
		}

		public override Vector2 texture
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 19
			[CompilerGenerated]
			 set { } //Length: 5
		}

		[CompilerGenerated]
		[IsReadOnly]
		public override Vector3 get_normal() { }

		[CompilerGenerated]
		[IsReadOnly]
		public override Vector3 get_position() { }

		[CompilerGenerated]
		[IsReadOnly]
		public override Vector2 get_texture() { }

		[CompilerGenerated]
		public override void set_normal(Vector3 value) { }

		[CompilerGenerated]
		public override void set_position(Vector3 value) { }

		[CompilerGenerated]
		public override void set_texture(Vector2 value) { }

	}

	private const int k_SidesMin = 2; //Field offset: 0x0
	private const int k_SidesMax = 2084; //Field offset: 0x0
	private static readonly VertexAttributeDescriptor[] k_PipeVertexAttribs; //Field offset: 0x0
	private const float k_AutosmoothAngle = 180; //Field offset: 0x0
	private static readonly Circle s_DefaultShape; //Field offset: 0x8
	internal static bool s_IsConvex; //Field offset: 0x10
	private static bool s_IsConvexComputed; //Field offset: 0x11
	private static readonly List<Int32> s_SeamVertexBuffer; //Field offset: 0x18

	private static SplineMesh() { }

	[CompilerGenerated]
	internal static int <Extrude>g__GetSegmentCount|21_0(T spline, ref <>c__DisplayClass21_0<T, K>& unnamed_param_1) { }

	private static void AutosmoothNormals(Mesh mesh, List<Int32> seamVertices) { }

	private static void ComputeIsConvex(NativeArray<TVertex> data, float3 normal, int start, int sideCount) { }

	private static void Extrude(TSplineType spline, NativeArray<TVertexType> vertices, NativeArray<TIndexType> indices, ExtrudeSettings<TShapeType> settings, int vertexArrayOffset = 0, int indicesArrayOffset = 0, List<Int32> seamVertices = null) { }

	public static void Extrude(TSplineType spline, NativeArray<TVertexType> vertices, NativeArray<TIndexType> indices, float radius, int sides, int segments, bool capped, float2 range) { }

	internal static void Extrude(IReadOnlyList<T> splines, Mesh mesh, ExtrudeSettings<K> settings, float segmentsPerUnit, bool autosmoothNormals = false) { }

	public static void Extrude(IReadOnlyList<T> splines, Mesh mesh, float radius, int sides, float segmentsPerUnit, bool capped, float2 range) { }

	public static bool Extrude(T spline, Mesh mesh, ExtrudeSettings<K> settings) { }

	public static void Extrude(T spline, Mesh mesh, float radius, int sides, int segments, bool capped, float2 range) { }

	public static void Extrude(T spline, Mesh mesh, float radius, int segments, bool capped, K shape) { }

	public static void Extrude(T spline, Mesh mesh, float radius, int sides, int segments, bool capped = true) { }

	public static void Extrude(T spline, Mesh mesh, float radius, int segments, bool capped, float2 range, K shape) { }

	private static void ExtrudeRing(TSpline spline, ExtrudeSettings<TShape> settings, int segment, NativeArray<TVertex> data, int start, bool uvsAreCaps = false) { }

	private static bool GetVertexAndIndexCount(T spline, ExtrudeSettings<K> settings, out int vertexCount, out int indexCount) { }

	public static void GetVertexAndIndexCount(int sides, int segments, bool capped, bool closed, Vector2 range, out int vertexCount, out int indexCount) { }

	public static bool GetVertexAndIndexCount(int sides, int segments, bool capped, bool closed, bool closeRing, out int vertexCount, out int indexCount) { }

	private static void SmoothSeamNormals(Vector3[] normals, List<Int32> seamVertices) { }

	private static void WindTris(NativeArray<UInt16> indices, T spline, ExtrudeSettings<K> settings, int vertexArrayOffset = 0, int indexArrayOffset = 0) { }

	private static void WindTris(NativeArray<UInt32> indices, T spline, ExtrudeSettings<K> settings, int vertexArrayOffset = 0, int indexArrayOffset = 0) { }

}

