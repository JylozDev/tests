namespace Tripolygon.UModelerX.Runtime;

public class VertexBVHNodeManager : BVHNodeManager
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public Int32[] noneEdgeVertexIter; //Field offset: 0x18
		public Bounds[] bounds; //Field offset: 0x20
		public VertexBVHNodeManager <>4__this; //Field offset: 0x28

		public <>c__DisplayClass0_0() { }

		internal bool <Build>b__0(int x) { }

		internal void <Build>b__1(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}


	public VertexBVHNodeManager() { }

	public virtual void Build(EdMesh edMesh) { }

	private Bounds CalcVertexBound(EdMesh edMesh, int vertexID) { }

	public virtual List<Vector3> GetVerticesPos(int vertexID) { }

	private bool IsFaceBlocking(Camera sceneCamera, Transform tm, Ray ray, EdMesh edMesh, bool cameraBasedSelect, bool backfaceSelect, HashSet<Int32> faceIDs) { }

	private bool IsVertexVisibleFromCamera(EdMesh edMesh, HashSet<Int32> faceIDs, Vector3 localCameraPos) { }

	public virtual bool RayHit(Camera sceneCamera, Transform tm, int vertexID, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out float dist) { }

}

