namespace Tripolygon.UModelerX.Runtime;

public class FollowEvolvingCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	[CompilerGenerated]
	[SerializeField]
	private List<List`1<Int32>> <NewFaces>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Vector3[] <Path>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private List<Vector3> <ProfilePoisitons>k__BackingField; //Field offset: 0x78
	private Int32[] vertices; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <KillVertexIDs>k__BackingField; //Field offset: 0x88

	public Int32[] KillVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public List<List`1<Int32>> NewFaces
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Vector3[] Path
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<Vector3> ProfilePoisitons
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public FollowEvolvingCommand() { }

	public void Assign(List<Vector3> path) { }

	private List<List`1<Vector3>> CalculateNewFaces() { }

	public void ClearDirtyElement() { }

	public override void CreateElement() { }

	[CompilerGenerated]
	public Int32[] get_KillVertexIDs() { }

	[CompilerGenerated]
	public List<List`1<Int32>> get_NewFaces() { }

	[CompilerGenerated]
	public Vector3[] get_Path() { }

	[CompilerGenerated]
	public List<Vector3> get_ProfilePoisitons() { }

	protected override void Initailize() { }

	public override void InitailizeShelf() { }

	public override void KillElement() { }

	public override void ModifyElement() { }

	[CompilerGenerated]
	public void set_KillVertexIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_NewFaces(List<List`1<Int32>> value) { }

	[CompilerGenerated]
	public void set_Path(Vector3[] value) { }

	[CompilerGenerated]
	public void set_ProfilePoisitons(List<Vector3> value) { }

	private void UpdatePosition() { }

}

