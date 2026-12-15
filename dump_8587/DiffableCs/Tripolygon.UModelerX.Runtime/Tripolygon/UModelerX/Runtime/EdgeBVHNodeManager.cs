namespace Tripolygon.UModelerX.Runtime;

public class EdgeBVHNodeManager : BVHNodeManager
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public Int32[] noneFaceEdgeIter; //Field offset: 0x18
		public Bounds[] bounds; //Field offset: 0x20
		public EdgeBVHNodeManager <>4__this; //Field offset: 0x28

		public <>c__DisplayClass0_0() { }

		internal bool <Build>b__0(int x) { }

		internal void <Build>b__1(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}


	public EdgeBVHNodeManager() { }

	public virtual void Build(EdMesh edMesh) { }

	private Bounds CalcEdgeBound(EdMesh edMesh, int edgeID) { }

	public virtual List<Vector3> GetVerticesPos(int edgeID) { }

	private bool IsEdgeVisibleFromCamera(Ray ray, EdMesh edMesh, HashSet<Int32> faceIDs) { }

	private bool IsFaceBlocking(Camera sceneCamera, Transform tm, Ray ray, EdMesh edMesh, bool cameraBasedSelect, bool backfaceSelect, HashSet<Int32> faceIDs) { }

	public virtual bool RayHit(Camera sceneCamera, Transform tm, int edgeID, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out float dist) { }

}

