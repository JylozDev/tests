namespace Tripolygon.UModelerX.Runtime;

public abstract class BVHNodeManager
{
	internal class BoundVolume
	{
		public Bounds bounds; //Field offset: 0x10
		public int parent; //Field offset: 0x28
		public int left; //Field offset: 0x2C
		public int right; //Field offset: 0x30
		public int offset; //Field offset: 0x34
		public int count; //Field offset: 0x38

		public bool isleaf
		{
			 get { } //Length: 8
		}

		public BoundVolume() { }

		public bool get_isleaf() { }

	}

	protected EdMesh edMesh; //Field offset: 0x10
	public int root; //Field offset: 0x18
	public List<Int32> childIDs; //Field offset: 0x20
	public List<Int32> elementIDs; //Field offset: 0x28
	public List<BoundVolume> bvs; //Field offset: 0x30
	private UInt64[] dirtyMask; //Field offset: 0x38
	private bool refitting; //Field offset: 0x40

	protected BVHNodeManager() { }

	public void AddBound(int elementID, Bounds bounds) { }

	protected void Build(Bounds[] itemBounds, Int32[] elementIDs, int bins_segment = 1, int max_depth = 12) { }

	public abstract void Build(EdMesh mesh) { }

	private static Bounds CalcBound(Bounds[] bounds, IList<Int32> index, int offset, int count) { }

	private static Bounds CalcBound(Bounds[] bounds) { }

	private Bounds CalcBVBound(IList<Int32> bv) { }

	private float CalculateBoundsOverlap(Bounds bounds1, Bounds bounds2) { }

	protected bool CheckIfBoundsExceed(Bounds origin, Bounds overlap) { }

	private int CreateLeaf(int offset, int count, Bounds bounds, int parent) { }

	private float Distance(Bounds bounds1, Bounds bounds2) { }

	public void ExpandBound(int elementID, Bounds bounds) { }

	private int FindBalancedAxis(Bounds[] bounds, Vector3 center) { }

	private int FindLeafRecur(int node, Bounds bounds) { }

	private int FindLeafRecur(int node, int id) { }

	public abstract List<Vector3> GetVerticesPos(int elementID) { }

	public void KillBounds(int elementID) { }

	private int LongestAxis(Vector3 v) { }

	private int MergeBV(List<Int32> bins, Bounds bounds, int total, int parent = -1) { }

	private int PartitionList(List<Int32> list, Bounds[] leafBounds, int offset, int count, int axis, float pivot) { }

	private void PrintInfo() { }

	public abstract bool RayHit(Camera sceneCamera, Transform tm, int elementID, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out float dist) { }

	public void Refiting() { }

	private void SetMask(int node) { }

	private int SplitBoundsBasedOnAxis(int offset, int count, Bounds[] leafBounds, Bounds bounds, int axis) { }

	private int Subdivide(int offset, int count, Bounds[] itemBounds, Bounds bounds, int parent, int level) { }

	private bool UpdateBound(int parent, int child) { }

	private ulong UpdateBVHBound(int offset, ulong mask) { }

}

