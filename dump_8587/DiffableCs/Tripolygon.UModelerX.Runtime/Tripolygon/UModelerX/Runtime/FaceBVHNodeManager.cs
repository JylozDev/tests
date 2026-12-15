namespace Tripolygon.UModelerX.Runtime;

public class FaceBVHNodeManager : BVHNodeManager
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public Int32[] faceIter; //Field offset: 0x10
		public Bounds[] bounds; //Field offset: 0x18
		public FaceBVHNodeManager <>4__this; //Field offset: 0x20
		public EdMesh edMesh; //Field offset: 0x28

		public <>c__DisplayClass0_0() { }

		internal void <Build>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}


	public FaceBVHNodeManager() { }

	public virtual void Build(EdMesh edMesh) { }

	private Bounds CalcFaceBound(EdMesh edMesh, int faceID) { }

	public virtual List<Vector3> GetVerticesPos(int faceID) { }

	private bool IsFaceVisibleFromCamera(Ray ray, EdMesh edMesh, int faceID) { }

	public virtual bool RayHit(Camera sceneCamera, Transform tm, int faceID, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out float dist) { }

}

