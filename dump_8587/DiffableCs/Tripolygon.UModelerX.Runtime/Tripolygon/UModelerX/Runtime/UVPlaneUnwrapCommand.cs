namespace Tripolygon.UModelerX.Runtime;

public class UVPlaneUnwrapCommand : UVPositionCommand
{
	internal enum ProjectionAxis : int
	{
		Normal = 0,
		View = 1,
		X = 2,
		Y = 3,
		Z = 4,
	}

	[CompilerGenerated]
	[SerializeField]
	private Int32[] <SelectedFaceIDs>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private ProjectionAxis <Axis>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private bool <Individual>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	[SerializeField]
	private bool <ProjectionReverse>k__BackingField; //Field offset: 0x85
	[CompilerGenerated]
	[SerializeField]
	private Matrix4x4 <WorldToCameraMatrix>k__BackingField; //Field offset: 0x88

	public ProjectionAxis Axis
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool Individual
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool ProjectionReverse
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Int32[] SelectedFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Matrix4x4 WorldToCameraMatrix
	{
		[CompilerGenerated]
		 get { } //Length: 47
		[CompilerGenerated]
		 set { } //Length: 44
	}

	private UVPlaneUnwrapCommand() { }

	public UVPlaneUnwrapCommand(UModelerXEditableMesh modelerMesh, Matrix4x4 inWorldToCameraMatrix, IEnumerable<Int32> inSelectedFaceIDs, int uvChannel, ProjectionAxis inAxis, bool inIndividual, bool inProjectionReverse = false) { }

	[CompilerGenerated]
	private int <.ctor>b__24_0(int a) { }

	[CompilerGenerated]
	public ProjectionAxis get_Axis() { }

	[CompilerGenerated]
	public bool get_Individual() { }

	[CompilerGenerated]
	public bool get_ProjectionReverse() { }

	[CompilerGenerated]
	public Int32[] get_SelectedFaceIDs() { }

	[CompilerGenerated]
	public Matrix4x4 get_WorldToCameraMatrix() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_Axis(ProjectionAxis value) { }

	[CompilerGenerated]
	public void set_Individual(bool value) { }

	[CompilerGenerated]
	public void set_ProjectionReverse(bool value) { }

	[CompilerGenerated]
	public void set_SelectedFaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_WorldToCameraMatrix(Matrix4x4 value) { }

	private void ViewportUnwrap(int faceID, Matrix4x4 matrix) { }

}

