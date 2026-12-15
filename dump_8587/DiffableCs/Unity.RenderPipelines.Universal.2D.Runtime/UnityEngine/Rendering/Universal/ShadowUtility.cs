namespace UnityEngine.Rendering.Universal;

[BurstCompile]
internal class ShadowUtility
{
	public static class CalculateEdgesFromLines_000002C9$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(ref NativeArray<Int32>& indices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge, out NativeArray<Boolean>& outShapeIsClosedArray) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class CalculateEdgesFromLines_000002C9$PostfixBurstDelegate : MulticastDelegate
	{

		public CalculateEdgesFromLines_000002C9$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(ref NativeArray<Int32>& indices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge, out NativeArray<Boolean>& outShapeIsClosedArray, AsyncCallback unnamed_param_4, object unnamed_param_5) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(ref NativeArray<Int32>& indices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge, out NativeArray<Boolean>& outShapeIsClosedArray) { }

	}

	public static class CalculateEdgesFromTriangles_000002CC$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(ref NativeArray<Vector3>& vertices, ref NativeArray<Int32>& indices, bool duplicatesVertices, out NativeArray<Vector3>& newVertices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge, out NativeArray<Boolean>& outShapeIsClosedArray) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class CalculateEdgesFromTriangles_000002CC$PostfixBurstDelegate : MulticastDelegate
	{

		public CalculateEdgesFromTriangles_000002CC$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(ref NativeArray<Vector3>& vertices, ref NativeArray<Int32>& indices, bool duplicatesVertices, out NativeArray<Vector3>& newVertices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge, out NativeArray<Boolean>& outShapeIsClosedArray, AsyncCallback unnamed_param_7, object unnamed_param_8) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(ref NativeArray<Vector3>& vertices, ref NativeArray<Int32>& indices, bool duplicatesVertices, out NativeArray<Vector3>& newVertices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge, out NativeArray<Boolean>& outShapeIsClosedArray) { }

	}

	public static class CalculateLocalBounds_000002C6$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(ref NativeArray<Vector3>& inVertices, out Bounds retBounds) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class CalculateLocalBounds_000002C6$PostfixBurstDelegate : MulticastDelegate
	{

		public CalculateLocalBounds_000002C6$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(ref NativeArray<Vector3>& inVertices, out Bounds retBounds, AsyncCallback unnamed_param_2, object unnamed_param_3) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(ref NativeArray<Vector3>& inVertices, out Bounds retBounds) { }

	}

	public static class CalculateProjectionInfo_000002C3$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, ref NativeArray<Vector2>& outProjectionInfo) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class CalculateProjectionInfo_000002C3$PostfixBurstDelegate : MulticastDelegate
	{

		public CalculateProjectionInfo_000002C3$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, ref NativeArray<Vector2>& outProjectionInfo, AsyncCallback unnamed_param_5, object unnamed_param_6) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, ref NativeArray<Vector2>& outProjectionInfo) { }

	}

	public static class CalculateTriangles_000002C5$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, ref NativeArray<Int32>& outMeshIndices) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class CalculateTriangles_000002C5$PostfixBurstDelegate : MulticastDelegate
	{

		public CalculateTriangles_000002C5$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, ref NativeArray<Int32>& outMeshIndices, AsyncCallback unnamed_param_5, object unnamed_param_6) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, ref NativeArray<Int32>& outMeshIndices) { }

	}

	public static class CalculateVertices_000002C4$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Vector2>& inEdgeOtherPoints, ref NativeArray<ShadowMeshVertex>& outMeshVertices) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class CalculateVertices_000002C4$PostfixBurstDelegate : MulticastDelegate
	{

		public CalculateVertices_000002C4$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Vector2>& inEdgeOtherPoints, ref NativeArray<ShadowMeshVertex>& outMeshVertices, AsyncCallback unnamed_param_4, object unnamed_param_5) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Vector2>& inEdgeOtherPoints, ref NativeArray<ShadowMeshVertex>& outMeshVertices) { }

	}

	public static class ClipEdges_000002D0$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, float contractEdge, out NativeArray<Vector3>& outVertices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class ClipEdges_000002D0$PostfixBurstDelegate : MulticastDelegate
	{

		public ClipEdges_000002D0$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, float contractEdge, out NativeArray<Vector3>& outVertices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge, AsyncCallback unnamed_param_8, object unnamed_param_9) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, float contractEdge, out NativeArray<Vector3>& outVertices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge) { }

	}

	public static class GenerateInteriorMesh_000002C7$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(ref NativeArray<ShadowMeshVertex>& inVertices, ref NativeArray<Int32>& inIndices, ref NativeArray<ShadowEdge>& inEdges, out NativeArray<ShadowMeshVertex>& outVertices, out NativeArray<Int32>& outIndices, out int outStartIndex, out int outIndexCount) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class GenerateInteriorMesh_000002C7$PostfixBurstDelegate : MulticastDelegate
	{

		public GenerateInteriorMesh_000002C7$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(ref NativeArray<ShadowMeshVertex>& inVertices, ref NativeArray<Int32>& inIndices, ref NativeArray<ShadowEdge>& inEdges, out NativeArray<ShadowMeshVertex>& outVertices, out NativeArray<Int32>& outIndices, out int outStartIndex, out int outIndexCount, AsyncCallback unnamed_param_7, object unnamed_param_8) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(ref NativeArray<ShadowMeshVertex>& inVertices, ref NativeArray<Int32>& inIndices, ref NativeArray<ShadowEdge>& inEdges, out NativeArray<ShadowMeshVertex>& outVertices, out NativeArray<Int32>& outIndices, out int outStartIndex, out int outIndexCount) { }

	}

	public static class GetVertexReferenceStats_000002CA$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(ref NativeArray<Vector3>& vertices, ref NativeArray<ShadowEdge>& edges, int vertexCount, out bool hasReusedVertices, out int newVertexCount, out NativeArray<RemappingInfo>& remappingInfo) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class GetVertexReferenceStats_000002CA$PostfixBurstDelegate : MulticastDelegate
	{

		public GetVertexReferenceStats_000002CA$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(ref NativeArray<Vector3>& vertices, ref NativeArray<ShadowEdge>& edges, int vertexCount, out bool hasReusedVertices, out int newVertexCount, out NativeArray<RemappingInfo>& remappingInfo, AsyncCallback unnamed_param_6, object unnamed_param_7) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(ref NativeArray<Vector3>& vertices, ref NativeArray<ShadowEdge>& edges, int vertexCount, out bool hasReusedVertices, out int newVertexCount, out NativeArray<RemappingInfo>& remappingInfo) { }

	}

	internal enum ProjectionType : int
	{
		ProjectionNone = -1,
		ProjectionHard = 0,
		ProjectionSoftLeft = 1,
		ProjectionSoftRight = 3,
	}

	public struct RemappingInfo
	{
		public int count; //Field offset: 0x0
		public int index; //Field offset: 0x4
		public int v0Offset; //Field offset: 0x8
		public int v1Offset; //Field offset: 0xC

		public void Initialize() { }

	}

	public static class ReverseWindingOrder_000002CD$BurstDirectCall
	{
		private static IntPtr Pointer; //Field offset: 0x0

		private static IntPtr GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref IntPtr unnamed_param_0) { }

		public static void Invoke(ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<ShadowEdge>& inOutSortedEdges) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	public sealed class ReverseWindingOrder_000002CD$PostfixBurstDelegate : MulticastDelegate
	{

		public ReverseWindingOrder_000002CD$PostfixBurstDelegate(object unnamed_param_0, IntPtr unnamed_param_1) { }

		public override IAsyncResult BeginInvoke(ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<ShadowEdge>& inOutSortedEdges, AsyncCallback unnamed_param_2, object unnamed_param_3) { }

		public override void EndInvoke(IAsyncResult unnamed_param_0) { }

		public override void Invoke(ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<ShadowEdge>& inOutSortedEdges) { }

	}

	public struct ShadowMeshVertex
	{
		internal Vector3 position; //Field offset: 0x0
		internal Vector4 tangent; //Field offset: 0xC

		internal ShadowMeshVertex(ProjectionType inProjectionType, Vector2 inEdgePosition0, Vector2 inEdgePosition1) { }

	}

	internal const int k_AdditionalVerticesPerEdge = 4; //Field offset: 0x0
	internal const int k_VerticesPerTriangle = 3; //Field offset: 0x0
	internal const int k_TrianglesPerEdge = 3; //Field offset: 0x0
	internal const int k_MinimumEdges = 3; //Field offset: 0x0
	internal const int k_SafeSize = 40; //Field offset: 0x0
	private static VertexAttributeDescriptor[] m_VertexLayout; //Field offset: 0x0

	private static ShadowUtility() { }

	public ShadowUtility() { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(CalculateEdgesFromLines_000002C9$PostfixBurstDelegate))]
	public static void CalculateEdgesFromLines(ref NativeArray<Int32>& indices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge, out NativeArray<Boolean>& outShapeIsClosedArray) { }

	[BurstCompile]
	internal static void CalculateEdgesFromLines$BurstManaged(ref NativeArray<Int32>& indices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge, out NativeArray<Boolean>& outShapeIsClosedArray) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(CalculateEdgesFromTriangles_000002CC$PostfixBurstDelegate))]
	public static void CalculateEdgesFromTriangles(ref NativeArray<Vector3>& vertices, ref NativeArray<Int32>& indices, bool duplicatesVertices, out NativeArray<Vector3>& newVertices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge, out NativeArray<Boolean>& outShapeIsClosedArray) { }

	[BurstCompile]
	internal static void CalculateEdgesFromTriangles$BurstManaged(ref NativeArray<Vector3>& vertices, ref NativeArray<Int32>& indices, bool duplicatesVertices, out NativeArray<Vector3>& newVertices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge, out NativeArray<Boolean>& outShapeIsClosedArray) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(CalculateLocalBounds_000002C6$PostfixBurstDelegate))]
	internal static void CalculateLocalBounds(ref NativeArray<Vector3>& inVertices, out Bounds retBounds) { }

	[BurstCompile]
	internal static void CalculateLocalBounds$BurstManaged(ref NativeArray<Vector3>& inVertices, out Bounds retBounds) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(CalculateProjectionInfo_000002C3$PostfixBurstDelegate))]
	internal static void CalculateProjectionInfo(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, ref NativeArray<Vector2>& outProjectionInfo) { }

	[BurstCompile]
	internal static void CalculateProjectionInfo$BurstManaged(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, ref NativeArray<Vector2>& outProjectionInfo) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(CalculateTriangles_000002C5$PostfixBurstDelegate))]
	internal static void CalculateTriangles(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, ref NativeArray<Int32>& outMeshIndices) { }

	[BurstCompile]
	internal static void CalculateTriangles$BurstManaged(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, ref NativeArray<Int32>& outMeshIndices) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(CalculateVertices_000002C4$PostfixBurstDelegate))]
	internal static void CalculateVertices(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Vector2>& inEdgeOtherPoints, ref NativeArray<ShadowMeshVertex>& outMeshVertices) { }

	[BurstCompile]
	internal static void CalculateVertices$BurstManaged(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Vector2>& inEdgeOtherPoints, ref NativeArray<ShadowMeshVertex>& outMeshVertices) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(ClipEdges_000002D0$PostfixBurstDelegate))]
	public static void ClipEdges(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, float contractEdge, out NativeArray<Vector3>& outVertices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge) { }

	[BurstCompile]
	internal static void ClipEdges$BurstManaged(ref NativeArray<Vector3>& inVertices, ref NativeArray<ShadowEdge>& inEdges, ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray, float contractEdge, out NativeArray<Vector3>& outVertices, out NativeArray<ShadowEdge>& outEdges, out NativeArray<Int32>& outShapeStartingEdge) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(GenerateInteriorMesh_000002C7$PostfixBurstDelegate))]
	private static void GenerateInteriorMesh(ref NativeArray<ShadowMeshVertex>& inVertices, ref NativeArray<Int32>& inIndices, ref NativeArray<ShadowEdge>& inEdges, out NativeArray<ShadowMeshVertex>& outVertices, out NativeArray<Int32>& outIndices, out int outStartIndex, out int outIndexCount) { }

	[BurstCompile]
	internal static void GenerateInteriorMesh$BurstManaged(ref NativeArray<ShadowMeshVertex>& inVertices, ref NativeArray<Int32>& inIndices, ref NativeArray<ShadowEdge>& inEdges, out NativeArray<ShadowMeshVertex>& outVertices, out NativeArray<Int32>& outIndices, out int outStartIndex, out int outIndexCount) { }

	public static Bounds GenerateShadowMesh(Mesh mesh, NativeArray<Vector3> inVertices, NativeArray<ShadowEdge> inEdges, NativeArray<Int32> inShapeStartingEdge, NativeArray<Boolean> inShapeIsClosedArray, bool allowContraction, bool fill, OutlineTopology topology) { }

	private static int GetClosedPathCount(ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<Boolean>& inShapeIsClosedArray) { }

	private static int GetNextShapeStart(int currentShape, Int32* inShapeStartingEdgePtr, int inShapeStartingEdgeLength, int maxValue) { }

	private static void GetPathInfo(NativeArray<ShadowEdge> inEdges, NativeArray<Int32> inShapeStartingEdge, NativeArray<Boolean> inShapeIsClosedArray, out int closedPathArrayCount, out int closedPathsCount, out int openPathArrayCount, out int openPathsCount) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(GetVertexReferenceStats_000002CA$PostfixBurstDelegate))]
	internal static void GetVertexReferenceStats(ref NativeArray<Vector3>& vertices, ref NativeArray<ShadowEdge>& edges, int vertexCount, out bool hasReusedVertices, out int newVertexCount, out NativeArray<RemappingInfo>& remappingInfo) { }

	[BurstCompile]
	internal static void GetVertexReferenceStats$BurstManaged(ref NativeArray<Vector3>& vertices, ref NativeArray<ShadowEdge>& edges, int vertexCount, out bool hasReusedVertices, out int newVertexCount, out NativeArray<RemappingInfo>& remappingInfo) { }

	public static bool IsTriangleReversed(NativeArray<Vector3> vertices, int idx0, int idx1, int idx2) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(ReverseWindingOrder_000002CD$PostfixBurstDelegate))]
	public static void ReverseWindingOrder(ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<ShadowEdge>& inOutSortedEdges) { }

	[BurstCompile]
	internal static void ReverseWindingOrder$BurstManaged(ref NativeArray<Int32>& inShapeStartingEdge, ref NativeArray<ShadowEdge>& inOutSortedEdges) { }

}

