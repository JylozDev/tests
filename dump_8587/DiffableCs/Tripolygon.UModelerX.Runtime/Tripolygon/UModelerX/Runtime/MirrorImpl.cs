namespace Tripolygon.UModelerX.Runtime;

internal class MirrorImpl
{
	[CompilerGenerated]
	private struct <>c__DisplayClass3_0
	{
		public Dictionary<Int32, Int32> inputToMirroredEdgeVertex; //Field offset: 0x0
		public Dictionary<EdUVEdgeKey, Int32> newMirrorUVs; //Field offset: 0x8
		public EdMesh outEdMesh; //Field offset: 0x10
		public Dictionary<Int32, Int32> inputToMirroredVertex; //Field offset: 0x18
		public Dictionary<Int32, Int32> newInnerMirrorUVs; //Field offset: 0x20

	}

	private enum MirrorLoopCondition : int
	{
		None = 0,
		AllMirror = 1,
		IncidenceMirror = 2,
		ReflectionMirror = 3,
	}

	private static PlaneEx mirrorPlane; //Field offset: 0x0
	private static MirrorCache cache; //Field offset: 0xB0

	private static MirrorImpl() { }

	public MirrorImpl() { }

	[CompilerGenerated]
	internal static MirrorLoopCondition <Mirror>g__MirrorRay|3_0(ref EdFaceHelper face, ref EdLoopHelper loop, List<Int32> mirroredVertexIDs, List<Int32> realVertexIDs, List<Int32> mirroredUVIDs, List<Int32> realUVIDs, ref <>c__DisplayClass3_0 unnamed_param_6) { }

	public static EdMesh Mirror(UModelerXEditableMesh modelerMesh, EdMesh inEdMesh, EdMesh outEdMesh, PlaneEx inMirrorPlane, bool killOriginalFace = false) { }

	private static Vector3 MirrorPos(Vector3 pos, out float t) { }

	private static Vector3 MirrorRaycast(Vector3 pos, Vector3 target, out float t) { }

	private static void RemoveStraitVertex(ref List<Int32>& vertexList, ref List<Int32>& uvList) { }

}

