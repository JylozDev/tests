namespace Tripolygon.UModelerX.Editor.Modelings;

public class InsetCommand : EdMeshShelfCommand, IEdMeshShelfExecutor, IBoolean2DShelf
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private float <Thickness>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private bool <Group>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	[SerializeField]
	private bool <Bridge>k__BackingField; //Field offset: 0x75
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <FaceLoopVertexIDs>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <FaceVerticesCounts>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private List<Vector3> <FaceNormals>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private List<Boolean> <FaceLoopEnables>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <FaceGroupIDs>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private List<Boolean> <FaceGroupUnwrapped>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private int <GroupIndex>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <RemakeFaceIDs>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <RemakeEdgeIDs>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <InnerAliveVertexIDs>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <InsetVertexIDs>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private List<Vector3> <InsetVertexPoses>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private List<Vector3> <InsetVertexNormals>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <InsetUVIDs>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <FaceLoopUVIDs>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private List<Vector2> <InsetUVPoses>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private List<Vector2> <InsetUVDirections>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private List<Int32> <InsetFaceIDs>k__BackingField; //Field offset: 0x100
	public Int32[][] BooleanFaceIDs; //Field offset: 0x108

	private bool Bridge
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public List<Int32> FaceGroupIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Boolean> FaceGroupUnwrapped
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<Boolean> FaceLoopEnables
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> FaceLoopUVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> FaceLoopVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<Vector3> FaceNormals
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> FaceVerticesCounts
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	private bool Group
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public int GroupIndex
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public List<Int32> InnerAliveVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> InsetFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Vector2> InsetUVDirections
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> InsetUVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Vector2> InsetUVPoses
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> InsetVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Vector3> InsetVertexNormals
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Vector3> InsetVertexPoses
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	private bool IsThickness
	{
		private get { } //Length: 23
	}

	public List<Int32> RemakeEdgeIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<Int32> RemakeFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	private float Thickness
	{
		[CompilerGenerated]
		private get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	private override Int32[][] Tripolygon.UModelerX.Runtime.IBoolean2DShelf.NewFaceIDs
	{
		private get { } //Length: 1426
	}

	public InsetCommand() { }

	public void Assign(IEnumerable<Int32> inFaceIDs, float inThickness, bool inGroup, bool inBridge) { }

	private void CreateBridgedFaces() { }

	private void CreateBridgedGroupedFaces() { }

	private void CreateBridgelessFaces() { }

	private void CreateElement() { }

	[CompilerGenerated]
	private bool get_Bridge() { }

	[CompilerGenerated]
	public List<Int32> get_FaceGroupIDs() { }

	[CompilerGenerated]
	public List<Boolean> get_FaceGroupUnwrapped() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public List<Boolean> get_FaceLoopEnables() { }

	[CompilerGenerated]
	public List<Int32> get_FaceLoopUVIDs() { }

	[CompilerGenerated]
	public List<Int32> get_FaceLoopVertexIDs() { }

	[CompilerGenerated]
	public List<Vector3> get_FaceNormals() { }

	[CompilerGenerated]
	public List<Int32> get_FaceVerticesCounts() { }

	[CompilerGenerated]
	private bool get_Group() { }

	[CompilerGenerated]
	public int get_GroupIndex() { }

	[CompilerGenerated]
	public List<Int32> get_InnerAliveVertexIDs() { }

	[CompilerGenerated]
	public List<Int32> get_InsetFaceIDs() { }

	[CompilerGenerated]
	public List<Vector2> get_InsetUVDirections() { }

	[CompilerGenerated]
	public List<Int32> get_InsetUVIDs() { }

	[CompilerGenerated]
	public List<Vector2> get_InsetUVPoses() { }

	[CompilerGenerated]
	public List<Int32> get_InsetVertexIDs() { }

	[CompilerGenerated]
	public List<Vector3> get_InsetVertexNormals() { }

	[CompilerGenerated]
	public List<Vector3> get_InsetVertexPoses() { }

	private bool get_IsThickness() { }

	[CompilerGenerated]
	public List<Int32> get_RemakeEdgeIDs() { }

	[CompilerGenerated]
	public List<Int32> get_RemakeFaceIDs() { }

	[CompilerGenerated]
	private float get_Thickness() { }

	private float GetArea(Path64 path) { }

	private Vector3 GetInsetNormal(Vector3 prevPos, Vector3 pos, Vector3 nextPos, Vector3 normal) { }

	private Vector3 GetInsetVertexNormal(Vector3 pos, Vector3 nextPos, Vector3 normal) { }

	private Paths64 GetOffsetSolution(Path64 path, float k) { }

	private int GetSolutionCount(Paths64 paths) { }

	private void ModifyElement() { }

	[CompilerGenerated]
	private void set_Bridge(bool value) { }

	[CompilerGenerated]
	public void set_FaceGroupIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_FaceGroupUnwrapped(List<Boolean> value) { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_FaceLoopEnables(List<Boolean> value) { }

	[CompilerGenerated]
	public void set_FaceLoopUVIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_FaceLoopVertexIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_FaceNormals(List<Vector3> value) { }

	[CompilerGenerated]
	public void set_FaceVerticesCounts(List<Int32> value) { }

	[CompilerGenerated]
	private void set_Group(bool value) { }

	[CompilerGenerated]
	public void set_GroupIndex(int value) { }

	[CompilerGenerated]
	public void set_InnerAliveVertexIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_InsetFaceIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_InsetUVDirections(List<Vector2> value) { }

	[CompilerGenerated]
	public void set_InsetUVIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_InsetUVPoses(List<Vector2> value) { }

	[CompilerGenerated]
	public void set_InsetVertexIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_InsetVertexNormals(List<Vector3> value) { }

	[CompilerGenerated]
	public void set_InsetVertexPoses(List<Vector3> value) { }

	[CompilerGenerated]
	public void set_RemakeEdgeIDs(List<Int32> value) { }

	[CompilerGenerated]
	public void set_RemakeFaceIDs(List<Int32> value) { }

	[CompilerGenerated]
	private void set_Thickness(float value) { }

	private override Int32[][] Tripolygon.UModelerX.Runtime.IBoolean2DShelf.get_NewFaceIDs() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

}

